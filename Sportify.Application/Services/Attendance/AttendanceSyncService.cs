using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Application.Services.Attendance;

public interface IAttendanceSyncService
{
    Task EnsureMandatoryAttendanceAsync(int eventId, int classId, DateTime eventDateUtc, CancellationToken ct);

    Task EnsureStudentFutureAttendanceAsync(int studentId, int classId, CancellationToken ct);

    Task RemoveStudentFutureAttendanceAsync(int studentId, int classId, CancellationToken ct);
}

public sealed class AttendanceSyncService(AppDbContext db) : IAttendanceSyncService
{
    public async Task EnsureMandatoryAttendanceAsync(int eventId, int classId, DateTime eventDateUtc, CancellationToken ct)
    {
        var activeStudentIds = await db.Users
            .AsNoTracking()
            .Where(u => u.ClassId == classId && u.IsActive)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var activeStudentSet = activeStudentIds.ToHashSet();

        var attendanceRows = await db.Attendances
            .Where(a => a.EventId == eventId)
            .ToListAsync(ct);

        var existingSet = attendanceRows.Select(a => a.StudentId).ToHashSet();

        var missingStudentIds = activeStudentIds
            .Where(id => !existingSet.Contains(id))
            .ToList();

        if (missingStudentIds.Count > 0)
        {
            var newRows = missingStudentIds
                .Select(studentId => new Attendance
                {
                    EventId = eventId,
                    StudentId = studentId,
                    Status = AttendanceStatus.Unknown,
                    RecordedBy = null,
                    RecordedAt = null,
                    EventDateUtcSnapshot = eventDateUtc,
                    ClassIdSnapshot = classId
                })
                .ToList();

            await db.Attendances.AddRangeAsync(newRows, ct);
        }

        var now = DateTime.UtcNow;
        List<Attendance>? toRemove = null;

        if (eventDateUtc >= now)
        {
            toRemove = attendanceRows
                .Where(a => !activeStudentSet.Contains(a.StudentId))
                .ToList();

            if (toRemove.Count > 0)
            {
                db.Attendances.RemoveRange(toRemove);
            }
        }

        var requiresUpdate = false;

        foreach (var row in attendanceRows)
        {
            if (row.ClassIdSnapshot != classId)
            {
                row.ClassIdSnapshot = classId;
                requiresUpdate = true;
            }

            if (row.EventDateUtcSnapshot != eventDateUtc)
            {
                row.EventDateUtcSnapshot = eventDateUtc;
                requiresUpdate = true;
            }
        }

        if (missingStudentIds.Count > 0 || (toRemove != null && toRemove.Count > 0) || requiresUpdate)
        {
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task EnsureStudentFutureAttendanceAsync(int studentId, int classId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var futureMandatoryEvents = await db.Events
            .AsNoTracking()
            .Where(e => e.ClassId == classId && e.IsActive && e.IsMandatory && e.StartAt >= now)
            .Select(e => new { e.Id, e.StartAt })
            .ToListAsync(ct);

        if (futureMandatoryEvents.Count == 0)
            return;

        var eventIds = futureMandatoryEvents.Select(e => e.Id).ToList();

        var existing = await db.Attendances
            .Where(a => a.StudentId == studentId && a.EventId.HasValue && eventIds.Contains(a.EventId.Value))
            .Select(a => a.EventId!.Value)
            .ToListAsync(ct);

        var existingSet = existing.ToHashSet();

        var newRows = futureMandatoryEvents
            .Where(e => !existingSet.Contains(e.Id))
            .Select(e => new Attendance
            {
                EventId = e.Id,
                StudentId = studentId,
                Status = AttendanceStatus.Unknown,
                RecordedBy = null,
                RecordedAt = null,
                EventDateUtcSnapshot = e.StartAt,
                ClassIdSnapshot = classId
            })
            .ToList();

        if (newRows.Count == 0)
            return;

        await db.Attendances.AddRangeAsync(newRows, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveStudentFutureAttendanceAsync(int studentId, int classId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var rows = await db.Attendances
            .Where(a => a.StudentId == studentId && a.EventId.HasValue)
            .Where(a => a.Event != null && a.Event.IsMandatory && a.Event.ClassId == classId && a.Event.StartAt >= now)
            .ToListAsync(ct);

        if (rows.Count == 0)
            return;

        db.Attendances.RemoveRange(rows);
        await db.SaveChangesAsync(ct);
    }
}
