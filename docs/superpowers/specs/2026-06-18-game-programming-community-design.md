# 游戏编程社区 - 设计文档

> 日期：2026-06-18
> 状态：设计已确认

## 1. 项目概述

一个专注**游戏编程**领域的兴趣社群网站，用户可发布技术帖子、交流讨论、私信互动。社区围绕游戏开发相关引擎（Unity、Unreal）、编程语言（C++、C#）、技术领域（图形、物理、AI）等内容组织。

## 2. 技术栈

| 层级 | 技术选型 |
|------|---------|
| **前端** | React 18 + Vite + React Router + Zustand + TailwindCSS + TipTap（富文本编辑器） |
| **后端** | Spring Boot 3 + Spring Security + JWT + MyBatis-Plus |
| **数据库** | PostgreSQL（含全文搜索 tsvector + GIN 索引） |
| **通信** | RESTful JSON API |
| **部署** | Nginx（前端静态资源） + Spring Boot Jar + PostgreSQL |

## 3. 系统架构

```
┌─────────────────────────────────────┐
│         React SPA (Vite)            │
│  ┌───────┐ ┌──────┐ ┌───────────┐  │
│  │ 页面层 │ │状态管理│ │ HTTP客户端│  │
│  └───┬───┘ └──────┘ └─────┬─────┘  │
└──────┼─────────────────────┼────────┘
       │        REST API     │
┌──────┼─────────────────────┼────────┐
│  ┌───┴─────────────────────┴──────┐ │
│  │   Spring Boot (REST API)       │ │
│  │  ┌──────────────────────────┐  │ │
│  │  │  Controller 层           │  │ │
│  │  ├──────────────────────────┤  │ │
│  │  │  Service 层              │  │ │
│  │  ├──────────────────────────┤  │ │
│  │  │  Repository 层           │  │ │
│  │  └──────────────────────────┘  │ │
│  └────────────────────────────────┘ │
└──────┼──────────────────────────────┘
       │
┌──────┴──────────────────────────────┐
│         PostgreSQL                  │
│  users / posts / comments / tags    │
│  categories / messages / likes      │
└─────────────────────────────────────┘
```

### 后端三层架构

- **Controller 层**：仅负责 HTTP 交互，逻辑行数 < 5 行
- **Service 层**：核心业务逻辑所在，不直接操作数据库连接
- **Repository 层**：仅负责数据存取，不含业务规则

## 4. 数据库模型

### 表结构

```sql
-- 用户表
CREATE TABLE users (
    id BIGSERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    email VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    avatar_url VARCHAR(255),
    bio TEXT,
    website VARCHAR(255),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP NOT NULL DEFAULT NOW()
);

-- 分类表（Unity / Unreal / 图形编程 / 游戏AI / 物理引擎 ...）
CREATE TABLE categories (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    slug VARCHAR(50) NOT NULL UNIQUE,
    description TEXT,
    sort_order INT NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);

-- 标签表（C++ / C# / 着色器 / 性能优化 ...）
CREATE TABLE tags (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    slug VARCHAR(50) NOT NULL UNIQUE,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);

-- 帖子表
CREATE TABLE posts (
    id BIGSERIAL PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    content TEXT NOT NULL,
    user_id BIGINT NOT NULL REFERENCES users(id),
    category_id BIGINT REFERENCES categories(id),
    view_count INT NOT NULL DEFAULT 0,
    like_count INT NOT NULL DEFAULT 0,
    comment_count INT NOT NULL DEFAULT 0,
    is_pinned BOOLEAN NOT NULL DEFAULT FALSE,
    is_essence BOOLEAN NOT NULL DEFAULT FALSE,
    search_vector TSVECTOR,
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_posts_search_vector ON posts USING GIN(search_vector);
CREATE INDEX idx_posts_user_id ON posts(user_id);
CREATE INDEX idx_posts_category_id ON posts(category_id);
CREATE INDEX idx_posts_created_at ON posts(created_at DESC);

-- 帖子-标签关联表
CREATE TABLE post_tags (
    post_id BIGINT NOT NULL REFERENCES posts(id),
    tag_id BIGINT NOT NULL REFERENCES tags(id),
    PRIMARY KEY (post_id, tag_id)
);

-- 评论表（支持楼中楼回复）
CREATE TABLE comments (
    id BIGSERIAL PRIMARY KEY,
    content TEXT NOT NULL,
    post_id BIGINT NOT NULL REFERENCES posts(id),
    user_id BIGINT NOT NULL REFERENCES users(id),
    parent_id BIGINT REFERENCES comments(id),
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_comments_post_id ON comments(post_id);

-- 点赞表
CREATE TABLE post_likes (
    id BIGSERIAL PRIMARY KEY,
    post_id BIGINT NOT NULL REFERENCES posts(id),
    user_id BIGINT NOT NULL REFERENCES users(id),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    UNIQUE (post_id, user_id)
);

-- 私信表
CREATE TABLE messages (
    id BIGSERIAL PRIMARY KEY,
    content TEXT NOT NULL,
    sender_id BIGINT NOT NULL REFERENCES users(id),
    receiver_id BIGINT NOT NULL REFERENCES users(id),
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_messages_sender_id ON messages(sender_id);
CREATE INDEX idx_messages_receiver_id ON messages(receiver_id);
```

