using Microsoft.EntityFrameworkCore;

namespace OpenClient.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}