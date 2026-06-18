using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.DTOs;

public record RegisterDto(
    string Username,
    string Email,
    string Password
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResponseDto(
    string Token,
    string Username,
    string Email
);
