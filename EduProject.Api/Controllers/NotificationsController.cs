using EduProject.Api.Data; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using System.Security.Claims;
namespace EduProject.Api.Controllers;
[ApiController][Route("api/notifications")][Authorize]
public class NotificationsController(AppDbContext db):ControllerBase{[HttpGet] public async Task<IActionResult> Get()=>Ok(await db.Notifications.Where(x=>x.UserId==int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)).OrderByDescending(x=>x.CreatedAt).ToListAsync());}
