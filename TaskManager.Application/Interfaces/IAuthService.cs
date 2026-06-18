using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.DTOs;

    namespace TaskManager.Application.Interfaces;

    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    }
