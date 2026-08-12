using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EfCore.Config
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.CategoryId);

            builder.Property(c => c.CategoryName)
                .IsRequired();

            builder.HasData(
                new Category { CategoryId = 1, CategoryName = "Elektronik" },
                new Category { CategoryId = 2, CategoryName = "Giyim" },
                new Category { CategoryId = 3, CategoryName = "Kitap" },
                new Category { CategoryId = 4, CategoryName = "Spor" },
                new Category { CategoryId = 5, CategoryName = "Ev ve Yaşam" }
            );
        }
    }
}