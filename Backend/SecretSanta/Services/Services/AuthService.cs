using Database.Context;
using Database.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Model.Dtos.Requests.User;
using Model.Dtos.Responses.User;
using Model.Utilities;
using Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly SSContext _context;
        private readonly UserManager<User> _userManager;
        private readonly JwtConfig _jwtConfig;
        public AuthService(UserManager<User> userManager,
            IOptionsMonitor<JwtConfig> optionsMonitor, SSContext context)
        {
            _userManager = userManager;
            _jwtConfig = optionsMonitor.CurrentValue;
            _context = context;
        }
        public async Task<LoginResponse> Login(LoginRequest request)
        {
            var existingUser = await _userManager.FindByNameAsync(request.UserName);

            if (existingUser == null)
                throw new UserException("Incorrect fullname or password");

            int employeeId;

            try
            {
                employeeId = await _context.Employees
                    .Where(x => x.UserId == existingUser.Id)
                    .Select(x => x.Id)
                    .SingleAsync();
            }
            catch (Exception ex)
            {
                throw new UserException("Incorrect fullname or password");
            }

            var isCorrect = await _userManager.CheckPasswordAsync(existingUser, request.Password);

            if (!isCorrect)
                throw new UserException("Incorrect fullname or password");

            IList<string> roles = await _userManager.GetRolesAsync(existingUser);

            var jwtToken = GenerateJwtToken(existingUser, roles, employeeId);

            return new LoginResponse
            {
                IsSuccess = true,
                Token = jwtToken,
                UserId = existingUser.Id,
                EmployeeId = employeeId,
                UserName = existingUser.UserName,
                Roles = roles
            };
        }
        private string GenerateJwtToken(User user, IList<string> roles, int employeeId)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();

            jwtTokenHandler.SetDefaultTimesOnTokenCreation = false;

            var key = Encoding.ASCII.GetBytes(_jwtConfig.SecretKey);

            List<Claim> claims = new List<Claim>
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim("UserName", user.UserName),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName),
                new Claim("EmployeeId", employeeId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = jwtTokenHandler.WriteToken(token);

            return jwtToken;
        }
    }
}
