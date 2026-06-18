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
