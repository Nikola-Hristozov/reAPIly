using CmsApiLambda.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Data.DbContexts;

public class CmsDbContext : DbContext
{
	public CmsDbContext(DbContextOptions<CmsDbContext> options) : base(options) { }
	public Guid? CurrentSubscriptionId { get; set; }

	public DbSet<SubscriptionEntity> Subscriptions => Set<SubscriptionEntity>();
	public DbSet<SubscriptionTypeEntity> SubscriptionTypes => Set<SubscriptionTypeEntity>();
	public DbSet<SiteEntity> Sites => Set<SiteEntity>();
	public DbSet<PageEntity> Pages => Set<PageEntity>();
	public DbSet<ComponentEntity> Components => Set<ComponentEntity>();
	public DbSet<ItemEntity> Items => Set<ItemEntity>();
	public DbSet<FeatureEntity> Features => Set<FeatureEntity>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<SiteEntity>().HasQueryFilter(e => e.SubscriptionId == CurrentSubscriptionId);
		modelBuilder.Entity<PageEntity>().HasQueryFilter(e => e.SubscriptionId == CurrentSubscriptionId);
		modelBuilder.Entity<ComponentEntity>().HasQueryFilter(e => e.SubscriptionId == CurrentSubscriptionId);
		modelBuilder.Entity<ItemEntity>().HasQueryFilter(e => e.SubscriptionId == CurrentSubscriptionId);

		modelBuilder.Entity<PageEntity>()
			.HasIndex(p => new { p.SiteId, p.ParentPageId, p.Slug })
			.IsUnique();

		modelBuilder.Entity<ComponentEntity>()
			.HasIndex(c => new { c.PageId, c.ParentComponentId, c.SortOrder });

		modelBuilder.Entity<ItemEntity>()
			.HasIndex(i => new { i.ComponentId });

		modelBuilder.Entity<ItemEntity>()
			.Property(i => i.Price)
			.HasColumnType("decimal(18,2)");
	}
}
