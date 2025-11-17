using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace mogaERP.Infrastructure._Data.Configurations
{
    public class ClientCampaignConfiguration : IEntityTypeConfiguration<ClientCampaign>
    {
        public void Configure(EntityTypeBuilder<ClientCampaign> builder)
        {
            builder.ToTable("ClientContracts", schema: SchemaNames.CRM);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ContractValue).HasColumnType("decimal(18,2)");
            builder.Property(x => x.CampaignsTotalAfterTax).HasColumnType("decimal(18,2)");
            builder.Property(e => e.SocialLinks)
                .HasConversion(
                    v => JsonSerializer.Serialize(v ?? new List<string>(), (JsonSerializerOptions)null),
                    v => string.IsNullOrEmpty(v)
                        ? new List<string>()
                        : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null)
                );
            builder.HasMany(x => x.Campaigns)
                .WithOne(c => c.ClientCampaign)
                .HasForeignKey(c => c.ClientCampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Attachments)
                .WithOne(a => a.ClientCampaign)
                .HasForeignKey(a => a.ClientCampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => x.CustomerId);
        }
    }
}
