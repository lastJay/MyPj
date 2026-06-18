package com.gamecommunity.model.dto.request;

import lombok.Data;

@Data
public class UpdateProfileRequest {
    private String bio;
    private String website;
    private String avatarUrl;
}
