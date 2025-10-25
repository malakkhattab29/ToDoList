using Microsoft.EntityFrameworkCore;
using ToDoList.Models;
namespace ToDoList.DataAccess
{
    public class ApplicationDBContext : DbContext
    {
        public DbSet<Lists> Lists { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-B2ATK14;initial catalog=ToDoList;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        
    }
}  
