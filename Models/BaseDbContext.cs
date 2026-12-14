using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Models;

public abstract class BaseDbContext : DbContext
{
    protected BaseDbContext(DbContextOptions options)
        : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<SalesRep> SalesReps { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired();
            entity.Property(c => c.Address).IsRequired(false);
            entity.Property(c => c.Province).IsRequired(false);
            entity.Property(c => c.Phone).IsRequired(false);
            entity.Property(c => c.CreatedAt).IsRequired();
            entity.Property(c => c.UpdatedAt).IsRequired(false);
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Code).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(i => i.Name).IsRequired();
            entity.Property(i => i.Type).IsRequired();
            entity.Property(i => i.Brand).IsRequired();
            entity.Property(i => i.Stock).IsRequired();
            entity.Property(i => i.Unit).IsRequired();
            entity.Property(i => i.BasePrice).IsRequired();
            entity.Property(i => i.SellPrice).IsRequired();
            entity.Property(i => i.CreatedAt).IsRequired();
            entity.Property(i => i.UpdatedAt).IsRequired(false);
        });

        modelBuilder.Entity<SalesRep>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired();
            entity.Property(s => s.Address).IsRequired(false);
            entity.Property(s => s.City).IsRequired(false);
            entity.Property(s => s.Province).IsRequired(false);
            entity.Property(s => s.Phone).IsRequired(false);
            entity.Property(s => s.CreatedAt).IsRequired();
            entity.Property(s => s.UpdatedAt).IsRequired(false);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Date).IsRequired();
            entity.Property(i => i.CreatedAt).IsRequired();
            entity.Property(i => i.UpdatedAt).IsRequired(false);

            entity
                .HasOne<SalesRep>()
                .WithMany()
                .HasForeignKey(i => i.SalesRepId1)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity
                .HasOne<SalesRep>()
                .WithMany()
                .HasForeignKey(i => i.SalesRepId2)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            entity
                .HasOne<SalesRep>()
                .WithMany()
                .HasForeignKey(i => i.SalesRepId3)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            entity
                .HasOne<SalesRep>()
                .WithMany()
                .HasForeignKey(i => i.SalesRepId4)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity
                .HasMany(i => i.InvoiceItems)
                .WithOne()
                .HasForeignKey(item => item.InvoiceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Quantity).IsRequired();
            entity.Property(i => i.PriceSnapshot).IsRequired();
            entity.Property(i => i.Discount1).IsRequired();
            entity.Property(i => i.Discount2).IsRequired();
            entity.Property(i => i.Discount3).IsRequired();
            entity.Property(i => i.Discount4).IsRequired();
            entity.HasIndex(x => new { x.InvoiceId, x.ItemId }).IsUnique();
            entity.HasOne<Item>().WithMany().HasForeignKey(i => i.ItemId).IsRequired();
        });
    }
}
