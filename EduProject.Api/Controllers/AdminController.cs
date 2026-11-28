using EduProject.Api.Data; using EduProject.Api.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace EduProject.Api.Controllers;
[ApiController][Route("api/admin")][Authorize(Roles="Admin")]
public class AdminController(AppDbContext db):ControllerBase{
 [HttpGet("pending-users")] public async Task<IActionResult> PendingUsers()=>Ok(await db.Users.Where(x=>!x.IsApproved).Select(x=>new { x.Id, x.Nom, x.Prenom, x.Email, x.Telephone, x.Role, x.IsApproved, x.CreatedAt }).ToListAsync());
 [HttpPatch("users/{id}/approve")] public async Task<IActionResult> Approve(int id){var u=await db.Users.FindAsync(id);if(u==null)return NotFound();u.IsApproved=true;await db.SaveChangesAsync();return Ok(u);}
 [HttpPost("assignments")] public async Task<IActionResult> Assign(AssignmentDto d){var s=await db.Subjects.FindAsync(d.SubjectId);if(s==null||s.Status!=SubjectStatus.Valide)return BadRequest("Sujet indisponible");if(await db.AssignmentRequests.AnyAsync(x=>x.SubjectId==d.SubjectId&&x.StudentId==d.StudentId&&x.Status=="EnAttente"))return Conflict("Demande déjà envoyée");db.AssignmentRequests.Add(new AssignmentRequest{SubjectId=d.SubjectId,StudentId=d.StudentId});db.Notifications.Add(new Notification{UserId=s.EncadrantId,Message="Un étudiant a demandé votre sujet"});await db.SaveChangesAsync();return Ok();}
}
public record AssignmentDto(int SubjectId,int StudentId);
