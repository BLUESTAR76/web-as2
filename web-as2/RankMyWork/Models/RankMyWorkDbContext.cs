using System.Data.Entity;
using RankMyWork.Models;

namespace RankMyWork.Models
{
    public class RankMyWorkDbContext : DbContext
    {
        
        public RankMyWorkDbContext() : base("name=RankMyWorkDbContext")
        {
            
            Database.SetInitializer(new CreateDatabaseIfNotExists<RankMyWorkDbContext>());
        }

        
        public DbSet<Work> Works { get; set; }
        public DbSet<LikeRecord> LikeRecords { get; set; }
    }
}