package com.gamecommunity.service;

import com.gamecommunity.model.dto.request.UpdateProfileRequest;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.PostRepository;
import com.gamecommunity.repository.UserRepository;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class UserServiceTest {

    @Mock
    private UserRepository userRepository;

    @Mock
    private PostRepository postRepository;

    @InjectMocks
    private UserService userService;

    @Test
    void getUserById_shouldReturnUser_whenExists() {
        User user = new User();
        user.setId(1L);
        user.setUsername("testuser");
        when(userRepository.selectById(1L)).thenReturn(user);
        when(postRepository.selectCount(any())).thenReturn(5);

        var resp = userService.getUserById(1L);
        assertEquals("testuser", resp.getUsername());
        assertEquals(5, resp.getPostCount());
    }

    @Test
    void getUserById_shouldThrow_whenNotExists() {
        when(userRepository.selectById(99L)).thenReturn(null);
        assertThrows(IllegalArgumentException.class, () -> userService.getUserById(99L));
    }

    @Test
    void updateProfile_shouldUpdateFields() {
        User user = new User();
        user.setId(1L);
        when(userRepository.selectById(1L)).thenReturn(user);

        UpdateProfileRequest req = new UpdateProfileRequest();
        req.setBio("new bio");
        req.setWebsite("https://example.com");
        req.setAvatarUrl("https://example.com/avatar.png");

        userService.updateProfile(1L, req);
        assertEquals("new bio", user.getBio());
        verify(userRepository).updateById(user);
    }

    @Test
    void updateProfile_shouldNotOverwriteNullFields() {
        User user = new User();
        user.setId(1L);
        user.setBio("original bio");
        user.setWebsite("https://original.com");
        when(userRepository.selectById(1L)).thenReturn(user);

        UpdateProfileRequest req = new UpdateProfileRequest();
        req.setBio("new bio");  // only set bio, website stays null in DTO

        userService.updateProfile(1L, req);
        assertEquals("new bio", user.getBio());
        assertEquals("https://original.com", user.getWebsite()); // should NOT be overwritten
        verify(userRepository).updateById(user);
    }
}
