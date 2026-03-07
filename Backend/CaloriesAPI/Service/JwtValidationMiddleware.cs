using CaloriesAPI.Exceptions;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace CaloriesAPI.Service
{
    public class JwtValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public JwtValidationMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? string.Empty;

            if (IsPublicPath(path))
            {
                await _next(context);
                return;
            }

            var authHeader = context.Request.Headers.Authorization.ToString();

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
                throw new AppException("Token lipsa sau format invalid", 401);

            var token = authHeader["Bearer ".Length..].Trim();

            if (string.IsNullOrWhiteSpace(token))
                throw new AppException("Token lipsa sau format invalid", 401);

            var jwtSecret = _configuration["JWT_SECRET"];
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(jwtSecret);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                }, out _);

                context.User = principal;
            }
            catch (SecurityTokenExpiredException)
            {
                throw new AppException("Token expirat", 401);
            }
            catch (Exception)
            {
                throw new AppException("Token invalid", 401);
            }

            await _next(context);
        }

        private static bool IsPublicPath(string path)
        {
            return path.StartsWith("/auth/login")
                || path.StartsWith("/auth/register")
                || path.StartsWith("/openapi")
                || path.StartsWith("/swagger");
        }
    }
}

