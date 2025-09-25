using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Domain.Entities;

namespace Portfolio.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Talk> Talks => Set<Talk>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<TimelineItem> Timeline => Set<TimelineItem>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>(entity =>
        {
            entity.HasIndex(p => p.Slug).IsUnique();
            entity.Property(p => p.Slug).IsRequired().HasMaxLength(128);
            entity.Property(p => p.Title).IsRequired().HasMaxLength(256);
            entity.Property(p => p.Status).HasMaxLength(32).HasDefaultValue("draft");
            entity.OwnsMany(p => p.Gallery, gallery =>
            {
                gallery.ToTable("ProjectGallery");
                gallery.Property<int>("Id");
                gallery.HasKey("Id");
                gallery.Property(item => item.Url).HasColumnName("Url").HasMaxLength(512);
                gallery.WithOwner().HasForeignKey("ProjectId");
            });
            entity.OwnsMany(p => p.TechStack, tech =>
            {
                tech.ToTable("ProjectTechStack");
                tech.Property<int>("Id");
                tech.HasKey("Id");
                tech.Property(item => item.Value).HasColumnName("Value").HasMaxLength(128);
                tech.WithOwner().HasForeignKey("ProjectId");
            });
            entity.OwnsMany(p => p.Links, link =>
            {
                link.ToTable("ProjectLinks");
                link.Property<int>("Id");
                link.HasKey("Id");
                link.Property(l => l.Key).HasColumnName("Key").HasMaxLength(64);
                link.Property(l => l.Value).HasColumnName("Value").HasMaxLength(512);
                link.WithOwner().HasForeignKey("ProjectId");
            });
            entity.OwnsMany(p => p.Metrics, metric =>
            {
                metric.ToTable("ProjectMetrics");
                metric.Property<int>("Id");
                metric.HasKey("Id");
                metric.Property(m => m.Key).HasColumnName("Key").HasMaxLength(64);
                metric.Property(m => m.Value).HasColumnName("Value").HasMaxLength(64);
                metric.WithOwner().HasForeignKey("ProjectId");
            });
        });

        builder.Entity<Post>(entity =>
        {
            entity.HasIndex(p => p.Slug).IsUnique();
            entity.Property(p => p.Title).IsRequired().HasMaxLength(256);
            entity.Property(p => p.Status).HasMaxLength(32).HasDefaultValue("draft");
            entity.OwnsMany(p => p.Tags, tag =>
            {
                tag.ToTable("PostTags");
                tag.Property<int>("Id");
                tag.HasKey("Id");
                tag.Property(t => t.Value).HasColumnName("Value").HasMaxLength(64);
                tag.WithOwner().HasForeignKey("PostId");
            });
        });

        builder.Entity<Skill>(entity =>
        {
            entity.Property(s => s.Name).HasMaxLength(128);
            entity.Property(s => s.Area).HasMaxLength(64);
        });

        builder.Entity<TimelineItem>(entity =>
        {
            entity.Property(t => t.Type).HasMaxLength(32);
        });
    }
}
