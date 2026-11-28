using EduProject.Api.Data; using EduProject.Api.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace EduProject.Api.Controllers;
[ApiController][Route("api/deliverables")][Authorize]
public class DeliverablesController(AppDbContext db):ControllerBase{
 [HttpGet("project/{projectId}")] public async Task<IActionResult> List(int projectId)=>Ok(await db.Deliverables.Where(x=>x.ProjectId==projectId).ToListAsync());
 [Authorize(Roles="Etudiant")][HttpPost] public async Task<IActionResult> Deposit(Deliverable d){var p=await db.Projects.FindAsync(d.ProjectId);if(p==null||p.Status!=ProjectStatus.EnCours)return BadRequest("Le projet doit être en cours");if(string.IsNullOrWhiteSpace(d.FileUrl))return BadRequest("Fichier obligatoire");d.Id=0;d.StudentId=int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);d.Status=DeliverableStatus.Depose;db.Deliverables.Add(d);db.Notifications.Add(new Notification{UserId=p.EncadrantId,Message="Un nouveau livrable a été déposé"});await db.SaveChangesAsync();return Ok(d);}
 [Authorize(Roles="Encadrant")][HttpPatch("{id}/decision")] public async Task<IActionResult> Decision(int id,DeliverableDecision d){var l=await db.Deliverables.FindAsync(id);if(l==null)return NotFound();l.Status=d.Status;l.Remarque=d.Remarque;db.Notifications.Add(new Notification{UserId=l.StudentId,Message="Votre livrable est maintenant : "+d.Status});await db.SaveChangesAsync();return Ok(l);}
}
public record DeliverableDecision(DeliverableStatus Status,string? Remarque);
