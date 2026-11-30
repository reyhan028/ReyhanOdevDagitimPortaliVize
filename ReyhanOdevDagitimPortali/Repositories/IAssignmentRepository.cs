using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Repositories
{
    public interface IAssignmentRepository : IRepository<Assignment>
    {
        Task<IEnumerable<Assignment>> GetAssignmentsWithDetailsAsync();
        Task<Assignment?> GetAssignmentWithDetailsAsync(int id);
        Task<IEnumerable<Assignment>> GetAssignmentsByTeacherAsync(int teacherId);
        Task<IEnumerable<Assignment>> GetAssignmentsByCourseAsync(int courseId);
    }

    public class AssignmentRepository : GenericRepository<Assignment>, IAssignmentRepository
    {
        public AssignmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsWithDetailsAsync()
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<Assignment?> GetAssignmentWithDetailsAsync(int id)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                    .ThenInclude(s => s.Student)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsByTeacherAsync(int teacherId)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Submissions)
                .Where(a => a.TeacherId == teacherId)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsByCourseAsync(int courseId)
        {
            return await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                .Where(a => a.CourseId == courseId)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }
    }
}
