using PC.Entities;
using Microsoft.EntityFrameworkCore;
namespace PC.Data;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<Pc>  Pcs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PcComponent>().HasKey(pc => new { pc.PcId, pc.ComponentCode });
        modelBuilder.Entity<PcComponent>().HasOne(pc=>pc.Pc).WithMany(pc=>pc.PcComponents).HasForeignKey(pc=>pc.PcId);
        modelBuilder.Entity<PcComponent>().HasOne(pc=>pc.Component).WithMany(c=>c.PcComponents).HasForeignKey(pc=>pc.ComponentCode);
        //pc
        modelBuilder.Entity<Pc>().HasData(
            new Pc
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5f,
                Warranty = 36,
                CreatedAt = new DateTime(2026,5,8),
                Stock = 5
            },
            new Pc
            {
                Id = 2,
                Name = "Office Mini Pro",
                Weight = 4.2f,
                Warranty = 24,
                CreatedAt = new DateTime(2026,3,15),
                Stock = 12
            },
            new Pc
            {
                Id = 3,
                Name = "Acer Poor pro",
                Weight = 2.2f,
                Warranty = 3,
                CreatedAt = new DateTime(2026,1,24),
                Stock = 30
            });
        //Component Types
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id=1,
                Abbrevation = "CPU",
                Name = "Processor",
            },
            new ComponentType
            {
                Id = 2,
                Abbrevation = "RAM",
                Name = "Random Access Memory",
            },
            new ComponentType()
            {
                Id = 3,
                Abbrevation = "GPU",
                Name = "Graphics Card",
            });
        //Manufactures
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "INTEL",
                FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968,7,18),
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "Kingston",
                FullName = "Kingston Technology",
                FoundationDate = new DateTime(1987,10,12),
            },
            new ComponentManufacturer
            {
                Id=3,
                Abbreviation="Nvidia",
                FullName = "Nvidia Corporation",
                FoundationDate = new DateTime(1993,3,5),
            },
            new ComponentManufacturer
            {
                Id=4,
                Abbreviation="AMD",
                FullName = "AMD Micro Devices",
                FoundationDate = new DateTime(1969,5,1),
            });
        //components
        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU0000001",
                Name = "Intel i8",
                Description = "Intel Core i8, the gamey one",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "RAM0000001",
                Name = "Kingston Fury 64GB",
                Description = "DDR5 RAM",
                ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new Component
            {
                Code = "GPU0000001",
                Name="RTX 6090",
                Description = "RTX 6090 graphics card",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            },
            new Component
            {
                Code = "CPU0000002",
                Name = "AMD RYZEN 5 3600",
                Description = "AMD RYZEN 5 3600 CPU",
                ComponentManufacturersId = 4,
                ComponentTypesId = 1
            });
        //pc componets
        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "RAM0000001",
                Amount = 4
            },
            new PcComponent
            {
                PcId = 2,
                ComponentCode = "GPU0000001",
                Amount = 1
            });
        base.OnModelCreating(modelBuilder);
    }
    
}