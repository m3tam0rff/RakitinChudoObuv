using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RakitinChudoObuv.Models;

namespace RakitinChudoObuv.Data;

public partial class Ispp5512Context : DbContext
{
    public Ispp5512Context()
    {
    }

    public Ispp5512Context(DbContextOptions<Ispp5512Context> options)
        : base(options)
    {
    }

    public virtual DbSet<ItogOrder> ItogOrders { get; set; }

    public virtual DbSet<ItogOrderItem> ItogOrderItems { get; set; }

    public virtual DbSet<ItogProduct> ItogProducts { get; set; }

    public virtual DbSet<ItogRole> ItogRoles { get; set; }

    public virtual DbSet<ItogSize> ItogSizes { get; set; }

    public virtual DbSet<ItogStockItem> ItogStockItems { get; set; }

    public virtual DbSet<ItogUser> ItogUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ispp5512;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItogOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__itogOrde__C3905BCFDC08EE44");

            entity.ToTable("itogOrder");

            entity.HasOne(d => d.User).WithMany(p => p.ItogOrders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itogOrder_User");
        });

        modelBuilder.Entity<ItogOrderItem>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.ProductId, e.Size });

            entity.ToTable("itogOrderItem");

            entity.Property(e => e.Size).HasColumnType("decimal(4, 1)");

            entity.HasOne(d => d.Order).WithMany(p => p.ItogOrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_itogOrderItem_Order");

            entity.HasOne(d => d.Product).WithMany(p => p.ItogOrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itogOrderItem_Product");

            entity.HasOne(d => d.SizeNavigation).WithMany(p => p.ItogOrderItems)
                .HasForeignKey(d => d.Size)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itogOrderItem_Size");
        });

        modelBuilder.Entity<ItogProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__itogProd__B40CC6CDA5858FFD");

            entity.ToTable("itogProduct");

            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Manufacturer).HasMaxLength(100);
            entity.Property(e => e.Photo).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subcategory).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<ItogRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__itogRole__8AFACE1A543E3F0D");

            entity.ToTable("itogRole");

            entity.HasIndex(e => e.Name, "UQ__itogRole__737584F6A8DD8066").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<ItogSize>(entity =>
        {
            entity.HasKey(e => e.Size).HasName("PK__itogSize__A3250D07D1F852BD");

            entity.ToTable("itogSize");

            entity.Property(e => e.Size).HasColumnType("decimal(4, 1)");
        });

        modelBuilder.Entity<ItogStockItem>(entity =>
        {
            entity.HasKey(e => new { e.ProductId, e.Size });

            entity.ToTable("itogStockItem");

            entity.Property(e => e.Size).HasColumnType("decimal(4, 1)");

            entity.HasOne(d => d.Product).WithMany(p => p.ItogStockItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_itogStockItem_Product");

            entity.HasOne(d => d.SizeNavigation).WithMany(p => p.ItogStockItems)
                .HasForeignKey(d => d.Size)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itogStockItem_Size");
        });

        modelBuilder.Entity<ItogUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__itogUser__1788CC4C85EF6A07");

            entity.ToTable("itogUser");

            entity.HasIndex(e => e.Login, "UQ__itogUser__5E55825B541DAAE5").IsUnique();

            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Patronymic).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.ItogUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_itogUser_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
