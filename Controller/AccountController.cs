using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RailWayManager.Dtos;
using RailWayManager.Interface;
using RailWayManager.Models;

namespace RailWayManager.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;

        public AccountController(UserManager<User> userManager, 
                                 RoleManager<IdentityRole> roleManager, 
                                 ITokenService tokenService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
        }
        
        // SignUp endpoint: registers user with the provided role (only "User" or "Admin")
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp([FromBody] SignUp signUpObj)
        {
            var existingUser = await _userManager.FindByEmailAsync(signUpObj.Email);
            if (existingUser != null)
                return BadRequest("Email already in use");
            
            // Determine role assignment:
            // Only allow Admin creation via this endpoint if absolutely needed
            // (Alternatively, you can block Admin creation from here).
            var roleInput = signUpObj.Role.Trim().ToLower();
            string roleToAssign = roleInput == "admin" ? "Admin" : "User";
            
            // Optionally: if you want to disallow non-authorized admin signup:
            // if (roleToAssign == "Admin")
            //      return BadRequest("Unauthorized to register as Admin");
            
            var user = new User
            {
                UserName = signUpObj.Name,
                Email = signUpObj.Email
            };

            var result = await _userManager.CreateAsync(user, signUpObj.Password);
            if (result.Succeeded)
            {
                // Ensure the role exists
                if (!await _roleManager.RoleExistsAsync(roleToAssign))
                    await _roleManager.CreateAsync(new IdentityRole(roleToAssign));
                
                await _userManager.AddToRoleAsync(user, roleToAssign);
                return Ok($"Account created as {roleToAssign.ToLower()}");
            }
            return BadRequest("Failed to create account");
        }
        
        // SignIn endpoint: returns a JWT token upon successful signin.
        [HttpPost("SignIn")]
        public async Task<IActionResult> SignIn([FromBody] SignIn signInObj)
        {
            var user = await _userManager.FindByEmailAsync(signInObj.Email);
            if (user != null && await _userManager.CheckPasswordAsync(user, signInObj.Password))
            {
                var token = await _tokenService.CreateTokenAsync(user);
                return Ok(new { Token = token });
            }
            return BadRequest("Incorrect Email/Password");
        }
        
        // CheckAdmin endpoint: returns appropriate message whether the caller is an admin.
        [HttpGet("CheckRole")]
        [Authorize] // Requires a valid JWT token
        public IActionResult CheckAdmin()
        {
            if (User.IsInRole("Admin"))
                return Ok("You are an admin");
            return Ok("You are an user");
        }
    }
}
