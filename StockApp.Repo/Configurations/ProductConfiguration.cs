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
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(
                    new Product { Id = 1, Name = "Mouse", Stock = 50, UnitPrice = 150, CategoryId = 1 },
                    new Product { Id = 2, Name = "Klavye", Stock = 30, UnitPrice = 300, CategoryId = 1 },
                    new Product { Id = 3, Name = "Kalem", Stock = 100, UnitPrice = 50, CategoryId = 2 });



        }
    }
}
