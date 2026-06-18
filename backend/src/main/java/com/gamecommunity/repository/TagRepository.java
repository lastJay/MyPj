package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Tag;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface TagRepository extends BaseMapper<Tag> {}
