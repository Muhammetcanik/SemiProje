using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(50);

            builder.HasData(
                    new Category { Id = 1, Name = "Elektronik" },
                    new Category { Id = 2, Name = "Kırtasiye" }
                );
        }
    }
}
