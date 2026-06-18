package com.gamecommunity.service;

import com.gamecommunity.model.entity.Tag;
import com.gamecommunity.repository.TagRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
@RequiredArgsConstructor
public class TagService {

    private final TagRepository tagRepository;

    public List<Tag> getAll() {
        return tagRepository.selectList(null);
    }
}
