using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LecDemo.ModelsS;

public partial class AddressbookContext : DbContext
{
    public AddressbookContext()
    {
    }

    public AddressbookContext(DbContextOptions<AddressbookContext> options)
        : base(options)
    {
    }    

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=LAPTOP-M5C2Q3TK\\SQLEXPRESS; database=Addressbook; trusted_connection=true; Encrypt=True; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Cityid).HasName("PK__CITY__EE8DC9FBC9ADD40A");

            entity.ToTable("CITY");

            entity.HasIndex(e => e.Cityname, "UQ__CITY__942D324B27E6CD77").IsUnique();

            entity.Property(e => e.Cityid).HasColumnName("CITYID");
            entity.Property(e => e.Cityname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CITYNAME");
            entity.Property(e => e.Countryid).HasColumnName("COUNTRYID");
            entity.Property(e => e.Creationdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("CREATIONDATE");
            entity.Property(e => e.Pincode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("PINCODE");
            entity.Property(e => e.Stateid).HasColumnName("STATEID");
            entity.Property(e => e.Stdcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STDCODE");
            entity.Property(e => e.Userid).HasColumnName("USERID");

            entity.HasOne(d => d.Country).WithMany(p => p.Cities)
                .HasForeignKey(d => d.Countryid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CITY__COUNTRYID__6AEFE058");

            entity.HasOne(d => d.State).WithMany(p => p.Cities)
                .HasForeignKey(d => d.Stateid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CITY__STATEID__69FBBC1F");

            entity.HasOne(d => d.User).WithMany(p => p.Cities)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CITY__USERID__6CD828CA");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Countryid).HasName("PK__COUNTRY__68C480EA20205569");

            entity.ToTable("COUNTRY");

            entity.HasIndex(e => e.Countryname, "UQ__COUNTRY__ACF7C063D897478B").IsUnique();

            entity.Property(e => e.Countryid).HasColumnName("COUNTRYID");
            entity.Property(e => e.Countrycode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COUNTRYCODE");
            entity.Property(e => e.Countryname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTRYNAME");
            entity.Property(e => e.Creationdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("CREATIONDATE");
            entity.Property(e => e.Userid).HasColumnName("USERID");

            entity.HasOne(d => d.User).WithMany(p => p.Countries)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__COUNTRY__USERID__607251E5");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpployeeId).HasName("PK__Employee__7514DDEC067E890A");

            entity.ToTable("Employee");

            entity.Property(e => e.EmpployeeId).HasColumnName("EmpployeeID");
            entity.Property(e => e.Dept).IsUnicode(false);
            entity.Property(e => e.EmployeeName).HasMaxLength(100);
            entity.Property(e => e.JoingDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.Stateid).HasName("PK__STATE__5014B1E00DB585CF");

            entity.ToTable("STATE");

            entity.HasIndex(e => e.Statename, "UQ__STATE__53F42A012E76BC3F").IsUnique();

            entity.Property(e => e.Stateid).HasColumnName("STATEID");
            entity.Property(e => e.Countryid).HasColumnName("COUNTRYID");
            entity.Property(e => e.Creationdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("CREATIONDATE");
            entity.Property(e => e.Statecode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATECODE");
            entity.Property(e => e.Statename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATENAME");
            entity.Property(e => e.Userid).HasColumnName("USERID");

            entity.HasOne(d => d.Country).WithMany(p => p.States)
                .HasForeignKey(d => d.Countryid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__STATE__COUNTRYID__6442E2C9");

            entity.HasOne(d => d.User).WithMany(p => p.States)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__STATE__USERID__662B2B3B");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("PK__USER__7B9E7F35C71261CC");

            entity.ToTable("USER");

            entity.Property(e => e.Userid).HasColumnName("USERID");
            entity.Property(e => e.Creationdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("CREATIONDATE");
            entity.Property(e => e.Emailid)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAILID");
            entity.Property(e => e.Mobileno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MOBILENO");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USERNAME");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
