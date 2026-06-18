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
