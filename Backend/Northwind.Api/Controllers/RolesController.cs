using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Northwind.Core.Entities;
using System;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly POSContext _context;
        public RolesController(POSContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetRoles() => Ok(await _context.Roles.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> CreateRole(Role role)
        {
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return Ok(role);
        }

        [HttpGet("permissions")]
        public async Task<IActionResult> GetRolePermissions()
        {
            var permissions = await _context.Permissions
                .ToListAsync();
            return Ok(permissions);
        }

        [HttpGet("{id}/permissions")]
        public async Task<IActionResult> GetRolePermissions(int id)
        {
            var permissions = await _context.RolePermissions
                .Where(rp => rp.RoleId == id)
                .Select(rp => rp.PermissionId)
                .ToListAsync();
            return Ok(permissions);
        }

        [HttpPost("{id}/permissions")]
        public async Task<IActionResult> AssignPermissions(int id, [FromBody] List<int> permissionIds)
        {
            var existing = _context.RolePermissions.Where(rp => rp.RoleId == id);
            _context.RolePermissions.RemoveRange(existing);

            foreach (var pid in permissionIds)
            {
                _context.RolePermissions.Add(new RolePermission { RoleId = id, PermissionId = pid });
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{userId}/roles")]
        public async Task<IActionResult> GetUserRoles(int userId)
        {
            var roles = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .ToListAsync();
            return Ok(roles);
        }

        [HttpPost("{userId}/roles")]
        public async Task<IActionResult> AssignRoles(int userId, [FromBody] List<int> roleIds)
        {
            var existing = _context.UserRoles.Where(ur => ur.UserId == userId);
            _context.UserRoles.RemoveRange(existing);

            foreach (var rid in roleIds)
            {
                _context.UserRoles.Add(new UserRole { UserId = userId, RoleId = rid });
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("GetUserAuthInfo")]
        public async Task<IActionResult> GetUserAuthInfo(int userId)
        {
            // Get user
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            // Get roles
            var roles = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.RoleName)
                .ToListAsync();

            // Get permissions from roles
            var permissions = await _context.RolePermissions
                .Where(rp => rp.Role.UserRoles.Any(ur => ur.UserId == userId))
                .Select(rp => rp.Permission.PermissionName)
                .Distinct()
                .ToListAsync();

            return Ok(new
            {
                userId = user.Id,
                username = user.Username,
                roles,
                permissions
            });
        }

    }
}
