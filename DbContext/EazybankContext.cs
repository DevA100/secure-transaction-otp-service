using OTP.Model;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OTP.Data

{
    public class EazybankContext : DbContext
    {
        public EazybankContext(DbContextOptions<EazybankContext> options) : base(options) { }

        public DbSet<VwCusMaster> VwCusMaster { get; set; }
        public DbSet<VwAccMasterRelationship> VwAccMasterRelationship { get; set; }
        public DbSet<AcctSMSNos> AcctSMSNos { get; set; }
        public DbSet<AcctEmailAddr> AcctEmailAddr { get; set; }
    }
}
