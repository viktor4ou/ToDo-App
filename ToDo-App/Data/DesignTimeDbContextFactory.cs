using Microsoft.EntityFrameworkCore.Design;

namespace ToDo_App.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TodoDbContext>
    {
        public TodoDbContext CreateDbContext(string[] args)
        {
            return new TodoDbContext(
                "Host=localhost;Port=5432;Database=TodoAppDb;Username=postgres;Password=780912");
        }
    }
}
