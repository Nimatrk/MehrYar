using MehrYar.Api.Modules.Audit;
using MehrYar.Api.Modules.Organization.Domain;
using Microsoft.EntityFrameworkCore;

namespace MehrYar.Api.Modules.Organization.Persistence;

public sealed class OrganizationDbContext(DbContextOptions<OrganizationDbContext> options) : DbContext(options)
{
    public DbSet<OrganizationalUnit> Units => Set<OrganizationalUnit>();
    public DbSet<Center> Centers => Set<Center>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("organization");
        AuditEvent.Configure(modelBuilder, true);

        var units = modelBuilder.Entity<OrganizationalUnit>();
        units.ToTable("units");
        units.HasKey(x => x.Id);
        units.Property(x => x.Id).HasColumnName("id");
        units.Property(x => x.IsActive).HasColumnName("is_active");
        units.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        units.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        units.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        units.Property(x => x.HeadName).HasColumnName("head_name").HasMaxLength(150).IsRequired();
        units.Property(x => x.EconomicId).HasColumnName("economic_id").HasMaxLength(32).IsRequired();
        units.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30).IsRequired();
        units.Property(x => x.Fax).HasColumnName("fax").HasMaxLength(30);
        units.Property(x => x.PostalCode).HasColumnName("postal_code").HasMaxLength(10);
        units.Property(x => x.Email).HasColumnName("email").HasMaxLength(254);
        units.Property(x => x.Website).HasColumnName("website").HasMaxLength(500);
        units.Property(x => x.SocialLinks).HasColumnName("social_links").HasMaxLength(1000);
        units.Property(x => x.Address).HasColumnName("address").HasMaxLength(1000);
        units.HasIndex(x => x.Name);

        var centers = modelBuilder.Entity<Center>();
        centers.ToTable("centers");
        centers.HasKey(x => x.Id);
        centers.Property(x => x.Id).HasColumnName("id");
        centers.Property(x => x.IsActive).HasColumnName("is_active");
        centers.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        centers.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        centers.Property(x => x.UnitId).HasColumnName("unit_id");
        centers.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        centers.Property(x => x.ManagerName).HasColumnName("manager_name").HasMaxLength(150).IsRequired();
        centers.Property(x => x.ManagerPhone).HasColumnName("manager_phone").HasMaxLength(30).IsRequired();
        centers.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(100).IsRequired();
        centers.Property(x => x.Fax).HasColumnName("fax").HasMaxLength(30);
        centers.Property(x => x.Email).HasColumnName("email").HasMaxLength(254);
        centers.Property(x => x.SocialLinks).HasColumnName("social_links").HasMaxLength(1000);
        centers.Property(x => x.Address).HasColumnName("address").HasMaxLength(1000);
        centers.HasIndex(x => x.Name);
        centers.HasOne<OrganizationalUnit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);

        var buildings = modelBuilder.Entity<Building>();
        buildings.ToTable("buildings");
        buildings.HasKey(x => x.Id);
        buildings.Property(x => x.Id).HasColumnName("id");
        buildings.Property(x => x.IsActive).HasColumnName("is_active");
        buildings.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        buildings.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        buildings.Property(x => x.CenterId).HasColumnName("center_id");
        buildings.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        buildings.Property(x => x.Ownership).HasColumnName("ownership").HasMaxLength(30).IsRequired();
        buildings.Property(x => x.OwnershipNotes).HasColumnName("ownership_notes").HasMaxLength(500);
        buildings.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30);
        buildings.Property(x => x.Fax).HasColumnName("fax").HasMaxLength(30);
        buildings.Property(x => x.PostalCode).HasColumnName("postal_code").HasMaxLength(10);
        buildings.Property(x => x.StreetNumber).HasColumnName("street_number").HasMaxLength(30);
        buildings.Property(x => x.MapCoordinates).HasColumnName("map_coordinates").HasMaxLength(100);
        buildings.Property(x => x.Address).HasColumnName("address").HasMaxLength(1000);
        buildings.HasIndex(x => x.Name);
        buildings.HasOne<Center>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);

        var classrooms = modelBuilder.Entity<Classroom>();
        classrooms.ToTable("classrooms");
        classrooms.HasKey(x => x.Id);
        classrooms.Property(x => x.Id).HasColumnName("id");
        classrooms.Property(x => x.IsActive).HasColumnName("is_active");
        classrooms.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        classrooms.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        classrooms.Property(x => x.BuildingId).HasColumnName("building_id");
        classrooms.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        classrooms.Property(x => x.ClassroomType).HasColumnName("classroom_type").HasMaxLength(30).IsRequired();
        classrooms.Property(x => x.Floor).HasColumnName("floor");
        classrooms.Property(x => x.Capacity).HasColumnName("capacity");
        classrooms.Property(x => x.ExtraSeats).HasColumnName("extra_seats");
        classrooms.Property(x => x.BoardType).HasColumnName("board_type").HasMaxLength(80);
        classrooms.Property(x => x.BoardSize).HasColumnName("board_size").HasMaxLength(100);
        classrooms.Property(x => x.Projector).HasColumnName("projector").HasMaxLength(100);
        classrooms.Property(x => x.Cooling).HasColumnName("cooling").HasMaxLength(80);
        classrooms.Property(x => x.Heating).HasColumnName("heating").HasMaxLength(80);
        classrooms.Property(x => x.TvCount).HasColumnName("tv_count");
        classrooms.Property(x => x.TvInches).HasColumnName("tv_inches");
        classrooms.Property(x => x.ComputerCount).HasColumnName("computer_count");
        classrooms.Property(x => x.ComputerSpecs).HasColumnName("computer_specs").HasMaxLength(500);
        classrooms.Property(x => x.ConferenceCapacity).HasColumnName("conference_capacity");
        classrooms.Property(x => x.EquipmentNotes).HasColumnName("equipment_notes").HasMaxLength(1000);
        classrooms.Property(x => x.AvailabilityNotes).HasColumnName("availability_notes").HasMaxLength(1000);
        classrooms.HasIndex(x => x.Name);
        classrooms.HasOne<Building>().WithMany().HasForeignKey(x => x.BuildingId).OnDelete(DeleteBehavior.Restrict);
    }
}
