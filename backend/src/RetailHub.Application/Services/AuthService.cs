using Microsoft.EntityFrameworkCore;
using RetailHub.Application.DTOs.Auth;
using RetailHub.Application.Interfaces.Repositories;
using RetailHub.Application.Interfaces.Services;
using RetailHub.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace RetailHub.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly IRoleRepository _roleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        Microsoft.Extensions.Options.IOptions<JwtSettings> jwtOptions,
        IRoleRepository roleRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtOptions.Value;
        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        var username = email.Split('@')[0];

        if (await _userRepository.UsernameExistsAsync(username))
        {
            throw new InvalidOperationException("Username already exists.");
        }

        var staffRole = await _roleRepository.GetByNameAsync("STAFF");

        if (staffRole == null)
        {
            throw new InvalidOperationException("STAFF role not found.");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            FullName = request.FullName.Trim(),
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.UserRoles.Add(new UserRole
        {
            User = user,
            Role = staffRole,
            RoleId = staffRole.Id
        });

        await _userRepository.AddAsync(user);

        await _userRepository.SaveChangesAsync();

        return await CreateAuthResponseAsync(user, ["STAFF"]);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(email);

        if (user == null ||
            !_passwordHasher.VerifyPassword(
                request.Password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            throw new InvalidOperationException("Account is inactive.");
        }

        var roles = user.UserRoles
            .Select(x => x.Role.Name)
            .ToList();

        return await CreateAuthResponseAsync(user, roles);
    }

    public async Task<AuthResponse> RefreshTokenAsync(
        RefreshTokenRequest request)
    {
        var tokenHash = Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(request.RefreshToken)));

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var storedToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash);

            if (storedToken == null)
                throw new InvalidOperationException("Invalid refresh token.");

            if (storedToken.RevokedAt != null)
            {
                var familyTokens =
                    await _refreshTokenRepository.GetByTokenFamilyIdAsync(
                        storedToken.TokenFamilyId);

                foreach (var token in familyTokens)
                {
                    if (token.RevokedAt == null)
                    {
                        token.RevokedAt = DateTime.UtcNow;
                        _refreshTokenRepository.Update(token);
                    }
                }

                await _refreshTokenRepository.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                throw new InvalidOperationException(
                    "Refresh token reuse detected. Token family has been revoked.");
            }

            if (storedToken.ExpiresAt <= DateTime.UtcNow)
                throw new InvalidOperationException("Refresh token has expired.");

            var user = await _userRepository.GetByIdAsync(storedToken.UserId);

            if (user == null || !user.IsActive)
                throw new InvalidOperationException("User is invalid or inactive.");

            storedToken.RevokedAt = DateTime.UtcNow;

            var roles = user.UserRoles
                .Select(x => x.Role.Name)
                .ToArray();

            var newResponse = await CreateAuthResponseAsync(
                user,
                roles,
                storedToken.TokenFamilyId);

            storedToken.ReplacedByTokenHash = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(newResponse.RefreshToken)));

            _refreshTokenRepository.Update(storedToken);

            await _refreshTokenRepository.SaveChangesAsync();

            await _unitOfWork.CommitTransactionAsync();

            return newResponse;
        }
        catch (DbUpdateConcurrencyException)
        {
            await _unitOfWork.RollbackTransactionAsync();

            throw new InvalidOperationException(
                "Refresh token has already been used by another request.");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        User user,
        IEnumerable<string> roles,
        Guid? tokenFamilyId = null)
    {
        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email,
            roles);

        var refreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var refreshTokenHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(
            _jwtSettings.RefreshTokenExpirationDays);

        var tokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            TokenFamilyId = tokenFamilyId ?? Guid.NewGuid(),
            ExpiresAt = refreshTokenExpiresAt,
            CreatedAt = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(tokenEntity);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.AccessTokenExpirationMinutes),
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };
    }
}