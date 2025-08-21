using Microsoft.EntityFrameworkCore;
using Librarys.Tables;

namespace SmartSearchAPI.Domains
{
    public class SmartSearchDbcontext : DbContext
    {
        public SmartSearchDbcontext(DbContextOptions<SmartSearchDbcontext> options) : base(options) { }

        public DbSet<Roles> roles { get; set; }
        public DbSet<Users> users { get; set; }
        public DbSet<Rules> rules { get; set; }
        public DbSet<Chat> chats { get; set; }

    }
}
