using WebApplication1.Entities;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace WebApplication1.DbContexts;

public class CityInfoDbContexts : IdentityDbContext<UserIdentity>
{
    public CityInfoDbContexts(DbContextOptions<CityInfoDbContexts> options) : base(options)
    {

    }

    public DbSet<City> Cities { get; set; } = null!;
    public DbSet<PointsOfInterest> PointsOfInterests { get; set; } = null!;

    /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer();
        base.OnConfiguring(optionsBuilder);
    }*/


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //city Model 

        modelBuilder.Entity<City>().HasData(
            new City()
            {
                Id = 1,
                Name = "Tehran",
                Description = "this is Tehran",
            },
             new City()
             {
                 Id = 2,
                 Name = "shiraz",
                 Description = "this is shiraz",
             },
             new City()
             {
                 Id = 3,
                 Name = "Tabriz",
                 Description = "this is Tabriz",
             }
               );

        //PointOfInterest Model

        modelBuilder.Entity<PointsOfInterest>().HasData(
          new PointsOfInterest()
          {
              Id = 1,
              Name = "Academy",
              CityId = 1,
              Description = "Tell 09156478734",
          },
          new PointsOfInterest()
          {
              Id = 2,
              Name = "Shemiran",
              CityId = 1,
              Description = "this is Shemiran",
          },
          new PointsOfInterest()
          {
              Id = 3,
              Name = "JangalShahr",
              CityId = 1,
              Description = "this is JangalShahr",
          }

       );


        base.OnModelCreating(modelBuilder);
    }
}