package com.gamecommunity.service;

import com.gamecommunity.model.dto.request.LoginRequest;
import com.gamecommunity.model.dto.request.RegisterRequest;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.UserRepository;
import com.gamecommunity.security.JwtProvider;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class AuthServiceTest {

    @Mock
    private UserRepository userRepository;

    private PasswordEncoder passwordEncoder;
    private JwtProvider jwtProvider;
    private AuthService authService;

    @BeforeEach
    void setUp() {
        passwordEncoder = new BCryptPasswordEncoder();
        jwtProvider = new JwtProvider("test-secret-key-game-community-2026-at-least-256-bits-long", 3600000, 604800000);
        authService = new AuthService(userRepository, passwordEncoder, jwtProvider);
    }

    @Test
    void register_shouldSucceed_whenUsernameNotExists() {
        when(userRepository.findByUsername("testuser")).thenReturn(null);
        when(userRepository.findByEmail("test@test.com")).thenReturn(null);
        when(userRepository.insert(any())).thenAnswer(i -> {
            User u = i.getArgument(0);
            u.setId(1L);
            return 1;
        });

        RegisterRequest req = new RegisterRequest();
        req.setUsername("testuser");
        req.setEmail("test@test.com");
        req.setPassword("password123");

        var resp = authService.register(req);
        assertEquals("testuser", resp.getUsername());
        assertNotNull(resp.getAccessToken());
        assertNotNull(resp.getRefreshToken());
    }

    @Test
    void register_shouldThrow_whenUsernameExists() {
        when(userRepository.findByUsername("existing")).thenReturn(new User());

        RegisterRequest req = new RegisterRequest();
        req.setUsername("existing");
        req.setEmail("e@t.com");
        req.setPassword("password123");

        assertThrows(IllegalArgumentException.class, () -> authService.register(req));
    }

    @Test
    void login_shouldSucceed_withValidCredentials() {
        User user = new User();
        user.setId(1L);
        user.setUsername("testuser");
        user.setPasswordHash(passwordEncoder.encode("password123"));

        when(userRepository.findByUsername("testuser")).thenReturn(user);

        LoginRequest req = new LoginRequest();
        req.setUsername("testuser");
        req.setPassword("password123");

        var resp = authService.login(req);
        assertEquals("testuser", resp.getUsername());
    }

    @Test
    void login_shouldThrow_withInvalidPassword() {
        User user = new User();
        user.setPasswordHash(passwordEncoder.encode("correctpassword"));
        when(userRepository.findByUsername("testuser")).thenReturn(user);

        LoginRequest req = new LoginRequest();
        req.setUsername("testuser");
        req.setPassword("wrongpassword");

        assertThrows(IllegalArgumentException.class, () -> authService.login(req));
    }
}
