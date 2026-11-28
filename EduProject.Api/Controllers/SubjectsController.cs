using EduProject.Api.Data; using EduProject.Api.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace EduProject.Api.Controllers;
[ApiController][Route("api/subjects")]
public class SubjectsController(AppDbContext db):ControllerBase{
 [HttpGet] public async Task<IActionResult> List([FromQuery]string? search)=>Ok(await db.Subjects.Where(x=>x.Status==SubjectStatus.Valide&&(search==null||x.Titre.ToLower().Contains(search.ToLower())||x.Specialite.ToLower().Contains(search.ToLower()))).ToListAsync());
 [Authorize(Roles="Encadrant")][HttpPost] public async Task<IActionResult> Create(Subject s){s.Id=0;s.Status=SubjectStatus.Propose;s.EncadrantId=int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);db.Subjects.Add(s);await db.SaveChangesAsync();return Ok(s);}
 [Authorize(Roles="Admin")][HttpPatch("{id}/decision")] public async Task<IActionResult> Decision(int id,DecisionDto d){var s=await db.Subjects.FindAsync(id);if(s==null)return NotFound();s.Status=d.Accept?SubjectStatus.Valide:SubjectStatus.Rejete;s.MotifRejet=d.Reason;await db.SaveChangesAsync();db.Notifications.Add(new Notification{UserId=s.EncadrantId,Message=d.Accept?"Votre sujet a été validé":"Votre sujet a été rejeté : "+d.Reason});await db.SaveChangesAsync();return Ok(s);}
}
public record DecisionDto(bool Accept,string? Reason);
