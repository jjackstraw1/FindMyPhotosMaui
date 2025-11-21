using System.Net.Http.Headers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FindMyPhotosMaui.Authorization
{
    public class ApplicationDBContext : IdentityDbContext
    {


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //ModelBuilder.Entity<Product>(builder =>
            //{
            //    builder.ToTable("Products", tablebuilder =>
            //    {
            //        tablebuilder.HasCheckConstraint(
            //            "Check_Price_NotNegative",
            //            sql: $"{nameof(Product.Price)} > 0");
            //    });
            //    builder.HasKey(p => p.Id);
            //}};
        }
    }
       
}
