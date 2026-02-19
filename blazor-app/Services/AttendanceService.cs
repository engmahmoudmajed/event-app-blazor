// Services/AttendanceService.cs - Service for attendance tracking
using blazor_app.Models;

namespace blazor_app.Services;

public class AttendanceService
{
    private readonly EventService _eventService;

    public AttendanceService(EventService eventService)
    {
        _eventService = eventService;
    }

    public async Task<AttendanceReport> GetAttendanceReportAsync(int eventId)
    {
        var registrations = await _eventService.GetAttendanceForEventAsync(eventId);
        var evt = await _eventService.GetEventByIdAsync(eventId);

        if (evt == null) return new AttendanceReport();

        return new AttendanceReport
        {
            EventName = evt.Name,
            TotalCapacity = evt.Capacity,
            RegisteredCount = registrations.Count,
            AttendedCount = registrations.Count(r => r.IsAttended),
            AttendanceRate = registrations.Any()
                ? (double)registrations.Count(r => r.IsAttended) / registrations.Count * 100
                : 0,
            Registrations = registrations
        };
    }
}

public class AttendanceReport
{
    public string EventName { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public int RegisteredCount { get; set; }
    public int AttendedCount { get; set; }
    public double AttendanceRate { get; set; }
    public List<Registration> Registrations { get; set; } = new();
}
