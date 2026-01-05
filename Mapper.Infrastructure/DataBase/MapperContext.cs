using Microsoft.EntityFrameworkCore;
using Mapper.Domain.Models.Entities;

namespace Mapper.Infrastructure.DataBase
{
    public class MapperContext : DbContext
    {
        public MapperContext(DbContextOptions<MapperContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Equipament> Equipaments { get; set; }

    }
}
