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
