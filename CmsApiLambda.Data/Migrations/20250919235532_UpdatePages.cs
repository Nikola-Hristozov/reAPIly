using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CmsApiLambda.Migrations;

/// <inheritdoc />
public partial class UpdatePages : Migration
{
	/// <inheritdoc />
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropForeignKey(
			name: "FK_Components_Sites_SiteId",
			table: "Components");

		migrationBuilder.DropIndex(
			name: "IX_Pages_SiteId",
			table: "Pages");

		migrationBuilder.DropIndex(
			name: "IX_Components_SiteId",
			table: "Components");

		migrationBuilder.RenameColumn(
			name: "SiteId",
			table: "Components",
			newName: "PageId");

		migrationBuilder.AddColumn<DateTime>(
			name: "ApiKeyCreatedAt",
			table: "Subscriptions",
			type: "datetime2",
			nullable: true);

		migrationBuilder.AddColumn<string>(
			name: "ApiKeyHash",
			table: "Subscriptions",
			type: "nvarchar(max)",
			nullable: true);

		migrationBuilder.AddColumn<Guid>(
			name: "ApiKeyId",
			table: "Subscriptions",
			type: "uniqueidentifier",
			nullable: true);

		migrationBuilder.AddColumn<string>(
			name: "ApiKeyLast4",
			table: "Subscriptions",
			type: "nvarchar(max)",
			nullable: true);

		migrationBuilder.AlterColumn<string>(
			name: "Slug",
			table: "Pages",
			type: "nvarchar(450)",
			nullable: false,
			oldClrType: typeof(string),
			oldType: "nvarchar(max)");

		migrationBuilder.AddColumn<Guid>(
			name: "SubscriptionId",
			table: "Pages",
			type: "uniqueidentifier",
			nullable: true);

		migrationBuilder.AddColumn<Guid>(
			name: "SubscriptionId",
			table: "Items",
			type: "uniqueidentifier",
			nullable: true);

		migrationBuilder.AddColumn<Guid>(
			name: "SubscriptionId",
			table: "Components",
			type: "uniqueidentifier",
			nullable: true);

		migrationBuilder.CreateIndex(
			name: "IX_Pages_SiteId_ParentPageId_Slug",
			table: "Pages",
			columns: new[] { "SiteId", "ParentPageId", "Slug" },
			unique: true,
			filter: "[ParentPageId] IS NOT NULL");

		migrationBuilder.CreateIndex(
			name: "IX_Pages_SubscriptionId",
			table: "Pages",
			column: "SubscriptionId");

		migrationBuilder.CreateIndex(
			name: "IX_Items_SubscriptionId",
			table: "Items",
			column: "SubscriptionId");

		migrationBuilder.CreateIndex(
			name: "IX_Components_PageId_ParentComponentId_SortOrder",
			table: "Components",
			columns: new[] { "PageId", "ParentComponentId", "SortOrder" });

		migrationBuilder.CreateIndex(
			name: "IX_Components_SubscriptionId",
			table: "Components",
			column: "SubscriptionId");

		migrationBuilder.AddForeignKey(
			name: "FK_Components_Pages_PageId",
			table: "Components",
			column: "PageId",
			principalTable: "Pages",
			principalColumn: "Id",
			onDelete: ReferentialAction.Cascade);

		migrationBuilder.AddForeignKey(
			name: "FK_Components_Subscriptions_SubscriptionId",
			table: "Components",
			column: "SubscriptionId",
			principalTable: "Subscriptions",
			principalColumn: "Id");

		migrationBuilder.AddForeignKey(
			name: "FK_Items_Subscriptions_SubscriptionId",
			table: "Items",
			column: "SubscriptionId",
			principalTable: "Subscriptions",
			principalColumn: "Id");

		migrationBuilder.AddForeignKey(
			name: "FK_Pages_Subscriptions_SubscriptionId",
			table: "Pages",
			column: "SubscriptionId",
			principalTable: "Subscriptions",
			principalColumn: "Id");
	}

	/// <inheritdoc />
	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropForeignKey(
			name: "FK_Components_Pages_PageId",
			table: "Components");

		migrationBuilder.DropForeignKey(
			name: "FK_Components_Subscriptions_SubscriptionId",
			table: "Components");

		migrationBuilder.DropForeignKey(
			name: "FK_Items_Subscriptions_SubscriptionId",
			table: "Items");

		migrationBuilder.DropForeignKey(
			name: "FK_Pages_Subscriptions_SubscriptionId",
			table: "Pages");

		migrationBuilder.DropIndex(
			name: "IX_Pages_SiteId_ParentPageId_Slug",
			table: "Pages");

		migrationBuilder.DropIndex(
			name: "IX_Pages_SubscriptionId",
			table: "Pages");

		migrationBuilder.DropIndex(
			name: "IX_Items_SubscriptionId",
			table: "Items");

		migrationBuilder.DropIndex(
			name: "IX_Components_PageId_ParentComponentId_SortOrder",
			table: "Components");

		migrationBuilder.DropIndex(
			name: "IX_Components_SubscriptionId",
			table: "Components");

		migrationBuilder.DropColumn(
			name: "ApiKeyCreatedAt",
			table: "Subscriptions");

		migrationBuilder.DropColumn(
			name: "ApiKeyHash",
			table: "Subscriptions");

		migrationBuilder.DropColumn(
			name: "ApiKeyId",
			table: "Subscriptions");

		migrationBuilder.DropColumn(
			name: "ApiKeyLast4",
			table: "Subscriptions");

		migrationBuilder.DropColumn(
			name: "SubscriptionId",
			table: "Pages");

		migrationBuilder.DropColumn(
			name: "SubscriptionId",
			table: "Items");

		migrationBuilder.DropColumn(
			name: "SubscriptionId",
			table: "Components");

		migrationBuilder.RenameColumn(
			name: "PageId",
			table: "Components",
			newName: "SiteId");

		migrationBuilder.AlterColumn<string>(
			name: "Slug",
			table: "Pages",
			type: "nvarchar(max)",
			nullable: false,
			oldClrType: typeof(string),
			oldType: "nvarchar(450)");

		migrationBuilder.CreateIndex(
			name: "IX_Pages_SiteId",
			table: "Pages",
			column: "SiteId");

		migrationBuilder.CreateIndex(
			name: "IX_Components_SiteId",
			table: "Components",
			column: "SiteId");

		migrationBuilder.AddForeignKey(
			name: "FK_Components_Sites_SiteId",
			table: "Components",
			column: "SiteId",
			principalTable: "Sites",
			principalColumn: "Id",
			onDelete: ReferentialAction.Cascade);
	}
}
