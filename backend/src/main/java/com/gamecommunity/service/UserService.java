package com.gamecommunity.service;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.request.UpdateProfileRequest;
import com.gamecommunity.model.dto.response.UserResponse;
import com.gamecommunity.model.entity.Post;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.PostRepository;
import com.gamecommunity.repository.UserRepository;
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
        if (req.getBio() != null) user.setBio(req.getBio());
        if (req.getWebsite() != null) user.setWebsite(req.getWebsite());
        if (req.getAvatarUrl() != null) user.setAvatarUrl(req.getAvatarUrl());
        userRepository.updateById(user);
    }
}
