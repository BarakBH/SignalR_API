using Microsoft.EntityFrameworkCore;
using SignalR_API.Models;

namespace SignalR_API.Data
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> options) : base(options) { }

        public DbSet<DemoRow> DemoRows => Set<DemoRow>();
    }
}
