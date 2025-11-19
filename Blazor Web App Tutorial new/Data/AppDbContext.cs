using Blazor_Web_App_Tutorial_new.Models;
using Microsoft.EntityFrameworkCore;

namespace Blazor_Web_App_Tutorial_new.Data
{
    public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options)
			: base(options)
		{
		}

		public DbSet<Anfrage> Anfragen { get; set; }
	}
}
