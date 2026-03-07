using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CaloriesAPI.DAO;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Model.DTO.Response;
using CaloriesAPI.Model.Entity;
using Microsoft.IdentityModel.Tokens;

namespace CaloriesAPI.Service
{
    public class AuthService
    {
        private readonly UserDAO _userDAO;
        private readonly IConfiguration _configuration;

        public AuthService(UserDAO userDAO, IConfiguration configuration)
        {
            _userDAO = userDAO;
            _configuration = configuration;
        }

        public async Task<AuthResp> Register(RegisterReq request)
        {
            var username = request.Username.Trim();

            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("Username is required", 400);

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new AppException("Password is required", 400);

            var existingUser = await _userDAO.GetByUsername(username);

            if (existingUser != null)
                throw new AppException("Username already exists", 400);

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            await _userDAO.Add(user);

            return GenerateJwt(user);
        }

        public async Task<AuthResp> Login(LoginReq request)
        {
            var username = request.Username.Trim();

            if (string.IsNullOrWhiteSpace(username))
                throw new AppException("Username is required", 400);

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new AppException("Password is required", 400);

            var user = await _userDAO.GetByUsername(username);

            if (user == null)
                throw new AppException("Invalid username or password", 401);

            var validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!validPassword)
                throw new AppException("Invalid username or password", 401);

            return GenerateJwt(user);
        }

        private AuthResp GenerateJwt(User user)
        {
            var jwtSecret = _configuration["JWT_SECRET"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiresAt = DateTime.UtcNow.AddHours(24);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("username", user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new AuthResp
            {
                Token = tokenString,
                Username = user.Username,
                ExpiresAt = expiresAt
            };
        }
    }
}