using BE.Data;
using BE.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE.Controllers;

[Authorize]
[Route("api/v1/notifications")]
public class NotificationsController(AppDbContext db) : ApiControllerBase
{
    [HttpGet]
    public async Task<List<NotificationDto>> Get()
    {
        var me = CurrentUserId;
        return await db.Notifications
            .Where(n => n.RecipientId == me)
            .OrderByDescending(n => n.CreatedAt)
            .Take(20)
            .Select(n => new NotificationDto(n.Id, n.ProductId, n.Sender.FirstName + " " + n.Sender.LastName, n.Message, n.CreatedAt))
            .ToListAsync();
    }
}
