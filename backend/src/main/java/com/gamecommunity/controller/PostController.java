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
