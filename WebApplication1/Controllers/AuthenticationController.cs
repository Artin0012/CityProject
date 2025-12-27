using Azure.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebApplication1.Identity;
using WebApplication1.Models.Authentication;
using WebApplication1.Models.Role;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        IConfiguration _Configuration;
        private readonly UserManager<UserIdentity> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthenticationController(IConfiguration configuration, UserManager<UserIdentity> userManager, RoleManager<IdentityRole> roleManager)
        {
            _Configuration = configuration;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        #region PostRegister-Login

        [HttpPost("register")]
        public async Task<ActionResult<string>> Register(RegisterRequestModel model)
        {
            var exists = await _userManager.FindByNameAsync(model.UserName);
            if (exists != null)
            {
                return BadRequest();
            }

            var User = new UserIdentity
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
            };


            var result = await _userManager.CreateAsync(User, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
            //var Result = await _cityInfoRepository.AddAutenticationAsync(User);
            //var user = ValidateUserCerdentials(request.UserName,
            //    request.Password);

            //if (user == null)
            //{
            //    return Unauthorized();
            //}

            //token
        }
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] LoginRequestModel request)
        {
            var user = await _userManager.FindByNameAsync(request.UserName);
            if (user == null)
            {
                return Unauthorized();
            }

            var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);

            if (!validPassword)
            {
                return Unauthorized();
            }

            // role Assignment
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("User"))
            {
                await _userManager.AddToRoleAsync(user, "User");
            }

            //Claim
            var ClaimsForToken = new List<Claim>
            {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            };

            foreach (var role in await _userManager.GetRolesAsync(user))
            {
                ClaimsForToken.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(
                    _Configuration["Authentication:SecretForKey"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var JwtSecurityToken = new JwtSecurityToken(
                _Configuration["Authentication:Issuer"],
                _Configuration["Authentication:Audience"],
                ClaimsForToken,
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                creds
                );

            var tokenToReturn = new JwtSecurityTokenHandler().WriteToken(JwtSecurityToken);
            return Ok(tokenToReturn);
        }
        #endregion

        #region AddRole

        [HttpPost("assign-role-by-username")]
        public async Task<IActionResult> AssignRoleByUsername([FromBody] AssignRoleRequest model)
        {
            // پیدا کردن User با UserName
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
                return NotFound("User not found");

            // ساخت Role اگر وجود نداشت
            if (!await _roleManager.RoleExistsAsync(model.RoleName))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(model.RoleName));
                if (!roleResult.Succeeded)
                    return BadRequest(roleResult.Errors);
            }

            // چک اگر User قبلاً Role داشت
            if (await _userManager.IsInRoleAsync(user, model.RoleName))
                return BadRequest("User already has this role");

            // Assign Role
            var result = await _userManager.AddToRoleAsync(user, model.RoleName);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok($"Role '{model.RoleName}' assigned to user '{model.UserName}'");
        }
        #endregion

        #region GetRole

        // GET ROLES OF CURRENT USER
        [HttpGet]
        public IActionResult GetRoles()
        {
            var roles = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();
            return Ok(roles);
        }
        #endregion

        #region DeleteRole

        // DELETE ROLE
        [HttpDelete("{roleName}")]
        public async Task<IActionResult> DeleteRole(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null)
                return NotFound("Role not found");

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }
        #endregion 

        private CityInfoUser ValidateUserCerdentials(string? userName, string? password)
        {

            return new CityInfoUser(
               userName ?? "",
               "artin",
               "092648296",
               "artksjgxn@gmail.com");
        }
    }
}
