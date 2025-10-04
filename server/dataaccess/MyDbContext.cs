using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace dataaccess;

public partial class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Container> Containers { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Container>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("containers_pkey");

            entity.ToTable("containers", "inventory");

            entity.HasIndex(e => e.Publicid, "containers_publicid_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.OwnedBy).HasColumnName("owned_by");
            entity.Property(e => e.Publicid).HasColumnName("publicid");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.OwnedByNavigation).WithMany(p => p.Containers)
                .HasForeignKey(d => d.OwnedBy)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("containers_owned_by_fkey");
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("items_pkey");

            entity.ToTable("items", "inventory");

            entity.HasIndex(e => e.Publicid, "items_publicid_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DateIn).HasColumnName("date_in");
            entity.Property(e => e.Expiration).HasColumnName("expiration");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.OwnedBy).HasColumnName("owned_by");
            entity.Property(e => e.Publicid).HasColumnName("publicid");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitOfMeasurementId).HasColumnName("unit_of_measurement_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.OwnedByNavigation).WithMany(p => p.Items)
                .HasForeignKey(d => d.OwnedBy)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("items_owned_by_fkey");

            entity.HasOne(d => d.UnitOfMeasurement).WithMany(p => p.Items)
                .HasForeignKey(d => d.UnitOfMeasurementId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("items_unit_of_measurement_id_fkey");

            entity.HasMany(d => d.Containers).WithMany(p => p.Items)
                .UsingEntity<Dictionary<string, object>>(
                    "ItemsContainer",
                    r => r.HasOne<Container>().WithMany()
                        .HasForeignKey("ContainerId")
                        .HasConstraintName("items_containers_container_id_fkey"),
                    l => l.HasOne<Item>().WithMany()
                        .HasForeignKey("ItemId")
                        .HasConstraintName("items_containers_item_id_fkey"),
                    j =>
                    {
                        j.HasKey("ItemId", "ContainerId").HasName("items_containers_pkey");
                        j.ToTable("items_containers", "inventory");
                        j.IndexerProperty<string>("ItemId").HasColumnName("item_id");
                        j.IndexerProperty<string>("ContainerId").HasColumnName("container_id");
                    });
        });

        modelBuilder.Entity<UnitOfMeasurement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("unit_of_measurement_pkey");

            entity.ToTable("unit_of_measurement", "inventory");

            entity.HasIndex(e => e.Publicid, "unit_of_measurement_publicid_key").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Abbreviation).HasColumnName("abbreviation");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.OwnedBy).HasColumnName("owned_by");
            entity.Property(e => e.Publicid).HasColumnName("publicid");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.OwnedByNavigation).WithMany(p => p.UnitOfMeasurements)
                .HasForeignKey(d => d.OwnedBy)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("unit_of_measurement_owned_by_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users", "inventory");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Publicid, "users_publicid_key").IsUnique();

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(250)
                .HasColumnName("ip_address");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.LastLogin)
                .HasDefaultValueSql("now()")
                .HasColumnName("last_login");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Publicid).HasColumnName("publicid");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Token).HasColumnName("token");
            entity.Property(e => e.TokenCreatedAt).HasColumnName("token_created_at");
            entity.Property(e => e.TokenExpiration).HasColumnName("token_expiration");
            entity.Property(e => e.TokenRevoked)
                .HasDefaultValue(false)
                .HasColumnName("token_revoked");
            entity.Property(e => e.TokenUsedAt).HasColumnName("token_used_at");
            entity.Property(e => e.Username).HasColumnName("username");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_roles_pkey");

            entity.ToTable("user_roles", "inventory");

            entity.HasIndex(e => e.Publicid, "user_roles_publicid_key").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Publicid).HasColumnName("publicid");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
