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
