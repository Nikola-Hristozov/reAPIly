using Microsoft.EntityFrameworkCore;
using CmsApiLambda.Entities;

namespace CmsApiLambda.Data;

public class CmsDbContext : DbContext
{
	public DbSet<SubscriptionTypeEntity> SubscriptionTypes { get; set; }
	public DbSet<SubscriptionEntity> Subscriptions { get; set; }
	public DbSet<SiteEntity> Sites { get; set; }
	public DbSet<PageEntity> Pages { get; set; }
	public DbSet<ComponentEntity> Components { get; set; }
	public DbSet<ItemEntity> Items { get; set; }
	public DbSet<FeatureEntity> Features { get; set; }

	public CmsDbContext(DbContextOptions<CmsDbContext> options) : base(options) { }
}
