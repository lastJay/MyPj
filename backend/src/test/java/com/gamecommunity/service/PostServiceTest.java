package com.gamecommunity.service;

import com.gamecommunity.model.dto.request.CreatePostRequest;
import com.gamecommunity.model.entity.*;
import com.gamecommunity.repository.*;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class PostServiceTest {

    @Mock
    private PostRepository postRepository;
    @Mock
    private PostTagRepository postTagRepository;
    @Mock
    private PostLikeRepository postLikeRepository;
    @Mock
    private UserRepository userRepository;
    @Mock
    private CategoryRepository categoryRepository;
    @Mock
    private TagRepository tagRepository;

    @InjectMocks
    private PostService postService;

    @Test
    void createPost_shouldIncrementViewCount() {
        Post post = new Post();
        post.setId(1L);
        post.setViewCount(5);
        when(postRepository.selectById(1L)).thenReturn(post);

        var resp = postService.getPostById(1L, null);
        assertEquals(6, resp.getViewCount());
        verify(postRepository).updateById(post);
    }

    @Test
    void createPost_shouldSucceed() {
        User user = new User();
        user.setId(1L);
        user.setUsername("testuser");
        when(userRepository.selectById(1L)).thenReturn(user);
        when(postRepository.insert(any())).thenAnswer(i -> {
            ((Post) i.getArgument(0)).setId(1L);
            return 1;
        });

        CreatePostRequest req = new CreatePostRequest();
        req.setTitle("Test Post");
        req.setContent("Test content");
        req.setCategoryId(1L);
        req.setTagIds(List.of(1L, 2L));

        var resp = postService.createPost(req, 1L);
        assertEquals("Test Post", resp.getTitle());
        verify(postTagRepository, times(2)).insert(any());
    }

    @Test
    void deletePost_shouldThrow_whenNotOwner() {
        Post post = new Post();
        post.setId(1L);
        post.setUserId(2L); // different user
        when(postRepository.selectById(1L)).thenReturn(post);

        assertThrows(IllegalArgumentException.class, () -> postService.deletePost(1L, 1L));
    }
}
