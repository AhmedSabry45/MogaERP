using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Infrastructure._Data.Configurations
{
    public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
    {
        public void Configure(EntityTypeBuilder<Campaign> builder)
        {
            builder.ToTable("Campaigns", schema: SchemaNames.CRM);
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).IsRequired().HasMaxLength(250);
            builder.Property(x => x.DailyCost).HasColumnType("decimal(18,2)");
            builder.Property(x => x.CampaignBudgetBeforeTax).HasColumnType("decimal(18,2)");
            builder.Property(x => x.CampaignBudgetAfterTax).HasColumnType("decimal(18,2)");
            builder.Property(x => x.SpentAmount).HasColumnType("decimal(18,2)");
            builder.Property(x => x.PaidAmount).HasColumnType("decimal(18,2)");

            builder.HasIndex(x => x.ClientCampaignId);
        }
    }
}
