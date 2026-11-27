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
    public class BookService
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;

        public BookService(DbContextOptions<AppDbContext> options)
        {
            _dbOptions = options;
        }

        public async Task<List<Books>> GetBooks()
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                return await context.Books.ToListAsync();
            }
        }

        public async Task AddBook(Books book) {
            using (var context = new AppDbContext(_dbOptions))
            {
                context.Books.Add(book);
                await context.SaveChangesAsync();
            }
        }

        public async Task RemoveBook(int id)
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                var blog = await context.Books.SingleOrDefaultAsync(b => b.Id == id);
                context.Books.Remove(blog);
                if (blog == null) return;
                await context.SaveChangesAsync();
            }
        }

        public async Task<Result> UpdateBook(int id, string name, double price, int total)
        {
            try
            {
                using (var context = new AppDbContext(_dbOptions))
                {
                    var blog = await context.Books.SingleOrDefaultAsync(b => b.Id == id);
                    if (blog == null) return Result.Rejected;
                    var bookTotal = blog.TotalStock;
                    var bookAvail = blog.AvailableStock;
                    //获得借出数量
                    var bookBorrow = bookTotal - bookAvail;
                    if (total < bookBorrow)
                    {
                        return Result.Rejected;
                    }
                    bookTotal = total - bookTotal;
                    blog.Title = name;
                    blog.Price = price;
                    blog.TotalStock = total;
                    blog.AvailableStock = bookAvail + bookTotal;
                    await context.SaveChangesAsync();
                    return Result.Success;
                }
            }
            catch (Exception ex) { 
            return Result.Failed;
            }
        }

        public async Task<Books> SearcheBook(int id)
        {
            using (var context = new AppDbContext(_dbOptions))
            {
                var blog = await context.Books.SingleOrDefaultAsync(b => b.Id == id);
                if (blog == null) return null;
                return blog;
            }
            
        }
    }
}
