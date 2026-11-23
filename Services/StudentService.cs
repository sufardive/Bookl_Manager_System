using Bookl_Manager_System.Data;
using Bookl_Manager_System.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookl_Manager_System.Services
{
    public class StudentService
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;
        public StudentService(DbContextOptions<AppDbContext> options)
        {
            _dbOptions = options;
        }

        public async Task<List<Students>> GetStudents()
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                return await context.Students.ToListAsync();
            }
        }

        public async Task AddBook(Students student)
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                context.Students.Add(student);
                await context.SaveChangesAsync();
            }
        }

        public async Task RemoveBook(int id)
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                var student = await context.Students.SingleOrDefaultAsync(b => b.Id == id);
                context.Students.Remove(student);
                if (student == null) return;
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateBook(int id, string name)
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                var blog = await context.Students.SingleOrDefaultAsync(b => b.Id == id);
                if (blog == null) return;
                blog.Name = name;
                await context.SaveChangesAsync();
            }
        }

        public async Task<Students> SearcheBook(int id)
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                var blog = await context.Students.SingleOrDefaultAsync(b => b.Id == id);
                if (blog == null) return null;
                return blog;
            }

        }
    }
}
