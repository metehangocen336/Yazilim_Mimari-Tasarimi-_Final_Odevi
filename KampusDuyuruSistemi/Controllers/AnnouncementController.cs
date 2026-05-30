using KampusDuyuruSistemi.Application;
using KampusDuyuruSistemi.Domain;
using KampusDuyuruSistemi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KampusDuyuruSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnnouncementController : ControllerBase
    {
        private readonly AnnouncementService _announcementService;
        private readonly AppDbContext _context;

        public AnnouncementController(AnnouncementService announcementService, AppDbContext context)
        {
            _announcementService = announcementService;
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var announcements = _context.Announcements
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
            return Ok(announcements);
        }

        [HttpGet("my")]
        public IActionResult GetMy()
        {
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            var announcements = _context.Announcements
                .Where(a => a.TargetRole == role || a.TargetRole == "all")
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            return Ok(announcements);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public IActionResult Create([FromBody] CreateAnnouncementDto dto)
        {
            if (string.IsNullOrEmpty(dto.Title) || string.IsNullOrEmpty(dto.Type))
                return BadRequest("Başlık ve tür zorunludur.");

            var announcement = _announcementService.CreateAndPublish(
                dto.Type,
                dto.Title,
                dto.Content,
                dto.TargetRole,
                dto.NotificationChannel
            );

            _context.Announcements.Add(announcement);
            _context.SaveChanges();

            return Ok(announcement);
        }
    }

    public class CreateAnnouncementDto
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string TargetRole { get; set; } = "all";
        public string NotificationChannel { get; set; } = "email";
    }
}