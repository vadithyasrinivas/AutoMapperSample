using Microsoft.EntityFrameworkCore;

namespace AutoMapperSample.Data
{
    public class Appdbcontext : DbContext
    {
        public Appdbcontext(DbContextOptions<Appdbcontext> options) : base(options)
        {
        }
            public DbSet<Models.Job> Jobs { get; set; }
        public DbSet<DTO.JobDTO> JobDTOs { get; set; }
    }
}
