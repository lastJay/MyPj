package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Post;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface PostRepository extends BaseMapper<Post> {
}
