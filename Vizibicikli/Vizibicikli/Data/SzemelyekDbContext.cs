using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Vizibicikli.Data;

public class SzemelyekDbContext(DbContextOptions<SzemelyekDbContext> option) : IdentityDbContext(option)
{
    public DbSet<Szemelyek> Szemelyek { get; set; }
}
