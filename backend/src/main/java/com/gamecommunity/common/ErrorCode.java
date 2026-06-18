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
