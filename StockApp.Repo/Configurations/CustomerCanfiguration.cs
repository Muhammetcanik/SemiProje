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
    public class CustomerCanfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Ignore(c => c.FullName);

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(c => c.Email)
                .IsUnique();

            builder.HasData(
                    new Customer { Id = 1, FirstName = "Ahmet", LastName = "Yılmaz", Email = "ahmet@mail.com" },
                    new Customer { Id = 2, FirstName = "Elif", LastName = "Kaya", Email = "elif@mail.com" }
                );
        }
    }
}
