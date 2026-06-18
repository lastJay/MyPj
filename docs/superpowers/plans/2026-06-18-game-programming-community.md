# 游戏编程社区 — 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 构建一个游戏编程兴趣社群网站，支持发帖、评论、分类/标签浏览、全文搜索、用户主页和私信功能。

**架构:** React SPA (Vite) + Spring Boot 3 REST API + PostgreSQL，严格 Controller → Service → Repository 三层架构。

**Tech Stack:** React 18, Vite, TailwindCSS, Zustand, TipTap, Spring Boot 3, Spring Security, JWT, MyBatis-Plus, PostgreSQL

## 全局约束

- 严格遵循 Controller → Service → Repository 三层架构，Controller 逻辑行数 < 5 行
- 所有 API 统一返回 `{ code, message, data }` 格式
- 密码使用 BCrypt 加密
- JWT access token 时效 2h，refresh token 时效 7d
- 数据库操作用参数化查询，禁止拼接 SQL
- 后端日志关键节点带 Trace ID
- 前端组件原子化设计，Props 透传不超过 3 层
- 命名全英文语义化，禁止 `a`、`b`、`tmp` 等无意义命名

---
### Task 1: 后端项目脚手架

**Files:**
- Create: `backend/pom.xml`
- Create: `backend/src/main/java/com/gamecommunity/GameCommunityApplication.java`
- Create: `backend/src/main/resources/application.yml`
- Create: `backend/src/test/resources/application-test.yml`

**Interfaces:**
- Produces: Spring Boot 3 项目骨架，包含所有依赖声明和数据库配置

- [ ] **Step 1: 创建 pom.xml**

```xml
<?xml version="1.0" encoding="UTF-8"?>
<project xmlns="http://maven.apache.org/POM/4.0.0"
         xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
         xsi:schemaLocation="http://maven.apache.org/POM/4.0.0
         https://maven.apache.org/xsd/maven-4.0.0.xsd">
    <modelVersion>4.0.0</modelVersion>
    <parent>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-parent</artifactId>
        <version>3.2.5</version>
        <relativePath/>
    </parent>
    <groupId>com.gamecommunity</groupId>
    <artifactId>game-community</artifactId>
    <version>0.0.1-SNAPSHOT</version>
    <name>game-community</name>

    <properties>
        <java.version>17</java.version>
    </properties>

    <dependencies>
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-starter-web</artifactId>
        </dependency>
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-starter-security</artifactId>
        </dependency>
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-starter-validation</artifactId>
        </dependency>
        <dependency>
            <groupId>com.baomidou</groupId>
            <artifactId>mybatis-plus-spring-boot3-starter</artifactId>
            <version>3.5.7</version>
        </dependency>
        <dependency>
            <groupId>org.postgresql</groupId>
            <artifactId>postgresql</artifactId>
            <scope>runtime</scope>
        </dependency>
        <dependency>
            <groupId>io.jsonwebtoken</groupId>
            <artifactId>jjwt-api</artifactId>
            <version>0.12.5</version>
        </dependency>
        <dependency>
            <groupId>io.jsonwebtoken</groupId>
            <artifactId>jjwt-impl</artifactId>
            <version>0.12.5</version>
            <scope>runtime</scope>
        </dependency>
        <dependency>
            <groupId>io.jsonwebtoken</groupId>
            <artifactId>jjwt-jackson</artifactId>
            <version>0.12.5</version>
            <scope>runtime</scope>
        </dependency>
        <dependency>
            <groupId>org.projectlombok</groupId>
            <artifactId>lombok</artifactId>
            <optional>true</optional>
        </dependency>
        <dependency>
            <groupId>org.springframework.boot</groupId>
            <artifactId>spring-boot-starter-test</artifactId>
            <scope>test</scope>
        </dependency>
        <dependency>
            <groupId>org.springframework.security</groupId>
            <artifactId>spring-security-test</artifactId>
            <scope>test</scope>
        </dependency>
    </dependencies>

    <build>
        <plugins>
            <plugin>
                <groupId>org.springframework.boot</groupId>
                <artifactId>spring-boot-maven-plugin</artifactId>
                <configuration>
                    <excludes>
                        <exclude>
                            <groupId>org.projectlombok</groupId>
                            <artifactId>lombok</artifactId>
                        </exclude>
                    </excludes>
                </configuration>
            </plugin>
        </plugins>
    </build>
</project>
```

- [ ] **Step 2: 创建应用主类**

```java
package com.gamecommunity;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;

@SpringBootApplication
public class GameCommunityApplication {
    public static void main(String[] args) {
        SpringApplication.run(GameCommunityApplication.class, args);
    }
}
```

- [ ] **Step 3: 创建 application.yml**

```yaml
server:
  port: 8080

spring:
  datasource:
    url: jdbc:postgresql://localhost:5432/game_community
    username: ${DB_USERNAME:postgres}
    password: ${DB_PASSWORD:postgres}
  jackson:
    property-naming-strategy: SNAKE_CASE
    date-format: yyyy-MM-dd HH:mm:ss
    time-zone: Asia/Shanghai

mybatis-plus:
  configuration:
    map-underscore-to-camel-case: true
  global-config:
    db-config:
      id-type: auto

jwt:
  secret: ${JWT_SECRET:dev-secret-key-game-community-2026-at-least-256-bits-long}
  access-token-expiration: 7200000
  refresh-token-expiration: 604800000
```

- [ ] **Step 4: 创建测试配置**

```yaml
# backend/src/test/resources/application-test.yml
spring:
  datasource:
    url: jdbc:h2:mem:testdb;DB_CLOSE_DELAY=-1
    driver-class-name: org.h2.Driver
    username: sa
    password:
  h2:
    console:
      enabled: true
```

- [ ] **Step 5: 验证项目可编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS（无错误输出）

- [ ] **Step 6: Commit**

```bash
git add backend/pom.xml backend/src/
git commit -m "feat: scaffold Spring Boot 3 backend project"
```

---
### Task 2: 数据库 Migration + 实体类

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/model/entity/User.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/Post.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/Comment.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/Category.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/Tag.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/Message.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/PostLike.java`
- Create: `backend/src/main/java/com/gamecommunity/model/entity/PostTag.java`
- Create: `backend/src/main/resources/db/migration/V1__init_schema.sql`

**Interfaces:**
- Produces: 所有 JPA/MyBatis-Plus 实体类 + SQL 建表脚本

- [ ] **Step 1: 创建数据库初始化 SQL**

```sql
-- backend/src/main/resources/db/migration/V1__init_schema.sql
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

