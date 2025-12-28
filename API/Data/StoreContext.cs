using System;
using API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using API.Entities.OrderAggregate;


namespace API.Data;

public class StoreContext(DbContextOptions options) : IdentityDbContext<User>(options)
{
    public required DbSet<Product> Products { get; set; }
    public required DbSet<Basket> Baskets { get; set; }
    public required DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<IdentityRole>()
            .HasData(
                new IdentityRole {Id ="065c2f41-d01b-42da-b44a-b6d5aa628c26", Name = "Member", NormalizedName = "MEMBER"},
                new IdentityRole {Id ="97941183-de22-4fdf-8a1e-5bfb0e53ff7a", Name = "Admin", NormalizedName = "ADMIN"}


            );
    }
}

