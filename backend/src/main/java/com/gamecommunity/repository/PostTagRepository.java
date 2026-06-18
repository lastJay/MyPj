package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.PostTag;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Select;

import java.util.List;

@Mapper
public interface PostTagRepository extends BaseMapper<PostTag> {
    @Select("SELECT tag_id FROM post_tags WHERE post_id = #{postId}")
    List<Long> findTagIdsByPostId(Long postId);
}
