package com.gamecommunity.service;

import com.gamecommunity.common.ErrorCode;
import com.gamecommunity.model.dto.request.LoginRequest;
import com.gamecommunity.model.dto.request.RegisterRequest;
import com.gamecommunity.model.dto.response.AuthResponse;
import com.gamecommunity.model.entity.User;
import com.gamecommunity.repository.UserRepository;
import com.gamecommunity.security.JwtProvider;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

@Slf4j
@Service
@RequiredArgsConstructor
public class AuthService {

    private final UserRepository userRepository;
    private final PasswordEncoder passwordEncoder;
    private final JwtProvider jwtProvider;

    public AuthResponse register(RegisterRequest req) {
        if (userRepository.findByUsername(req.getUsername()) != null) {
            throw new IllegalArgumentException(ErrorCode.USERNAME_EXISTS.getMessage());
        }
        if (userRepository.findByEmail(req.getEmail()) != null) {
            throw new IllegalArgumentException(ErrorCode.EMAIL_EXISTS.getMessage());
        }

        User user = new User();
        user.setUsername(req.getUsername());
        user.setEmail(req.getEmail());
        user.setPasswordHash(passwordEncoder.encode(req.getPassword()));
        userRepository.insert(user);

        String accessToken = jwtProvider.generateAccessToken(user.getId());
        String refreshToken = jwtProvider.generateRefreshToken(user.getId());

        log.info("[AUTH] user register: userId={}, username={}", user.getId(), user.getUsername());
        return new AuthResponse(user.getId(), user.getUsername(), user.getAvatarUrl(), accessToken, refreshToken);
    }

    public AuthResponse login(LoginRequest req) {
        User user = userRepository.findByUsername(req.getUsername());
        if (user == null || !passwordEncoder.matches(req.getPassword(), user.getPasswordHash())) {
            throw new IllegalArgumentException(ErrorCode.INVALID_CREDENTIALS.getMessage());
        }

        String accessToken = jwtProvider.generateAccessToken(user.getId());
        String refreshToken = jwtProvider.generateRefreshToken(user.getId());

        log.info("[AUTH] user login: userId={}, username={}", user.getId(), user.getUsername());
        return new AuthResponse(user.getId(), user.getUsername(), user.getAvatarUrl(), accessToken, refreshToken);
    }

    public AuthResponse refresh(Long userId) {
        User user = userRepository.selectById(userId);
        if (user == null) {
            throw new IllegalArgumentException(ErrorCode.UNAUTHORIZED.getMessage());
        }
        String accessToken = jwtProvider.generateAccessToken(user.getId());
        String refreshToken = jwtProvider.generateRefreshToken(user.getId());
        return new AuthResponse(user.getId(), user.getUsername(), user.getAvatarUrl(), accessToken, refreshToken);
    }
}
