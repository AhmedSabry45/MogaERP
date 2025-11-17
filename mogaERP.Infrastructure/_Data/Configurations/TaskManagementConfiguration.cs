using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;


namespace mogaERP.Infrastructure._Data.Configurations
{
    public class TaskManagementConfiguration : IEntityTypeConfiguration<TaskManagement>
    {
        public void Configure(EntityTypeBuilder<TaskManagement> builder)
        {
            builder.ToTable("TaskManagements", SchemaNames.HR);

            builder.Property(x => x.TaskNumber)
                .HasMaxLength(250);

            builder.Property(x => x.Title)
               .HasMaxLength(500)
               .IsRequired();

            builder.Property(x => x.Description)
               .HasMaxLength(1000);

            builder.Property(x => x.Priority)
                .HasMaxLength(250);

            builder.Property(x => x.Status)
                .HasMaxLength(250);

            builder.Property(x => x.StartDate)
              .HasColumnType("date")
              .IsRequired();

            builder.Property(x => x.EndDate)
               .HasColumnType("date")
               .IsRequired();

            var stringListConverter = new ValueConverter<List<string>, string>(
                           v => JsonSerializer.Serialize(v ?? new List<string>(), new JsonSerializerOptions()),
                           v => string.IsNullOrEmpty(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions())
                       );

            // ✅ Converter for List<DateTime>
            var dateListConverter = new ValueConverter<List<DateTime>, string>(
                v => JsonSerializer.Serialize(v ?? new List<DateTime>(), new JsonSerializerOptions()),
                v => string.IsNullOrEmpty(v) ? new List<DateTime>() : JsonSerializer.Deserialize<List<DateTime>>(v, new JsonSerializerOptions())
            );

            builder.Property(x => x.TextResults)
                .HasConversion(stringListConverter)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.ResultDates)
                .HasConversion(dateListConverter)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.ResultUsers)
                .HasConversion(stringListConverter)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.FileResultPath)
                .HasMaxLength(500);

        }
    }
}