### 关键设计说明

- **全文搜索**：posts.search_vector 使用 tsvector 类型 + GIN 索引，覆盖标题和内容联合搜索，通过数据库触发器自动更新
- **楼中楼**：comments.parent_id 自关联，支持嵌套回复
- **计数冗余**：like_count、comment_count 冗余在 posts 表，避免频繁 COUNT 查询
- **精华帖**：is_essence 标记优质内容

## 5. API 设计

### 认证模块
| 方法 | 路径 | 说明 |
|------|------|------|
| POST | /api/auth/register | 注册 |
| POST | /api/auth/login | 登录，返回 JWT |
| POST | /api/auth/refresh | 刷新 Token |

### 用户模块
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/users/{id} | 用户个人信息 |
| PUT | /api/users/profile | 编辑个人资料 |
| GET | /api/users/{id}/posts | 用户发布的帖子列表 |

### 帖子模块
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/posts | 帖子列表（分页，支持分类/标签过滤） |
| POST | /api/posts | 发布帖子 |
| GET | /api/posts/{id} | 帖子详情 |
| PUT | /api/posts/{id} | 编辑帖子 |
| DELETE | /api/posts/{id} | 删除帖子 |
| POST | /api/posts/{id}/like | 点赞/取消点赞 |

### 评论模块
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/posts/{id}/comments | 获取帖子评论（树形结构） |
| POST | /api/posts/{id}/comments | 发表评论 |
| DELETE | /api/comments/{id} | 删除评论 |

### 分类/标签模块
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/categories | 获取所有分类 |
| GET | /api/tags | 获取所有标签 |
| GET | /api/categories/{id}/posts | 按分类查帖子 |
| GET | /api/tags/{id}/posts | 按标签查帖子 |

### 搜索模块
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/search?q=xxx | 全文搜索帖子 |

### 私信模块
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/messages | 消息列表（按会话分组） |
| POST | /api/messages | 发送私信 |
| GET | /api/messages/conversation/{userId} | 与某用户的聊天记录 |

### 统一响应格式
```json
{
  "code": 200,
  "message": "success",
  "data": {}
}
```
错误码：200 成功、400 参数错误、401 未登录、403 无权限、404 未找到、500 服务端异常

## 6. 前端页面与组件

### 路由
```
/                    → 首页（时间线/热门）
/login               → 登录页
/register            → 注册页
/categories          → 分类浏览
/categories/:id      → 分类下帖子列表
/tags/:id            → 标签下帖子列表
/posts/:id           → 帖子详情
/posts/new           → 发布帖子
/users/:id           → 个人主页
/users/:id/settings  → 编辑资料
/search?q=xxx        → 搜索结果
/messages            → 私信列表
/messages/:userId    → 聊天窗口
```

### 组件划分
```
components/
├── common/          Button, Input, Modal, Pagination, Loading, ErrorBoundary
├── layout/          Header, Sidebar, Footer
├── post/            PostCard, PostDetail, PostEditor, PostActions, PostList
├── comment/         CommentItem, CommentTree, CommentInput
├── user/            UserCard, UserProfile, UserPosts
├── message/         ConversationList, ChatWindow
└── search/          SearchResults
```

### 状态管理（Zustand）
- useAuthStore：登录状态、Token
- usePostStore：帖子列表、当前帖子
- useMessageStore：会话列表、未读计数

## 7. 认证与安全

- **注册/登录**：密码 BCrypt 加密存储
- **JWT**：access token（短时效 2h）+ refresh token（长时效 7d）
- **前端存储**：localStorage，axios 拦截器统一注入 Authorization header
- **Token 刷新**：401 时自动尝试 refresh，失败跳转登录页
- **Spring Security**：JWT 过滤器 + 接口权限注解

## 8. 错误处理与日志

- **后端**：@ControllerAdvice 全局统一异常拦截
- **日志**：关键业务节点（注册、登录、发帖、私信）打印带 Trace ID 的日志
- **前端**：axios 响应拦截器统一处理异常，Toast 提示

## 9. 测试策略

- **后端**：JUnit + Mockito（Service 层单元测试）+ MockMvc（Controller 层测试）
- **前端**：Vitest 测试工具函数和 Store

## 10. 部署方案

- **前端**：Vite build → dist/ → Nginx 静态托管
- **后端**：Maven package → jar → Java 17 运行
- **数据库**：PostgreSQL 独立实例
- 可选 Docker Compose 一键编排
