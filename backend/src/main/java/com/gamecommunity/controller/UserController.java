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