CREATE TABLE categories (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    slug VARCHAR(50) NOT NULL UNIQUE,
    description TEXT,
    sort_order INT NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE tags (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    slug VARCHAR(50) NOT NULL UNIQUE,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);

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

CREATE TABLE post_tags (
    post_id BIGINT NOT NULL REFERENCES posts(id),
    tag_id BIGINT NOT NULL REFERENCES tags(id),
    PRIMARY KEY (post_id, tag_id)
);

CREATE TABLE comments (
    id BIGSERIAL PRIMARY KEY,
    content TEXT NOT NULL,
    post_id BIGINT NOT NULL REFERENCES posts(id),
    user_id BIGINT NOT NULL REFERENCES users(id),
    parent_id BIGINT REFERENCES comments(id),
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_comments_post_id ON comments(post_id);

CREATE TABLE post_likes (
    id BIGSERIAL PRIMARY KEY,
    post_id BIGINT NOT NULL REFERENCES posts(id),
    user_id BIGINT NOT NULL REFERENCES users(id),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    UNIQUE (post_id, user_id)
);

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

-- 全文搜索触发器
CREATE FUNCTION posts_search_update() RETURNS TRIGGER AS $$
BEGIN
    NEW.search_vector := to_tsvector('simple', COALESCE(NEW.title, '') || ' ' || COALESCE(NEW.content, ''));
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_posts_search_vector
    BEFORE INSERT OR UPDATE ON posts
    FOR EACH ROW EXECUTE FUNCTION posts_search_update();

-- 插入初始分类
INSERT INTO categories (name, slug, description, sort_order) VALUES
    ('Unity', 'unity', 'Unity 引擎开发相关讨论', 1),
    ('Unreal Engine', 'unreal', 'Unreal Engine 开发相关讨论', 2),
    ('图形编程', 'graphics', '渲染、着色器、图形学技术', 3),
    ('游戏AI', 'game-ai', '游戏人工智能、行为树、寻路', 4),
    ('物理引擎', 'physics', '物理模拟、碰撞检测、刚体', 5),
    ('音频编程', 'audio', '游戏音频、FMOD、Wwise', 6),
    ('性能优化', 'performance', '优化技巧、Profiling、内存管理', 7),
    ('工具开发', 'tools', '编辑器工具、Pipeline 开发', 8);
```

- [ ] **Step 2: 创建所有实体类**

```java
// User.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("users")
public class User {
    @TableId(type = IdType.AUTO)
    private Long id;
    private String username;
    private String email;
    private String passwordHash;
    private String avatarUrl;
    private String bio;
    private String website;
    @TableField(fill = FieldFill.INSERT)
    private LocalDateTime createdAt;
    @TableField(fill = FieldFill.INSERT_UPDATE)
    private LocalDateTime updatedAt;
}
```

```java
// Post.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("posts")
public class Post {
    @TableId(type = IdType.AUTO)
    private Long id;
    private String title;
    private String content;
    private Long userId;
    private Long categoryId;
    private Integer viewCount;
    private Integer likeCount;
    private Integer commentCount;
    private Boolean isPinned;
    private Boolean isEssence;
    private LocalDateTime createdAt;
    private LocalDateTime updatedAt;
}
```

```java
// Category.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("categories")
public class Category {
    @TableId(type = IdType.AUTO)
    private Long id;
    private String name;
    private String slug;
    private String description;
    private Integer sortOrder;
    private LocalDateTime createdAt;
}
```

```java
// Tag.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("tags")
public class Tag {
    @TableId(type = IdType.AUTO)
    private Long id;
    private String name;
    private String slug;
    private LocalDateTime createdAt;
}
```

```java
// Comment.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("comments")
public class Comment {
    @TableId(type = IdType.AUTO)
    private Long id;
    private String content;
    private Long postId;
    private Long userId;
    private Long parentId;
    private LocalDateTime createdAt;
}
```

```java
// Message.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("messages")
public class Message {
    @TableId(type = IdType.AUTO)
    private Long id;
    private String content;
    private Long senderId;
    private Long receiverId;
    private Boolean isRead;
    private LocalDateTime createdAt;
}
```

```java
// PostLike.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data
@TableName("post_likes")
public class PostLike {
    @TableId(type = IdType.AUTO)
    private Long id;
    private Long postId;
    private Long userId;
    private LocalDateTime createdAt;
}
```

```java
// PostTag.java
package com.gamecommunity.model.entity;
import com.baomidou.mybatisplus.annotation.*;
import lombok.Data;

@Data
@TableName("post_tags")
public class PostTag {
    private Long postId;
    private Long tagId;
}
```

- [ ] **Step 3: 创建 MyBatis-Plus 自动填充处理器**

```java
package com.gamecommunity.config;

import com.baomidou.mybatisplus.core.handlers.MetaObjectHandler;
import org.apache.ibatis.reflection.MetaObject;
import org.springframework.stereotype.Component;
import java.time.LocalDateTime;

@Component
public class MyMetaObjectHandler implements MetaObjectHandler {
    @Override
    public void insertFill(MetaObject metaObject) {
        this.strictInsertFill(metaObject, "createdAt", LocalDateTime::now, LocalDateTime.class);
        this.strictInsertFill(metaObject, "updatedAt", LocalDateTime::now, LocalDateTime.class);
    }

    @Override
    public void updateFill(MetaObject metaObject) {
        this.strictUpdateFill(metaObject, "updatedAt", LocalDateTime::now, LocalDateTime.class);
    }
}
```

- [ ] **Step 4: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 5: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/model/ backend/src/main/resources/ backend/src/main/java/com/gamecommunity/config/
git commit -m "feat: add database schema and entity models"
```

---
### Task 3: 统一响应 + 全局异常处理 + JWT 安全

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/common/ApiResponse.java`
- Create: `backend/src/main/java/com/gamecommunity/common/ErrorCode.java`
- Create: `backend/src/main/java/com/gamecommunity/common/GlobalExceptionHandler.java`
- Create: `backend/src/main/java/com/gamecommunity/security/JwtProvider.java`
- Create: `backend/src/main/java/com/gamecommunity/security/JwtAuthenticationFilter.java`
- Create: `backend/src/main/java/com/gamecommunity/security/UserDetailsServiceImpl.java`
- Create: `backend/src/main/java/com/gamecommunity/config/SecurityConfig.java`
- Create: `backend/src/main/java/com/gamecommunity/config/WebConfig.java`

**Interfaces:**
- Consumes: 实体类 (Task 2)
- Produces: `JwtProvider.generateAccessToken(userId)`, `JwtProvider.validateToken(token)`, `ApiResponse.success(data)`, `ApiResponse.error(code, message)`

- [ ] **Step 1: 创建 ApiResponse**

```java
package com.gamecommunity.common;

import lombok.Data;

@Data
public class ApiResponse<T> {
    private int code;
    private String message;
    private T data;

    public static <T> ApiResponse<T> success(T data) {
        ApiResponse<T> resp = new ApiResponse<>();
        resp.code = 200;
        resp.message = "success";
        resp.data = data;
        return resp;
    }

    public static <T> ApiResponse<T> error(int code, String message) {
        ApiResponse<T> resp = new ApiResponse<>();
        resp.code = code;
        resp.message = message;
        return resp;
    }

    public static <T> ApiResponse<T> error(ErrorCode errorCode) {
        return error(errorCode.getCode(), errorCode.getMessage());
    }
}
```

- [ ] **Step 2: 创建 ErrorCode**

```java
package com.gamecommunity.common;

import lombok.Getter;

@Getter
public enum ErrorCode {
    BAD_REQUEST(400, "参数错误"),
    UNAUTHORIZED(401, "未登录"),
    FORBIDDEN(403, "无权限"),
    NOT_FOUND(404, "资源不存在"),
    USERNAME_EXISTS(40001, "用户名已存在"),
    EMAIL_EXISTS(40002, "邮箱已注册"),
    INVALID_CREDENTIALS(40003, "用户名或密码错误"),
    INTERNAL_ERROR(500, "服务器内部错误");

    private final int code;
    private final String message;

    ErrorCode(int code, String message) {
        this.code = code;
        this.message = message;
    }
}
```

- [ ] **Step 3: 创建全局异常处理器**

```java
package com.gamecommunity.common;

import lombok.extern.slf4j.Slf4j;
import org.springframework.http.HttpStatus;
import org.springframework.validation.FieldError;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import java.util.UUID;

@Slf4j
@RestControllerAdvice
public class GlobalExceptionHandler {

    @ExceptionHandler(MethodArgumentNotValidException.class)
    @ResponseStatus(HttpStatus.BAD_REQUEST)
    public ApiResponse<Void> handleValidation(MethodArgumentNotValidException e) {
        String msg = e.getBindingResult().getFieldErrors().stream()
                .map(FieldError::getDefaultMessage)
                .reduce((a, b) -> a + "; " + b)
                .orElse("参数验证失败");
        return ApiResponse.error(400, msg);
    }

    @ExceptionHandler(IllegalArgumentException.class)
    @ResponseStatus(HttpStatus.BAD_REQUEST)
    public ApiResponse<Void> handleIllegalArg(IllegalArgumentException e) {
        return ApiResponse.error(400, e.getMessage());
    }

    @ExceptionHandler(RuntimeException.class)
    @ResponseStatus(HttpStatus.INTERNAL_SERVER_ERROR)
    public ApiResponse<Void> handleRuntime(RuntimeException e) {
        String traceId = UUID.randomUUID().toString().substring(0, 8);
        log.error("[{}] Internal error", traceId, e);
        return ApiResponse.error(500, "服务器内部错误，Trace ID: " + traceId);
    }
}
```

- [ ] **Step 4: 创建 JwtProvider**

```java
package com.gamecommunity.security;

import io.jsonwebtoken.*;
import io.jsonwebtoken.security.Keys;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.crypto.SecretKey;
import java.nio.charset.StandardCharsets;
import java.util.Date;

@Component
public class JwtProvider {

    private final SecretKey key;
    private final long accessExpiration;
    private final long refreshExpiration;

    public JwtProvider(
            @Value("${jwt.secret}") String secret,
            @Value("${jwt.access-token-expiration}") long accessExpiration,
            @Value("${jwt.refresh-token-expiration}") long refreshExpiration) {
        this.key = Keys.hmacShaKeyFor(secret.getBytes(StandardCharsets.UTF_8));
        this.accessExpiration = accessExpiration;
        this.refreshExpiration = refreshExpiration;
    }

    public String generateAccessToken(Long userId) {
        return Jwts.builder()
                .subject(String.valueOf(userId))
                .issuedAt(new Date())
                .expiration(new Date(System.currentTimeMillis() + accessExpiration))
                .signWith(key)
                .compact();
    }

    public String generateRefreshToken(Long userId) {
        return Jwts.builder()
                .subject(String.valueOf(userId))
                .issuedAt(new Date())
                .expiration(new Date(System.currentTimeMillis() + refreshExpiration))
                .signWith(key)
                .compact();
    }

    public Long validateToken(String token) {
        try {
            String subject = Jwts.parser()
                    .verifyWith(key)
                    .build()
                    .parseSignedClaims(token)
                    .getPayload()
                    .getSubject();
            return Long.parseLong(subject);
        } catch (JwtException | IllegalArgumentException e) {
            return null;
        }
    }
}
```

- [ ] **Step 5: 创建 JwtAuthenticationFilter**

```java
package com.gamecommunity.security;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import lombok.RequiredArgsConstructor;
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;

import java.io.IOException;
import java.util.Collections;

@Component
@RequiredArgsConstructor
public class JwtAuthenticationFilter extends OncePerRequestFilter {

    private final JwtProvider jwtProvider;

    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
                                    FilterChain filterChain) throws ServletException, IOException {
        String header = request.getHeader("Authorization");
        if (header != null && header.startsWith("Bearer ")) {
            String token = header.substring(7);
            Long userId = jwtProvider.validateToken(token);
            if (userId != null) {
                var auth = new UsernamePasswordAuthenticationToken(
                        userId, null, Collections.emptyList());
                SecurityContextHolder.getContext().setAuthentication(auth);
            }
        }
        filterChain.doFilter(request, response);
    }
}
```

- [ ] **Step 6: 创建 UserDetailsServiceImpl**

```java
package com.gamecommunity.security;

import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.stereotype.Service;

import java.util.Collections;

@Service
@RequiredArgsConstructor
public class UserDetailsServiceImpl implements UserDetailsService {

    private final UserRepository userRepository;

    @Override
    public UserDetails loadUserByUsername(String username) throws UsernameNotFoundException {
        User user = userRepository.findByUsername(username);
        if (user == null) {
            throw new UsernameNotFoundException("用户不存在");
        }
        return new org.springframework.security.core.userdetails.User(
                String.valueOf(user.getId()), user.getPasswordHash(), Collections.emptyList());
    }
}
```

- [ ] **Step 7: 创建 SecurityConfig**

```java
package com.gamecommunity.config;

import com.gamecommunity.security.JwtAuthenticationFilter;
import lombok.RequiredArgsConstructor;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity;
import org.springframework.security.config.http.SessionCreationPolicy;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.security.web.SecurityFilterChain;
import org.springframework.security.web.authentication.UsernamePasswordAuthenticationFilter;

@Configuration
@EnableWebSecurity
@RequiredArgsConstructor
public class SecurityConfig {

    private final JwtAuthenticationFilter jwtFilter;

    @Bean
    public SecurityFilterChain filterChain(HttpSecurity http) throws Exception {
        http.csrf(csrf -> csrf.disable())
            .sessionManagement(sm -> sm.sessionCreationPolicy(SessionCreationPolicy.STATELESS))
            .authorizeHttpRequests(auth -> auth
                .requestMatchers("/api/auth/**").permitAll()
                .requestMatchers("/api/categories/**", "/api/tags/**").permitAll()
                .requestMatchers("/api/posts", "/api/posts/*").permitAll()
                .requestMatchers("/api/posts/*/comments").permitAll()
                .requestMatchers("/api/search/**").permitAll()
                .anyRequest().authenticated()
            )
            .addFilterBefore(jwtFilter, UsernamePasswordAuthenticationFilter.class);
        return http.build();
    }

    @Bean
    public PasswordEncoder passwordEncoder() {
        return new BCryptPasswordEncoder();
    }
}
```

- [ ] **Step 8: 创建 WebConfig（CORS）**

```java
package com.gamecommunity.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.web.cors.CorsConfiguration;
import org.springframework.web.cors.UrlBasedCorsConfigurationSource;
import org.springframework.web.filter.CorsFilter;

@Configuration
public class WebConfig {

    @Bean
    public CorsFilter corsFilter() {
        var config = new CorsConfiguration();
        config.addAllowedOriginPattern("*");
        config.addAllowedHeader("*");
        config.addAllowedMethod("*");
        config.setAllowCredentials(true);

        var source = new UrlBasedCorsConfigurationSource();
        source.registerCorsConfiguration("/api/**", config);
        return new CorsFilter(source);
    }
}
```

- [ ] **Step 9: 创建 UserRepository（MyBatis-Plus）**

```java
package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.User;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Select;

@Mapper
public interface UserRepository extends BaseMapper<User> {
    @Select("SELECT * FROM users WHERE username = #{username}")
    User findByUsername(String username);

    @Select("SELECT * FROM users WHERE email = #{email}")
    User findByEmail(String email);
}
```

- [ ] **Step 10: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 11: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/common/ backend/src/main/java/com/gamecommunity/security/ backend/src/main/java/com/gamecommunity/config/ backend/src/main/java/com/gamecommunity/repository/
git commit -m "feat: add JWT security, global exception handler, and unified response"
```

---
### Task 4: 认证模块（注册/登录/刷新）

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/model/dto/request/RegisterRequest.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/request/LoginRequest.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/response/AuthResponse.java`
- Create: `backend/src/main/java/com/gamecommunity/service/AuthService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/AuthController.java`
- Create: `backend/src/test/java/com/gamecommunity/service/AuthServiceTest.java`

**Interfaces:**
- Consumes: `JwtProvider`, `UserRepository`, `PasswordEncoder`
- Produces: `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh`

- [ ] **Step 1: 创建 DTO**

```java
// RegisterRequest.java
package com.gamecommunity.model.dto.request;
import jakarta.validation.constraints.Email;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;
import lombok.Data;

@Data
public class RegisterRequest {
    @NotBlank(message = "用户名不能为空")
    @Size(min = 3, max = 50, message = "用户名长度3-50字符")
    private String username;

    @NotBlank(message = "邮箱不能为空")
    @Email(message = "邮箱格式不正确")
    private String email;

    @NotBlank(message = "密码不能为空")
    @Size(min = 6, max = 100, message = "密码长度6-100字符")
    private String password;
}
```

```java
// LoginRequest.java
package com.gamecommunity.model.dto.request;
import jakarta.validation.constraints.NotBlank;
import lombok.Data;

@Data
public class LoginRequest {
    @NotBlank(message = "用户名不能为空")
    private String username;

    @NotBlank(message = "密码不能为空")
    private String password;
}
```

```java
// AuthResponse.java
package com.gamecommunity.model.dto.response;
import lombok.AllArgsConstructor;
import lombok.Data;

@Data
@AllArgsConstructor
public class AuthResponse {
    private Long userId;
    private String username;
    private String avatarUrl;
    private String accessToken;
    private String refreshToken;
}
```

- [ ] **Step 2: 创建 AuthService**

```java
package com.gamecommunity.service;

import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.request.LoginRequest;
import com.gamecommunity.model.dto.request.RegisterRequest;
import com.gamecommunity.model.dto.response.AuthResponse;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.UserRepository;
import com.gamecommunity.security.JwtProvider;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

@Slf4j
@Service
@RequiredArgsConstructor
public class AuthService {

    private final UserRepository userRepository;
    private final PasswordEncoder passwordEncoder;
    private final JwtProvider jwtProvider;

    public AuthResponse register(RegisterRequest req) {
        if (userRepository.findByUsername(req.getUsername()) != null) {
            throw new IllegalArgumentException(ErrorCode.USERNAME_EXISTS.getMessage());
        }
        if (userRepository.findByEmail(req.getEmail()) != null) {
            throw new IllegalArgumentException(ErrorCode.EMAIL_EXISTS.getMessage());
        }

        User user = new User();
        user.setUsername(req.getUsername());
        user.setEmail(req.getEmail());
        user.setPasswordHash(passwordEncoder.encode(req.getPassword()));
        userRepository.insert(user);

        String accessToken = jwtProvider.generateAccessToken(user.getId());
        String refreshToken = jwtProvider.generateRefreshToken(user.getId());

        log.info("[AUTH] user register: userId={}, username={}", user.getId(), user.getUsername());
        return new AuthResponse(user.getId(), user.getUsername(), user.getAvatarUrl(), accessToken, refreshToken);
    }

    public AuthResponse login(LoginRequest req) {
        User user = userRepository.findByUsername(req.getUsername());
        if (user == null || !passwordEncoder.matches(req.getPassword(), user.getPasswordHash())) {
            throw new IllegalArgumentException(ErrorCode.INVALID_CREDENTIALS.getMessage());
        }

        String accessToken = jwtProvider.generateAccessToken(user.getId());
        String refreshToken = jwtProvider.generateRefreshToken(user.getId());

        log.info("[AUTH] user login: userId={}, username={}", user.getId(), user.getUsername());
        return new AuthResponse(user.getId(), user.getUsername(), user.getAvatarUrl(), accessToken, refreshToken);
    }

    public AuthResponse refresh(Long userId) {
        User user = userRepository.selectById(userId);
        if (user == null) {
            throw new IllegalArgumentException(ErrorCode.UNAUTHORIZED.getMessage());
        }
        String accessToken = jwtProvider.generateAccessToken(user.getId());
        String refreshToken = jwtProvider.generateRefreshToken(user.getId());
        return new AuthResponse(user.getId(), user.getUsername(), user.getAvatarUrl(), accessToken, refreshToken);
    }
}
```

- [ ] **Step 3: 创建 AuthController**

```java
package com.gamecommunity.controller;

import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.dto.request.LoginRequest;
import com.gamecommunity.model.dto.request.RegisterRequest;
import com.gamecommunity.model.dto.response.AuthResponse;
import com.gamecommunity.service.AuthService;
import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/api/auth")
@RequiredArgsConstructor
public class AuthController {

    private final AuthService authService;

    @PostMapping("/register")
    public ApiResponse<AuthResponse> register(@Valid @RequestBody RegisterRequest req) {
        return ApiResponse.success(authService.register(req));
    }

    @PostMapping("/login")
    public ApiResponse<AuthResponse> login(@Valid @RequestBody LoginRequest req) {
        return ApiResponse.success(authService.login(req));
    }

    @PostMapping("/refresh")
    public ApiResponse<AuthResponse> refresh(@RequestAttribute Long userId) {
        return ApiResponse.success(authService.refresh(userId));
    }
}
```

- [ ] **Step 4: 编写 AuthServiceTest**

```java
package com.gamecommunity.service;

import com.gamecommunity.model.dto.request.LoginRequest;
import com.gamecommunity.model.dto.request.RegisterRequest;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.UserRepository;
import com.gamecommunity.security.JwtProvider;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class AuthServiceTest {

    @Mock
    private UserRepository userRepository;

    private PasswordEncoder passwordEncoder;
    private JwtProvider jwtProvider;
    private AuthService authService;

    @BeforeEach
    void setUp() {
        passwordEncoder = new BCryptPasswordEncoder();
        jwtProvider = new JwtProvider("test-secret-key-game-community-2026-at-least-256-bits-long", 3600000, 604800000);
        authService = new AuthService(userRepository, passwordEncoder, jwtProvider);
    }

    @Test
    void register_shouldSucceed_whenUsernameNotExists() {
        when(userRepository.findByUsername("testuser")).thenReturn(null);
        when(userRepository.findByEmail("test@test.com")).thenReturn(null);
        when(userRepository.insert(any())).thenAnswer(i -> {
            User u = i.getArgument(0);
            u.setId(1L);
            return 1;
        });

        RegisterRequest req = new RegisterRequest();
        req.setUsername("testuser");
        req.setEmail("test@test.com");
        req.setPassword("password123");

        var resp = authService.register(req);
        assertEquals("testuser", resp.getUsername());
        assertNotNull(resp.getAccessToken());
        assertNotNull(resp.getRefreshToken());
    }

    @Test
    void register_shouldThrow_whenUsernameExists() {
        when(userRepository.findByUsername("existing")).thenReturn(new User());

        RegisterRequest req = new RegisterRequest();
        req.setUsername("existing");
        req.setEmail("e@t.com");
        req.setPassword("password123");

        assertThrows(IllegalArgumentException.class, () -> authService.register(req));
    }

    @Test
    void login_shouldSucceed_withValidCredentials() {
        User user = new User();
        user.setId(1L);
        user.setUsername("testuser");
        user.setPasswordHash(passwordEncoder.encode("password123"));

        when(userRepository.findByUsername("testuser")).thenReturn(user);

        LoginRequest req = new LoginRequest();
        req.setUsername("testuser");
        req.setPassword("password123");

        var resp = authService.login(req);
        assertEquals("testuser", resp.getUsername());
    }

    @Test
    void login_shouldThrow_withInvalidPassword() {
        User user = new User();
        user.setPasswordHash(passwordEncoder.encode("correctpassword"));
        when(userRepository.findByUsername("testuser")).thenReturn(user);

        LoginRequest req = new LoginRequest();
        req.setUsername("testuser");
        req.setPassword("wrongpassword");

        assertThrows(IllegalArgumentException.class, () -> authService.login(req));
    }
}
```

- [ ] **Step 5: 运行测试**

Run: `cd backend && mvn test -q -Dtest=AuthServiceTest`
Expected: Tests run: 4, Failures: 0

- [ ] **Step 6: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/model/dto/ backend/src/main/java/com/gamecommunity/service/AuthService.java backend/src/main/java/com/gamecommunity/controller/AuthController.java backend/src/test/java/com/gamecommunity/service/AuthServiceTest.java
git commit -m "feat: implement auth module (register/login/refresh)"
```

---
### Task 5: 用户模块（个人资料）

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/model/dto/request/UpdateProfileRequest.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/response/UserResponse.java`
- Create: `backend/src/main/java/com/gamecommunity/service/UserService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/UserController.java`
- Create: `backend/src/test/java/com/gamecommunity/service/UserServiceTest.java`

**Interfaces:**
- Consumes: `UserRepository`, `PostRepository`, `JwtProvider`
- Produces: `GET /api/users/{id}`, `PUT /api/users/profile`, `GET /api/users/{id}/posts`

- [ ] **Step 1: 创建 DTO**

```java
// UpdateProfileRequest.java
package com.gamecommunity.model.dto.request;
import lombok.Data;

@Data
public class UpdateProfileRequest {
    private String bio;
    private String website;
    private String avatarUrl;
}
```

```java
// UserResponse.java
package com.gamecommunity.model.dto.response;
import lombok.Data;
import java.time.LocalDateTime;

@Data
public class UserResponse {
    private Long id;
    private String username;
    private String avatarUrl;
    private String bio;
    private String website;
    private LocalDateTime createdAt;
    private Integer postCount;
}
```

- [ ] **Step 2: 创建 UserService**

```java
package com.gamecommunity.service;

import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.request.UpdateProfileRequest;
import com.gamecommunity.model.dto.response.UserResponse;
import com.gamecommunity.model.entity.Post;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.PostRepository;
import com.gamecommunity.repository.UserRepository;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

@Service
@RequiredArgsConstructor
public class UserService {

    private final UserRepository userRepository;
    private final PostRepository postRepository;

    public UserResponse getUserById(Long id) {
        User user = userRepository.selectById(id);
        if (user == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        UserResponse resp = new UserResponse();
        resp.setId(user.getId());
        resp.setUsername(user.getUsername());
        resp.setAvatarUrl(user.getAvatarUrl());
        resp.setBio(user.getBio());
        resp.setWebsite(user.getWebsite());
        resp.setCreatedAt(user.getCreatedAt());
        resp.setPostCount(postRepository.selectCount(
                new LambdaQueryWrapper<Post>().eq(Post::getUserId, id)));
        return resp;
    }

    public void updateProfile(Long userId, UpdateProfileRequest req) {
        User user = userRepository.selectById(userId);
        if (user == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        user.setBio(req.getBio());
        user.setWebsite(req.getWebsite());
        user.setAvatarUrl(req.getAvatarUrl());
        userRepository.updateById(user);
    }
}
```

- [ ] **Step 3: 创建 PostRepository（被 UserService 依赖）**

```java
package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Post;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface PostRepository extends BaseMapper<Post> {
}
```

- [ ] **Step 4: 创建 UserController**

```java
package com.gamecommunity.controller;

import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.dto.request.UpdateProfileRequest;
import com.gamecommunity.model.dto.response.UserResponse;
import com.gamecommunity.service.UserService;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/api/users")
@RequiredArgsConstructor
public class UserController {

    private final UserService userService;

    @GetMapping("/{id}")
    public ApiResponse<UserResponse> getUser(@PathVariable Long id) {
        return ApiResponse.success(userService.getUserById(id));
    }

    @PutMapping("/profile")
    public ApiResponse<Void> updateProfile(@AuthenticationPrincipal Long userId,
                                           @RequestBody UpdateProfileRequest req) {
        userService.updateProfile(userId, req);
        return ApiResponse.success(null);
    }
}
```

- [ ] **Step 5: 编写 UserServiceTest**

```java
package com.gamecommunity.service;

import com.gamecommunity.model.dto.request.UpdateProfileRequest;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.PostRepository;
import com.gamecommunity.repository.UserRepository;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class UserServiceTest {

    @Mock
    private UserRepository userRepository;

    @Mock
    private PostRepository postRepository;

    @InjectMocks
    private UserService userService;

    @Test
    void getUserById_shouldReturnUser_whenExists() {
        User user = new User();
        user.setId(1L);
        user.setUsername("testuser");
        when(userRepository.selectById(1L)).thenReturn(user);
        when(postRepository.selectCount(any())).thenReturn(5);

        var resp = userService.getUserById(1L);
        assertEquals("testuser", resp.getUsername());
        assertEquals(5, resp.getPostCount());
    }

    @Test
    void getUserById_shouldThrow_whenNotExists() {
        when(userRepository.selectById(99L)).thenReturn(null);
        assertThrows(IllegalArgumentException.class, () -> userService.getUserById(99L));
    }

    @Test
    void updateProfile_shouldUpdateFields() {
        User user = new User();
        user.setId(1L);
        when(userRepository.selectById(1L)).thenReturn(user);

        UpdateProfileRequest req = new UpdateProfileRequest();
        req.setBio("new bio");
        req.setWebsite("https://example.com");
        req.setAvatarUrl("https://example.com/avatar.png");

        userService.updateProfile(1L, req);
        assertEquals("new bio", user.getBio());
        verify(userRepository).updateById(user);
    }
}
```

- [ ] **Step 6: 运行测试**

Run: `cd backend && mvn test -q -Dtest=UserServiceTest`
Expected: Tests run: 3, Failures: 0

- [ ] **Step 7: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/model/dto/request/UpdateProfileRequest.java backend/src/main/java/com/gamecommunity/model/dto/response/UserResponse.java backend/src/main/java/com/gamecommunity/service/UserService.java backend/src/main/java/com/gamecommunity/controller/UserController.java backend/src/main/java/com/gamecommunity/repository/PostRepository.java backend/src/test/java/com/gamecommunity/service/UserServiceTest.java
git commit -m "feat: implement user profile module"
```

---
### Task 6: 分类和标签模块

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/repository/CategoryRepository.java`
- Create: `backend/src/main/java/com/gamecommunity/repository/TagRepository.java`
- Create: `backend/src/main/java/com/gamecommunity/service/CategoryService.java`
- Create: `backend/src/main/java/com/gamecommunity/service/TagService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/CategoryController.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/TagController.java`

**Interfaces:**
- Consumes: `CategoryRepository`, `TagRepository`
- Produces: `GET /api/categories`, `GET /api/tags`

- [ ] **Step 1: 创建 Repository**

```java
// CategoryRepository.java
package com.gamecommunity.repository;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Category;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface CategoryRepository extends BaseMapper<Category> {}
```

```java
// TagRepository.java
package com.gamecommunity.repository;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Tag;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface TagRepository extends BaseMapper<Tag> {}
```

- [ ] **Step 2: 创建 Service**

```java
// CategoryService.java
package com.gamecommunity.service;
import com.gamecommunity.model.entity.Category;
import com.gamecommunity.repository.CategoryRepository;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import java.util.List;

@Service
@RequiredArgsConstructor
public class CategoryService {
    private final CategoryRepository categoryRepository;

    public List<Category> getAll() {
        return categoryRepository.selectList(
                new LambdaQueryWrapper<Category>().orderByAsc(Category::getSortOrder));
    }
}
```

```java
// TagService.java
package com.gamecommunity.service;
import com.gamecommunity.model.entity.Tag;
import com.gamecommunity.repository.TagRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import java.util.List;

@Service
@RequiredArgsConstructor
public class TagService {
    private final TagRepository tagRepository;

    public List<Tag> getAll() {
        return tagRepository.selectList(null);
    }
}
```

- [ ] **Step 3: 创建 Controller**

```java
// CategoryController.java
package com.gamecommunity.controller;
import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.entity.Category;
import com.gamecommunity.service.CategoryService;
import lombok.RequiredArgsConstructor;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import java.util.List;

@RestController
@RequestMapping("/api/categories")
@RequiredArgsConstructor
public class CategoryController {
    private final CategoryService categoryService;

    @GetMapping
    public ApiResponse<List<Category>> getAll() {
        return ApiResponse.success(categoryService.getAll());
    }
}
```

```java
// TagController.java
package com.gamecommunity.controller;
import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.entity.Tag;
import com.gamecommunity.service.TagService;
import lombok.RequiredArgsConstructor;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import java.util.List;

@RestController
@RequestMapping("/api/tags")
@RequiredArgsConstructor
public class TagController {
    private final TagService tagService;

    @GetMapping
    public ApiResponse<List<Tag>> getAll() {
        return ApiResponse.success(tagService.getAll());
    }
}
```

- [ ] **Step 4: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 5: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/repository/CategoryRepository.java backend/src/main/java/com/gamecommunity/repository/TagRepository.java backend/src/main/java/com/gamecommunity/service/CategoryService.java backend/src/main/java/com/gamecommunity/service/TagService.java backend/src/main/java/com/gamecommunity/controller/CategoryController.java backend/src/main/java/com/gamecommunity/controller/TagController.java
git commit -m "feat: implement category and tag modules"
```

---
### Task 7: 帖子模块 CRUD

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/repository/PostTagRepository.java`
- Create: `backend/src/main/java/com/gamecommunity/repository/PostLikeRepository.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/request/CreatePostRequest.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/response/PostResponse.java`
- Create: `backend/src/main/java/com/gamecommunity/service/PostService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/PostController.java`
- Create: `backend/src/test/java/com/gamecommunity/service/PostServiceTest.java`

**Interfaces:**
- Consumes: `PostRepository`, `PostTagRepository`, `PostLikeRepository`, `UserRepository`, `CategoryRepository`
- Produces: `GET/POST /api/posts`, `GET/PUT/DELETE /api/posts/{id}`, `POST /api/posts/{id}/like`

- [ ] **Step 1: 创建 Repository**

```java
// PostTagRepository.java
package com.gamecommunity.repository;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.PostTag;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Select;
import java.util.List;

@Mapper
public interface PostTagRepository extends BaseMapper<PostTag> {
    @Select("SELECT tag_id FROM post_tags WHERE post_id = #{postId}")
    List<Long> findTagIdsByPostId(Long postId);
}
```

```java
// PostLikeRepository.java
package com.gamecommunity.repository;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.PostLike;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Select;

@Mapper
public interface PostLikeRepository extends BaseMapper<PostLike> {
    @Select("SELECT COUNT(*) FROM post_likes WHERE post_id = #{postId} AND user_id = #{userId}")
    int countByPostIdAndUserId(Long postId, Long userId);

    @Delete("DELETE FROM post_likes WHERE post_id = #{postId} AND user_id = #{userId}")
    void deleteByPostIdAndUserId(Long postId, Long userId);
}
```

- [ ] **Step 2: 创建 DTO**

```java
// CreatePostRequest.java
package com.gamecommunity.model.dto.request;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;
import lombok.Data;
import java.util.List;

@Data
public class CreatePostRequest {
    @NotBlank(message = "标题不能为空")
    @Size(max = 200, message = "标题不超过200字符")
    private String title;

    @NotBlank(message = "内容不能为空")
    private String content;

    private Long categoryId;

    private List<Long> tagIds;
}
```

```java
// PostResponse.java
package com.gamecommunity.model.dto.response;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

@Data
public class PostResponse {
    private Long id;
    private String title;
    private String content;
    private Long userId;
    private String username;
    private String userAvatar;
    private Long categoryId;
    private String categoryName;
    private List<String> tags;
    private Integer viewCount;
    private Integer likeCount;
    private Integer commentCount;
    private Boolean isPinned;
    private Boolean isEssence;
    private Boolean isLiked;
    private LocalDateTime createdAt;
}
```

- [ ] **Step 3: 创建 PostService（核心业务逻辑）**

```java
package com.gamecommunity.service;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.request.CreatePostRequest;
import com.gamecommunity.model.dto.response.PostResponse;
import com.gamecommunity.model.entity.*;
import com.gamecommunity.repository.*;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

@Slf4j
@Service
@RequiredArgsConstructor
public class PostService {

    private final PostRepository postRepository;
    private final PostTagRepository postTagRepository;
    private final PostLikeRepository postLikeRepository;
    private final UserRepository userRepository;
    private final CategoryRepository categoryRepository;
    private final TagRepository tagRepository;

    public Page<PostResponse> getPosts(int page, int size, Long categoryId, Long tagId) {
        var query = new LambdaQueryWrapper<Post>()
                .eq(categoryId != null, Post::getCategoryId, categoryId)
                .orderByDesc(Post::getIsPinned)
                .orderByDesc(Post::getCreatedAt);

        var postPage = postRepository.selectPage(new Page<>(page, size), query);
        var responses = postPage.getRecords().stream()
                .map(this::toResponse)
                .collect(Collectors.toList());

        Page<PostResponse> result = new Page<>(postPage.getCurrent(), postPage.getSize(), postPage.getTotal());
        result.setRecords(responses);
        return result;
    }

    public PostResponse getPostById(Long id, Long currentUserId) {
        Post post = postRepository.selectById(id);
        if (post == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        // 增加浏览量
        post.setViewCount(post.getViewCount() + 1);
        postRepository.updateById(post);

        PostResponse resp = toResponse(post);
        if (currentUserId != null) {
            resp.setIsLiked(postLikeRepository.countByPostIdAndUserId(id, currentUserId) > 0);
        }
        return resp;
    }

    @Transactional
    public PostResponse createPost(CreatePostRequest req, Long userId) {
        Post post = new Post();
        post.setTitle(req.getTitle());
        post.setContent(req.getContent());
        post.setUserId(userId);
        post.setCategoryId(req.getCategoryId());
        postRepository.insert(post);

        if (req.getTagIds() != null) {
            for (Long tagId : req.getTagIds()) {
                PostTag pt = new PostTag();
                pt.setPostId(post.getId());
                pt.setTagId(tagId);
                postTagRepository.insert(pt);
            }
        }

        log.info("[POST] create: postId={}, userId={}", post.getId(), userId);
        return toResponse(post);
    }

    @Transactional
    public void updatePost(Long id, CreatePostRequest req, Long userId) {
        Post post = postRepository.selectById(id);
        if (post == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        if (!post.getUserId().equals(userId)) {
            throw new IllegalArgumentException(ErrorCode.FORBIDDEN.getMessage());
        }
        post.setTitle(req.getTitle());
        post.setContent(req.getContent());
        post.setCategoryId(req.getCategoryId());
        postRepository.updateById(post);

        // 重建标签关联
        postTagRepository.delete(new LambdaQueryWrapper<PostTag>().eq(PostTag::getPostId, id));
        if (req.getTagIds() != null) {
            for (Long tagId : req.getTagIds()) {
                PostTag pt = new PostTag();
                pt.setPostId(id);
                pt.setTagId(tagId);
                postTagRepository.insert(pt);
            }
        }
    }

    @Transactional
    public void deletePost(Long id, Long userId) {
        Post post = postRepository.selectById(id);
        if (post == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        if (!post.getUserId().equals(userId)) {
            throw new IllegalArgumentException(ErrorCode.FORBIDDEN.getMessage());
        }
        postTagRepository.delete(new LambdaQueryWrapper<PostTag>().eq(PostTag::getPostId, id));
        postRepository.deleteById(id);
        log.info("[POST] delete: postId={}, userId={}", id, userId);
    }

    @Transactional
    public void toggleLike(Long postId, Long userId) {
        Post post = postRepository.selectById(postId);
        if (post == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        if (postLikeRepository.countByPostIdAndUserId(postId, userId) > 0) {
            postLikeRepository.deleteByPostIdAndUserId(postId, userId);
            post.setLikeCount(Math.max(0, post.getLikeCount() - 1));
        } else {
            PostLike like = new PostLike();
            like.setPostId(postId);
            like.setUserId(userId);
            postLikeRepository.insert(like);
            post.setLikeCount(post.getLikeCount() + 1);
        }
        postRepository.updateById(post);
    }

    public List<PostResponse> getUserPosts(Long userId) {
        var posts = postRepository.selectList(
                new LambdaQueryWrapper<Post>()
                        .eq(Post::getUserId, userId)
                        .orderByDesc(Post::getCreatedAt));
        return posts.stream().map(this::toResponse).collect(Collectors.toList());
    }

    private PostResponse toResponse(Post post) {
        PostResponse resp = new PostResponse();
        resp.setId(post.getId());
        resp.setTitle(post.getTitle());
        resp.setContent(post.getContent());
        resp.setUserId(post.getUserId());
        resp.setCategoryId(post.getCategoryId());
        resp.setViewCount(post.getViewCount());
        resp.setLikeCount(post.getLikeCount());
        resp.setCommentCount(post.getCommentCount());
        resp.setIsPinned(post.getIsPinned());
        resp.setIsEssence(post.getIsEssence());
        resp.setCreatedAt(post.getCreatedAt());

        User user = userRepository.selectById(post.getUserId());
        if (user != null) {
            resp.setUsername(user.getUsername());
            resp.setUserAvatar(user.getAvatarUrl());
        }

        if (post.getCategoryId() != null) {
            Category cat = categoryRepository.selectById(post.getCategoryId());
            if (cat != null) {
                resp.setCategoryName(cat.getName());
            }
        }

        List<Long> tagIds = postTagRepository.findTagIdsByPostId(post.getId());
        if (!tagIds.isEmpty()) {
            var tags = tagRepository.selectBatchIds(tagIds);
            resp.setTags(tags.stream().map(Tag::getName).collect(Collectors.toList()));
        } else {
            resp.setTags(Collections.emptyList());
        }

        return resp;
    }
}
```

- [ ] **Step 4: 创建 PostController**

```java
package com.gamecommunity.controller;

import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.dto.request.CreatePostRequest;
import com.gamecommunity.model.dto.response.PostResponse;
import com.gamecommunity.service.PostService;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/api/posts")
@RequiredArgsConstructor
public class PostController {

    private final PostService postService;

    @GetMapping
    public ApiResponse<Page<PostResponse>> getPosts(
            @RequestParam(defaultValue = "1") int page,
            @RequestParam(defaultValue = "20") int size,
            @RequestParam(required = false) Long categoryId,
            @RequestParam(required = false) Long tagId) {
        return ApiResponse.success(postService.getPosts(page, size, categoryId, tagId));
    }

    @GetMapping("/{id}")
    public ApiResponse<PostResponse> getPost(@PathVariable Long id,
                                             @AuthenticationPrincipal Long userId) {
        return ApiResponse.success(postService.getPostById(id, userId));
    }

    @PostMapping
    public ApiResponse<PostResponse> createPost(@Valid @RequestBody CreatePostRequest req,
                                                @AuthenticationPrincipal Long userId) {
        return ApiResponse.success(postService.createPost(req, userId));
    }

    @PutMapping("/{id}")
    public ApiResponse<Void> updatePost(@PathVariable Long id,
                                        @Valid @RequestBody CreatePostRequest req,
                                        @AuthenticationPrincipal Long userId) {
        postService.updatePost(id, req, userId);
        return ApiResponse.success(null);
    }

    @DeleteMapping("/{id}")
    public ApiResponse<Void> deletePost(@PathVariable Long id,
                                        @AuthenticationPrincipal Long userId) {
        postService.deletePost(id, userId);
        return ApiResponse.success(null);
    }

    @PostMapping("/{id}/like")
    public ApiResponse<Void> toggleLike(@PathVariable Long id,
                                        @AuthenticationPrincipal Long userId) {
        postService.toggleLike(id, userId);
        return ApiResponse.success(null);
    }
}
```

- [ ] **Step 5: 编写 PostServiceTest**

```java
package com.gamecommunity.service;

import com.gamecommunity.model.dto.request.CreatePostRequest;
import com.gamecommunity.model.entity.*;
import com.gamecommunity.repository.*;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class PostServiceTest {

    @Mock
    private PostRepository postRepository;
    @Mock
    private PostTagRepository postTagRepository;
    @Mock
    private PostLikeRepository postLikeRepository;
    @Mock
    private UserRepository userRepository;
    @Mock
    private CategoryRepository categoryRepository;
    @Mock
    private TagRepository tagRepository;

    @InjectMocks
    private PostService postService;

    @Test
    void createPost_shouldIncrementViewCount() {
        Post post = new Post();
        post.setId(1L);
        post.setViewCount(5);
        when(postRepository.selectById(1L)).thenReturn(post);

        var resp = postService.getPostById(1L, null);
        assertEquals(6, resp.getViewCount());
        verify(postRepository).updateById(post);
    }

    @Test
    void createPost_shouldSucceed() {
        User user = new User();
        user.setId(1L);
        user.setUsername("testuser");
        when(userRepository.selectById(1L)).thenReturn(user);
        when(postRepository.insert(any())).thenAnswer(i -> {
            ((Post) i.getArgument(0)).setId(1L);
            return 1;
        });

        CreatePostRequest req = new CreatePostRequest();
        req.setTitle("Test Post");
        req.setContent("Test content");
        req.setCategoryId(1L);
        req.setTagIds(List.of(1L, 2L));

        var resp = postService.createPost(req, 1L);
        assertEquals("Test Post", resp.getTitle());
        verify(postTagRepository, times(2)).insert(any());
    }

    @Test
    void deletePost_shouldThrow_whenNotOwner() {
        Post post = new Post();
        post.setId(1L);
        post.setUserId(2L); // different user
        when(postRepository.selectById(1L)).thenReturn(post);

        assertThrows(IllegalArgumentException.class, () -> postService.deletePost(1L, 1L));
    }
}
```

- [ ] **Step 6: 运行测试**

Run: `cd backend && mvn test -q -Dtest=PostServiceTest`
Expected: Tests run: 3, Failures: 0

- [ ] **Step 7: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/repository/PostTagRepository.java backend/src/main/java/com/gamecommunity/repository/PostLikeRepository.java backend/src/main/java/com/gamecommunity/model/dto/request/CreatePostRequest.java backend/src/main/java/com/gamecommunity/model/dto/response/PostResponse.java backend/src/main/java/com/gamecommunity/service/PostService.java backend/src/main/java/com/gamecommunity/controller/PostController.java backend/src/test/java/com/gamecommunity/service/PostServiceTest.java
git commit -m "feat: implement post module CRUD and like"
```

---
### Task 8: 评论模块（含楼中楼）

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/repository/CommentRepository.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/response/CommentResponse.java`
- Create: `backend/src/main/java/com/gamecommunity/service/CommentService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/CommentController.java`

**Interfaces:**
- Consumes: `CommentRepository`, `PostRepository`, `UserRepository`
- Produces: `GET /api/posts/{id}/comments`, `POST /api/posts/{id}/comments`, `DELETE /api/comments/{id}`

- [ ] **Step 1: 创建 Repository**

```java
package com.gamecommunity.repository;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Comment;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface CommentRepository extends BaseMapper<Comment> {}
```

- [ ] **Step 2: 创建 DTO**

```java
package com.gamecommunity.model.dto.response;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

@Data
public class CommentResponse {
    private Long id;
    private String content;
    private Long postId;
    private Long userId;
    private String username;
    private String userAvatar;
    private Long parentId;
    private List<CommentResponse> replies;
    private LocalDateTime createdAt;
}
```

- [ ] **Step 3: 创建 CommentService**

```java
package com.gamecommunity.service;

import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.response.CommentResponse;
import com.gamecommunity.model.entity.Comment;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.CommentRepository;
import com.gamecommunity.repository.PostRepository;
import com.gamecommunity.repository.UserRepository;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
@RequiredArgsConstructor
public class CommentService {

    private final CommentRepository commentRepository;
    private final PostRepository postRepository;
    private final UserRepository userRepository;

    public List<CommentResponse> getComments(Long postId) {
        List<Comment> comments = commentRepository.selectList(
                new LambdaQueryWrapper<Comment>()
                        .eq(Comment::getPostId, postId)
                        .orderByAsc(Comment::getCreatedAt));

        Map<Long, User> userCache = comments.stream()
                .map(c -> userRepository.selectById(c.getUserId()))
                .collect(Collectors.toMap(u -> u.getId(), u -> u, (a, b) -> a));

        List<CommentResponse> rootComments = comments.stream()
                .filter(c -> c.getParentId() == null)
                .map(c -> toResponse(c, comments, userCache))
                .collect(Collectors.toList());

        return rootComments;
    }

    @Transactional
    public CommentResponse createComment(Long postId, String content, Long parentId, Long userId) {
        if (postRepository.selectById(postId) == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        if (parentId != null && commentRepository.selectById(parentId) == null) {
            throw new IllegalArgumentException("父评论不存在");
        }

        Comment comment = new Comment();
        comment.setContent(content);
        comment.setPostId(postId);
        comment.setUserId(userId);
        comment.setParentId(parentId);
        commentRepository.insert(comment);

        // 更新帖子评论计数
        var post = postRepository.selectById(postId);
        post.setCommentCount(post.getCommentCount() + 1);
        postRepository.updateById(post);

        User user = userRepository.selectById(userId);
        CommentResponse resp = new CommentResponse();
        resp.setId(comment.getId());
        resp.setContent(comment.getContent());
        resp.setPostId(postId);
        resp.setUserId(userId);
        resp.setUsername(user.getUsername());
        resp.setUserAvatar(user.getAvatarUrl());
        resp.setParentId(parentId);
        resp.setCreatedAt(comment.getCreatedAt());
        return resp;
    }

    public void deleteComment(Long id, Long userId) {
        Comment comment = commentRepository.selectById(id);
        if (comment == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        if (!comment.getUserId().equals(userId)) {
            throw new IllegalArgumentException(ErrorCode.FORBIDDEN.getMessage());
        }
        commentRepository.deleteById(id);
    }

    private CommentResponse toResponse(Comment comment, List<Comment> all, Map<Long, User> userCache) {
        CommentResponse resp = new CommentResponse();
        resp.setId(comment.getId());
        resp.setContent(comment.getContent());
        resp.setPostId(comment.getPostId());
        resp.setUserId(comment.getUserId());
        resp.setParentId(comment.getParentId());
        resp.setCreatedAt(comment.getCreatedAt());

        User user = userCache.get(comment.getUserId());
        if (user != null) {
            resp.setUsername(user.getUsername());
            resp.setUserAvatar(user.getAvatarUrl());
        }

        List<CommentResponse> replies = all.stream()
                .filter(c -> comment.getId().equals(c.getParentId()))
                .map(c -> toResponse(c, all, userCache))
                .collect(Collectors.toList());
        resp.setReplies(replies.isEmpty() ? null : replies);

        return resp;
    }
}
```

- [ ] **Step 4: 创建 CommentController**

```java
package com.gamecommunity.controller;

import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.dto.response.CommentResponse;
import com.gamecommunity.service.CommentService;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

@RestController
@RequiredArgsConstructor
public class CommentController {

    private final CommentService commentService;

    @GetMapping("/api/posts/{postId}/comments")
    public ApiResponse<List<CommentResponse>> getComments(@PathVariable Long postId) {
        return ApiResponse.success(commentService.getComments(postId));
    }

    @PostMapping("/api/posts/{postId}/comments")
    public ApiResponse<CommentResponse> createComment(
            @PathVariable Long postId,
            @RequestBody Map<String, Object> body,
            @AuthenticationPrincipal Long userId) {
        String content = (String) body.get("content");
        Long parentId = body.get("parentId") != null
                ? Long.valueOf(body.get("parentId").toString()) : null;
        return ApiResponse.success(commentService.createComment(postId, content, parentId, userId));
    }

    @DeleteMapping("/api/comments/{id}")
    public ApiResponse<Void> deleteComment(@PathVariable Long id,
                                           @AuthenticationPrincipal Long userId) {
        commentService.deleteComment(id, userId);
        return ApiResponse.success(null);
    }
}
```

- [ ] **Step 5: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 6: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/repository/CommentRepository.java backend/src/main/java/com/gamecommunity/model/dto/response/CommentResponse.java backend/src/main/java/com/gamecommunity/service/CommentService.java backend/src/main/java/com/gamecommunity/controller/CommentController.java
git commit -m "feat: implement comment module with nested replies"
```

---
### Task 9: 全文搜索模块

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/service/SearchService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/SearchController.java`

**Interfaces:**
- Consumes: `PostRepository`, `UserRepository`
- Produces: `GET /api/search?q=xxx`

- [ ] **Step 1: 在 PostRepository 中添加搜索方法**

修改 `PostRepository.java`:

```java
package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Post;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Select;
import java.util.List;

@Mapper
public interface PostRepository extends BaseMapper<Post> {
    @Select("SELECT * FROM posts WHERE search_vector @@ plainto_tsquery('simple', #{query}) " +
            "ORDER BY ts_rank(search_vector, plainto_tsquery('simple', #{query})) DESC " +
            "LIMIT #{limit} OFFSET #{offset}")
    List<Post> searchByFullText(@Param("query") String query,
                                @Param("limit") int limit,
                                @Param("offset") int offset);

    @Select("SELECT COUNT(*) FROM posts WHERE search_vector @@ plainto_tsquery('simple', #{query})")
    long countByFullText(@Param("query") String query);
}
```

- [ ] **Step 2: 创建 SearchService**

```java
package com.gamecommunity.service;

import com.gamecommunity.model.dto.response.PostResponse;
import com.gamecommunity.model.entity.Post;
import com.gamecommunity.repository.PostRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@RequiredArgsConstructor
public class SearchService {

    private final PostRepository postRepository;
    private final PostService postService;

    public List<PostResponse> search(String query, int page, int size) {
        int offset = (page - 1) * size;
        List<Post> posts = postRepository.searchByFullText(query, size, offset);
        return posts.stream()
                .map(post -> postService.getPostById(post.getId(), null))
                .collect(Collectors.toList());
    }

    public long count(String query) {
        return postRepository.countByFullText(query);
    }
}
```

- [ ] **Step 3: 创建 SearchController**

```java
package com.gamecommunity.controller;

import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.dto.response.PostResponse;
import com.gamecommunity.service.SearchService;
import lombok.RequiredArgsConstructor;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("/api/search")
@RequiredArgsConstructor
public class SearchController {

    private final SearchService searchService;

    @GetMapping
    public ApiResponse<Map<String, Object>> search(
            @RequestParam String q,
            @RequestParam(defaultValue = "1") int page,
            @RequestParam(defaultValue = "20") int size) {
        List<PostResponse> posts = searchService.search(q, page, size);
        long total = searchService.count(q);

        Map<String, Object> data = new HashMap<>();
        data.put("posts", posts);
        data.put("total", total);
        data.put("page", page);
        data.put("size", size);
        return ApiResponse.success(data);
    }
}
```

- [ ] **Step 4: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 5: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/repository/PostRepository.java backend/src/main/java/com/gamecommunity/service/SearchService.java backend/src/main/java/com/gamecommunity/controller/SearchController.java
git commit -m "feat: implement full-text search using PostgreSQL tsvector"
```

---
### Task 10: 私信模块

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/repository/MessageRepository.java`
- Create: `backend/src/main/java/com/gamecommunity/model/dto/response/ConversationResponse.java`
- Create: `backend/src/main/java/com/gamecommunity/service/MessageService.java`
- Create: `backend/src/main/java/com/gamecommunity/controller/MessageController.java`

**Interfaces:**
- Consumes: `MessageRepository`, `UserRepository`
- Produces: `GET /api/messages`, `POST /api/messages`, `GET /api/messages/conversation/{userId}`

- [ ] **Step 1: 创建 Repository**

```java
package com.gamecommunity.repository;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Message;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Select;
import java.util.List;

@Mapper
public interface MessageRepository extends BaseMapper<Message> {
    @Select("SELECT DISTINCT ON (CASE WHEN sender_id = #{userId} THEN receiver_id ELSE sender_id END) * " +
            "FROM messages WHERE sender_id = #{userId} OR receiver_id = #{userId} " +
            "ORDER BY CASE WHEN sender_id = #{userId} THEN receiver_id ELSE sender_id END, created_at DESC")
    List<Message> findConversations(@Param("userId") Long userId);

    @Select("SELECT * FROM messages " +
            "WHERE (sender_id = #{userId} AND receiver_id = #{otherId}) " +
            "   OR (sender_id = #{otherId} AND receiver_id = #{userId}) " +
            "ORDER BY created_at ASC")
    List<Message> findConversation(@Param("userId") Long userId, @Param("otherId") Long otherId);

    @Select("SELECT COUNT(*) FROM messages " +
            "WHERE receiver_id = #{userId} AND is_read = FALSE")
    long countUnread(@Param("userId") Long userId);
}
```

- [ ] **Step 2: 创建 DTO**

```java
package com.gamecommunity.model.dto.response;
import lombok.Data;
import java.time.LocalDateTime;

@Data
public class ConversationResponse {
    private Long userId;
    private String username;
    private String avatarUrl;
    private String lastMessage;
    private LocalDateTime lastMessageAt;
    private Long unreadCount;
}
```

- [ ] **Step 3: 创建 MessageService**

```java
package com.gamecommunity.service;

import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.response.ConversationResponse;
import com.gamecommunity.model.entity.Message;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.MessageRepository;
import com.gamecommunity.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.List;
import java.util.stream.Collectors;

@Slf4j
@Service
@RequiredArgsConstructor
public class MessageService {

    private final MessageRepository messageRepository;
    private final UserRepository userRepository;

    public List<ConversationResponse> getConversations(Long userId) {
        List<Message> messages = messageRepository.findConversations(userId);
        return messages.stream().map(msg -> {
            Long otherId = msg.getSenderId().equals(userId) ? msg.getReceiverId() : msg.getSenderId();
            User other = userRepository.selectById(otherId);
            ConversationResponse resp = new ConversationResponse();
            resp.setUserId(otherId);
            resp.setUsername(other != null ? other.getUsername() : "未知");
            resp.setAvatarUrl(other != null ? other.getAvatarUrl() : null);
            resp.setLastMessage(msg.getContent());
            resp.setLastMessageAt(msg.getCreatedAt());
            return resp;
        }).collect(Collectors.toList());
    }

    public List<Message> getConversation(Long userId, Long otherId) {
        return messageRepository.findConversation(userId, otherId);
    }

    @Transactional
    public Message sendMessage(Long senderId, Long receiverId, String content) {
        if (userRepository.selectById(receiverId) == null) {
            throw new IllegalArgumentException(ErrorCode.NOT_FOUND.getMessage());
        }
        Message msg = new Message();
        msg.setSenderId(senderId);
        msg.setReceiverId(receiverId);
        msg.setContent(content);
        msg.setIsRead(false);
        messageRepository.insert(msg);

        log.info("[MESSAGE] send: from={}, to={}", senderId, receiverId);
        return msg;
    }

    public long getUnreadCount(Long userId) {
        return messageRepository.countUnread(userId);
    }
}
```

- [ ] **Step 4: 创建 MessageController**

```java
package com.gamecommunity.controller;

import com.gamecommunity.common.ApiResponse;
import com.gamecommunity.model.dto.response.ConversationResponse;
import com.gamecommunity.model.entity.Message;
import com.gamecommunity.service.MessageService;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("/api/messages")
@RequiredArgsConstructor
public class MessageController {

    private final MessageService messageService;

    @GetMapping
    public ApiResponse<List<ConversationResponse>> getConversations(@AuthenticationPrincipal Long userId) {
        return ApiResponse.success(messageService.getConversations(userId));
    }

    @GetMapping("/conversation/{otherId}")
    public ApiResponse<List<Message>> getConversation(@AuthenticationPrincipal Long userId,
                                                       @PathVariable Long otherId) {
        return ApiResponse.success(messageService.getConversation(userId, otherId));
    }

    @PostMapping
    public ApiResponse<Message> sendMessage(@AuthenticationPrincipal Long userId,
                                            @RequestBody Map<String, Object> body) {
        Long receiverId = Long.valueOf(body.get("receiverId").toString());
        String content = (String) body.get("content");
        return ApiResponse.success(messageService.sendMessage(userId, receiverId, content));
    }

    @GetMapping("/unread")
    public ApiResponse<Long> getUnreadCount(@AuthenticationPrincipal Long userId) {
        return ApiResponse.success(messageService.getUnreadCount(userId));
    }
}
```

- [ ] **Step 5: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 6: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/repository/MessageRepository.java backend/src/main/java/com/gamecommunity/model/dto/response/ConversationResponse.java backend/src/main/java/com/gamecommunity/service/MessageService.java backend/src/main/java/com/gamecommunity/controller/MessageController.java
git commit -m "feat: implement private messaging module"
```

---
### Task 11: 前端项目脚手架

**Files:**
- Create: `frontend/package.json`
- Create: `frontend/vite.config.js`
- Create: `frontend/tailwind.config.js`
- Create: `frontend/postcss.config.js`
- Create: `frontend/index.html`
- Create: `frontend/src/main.jsx`
- Create: `frontend/src/App.jsx`
- Create: `frontend/src/api/client.js`
- Create: `frontend/src/index.css`

**Interfaces:**
- Produces: React + Vite + TailwindCSS 项目骨架，配置好路由和 API 客户端

- [ ] **Step 1: 创建 package.json**

```json
{
  "name": "game-community-frontend",
  "private": true,
  "version": "0.0.1",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "vite build",
    "preview": "vite preview",
    "test": "vitest"
  },
  "dependencies": {
    "react": "^18.3.1",
    "react-dom": "^18.3.1",
    "react-router-dom": "^6.23.0",
    "zustand": "^4.5.2",
    "@tiptap/react": "^2.4.0",
    "@tiptap/starter-kit": "^2.4.0",
    "@tiptap/code-block-lowlight": "^2.4.0",
    "@tiptap/image": "^2.4.0",
    "axios": "^1.7.2",
    "lowlight": "^3.1.0"
  },
  "devDependencies": {
    "@vitejs/plugin-react": "^4.3.0",
    "vite": "^5.2.12",
    "tailwindcss": "^3.4.3",
    "postcss": "^8.4.38",
    "autoprefixer": "^10.4.19",
    "vitest": "^1.6.0",
    "@testing-library/react": "^15.0.7",
    "jsdom": "^24.0.0"
  }
}
```

- [ ] **Step 2: 创建 Vite 配置**

```js
// frontend/vite.config.js
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: {
      '/api': 'http://localhost:8080'
    }
  }
});
```

- [ ] **Step 3: 创建 TailwindCSS 配置**

```js
// frontend/tailwind.config.js
/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,jsx}'],
  theme: {
    extend: {}
  },
  plugins: []
};
```

- [ ] **Step 4: 创建 postcss.config.js**

```js
export default {
  plugins: {
    tailwindcss: {},
    autoprefixer: {}
  }
};
```

- [ ] **Step 5: 创建 index.html**

```html
<!DOCTYPE html>
<html lang="zh-CN">
<head>
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>游戏编程社区</title>
</head>
<body class="bg-gray-50 text-gray-900">
  <div id="root"></div>
  <script type="module" src="/src/main.jsx"></script>
</body>
</html>
```

- [ ] **Step 6: 创建入口文件和全局样式**

```jsx
// frontend/src/main.jsx
import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App';
import './index.css';

ReactDOM.createRoot(document.getElementById('root')).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
```

```css
/* frontend/src/index.css */
@tailwind base;
@tailwind components;
@tailwind utilities;
```

- [ ] **Step 7: 创建 App.jsx（路由）**

```jsx
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './components/layout/Layout';
import Home from './pages/Home';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route path="/" element={<Home />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
```

- [ ] **Step 8: 创建 API 客户端**

```js
// frontend/src/api/client.js
import axios from 'axios';

const client = axios.create({
  baseURL: '/api',
  timeout: 10000
});

client.interceptors.request.use(config => {
  const token = localStorage.getItem('accessToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

client.interceptors.response.use(
  response => response.data,
  error => {
    if (error.response?.status === 401) {
      localStorage.removeItem('accessToken');
      localStorage.removeItem('refreshToken');
      window.location.href = '/login';
    }
    return Promise.reject(error.response?.data || error);
  }
);

export default client;
```

- [ ] **Step 9: 安装依赖**

Run: `cd frontend && npm install`
Expected: 无错误

- [ ] **Step 10: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 11: Commit**

```bash
git add frontend/package.json frontend/vite.config.js frontend/tailwind.config.js frontend/postcss.config.js frontend/index.html frontend/src/
git commit -m "feat: scaffold React frontend project with Vite and TailwindCSS"
```

---
### Task 12: 前端布局组件

**Files:**
- Create: `frontend/src/components/layout/Layout.jsx`
- Create: `frontend/src/components/layout/Header.jsx`
- Create: `frontend/src/components/layout/Sidebar.jsx`
- Create: `frontend/src/components/layout/Footer.jsx`
- Create: `frontend/src/stores/authStore.js`
- Create: `frontend/src/api/auth.js`

**Interfaces:**
- Consumes: `client` API 客户端
- Produces: 全局布局（Header 含导航+搜索框+用户菜单，Sidebar 含分类列表）

- [ ] **Step 1: 创建 authStore**

```js
// frontend/src/stores/authStore.js
import { create } from 'zustand';

const useAuthStore = create(set => ({
  user: null,
  accessToken: localStorage.getItem('accessToken') || null,

  setAuth: (user, token) => {
    localStorage.setItem('accessToken', token);
    set({ user, accessToken: token });
  },

  logout: () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    set({ user: null, accessToken: null });
  }
}));

export default useAuthStore;
```

- [ ] **Step 2: 创建 API 模块**

```js
// frontend/src/api/auth.js
import client from './client';

export const login = (username, password) =>
  client.post('/auth/login', { username, password });

export const register = (username, email, password) =>
  client.post('/auth/register', { username, email, password });
```

```js
// frontend/src/api/posts.js
import client from './client';

export const getPosts = (page = 1, params = {}) =>
  client.get('/posts', { params: { page, ...params } });

export const getPostById = (id) =>
  client.get(`/posts/${id}`);

export const createPost = (data) =>
  client.post('/posts', data);

export const updatePost = (id, data) =>
  client.put(`/posts/${id}`, data);

export const deletePost = (id) =>
  client.delete(`/posts/${id}`);

export const toggleLike = (id) =>
  client.post(`/posts/${id}/like`);
```

```js
// frontend/src/api/categories.js
import client from './client';
export const getCategories = () => client.get('/categories');
export const getTags = () => client.get('/tags');
```

```js
// frontend/src/api/comments.js
import client from './client';
export const getComments = (postId) => client.get(`/posts/${postId}/comments`);
export const createComment = (postId, data) => client.post(`/posts/${postId}/comments`, data);
export const deleteComment = (id) => client.delete(`/api/comments/${id}`);
```

```js
// frontend/src/api/messages.js
import client from './client';
export const getConversations = () => client.get('/messages');
export const getConversation = (userId) => client.get(`/messages/conversation/${userId}`);
export const sendMessage = (receiverId, content) => client.post('/messages', { receiverId, content });
export const getUnreadCount = () => client.get('/messages/unread');
```

```js
// frontend/src/api/users.js
import client from './client';
export const getUserById = (id) => client.get(`/users/${id}`);
export const updateProfile = (data) => client.put('/users/profile', data);
export const getUserPosts = (id) => client.get(`/users/${id}/posts`);
```

- [ ] **Step 3: 创建 Header**

```jsx
// frontend/src/components/layout/Header.jsx
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import useAuthStore from '../../stores/authStore';

export default function Header() {
  const { user, accessToken, logout } = useAuthStore();
  const [query, setQuery] = useState('');
  const navigate = useNavigate();

  const handleSearch = e => {
    e.preventDefault();
    if (query.trim()) navigate(`/search?q=${encodeURIComponent(query.trim())}`);
  };

  return (
    <header className="bg-white shadow-sm border-b">
      <div className="max-w-6xl mx-auto px-4 h-14 flex items-center justify-between">
        <Link to="/" className="text-lg font-bold text-blue-600">GameDev社区</Link>

        <form onSubmit={handleSearch} className="flex-1 max-w-md mx-4">
          <input
            type="text"
            placeholder="搜索帖子..."
            value={query}
            onChange={e => setQuery(e.target.value)}
            className="w-full px-3 py-1.5 border rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-400"
          />
        </form>

        <nav className="flex items-center gap-3 text-sm">
          {accessToken ? (
            <>
              <Link to="/posts/new" className="px-3 py-1.5 bg-blue-600 text-white rounded-lg hover:bg-blue-700">
                发帖
              </Link>
              <Link to="/messages" className="text-gray-600 hover:text-blue-600">消息</Link>
              <Link to={`/users/${user?.id}`} className="text-gray-600 hover:text-blue-600">
                {user?.username || '个人'}
              </Link>
              <button onClick={logout} className="text-gray-500 hover:text-red-500">退出</button>
            </>
          ) : (
            <>
              <Link to="/login" className="text-gray-600 hover:text-blue-600">登录</Link>
              <Link to="/register" className="px-3 py-1.5 bg-blue-600 text-white rounded-lg hover:bg-blue-700">注册</Link>
            </>
          )}
        </nav>
      </div>
    </header>
  );
}
```

- [ ] **Step 4: 创建 Sidebar**

```jsx
// frontend/src/components/layout/Sidebar.jsx
import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { getCategories, getTags } from '../../api/categories';

export default function Sidebar() {
  const [categories, setCategories] = useState([]);

  useEffect(() => {
    getCategories().then(res => setCategories(res.data || [])).catch(() => {});
  }, []);

  return (
    <aside className="w-56 shrink-0">
      <div className="bg-white rounded-lg shadow-sm p-4 mb-4">
        <h3 className="font-semibold text-gray-800 mb-2">分类</h3>
        <ul className="space-y-1">
          {categories.map(cat => (
            <li key={cat.id}>
              <Link to={`/categories/${cat.id}`} className="block px-2 py-1 text-sm text-gray-600 hover:text-blue-600 hover:bg-blue-50 rounded">
                {cat.name}
              </Link>
            </li>
          ))}
        </ul>
      </div>
    </aside>
  );
}
```

- [ ] **Step 5: 创建 Footer**

```jsx
// frontend/src/components/layout/Footer.jsx
export default function Footer() {
  return (
    <footer className="bg-white border-t mt-8 py-4 text-center text-sm text-gray-400">
      &copy; {new Date().getFullYear()} GameDev 游戏编程社区
    </footer>
  );
}
```

- [ ] **Step 6: 创建 Layout**

```jsx
// frontend/src/components/layout/Layout.jsx
import { Outlet, useLocation } from 'react-router-dom';
import Header from './Header';
import Sidebar from './Sidebar';
import Footer from './Footer';

export default function Layout() {
  const location = useLocation();
  const hideSidebar = ['/login', '/register', '/messages'].some(p => location.pathname.startsWith(p));

  return (
    <div className="min-h-screen flex flex-col">
      <Header />
      <div className="flex-1 max-w-6xl mx-auto w-full px-4 py-4 flex gap-6">
        {!hideSidebar && <Sidebar />}
        <main className="flex-1 min-w-0">
          <Outlet />
        </main>
      </div>
      <Footer />
    </div>
  );
}
```

- [ ] **Step 7: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 8: Commit**

```bash
git add frontend/src/components/layout/ frontend/src/stores/ frontend/src/api/
git commit -m "feat: add layout components, auth store, and API modules"
```

---
### Task 13: 前端认证页面

**Files:**
- Create: `frontend/src/pages/Login.jsx`
- Create: `frontend/src/pages/Register.jsx`
- Update: `frontend/src/App.jsx`
- Update: `frontend/src/stores/authStore.js`

- [ ] **Step 1: 更新 authStore（添加 setUser）**

```js
// 修改 frontend/src/stores/authStore.js
import { create } from 'zustand';
import client from '../api/client';

const useAuthStore = create((set) => ({
  user: JSON.parse(localStorage.getItem('user') || 'null'),
  accessToken: localStorage.getItem('accessToken') || null,

  setAuth: (user, accessToken, refreshToken) => {
    localStorage.setItem('accessToken', accessToken);
    if (refreshToken) localStorage.setItem('refreshToken', refreshToken);
    localStorage.setItem('user', JSON.stringify(user));
    set({ user, accessToken });
  },

  logout: () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
    set({ user: null, accessToken: null });
  }
}));

export default useAuthStore;
```

- [ ] **Step 2: 创建 Login 页面**

```jsx
// frontend/src/pages/Login.jsx
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { login } from '../api/auth';
import useAuthStore from '../stores/authStore';

export default function Login() {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const setAuth = useAuthStore(s => s.setAuth);
  const navigate = useNavigate();

  const handleSubmit = async e => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const res = await login(username, password);
      const { userId, username: name, avatarUrl, accessToken, refreshToken } = res.data;
      setAuth({ id: userId, username: name, avatarUrl }, accessToken, refreshToken);
      navigate('/');
    } catch (err) {
      setError(err?.message || '登录失败');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-sm mx-auto mt-10">
      <h1 className="text-2xl font-bold mb-6 text-center">登录</h1>
      <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow-sm p-6 space-y-4">
        {error && <div className="text-red-500 text-sm">{error}</div>}
        <input
          type="text" placeholder="用户名" value={username}
          onChange={e => setUsername(e.target.value)} required
          className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400"
        />
        <input
          type="password" placeholder="密码" value={password}
          onChange={e => setPassword(e.target.value)} required
          className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400"
        />
        <button type="submit" disabled={loading}
          className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
          {loading ? '登录中...' : '登录'}
        </button>
        <p className="text-sm text-center text-gray-500">
          没有账号？<Link to="/register" className="text-blue-600 hover:underline">注册</Link>
        </p>
      </form>
    </div>
  );
}
```

- [ ] **Step 3: 创建 Register 页面**

```jsx
// frontend/src/pages/Register.jsx
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { register } from '../api/auth';
import useAuthStore from '../stores/authStore';

export default function Register() {
  const [form, setForm] = useState({ username: '', email: '', password: '', confirmPassword: '' });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const setAuth = useAuthStore(s => s.setAuth);
  const navigate = useNavigate();

  const handleSubmit = async e => {
    e.preventDefault();
    setError('');
    if (form.password !== form.confirmPassword) {
      setError('两次密码不一致');
      return;
    }
    setLoading(true);
    try {
      const res = await register(form.username, form.email, form.password);
      const { userId, username, avatarUrl, accessToken, refreshToken } = res.data;
      setAuth({ id: userId, username, avatarUrl }, accessToken, refreshToken);
      navigate('/');
    } catch (err) {
      setError(err?.message || '注册失败');
    } finally {
      setLoading(false);
    }
  };

  const update = key => e => setForm(p => ({ ...p, [key]: e.target.value }));

  return (
    <div className="max-w-sm mx-auto mt-10">
      <h1 className="text-2xl font-bold mb-6 text-center">注册</h1>
      <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow-sm p-6 space-y-4">
        {error && <div className="text-red-500 text-sm">{error}</div>}
        <input type="text" placeholder="用户名" value={form.username} onChange={update('username')} required className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400" />
        <input type="email" placeholder="邮箱" value={form.email} onChange={update('email')} required className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400" />
        <input type="password" placeholder="密码" value={form.password} onChange={update('password')} required className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400" />
        <input type="password" placeholder="确认密码" value={form.confirmPassword} onChange={update('confirmPassword')} required className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400" />
        <button type="submit" disabled={loading} className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
          {loading ? '注册中...' : '注册'}
        </button>
        <p className="text-sm text-center text-gray-500">
          已有账号？<Link to="/login" className="text-blue-600 hover:underline">登录</Link>
        </p>
      </form>
    </div>
  );
}
```

- [ ] **Step 4: 更新路由**

```jsx
// frontend/src/App.jsx
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './components/layout/Layout';
import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route path="/" element={<Home />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
```

- [ ] **Step 5: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 6: Commit**

```bash
git add frontend/src/pages/Login.jsx frontend/src/pages/Register.jsx frontend/src/App.jsx frontend/src/stores/authStore.js
git commit -m "feat: add login and register pages"
```

---
### Task 14: 前端首页 + 帖子列表

**Files:**
- Create: `frontend/src/pages/Home.jsx`
- Create: `frontend/src/components/common/Loading.jsx`
- Create: `frontend/src/components/common/Pagination.jsx`
- Create: `frontend/src/components/post/PostCard.jsx`
- Create: `frontend/src/components/post/PostList.jsx`

- [ ] **Step 1: 创建 Loading 组件**

```jsx
// frontend/src/components/common/Loading.jsx
export default function Loading() {
  return (
    <div className="flex justify-center py-8">
      <div className="w-6 h-6 border-2 border-blue-600 border-t-transparent rounded-full animate-spin" />
    </div>
  );
}
```

- [ ] **Step 2: 创建 Pagination**

```jsx
// frontend/src/components/common/Pagination.jsx
export default function Pagination({ page, totalPages, onChange }) {
  if (totalPages <= 1) return null;
  return (
    <div className="flex justify-center gap-2 mt-6">
      <button disabled={page <= 1} onClick={() => onChange(page - 1)}
        className="px-3 py-1 border rounded disabled:opacity-30 hover:bg-gray-100">上一页</button>
      <span className="px-3 py-1 text-sm text-gray-600">{page} / {totalPages}</span>
      <button disabled={page >= totalPages} onClick={() => onChange(page + 1)}
        className="px-3 py-1 border rounded disabled:opacity-30 hover:bg-gray-100">下一页</button>
    </div>
  );
}
```

- [ ] **Step 3: 创建 PostCard**

```jsx
// frontend/src/components/post/PostCard.jsx
import { Link } from 'react-router-dom';

export default function PostCard({ post }) {
  return (
    <Link to={`/posts/${post.id}`} className="block bg-white rounded-lg shadow-sm p-4 hover:shadow-md transition">
      <div className="flex items-start justify-between">
        <h2 className="text-base font-semibold text-gray-900">{post.title}</h2>
        {post.isEssence && <span className="text-xs bg-yellow-100 text-yellow-700 px-1.5 py-0.5 rounded">精华</span>}
      </div>
      <p className="text-sm text-gray-500 mt-1 line-clamp-2">{post.content?.replace(/<[^>]*>/g, '').slice(0, 200)}</p>
      <div className="flex items-center gap-3 mt-3 text-xs text-gray-400">
        <span>{post.username}</span>
        {post.categoryName && <span className="bg-gray-100 px-1.5 py-0.5 rounded">{post.categoryName}</span>}
        <span>👁 {post.viewCount}</span>
        <span>👍 {post.likeCount}</span>
        <span>💬 {post.commentCount}</span>
        <span>{post.createdAt?.slice(0, 10)}</span>
      </div>
    </Link>
  );
}
```

- [ ] **Step 4: 创建 PostList**

```jsx
// frontend/src/components/post/PostList.jsx
import PostCard from './PostCard';

export default function PostList({ posts }) {
  return (
    <div className="space-y-3">
      {posts.map(post => <PostCard key={post.id} post={post} />)}
    </div>
  );
}
```

- [ ] **Step 5: 创建 Home 页面**

```jsx
// frontend/src/pages/Home.jsx
import { useState, useEffect } from 'react';
import { getPosts } from '../api/posts';
import PostList from '../components/post/PostList';
import Pagination from '../components/common/Pagination';
import Loading from '../components/common/Loading';

export default function Home() {
  const [posts, setPosts] = useState([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setLoading(true);
    getPosts(page).then(res => {
      const data = res.data;
      setPosts(data.records || []);
      setTotalPages(Math.ceil((data.total || 0) / (data.size || 20)));
    }).catch(() => {}).finally(() => setLoading(false));
  }, [page]);

  if (loading) return <Loading />;

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-xl font-bold">最新帖子</h1>
      </div>
      {posts.length === 0 ? (
        <p className="text-gray-400 text-center py-8">暂无帖子，快来发布第一篇吧！</p>
      ) : (
        <PostList posts={posts} />
      )}
      <Pagination page={page} totalPages={totalPages} onChange={setPage} />
    </div>
  );
}
```

- [ ] **Step 6: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 7: Commit**

```bash
git add frontend/src/pages/Home.jsx frontend/src/components/common/ frontend/src/components/post/PostCard.jsx frontend/src/components/post/PostList.jsx
git commit -m "feat: add home page with post list and pagination"
```

---
### Task 15: 前端帖子详情 + 发布 + 评论

**Files:**
- Create: `frontend/src/pages/PostDetail.jsx`
- Create: `frontend/src/pages/PostNew.jsx`
- Create: `frontend/src/components/post/PostActions.jsx`
- Create: `frontend/src/components/comment/CommentItem.jsx`
- Create: `frontend/src/components/comment/CommentTree.jsx`
- Create: `frontend/src/components/comment/CommentInput.jsx`
- Update: `frontend/src/App.jsx`

- [ ] **Step 1: 创建 CommentInput**

```jsx
// frontend/src/components/comment/CommentInput.jsx
import { useState } from 'react';

export default function CommentInput({ onSubmit, placeholder = '写下你的评论...' }) {
  const [content, setContent] = useState('');

  const handleSubmit = e => {
    e.preventDefault();
    if (!content.trim()) return;
    onSubmit(content.trim());
    setContent('');
  };

  return (
    <form onSubmit={handleSubmit} className="flex gap-2">
      <input
        type="text" value={content} onChange={e => setContent(e.target.value)}
        placeholder={placeholder} required
        className="flex-1 px-3 py-2 border rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-400"
      />
      <button type="submit" className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700">
        发送
      </button>
    </form>
  );
}
```

- [ ] **Step 2: 创建 CommentItem**

```jsx
// frontend/src/components/comment/CommentItem.jsx
import { useState } from 'react';
import CommentInput from './CommentInput';

export default function CommentItem({ comment, onReply, onDelete, currentUserId }) {
  const [showReply, setShowReply] = useState(false);

  return (
    <div className="py-3">
      <div className="flex items-start gap-2">
        <div className="w-6 h-6 bg-gray-200 rounded-full shrink-0" />
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2">
            <span className="text-sm font-medium">{comment.username}</span>
            <span className="text-xs text-gray-400">{comment.createdAt?.slice(0, 10)}</span>
          </div>
          <p className="text-sm text-gray-700 mt-1">{comment.content}</p>
          <div className="flex gap-3 mt-1">
            <button onClick={() => setShowReply(!showReply)}
              className="text-xs text-gray-400 hover:text-blue-600">回复</button>
            {currentUserId === comment.userId && (
              <button onClick={() => onDelete(comment.id)}
                className="text-xs text-gray-400 hover:text-red-500">删除</button>
            )}
          </div>
          {showReply && (
            <div className="mt-2">
              <CommentInput onSubmit={content => { onReply(comment.id, content); setShowReply(false); }}
                placeholder={`回复 ${comment.username}...`} />
            </div>
          )}
        </div>
      </div>
      {comment.replies && comment.replies.length > 0 && (
        <div className="ml-8 border-l-2 border-gray-100 pl-4 mt-1">
          {comment.replies.map(reply => (
            <CommentItem key={reply.id} comment={reply} onReply={onReply} onDelete={onDelete} currentUserId={currentUserId} />
          ))}
        </div>
      )}
    </div>
  );
}
```

- [ ] **Step 3: 创建 CommentTree**

```jsx
// frontend/src/components/comment/CommentTree.jsx
import { useState, useEffect } from 'react';
import { getComments, createComment, deleteComment } from '../../api/comments';
import CommentItem from './CommentItem';
import CommentInput from './CommentInput';
import useAuthStore from '../../stores/authStore';

export default function CommentTree({ postId }) {
  const [comments, setComments] = useState([]);
  const user = useAuthStore(s => s.user);

  const load = () => getComments(postId).then(res => setComments(res.data || [])).catch(() => {});
  useEffect(() => { load(); }, [postId]);

  const handleCreate = async content => {
    await createComment(postId, { content });
    load();
  };

  const handleReply = async (parentId, content) => {
    await createComment(postId, { content, parentId });
    load();
  };

  const handleDelete = async id => {
    await deleteComment(id);
    load();
  };

  return (
    <div>
      <h3 className="font-semibold mb-3">评论</h3>
      {user && <div className="mb-4"><CommentInput onSubmit={handleCreate} /></div>}
      <div className="divide-y">
        {comments.length === 0 ? (
          <p className="text-gray-400 text-sm py-4">暂无评论</p>
        ) : (
          comments.map(c => (
            <CommentItem key={c.id} comment={c} onReply={handleReply} onDelete={handleDelete}
              currentUserId={user?.id} />
          ))
        )}
      </div>
    </div>
  );
}
```

- [ ] **Step 4: 创建 PostDetail**

```jsx
// frontend/src/pages/PostDetail.jsx
import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getPostById, toggleLike, deletePost } from '../api/posts';
import CommentTree from '../components/comment/CommentTree';
import Loading from '../components/common/Loading';
import useAuthStore from '../stores/authStore';

export default function PostDetail() {
  const { id } = useParams();
  const [post, setPost] = useState(null);
  const [loading, setLoading] = useState(true);
  const user = useAuthStore(s => s.user);
  const navigate = useNavigate();

  useEffect(() => {
    setLoading(true);
    getPostById(id).then(res => setPost(res.data)).catch(() => navigate('/'))
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <Loading />;
  if (!post) return null;

  return (
    <article className="bg-white rounded-lg shadow-sm p-6">
      <div className="flex items-center gap-2 mb-2">
        {post.categoryName && <span className="text-xs bg-blue-100 text-blue-700 px-2 py-0.5 rounded">{post.categoryName}</span>}
        {post.isEssence && <span className="text-xs bg-yellow-100 text-yellow-700 px-2 py-0.5 rounded">精华</span>}
      </div>
      <h1 className="text-2xl font-bold mb-2">{post.title}</h1>
      <div className="flex items-center gap-3 text-sm text-gray-400 mb-4">
        <span>{post.username}</span>
        <span>{post.createdAt?.slice(0, 10)}</span>
        <span>👁 {post.viewCount}</span>
      </div>
      {post.tags?.length > 0 && (
        <div className="flex gap-1 mb-4 flex-wrap">
          {post.tags.map(tag => <span key={tag} className="text-xs bg-gray-100 text-gray-600 px-2 py-0.5 rounded">{tag}</span>)}
        </div>
      )}
      <div className="prose max-w-none mb-6" dangerouslySetInnerHTML={{ __html: post.content }} />

      <div className="flex items-center gap-4 border-t pt-4">
        {user && (
          <button onClick={() => toggleLike(id).then(() => getPostById(id).then(r => setPost(r.data)))}
            className={`flex items-center gap-1 text-sm ${post.isLiked ? 'text-blue-600' : 'text-gray-500 hover:text-blue-600'}`}>
            👍 {post.likeCount}
          </button>
        )}
        {user?.id === post.userId && (
          <button onClick={() => { if (confirm('确认删除？')) deletePost(id).then(() => navigate('/')); }}
            className="text-sm text-gray-400 hover:text-red-500">删除</button>
        )}
      </div>

      <div className="border-t mt-6 pt-6">
        <CommentTree postId={post.id} />
      </div>
    </article>
  );
}
```

- [ ] **Step 5: 创建 PostNew（发帖页面）**

```jsx
// frontend/src/pages/PostNew.jsx
import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { createPost } from '../api/posts';
import { getCategories, getTags } from '../api/categories';

export default function PostNew() {
  const [title, setTitle] = useState('');
  const [content, setContent] = useState('');
  const [categoryId, setCategoryId] = useState('');
  const [selectedTags, setSelectedTags] = useState([]);
  const [categories, setCategories] = useState([]);
  const [tags, setTags] = useState([]);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    getCategories().then(r => setCategories(r.data || [])).catch(() => {});
    getTags().then(r => setTags(r.data || [])).catch(() => {});
  }, []);

  const toggleTag = id => {
    setSelectedTags(prev => prev.includes(id) ? prev.filter(t => t !== id) : [...prev, id]);
  };

  const handleSubmit = async e => {
    e.preventDefault();
    if (!title.trim() || !content.trim()) { setError('标题和内容不能为空'); return; }
    try {
      const res = await createPost({
        title, content,
        categoryId: categoryId || null,
        tagIds: selectedTags.length > 0 ? selectedTags : null
      });
      navigate(`/posts/${res.data.id}`);
    } catch (err) {
      setError(err?.message || '发布失败');
    }
  };

  return (
    <div className="max-w-3xl mx-auto">
      <h1 className="text-xl font-bold mb-4">发布帖子</h1>
      <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow-sm p-6 space-y-4">
        {error && <div className="text-red-500 text-sm">{error}</div>}

        <input type="text" placeholder="标题" value={title} onChange={e => setTitle(e.target.value)} required
          className="w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400" />

        <select value={categoryId} onChange={e => setCategoryId(e.target.value)}
          className="w-full px-3 py-2 border rounded-lg">
          <option value="">选择分类（可选）</option>
          {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
        </select>

        <div>
          <p className="text-sm text-gray-500 mb-1">标签（可选）</p>
          <div className="flex gap-1 flex-wrap">
            {tags.map(tag => (
              <button type="button" key={tag.id} onClick={() => toggleTag(tag.id)}
                className={`text-xs px-2 py-1 rounded border ${selectedTags.includes(tag.id) ? 'bg-blue-600 text-white border-blue-600' : 'text-gray-600 hover:border-blue-400'}`}>
                {tag.name}
              </button>
            ))}
          </div>
        </div>

        <textarea placeholder="内容（支持 HTML）" value={content} onChange={e => setContent(e.target.value)} required rows={12}
          className="w-full px-3 py-2 border rounded-lg font-mono text-sm focus:outline-none focus:ring-2 focus:ring-blue-400" />

        <button type="submit" className="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700">发布</button>
      </form>
    </div>
  );
}
```

- [ ] **Step 6: 更新路由**

```jsx
// frontend/src/App.jsx
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './components/layout/Layout';
import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';
import PostDetail from './pages/PostDetail';
import PostNew from './pages/PostNew';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route path="/" element={<Home />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/posts/:id" element={<PostDetail />} />
          <Route path="/posts/new" element={<PostNew />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
```

- [ ] **Step 7: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 8: Commit**

```bash
git add frontend/src/pages/PostDetail.jsx frontend/src/pages/PostNew.jsx frontend/src/components/comment/ frontend/src/App.jsx
git commit -m "feat: add post detail, post editor, and comment components"
```

---
### Task 16: 前端分类/标签浏览 + 搜索 + 用户主页

**Files:**
- Create: `frontend/src/pages/CategoryBrowse.jsx`
- Create: `frontend/src/pages/SearchResults.jsx`
- Create: `frontend/src/pages/UserProfile.jsx`
- Update: `frontend/src/App.jsx`

- [ ] **Step 1: 创建 CategoryBrowse**

```jsx
// frontend/src/pages/CategoryBrowse.jsx
import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { getPosts } from '../api/posts';
import PostList from '../components/post/PostList';
import Pagination from '../components/common/Pagination';
import Loading from '../components/common/Loading';

export default function CategoryBrowse() {
  const { id } = useParams();
  const [posts, setPosts] = useState([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [loading, setLoading] = useState(true);

  useEffect(() => { setPage(1); }, [id]);

  useEffect(() => {
    setLoading(true);
    getPosts(page, { categoryId: id }).then(res => {
      const d = res.data;
      setPosts(d.records || []);
      setTotalPages(Math.ceil((d.total || 0) / (d.size || 20)));
    }).catch(() => {}).finally(() => setLoading(false));
  }, [id, page]);

  if (loading) return <Loading />;
  return (
    <div>
      <h1 className="text-xl font-bold mb-4">分类浏览</h1>
      {posts.length === 0 ? <p className="text-gray-400 text-center py-8">该分类下暂无帖子</p> : <PostList posts={posts} />}
      <Pagination page={page} totalPages={totalPages} onChange={setPage} />
    </div>
  );
}
```

- [ ] **Step 2: 创建 SearchResults**

```jsx
// frontend/src/pages/SearchResults.jsx
import { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import client from '../api/client';
import PostList from '../components/post/PostList';
import Loading from '../components/common/Loading';

export default function SearchResults() {
  const [searchParams] = useSearchParams();
  const query = searchParams.get('q') || '';
  const [posts, setPosts] = useState([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!query) return;
    setLoading(true);
    client.get('/search', { params: { q: query } }).then(res => {
      setPosts(res.data?.posts || []);
      setTotal(res.data?.total || 0);
    }).catch(() => {}).finally(() => setLoading(false));
  }, [query]);

  return (
    <div>
      <h1 className="text-xl font-bold mb-2">搜索结果</h1>
      <p className="text-sm text-gray-400 mb-4">关键词：「{query}」— 共 {total} 条结果</p>
      {loading ? <Loading /> : (
        posts.length === 0
          ? <p className="text-gray-400 text-center py-8">没有找到相关帖子</p>
          : <PostList posts={posts} />
      )}
    </div>
  );
}
```

- [ ] **Step 3: 创建 UserProfile**

```jsx
// frontend/src/pages/UserProfile.jsx
import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { getUserById, getUserPosts } from '../api/users';
import PostList from '../components/post/PostList';
import Loading from '../components/common/Loading';

export default function UserProfile() {
  const { id } = useParams();
  const [user, setUser] = useState(null);
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setLoading(true);
    Promise.all([getUserById(id), getUserPosts(id)])
      .then(([uRes, pRes]) => {
        setUser(uRes.data);
        setPosts(pRes.data || []);
      }).catch(() => {}).finally(() => setLoading(false));
  }, [id]);

  if (loading) return <Loading />;
  if (!user) return <p className="text-gray-400 text-center py-8">用户不存在</p>;

  return (
    <div>
      <div className="bg-white rounded-lg shadow-sm p-6 mb-4">
        <div className="flex items-center gap-4">
          <div className="w-16 h-16 bg-gray-200 rounded-full" />
          <div>
            <h1 className="text-xl font-bold">{user.username}</h1>
            <p className="text-sm text-gray-500">{user.bio || '这个人很懒，什么都没写...'}</p>
            <p className="text-xs text-gray-400 mt-1">
              加入于 {user.createdAt?.slice(0, 10)} · 发布了 {user.postCount} 篇帖子
            </p>
            {user.website && (
              <a href={user.website} target="_blank" rel="noopener noreferrer"
                className="text-xs text-blue-600 hover:underline">{user.website}</a>
            )}
          </div>
        </div>
      </div>
      <h2 className="font-semibold mb-3">发布的帖子</h2>
      {posts.length === 0 ? <p className="text-gray-400 text-center py-8">暂无帖子</p> : <PostList posts={posts} />}
    </div>
  );
}
```

- [ ] **Step 4: 更新路由**

```jsx
// frontend/src/App.jsx
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './components/layout/Layout';
import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';
import PostDetail from './pages/PostDetail';
import PostNew from './pages/PostNew';
import CategoryBrowse from './pages/CategoryBrowse';
import SearchResults from './pages/SearchResults';
import UserProfile from './pages/UserProfile';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route path="/" element={<Home />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/posts/:id" element={<PostDetail />} />
          <Route path="/posts/new" element={<PostNew />} />
          <Route path="/categories/:id" element={<CategoryBrowse />} />
          <Route path="/search" element={<SearchResults />} />
          <Route path="/users/:id" element={<UserProfile />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
```

- [ ] **Step 5: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 6: Commit**

```bash
git add frontend/src/pages/CategoryBrowse.jsx frontend/src/pages/SearchResults.jsx frontend/src/pages/UserProfile.jsx frontend/src/App.jsx
git commit -m "feat: add category browsing, search results, and user profile pages"
```

---
### Task 17: 前端私信页面

**Files:**
- Create: `frontend/src/components/message/ConversationList.jsx`
- Create: `frontend/src/components/message/ChatWindow.jsx`
- Create: `frontend/src/pages/Messages.jsx`
- Update: `frontend/src/App.jsx`

- [ ] **Step 1: 创建 ConversationList**

```jsx
// frontend/src/components/message/ConversationList.jsx
import { Link } from 'react-router-dom';

export default function ConversationList({ conversations, currentId }) {
  return (
    <div className="divide-y">
      {conversations.map(c => (
        <Link key={c.userId} to={`/messages/${c.userId}`}
          className={`flex items-center gap-3 p-3 hover:bg-gray-50 ${currentId === c.userId ? 'bg-blue-50' : ''}`}>
          <div className="w-8 h-8 bg-gray-200 rounded-full shrink-0" />
          <div className="flex-1 min-w-0">
            <p className="text-sm font-medium">{c.username}</p>
            <p className="text-xs text-gray-400 truncate">{c.lastMessage}</p>
          </div>
        </Link>
      ))}
    </div>
  );
}
```

- [ ] **Step 2: 创建 ChatWindow**

```jsx
// frontend/src/components/message/ChatWindow.jsx
import { useState, useEffect, useRef } from 'react';
import { getConversation, sendMessage } from '../../api/messages';
import useAuthStore from '../../stores/authStore';

export default function ChatWindow({ otherUser }) {
  const [messages, setMessages] = useState([]);
  const [content, setContent] = useState('');
  const user = useAuthStore(s => s.user);
  const bottomRef = useRef(null);

  useEffect(() => {
    if (otherUser?.id) {
      getConversation(otherUser.id).then(res => setMessages(res.data || [])).catch(() => {});
    }
  }, [otherUser?.id]);

  useEffect(() => { bottomRef.current?.scrollIntoView({ behavior: 'smooth' }); }, [messages]);

  const handleSend = async e => {
    e.preventDefault();
    if (!content.trim()) return;
    await sendMessage(otherUser.id, content.trim());
    const res = await getConversation(otherUser.id);
    setMessages(res.data || []);
    setContent('');
  };

  return (
    <div className="flex flex-col h-[500px]">
      <div className="p-3 border-b font-medium text-sm">{otherUser?.username}</div>
      <div className="flex-1 overflow-y-auto p-3 space-y-3">
        {messages.map(msg => (
          <div key={msg.id} className={`flex ${msg.senderId === user?.id ? 'justify-end' : 'justify-start'}`}>
            <div className={`max-w-xs px-3 py-2 rounded-lg text-sm ${msg.senderId === user?.id ? 'bg-blue-600 text-white' : 'bg-gray-100'}`}>
              {msg.content}
              <div className={`text-xs mt-1 ${msg.senderId === user?.id ? 'text-blue-200' : 'text-gray-400'}`}>
                {msg.createdAt?.slice(11, 16)}
              </div>
            </div>
          </div>
        ))}
        <div ref={bottomRef} />
      </div>
      <form onSubmit={handleSend} className="flex gap-2 p-3 border-t">
        <input type="text" value={content} onChange={e => setContent(e.target.value)} placeholder="输入消息..."
          className="flex-1 px-3 py-2 border rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-400" />
        <button type="submit" className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700">发送</button>
      </form>
    </div>
  );
}
```

- [ ] **Step 3: 创建 Messages 页面**

```jsx
// frontend/src/pages/Messages.jsx
import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { getConversations, getConversation } from '../api/messages';
import { getUserById } from '../api/users';
import ConversationList from '../components/message/ConversationList';
import ChatWindow from '../components/message/ChatWindow';
import Loading from '../components/common/Loading';

export default function Messages() {
  const { userId } = useParams();
  const [conversations, setConversations] = useState([]);
  const [otherUser, setOtherUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setLoading(true);
    getConversations().then(res => setConversations(res.data || [])).catch(() => {}).finally(() => setLoading(false));
  }, []);

  useEffect(() => {
    if (userId) {
      getUserById(userId).then(res => setOtherUser(res.data)).catch(() => {});
    } else {
      setOtherUser(null);
    }
  }, [userId]);

  if (loading) return <Loading />;

  return (
    <div className="bg-white rounded-lg shadow-sm flex h-[550px]">
      <div className="w-60 border-r overflow-y-auto shrink-0">
        {conversations.length === 0 ? (
          <p className="text-gray-400 text-sm text-center py-8">暂无消息</p>
        ) : (
          <ConversationList conversations={conversations} currentId={Number(userId)} />
        )}
      </div>
      <div className="flex-1">
        {otherUser ? <ChatWindow otherUser={otherUser} /> : (
          <div className="flex items-center justify-center h-full text-gray-400 text-sm">选择会话开始聊天</div>
        )}
      </div>
    </div>
  );
}
```

- [ ] **Step 4: 更新路由**

```jsx
// frontend/src/App.jsx（更新路由配置）
import Messages from './pages/Messages';
// ...
<Route path="/messages" element={<Messages />} />
<Route path="/messages/:userId" element={<Messages />} />
```

- [ ] **Step 5: 验证构建**

Run: `cd frontend && npx vite build`
Expected: BUILD SUCCESS

- [ ] **Step 6: Commit**

```bash
git add frontend/src/components/message/ frontend/src/pages/Messages.jsx frontend/src/App.jsx
git commit -m "feat: add private messaging UI"
```

---
### Task 18: MyBatis-Plus 分页配置 + Docker Compose

**Files:**
- Create: `backend/src/main/java/com/gamecommunity/config/MyBatisPlusConfig.java`
- Create: `docker-compose.yml`

- [ ] **Step 1: 创建 MyBatis-Plus 分页插件**

```java
package com.gamecommunity.config;

import com.baomidou.mybatisplus.annotation.DbType;
import com.baomidou.mybatisplus.extension.plugins.MybatisPlusInterceptor;
import com.baomidou.mybatisplus.extension.plugins.inner.PaginationInnerInterceptor;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class MyBatisPlusConfig {

    @Bean
    public MybatisPlusInterceptor mybatisPlusInterceptor() {
        MybatisPlusInterceptor interceptor = new MybatisPlusInterceptor();
        interceptor.addInnerInterceptor(new PaginationInnerInterceptor(DbType.POSTGRESQL));
        return interceptor;
    }
}
```

- [ ] **Step 2: 创建 Docker Compose**

```yaml
# docker-compose.yml
version: '3.8'

services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: game_community
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data
      - ./backend/src/main/resources/db/migration:/docker-entrypoint-initdb.d

  backend:
    build:
      context: ./backend
      dockerfile: Dockerfile
    environment:
      DB_URL: jdbc:postgresql://postgres:5432/game_community
      DB_USERNAME: postgres
      DB_PASSWORD: postgres
    ports:
      - "8080:8080"
    depends_on:
      - postgres

  frontend:
    build:
      context: ./frontend
      dockerfile: Dockerfile
    ports:
      - "80:80"
    depends_on:
      - backend

volumes:
  pgdata:
```

- [ ] **Step 3: 验证编译**

Run: `cd backend && mvn clean compile -q`
Expected: BUILD SUCCESS

- [ ] **Step 4: Commit**

```bash
git add backend/src/main/java/com/gamecommunity/config/MyBatisPlusConfig.java docker-compose.yml
git commit -m "feat: add MyBatis-Plus pagination config and Docker Compose"
```
