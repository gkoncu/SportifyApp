using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Sportify.Api.Security
{
    public interface IUserContext
    {
        string? GetUserId(ClaimsPrincipal user);
        Guid? GetUserIdAsGuid(ClaimsPrincipal user);

        bool IsAdmin(ClaimsPrincipal user);
        bool IsCoach(ClaimsPrincipal user);
        bool IsStudent(ClaimsPrincipal user);

        Task<int?> GetCurrentStudentIdAsync(ClaimsPrincipal user, CancellationToken ct = default);

        Task<bool> CanAccessStudentAsync(ClaimsPrincipal user, int studentId, CancellationToken ct = default);
        IQueryable<T> FilterByCoach<T>(IQueryable<T> source, Expression<Func<T, int>> studentIdSelector, Guid coachUserId);
        IQueryable<Student> FilterStudentsForCoach(IQueryable<Student> source, Guid coachUserId);
    }

    public sealed class UserContext : IUserContext
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;
        private const string CacheKey = "__current_student_id";

        public UserContext(AppDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        public string? GetUserId(ClaimsPrincipal user)
            => user.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? user.FindFirst("sub")?.Value;

        public Guid? GetUserIdAsGuid(ClaimsPrincipal user)
        {
            var raw = GetUserId(user);
            return Guid.TryParse(raw, out var gid) ? gid : (Guid?)null;
        }

        public bool IsAdmin(ClaimsPrincipal user) => user.IsInRole(RoleNames.Admin);
        public bool IsCoach(ClaimsPrincipal user) => user.IsInRole(RoleNames.Coach);
        public bool IsStudent(ClaimsPrincipal user) => user.IsInRole(RoleNames.Student);

        public async Task<int?> GetCurrentStudentIdAsync(ClaimsPrincipal user, CancellationToken ct = default)
        {
            var httpCtx = _http.HttpContext;
            if (httpCtx?.Items.TryGetValue(CacheKey, out var cached) == true)
                return cached as int?;

            var aspNetUserId = GetUserId(user);
            if (string.IsNullOrWhiteSpace(aspNetUserId))
                return null;

            var sid = await _db.Students.AsNoTracking()
                        .Where(s => s.AspNetUserId == aspNetUserId)
                        .Select(s => (int?)s.Id)
                        .FirstOrDefaultAsync(ct);

            if (httpCtx != null) httpCtx.Items[CacheKey] = sid;
            return sid;
        }

        public async Task<bool> CanAccessStudentAsync(ClaimsPrincipal user, int studentId, CancellationToken ct = default)
        {
            if (IsAdmin(user)) return true;

            if (IsStudent(user))
            {
                var me = await GetCurrentStudentIdAsync(user, ct);
                return me.HasValue && me.Value == studentId;
            }

            if (IsCoach(user))
            {
                var coachId = GetUserIdAsGuid(user);
                if (coachId is null) return false;

                return await _db.Students.AsNoTracking()
                    .Where(s => s.Id == studentId)
                    .Join(_db.Classes.AsNoTracking(), s => s.ClassId, c => c.Id, (s, c) => c.CoachId)
                    .AnyAsync(id => id == coachId.Value, ct);
            }

            return false;
        }

        public IQueryable<T> FilterByCoach<T>(IQueryable<T> source, Expression<Func<T, int>> studentIdSelector, Guid coachUserId)
        {
            var students = _db.Students.AsNoTracking();
            var classes = _db.Classes.AsNoTracking();

            var q = source
                .Join(students, studentIdSelector, s => s.Id, (e, s) => new { e, s })
                .Join(classes, es => es.s.ClassId, c => c.Id, (es, c) => new { es.e, c })
                .Where(x => x.c.CoachId == coachUserId)
                .Select(x => x.e);

            return q;
        }

        public IQueryable<Student> FilterStudentsForCoach(IQueryable<Student> source, Guid coachUserId)
        {
            return from s in source
                   join c in _db.Classes.AsNoTracking() on s.ClassId equals c.Id
                   where c.CoachId == coachUserId
                   select s;
        }
    }


}
