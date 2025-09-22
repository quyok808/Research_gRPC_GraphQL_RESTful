using Microsoft.EntityFrameworkCore;

namespace SharedDb
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<User> Users => Set<User>();
	}
}

