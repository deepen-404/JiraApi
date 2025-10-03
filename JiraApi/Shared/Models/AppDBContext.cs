using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace JiraApi.Shared.Models;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
    }

    public DbSet<Member> Members { get; set; }
    public DbSet<Facility> Facilities { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Members table
        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("members", "cd");

            entity.HasKey(e => e.MemId);

            entity.Property(e => e.MemId).HasColumnName("memid");
            entity.Property(e => e.Surname).HasColumnName("surname").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Firstname).HasColumnName("firstname").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(300).IsRequired();
            entity.Property(e => e.Zipcode).HasColumnName("zipcode").IsRequired();
            entity.Property(e => e.Telephone).HasColumnName("telephone").HasMaxLength(20).IsRequired();
            entity.Property(e => e.RecommendedBy).HasColumnName("recommendedby");
            entity.Property(e => e.JoinDate).HasColumnName("joindate").IsRequired();

            entity.HasOne(e => e.Recommender)
                .WithMany(e => e.RecommendedMembers)
                .HasForeignKey(e => e.RecommendedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_members_recommendedby");
        });


        // Facilities table
        modelBuilder.Entity<Facility>(entity =>
        {
            entity.ToTable("facilities", "cd");

            entity.HasKey(e => e.FacId);

            entity.Property(e => e.FacId).HasColumnName("facid");
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.MemberCost).HasColumnType("numeric").IsRequired();
            entity.Property(e => e.GuestCost).HasColumnType("numeric").IsRequired();
            entity.Property(e => e.InitialOutlay).HasColumnType("numeric").IsRequired();
            entity.Property(e => e.MonthlyMaintenance).HasColumnType("numeric").IsRequired();
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("bookings", "cd");

            entity.HasKey(e => e.BookId);

            entity.Property(e => e.BookId).HasColumnName("bookid");
            entity.Property(e => e.FacId).HasColumnName("facid").IsRequired();
            entity.Property(e => e.MemId).HasColumnName("memid").IsRequired();
            entity.Property(e => e.StartTime).HasColumnName("starttime").IsRequired();
            entity.Property(e => e.Slots).IsRequired();

            entity.HasOne(e => e.Member)
                .WithMany(e => e.Bookings)
                .HasForeignKey(e => e.MemId)
                .HasConstraintName("fk_bookings_memid");

            entity.HasOne(e => e.Facility)
                .WithMany(e => e.Bookings)
                .HasForeignKey(e => e.FacId)
                .HasConstraintName("fk_bookings_facid");
        });
    }
}

public class Member
{
    public int MemId { get; set; }
    public string Surname { get; set; } = string.Empty;
    public string Firstname { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Zipcode { get; set; }
    public string Telephone { get; set; } = string.Empty;
    public int? RecommendedBy { get; set; }
    public DateTime JoinDate { get; set; }

    [JsonIgnore]
    public Member? Recommender { get; set; }
    public ICollection<Member> RecommendedMembers { get; set; } = new List<Member>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Facility
{
    public int FacId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MemberCost { get; set; }
    public decimal GuestCost { get; set; }
    public decimal InitialOutlay { get; set; }
    public decimal MonthlyMaintenance { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Booking
{
    public int BookId { get; set; }
    public int FacId { get; set; }
    public int MemId { get; set; }
    public DateTime StartTime { get; set; }
    public int Slots { get; set; }

    public Member Member { get; set; } = null!;
    public Facility Facility { get; set; } = null!;
}