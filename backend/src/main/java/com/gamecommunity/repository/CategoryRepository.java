package com.gamecommunity.repository;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.gamecommunity.model.entity.Category;
import org.apache.ibatis.annotations.Mapper;

@Mapper
public interface CategoryRepository extends BaseMapper<Category> {}
