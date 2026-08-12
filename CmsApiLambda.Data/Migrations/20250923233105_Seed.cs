using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CmsApiLambda.Migrations;

/// <inheritdoc />
public partial class Seed : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		// Fixed timestamp for deterministic seeding
		var createdAt = new DateTime(2025, 9, 24, 0, 0, 0, DateTimeKind.Utc);

		// Known IDs (stable)
		var subscriptionId = Guid.Parse("5F10DDD7-60DC-406E-A80E-B7A9DD3B8902");

		var siteId = Guid.Parse("11111111-1111-1111-1111-111111111111");

		var pageAboutId = Guid.Parse("22222222-2222-2222-2222-222222222222");
		var pageFaqId = Guid.Parse("33333333-3333-3333-3333-333333333333");
		var pageSubsId = Guid.Parse("44444444-4444-4444-4444-444444444444");
		var pageSubsDemoId = Guid.Parse("55555555-5555-5555-5555-555555555555");

		var compAboutId = Guid.Parse("66666666-6666-6666-6666-666666666666");
		var compFaqListId = Guid.Parse("77777777-7777-7777-7777-777777777777");
		var compSubsGridId = Guid.Parse("88888888-8888-8888-8888-888888888888");
		var compDemoRichId = Guid.Parse("99999999-9999-9999-9999-999999999999");

		var itemAboutId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
		var itemFaq1Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
		var itemFaq2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
		var itemFaq3Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
		var itemDemoId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
		var itemPlusId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");
		var itemProId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
		var itemDemoTxtId = Guid.Parse("bbbbbbbb-aaaa-cccc-dddd-eeeeeeeeeeee");

		// ---------------- SITES ----------------
		migrationBuilder.InsertData(
			table: "Sites",
			columns: new[] { "Id", "SubscriptionId", "Name", "Domain", "Status", "Version", "PublishedAt", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				siteId, subscriptionId, "ReAPIly Demo Site", "demo.reapily.local",
				"published", 1, createdAt, createdAt, createdAt
			});

		// ---------------- PAGES ----------------
		// About
		migrationBuilder.InsertData(
			table: "Pages",
			columns: new[] { "Id", "SiteId", "SubscriptionId", "ParentPageId", "PageType", "Title", "Slug", "Content", "SortOrder", "Status", "Version", "PublishedAt", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				pageAboutId, siteId, subscriptionId, null, "information",
				"За приложението", "about",
				"ReAPIly предоставя преизползваем headless CMS и публичен API, за да могат front-end екипите да стартират и развиват сайтове без да поддържат бекенд.",
				0, "published", 1, createdAt, createdAt, createdAt
			});

		// FAQ
		migrationBuilder.InsertData(
			table: "Pages",
			columns: new[] { "Id", "SiteId", "SubscriptionId", "ParentPageId", "PageType", "Title", "Slug", "Content", "SortOrder", "Status", "Version", "PublishedAt", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				pageFaqId, siteId, subscriptionId, null, "faq",
				"FAQ", "faq",
				"Често задавани въпроси относно използването на системата и публичния API.",
				1, "published", 1, createdAt, createdAt, createdAt
			});

		// Subscriptions (parent)
		migrationBuilder.InsertData(
			table: "Pages",
			columns: new[] { "Id", "SiteId", "SubscriptionId", "ParentPageId", "PageType", "Title", "Slug", "Content", "SortOrder", "Status", "Version", "PublishedAt", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				pageSubsId, siteId, subscriptionId, null, "pricing",
				"Subscriptions", "subscriptions",
				"Планове и възможности на платформата.",
				2, "published", 1, createdAt, createdAt, createdAt
			});

		// Subscriptions/Demo (child of Subscriptions)
		migrationBuilder.InsertData(
			table: "Pages",
			columns: new[] { "Id", "SiteId", "SubscriptionId", "ParentPageId", "PageType", "Title", "Slug", "Content", "SortOrder", "Status", "Version", "PublishedAt", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				pageSubsDemoId, siteId, subscriptionId, pageSubsId, "information",
				"Demo – какво можете да правите", "demo",
				"В демо режима можете да създавате сайтове, страници, компоненти и елементи; да публикувате съдържание и да го четете през публичния API с API ключ.",
				0, "published", 1, createdAt, createdAt, createdAt
			});

		// ---------------- COMPONENTS ----------------
		// About -> richText
		migrationBuilder.InsertData(
			table: "Components",
			columns: new[] { "Id", "SubscriptionId", "PageId", "ParentComponentId", "Name", "ComponentType", "Description", "SortOrder", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				compAboutId, subscriptionId, pageAboutId, null,
				"About", "richText", "Обща информация за системата", 0, createdAt, createdAt
			});

		// FAQ -> list
		migrationBuilder.InsertData(
			table: "Components",
			columns: new[] { "Id", "SubscriptionId", "PageId", "ParentComponentId", "Name", "ComponentType", "Description", "SortOrder", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				compFaqListId, subscriptionId, pageFaqId, null,
				"Questions", "list", "Най-чести въпроси", 0, createdAt, createdAt
			});

		// Subscriptions -> cardGrid
		migrationBuilder.InsertData(
			table: "Components",
			columns: new[] { "Id", "SubscriptionId", "PageId", "ParentComponentId", "Name", "ComponentType", "Description", "SortOrder", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				compSubsGridId, subscriptionId, pageSubsId, null,
				"Plans", "cardGrid", "Планове и визуализации", 0, createdAt, createdAt
			});

		// Subscriptions/Demo -> richText
		migrationBuilder.InsertData(
			table: "Components",
			columns: new[] { "Id", "SubscriptionId", "PageId", "ParentComponentId", "Name", "ComponentType", "Description", "SortOrder", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				compDemoRichId, subscriptionId, pageSubsDemoId, null,
				"Demo Intro", "richText", "Описание на възможностите", 0, createdAt, createdAt
			});

		// ---------------- ITEMS ----------------
		// About content item
		migrationBuilder.InsertData(
			table: "Items",
			columns: new[] { "Id", "SubscriptionId", "ComponentId", "Name", "Description", "Price", "ImageUrl", "Content", "Metadata", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				itemAboutId, subscriptionId, compAboutId,
				"Какво е ReAPIly?",
				"Headless CMS + публичен API за бързи фронтенд проекти.",
				0m, null,
				"<p>ReAPIly позволява на фронтенд екипи да управляват съдържание и да го доставят към своите приложения чрез стабилен публичен API, без да поддържат собствен бекенд.</p>",
				null, createdAt, createdAt
			});

		// FAQ items
		migrationBuilder.InsertData(
			table: "Items",
			columns: new[] { "Id", "SubscriptionId", "ComponentId", "Name", "Description", "Price", "ImageUrl", "Content", "Metadata", "CreatedAt", "UpdatedAt" },
			values: new object[,]
			{
				{
					itemFaq1Id, subscriptionId, compFaqListId,
					"Как работи API ключът?",
					"Генерирате ключ от Dashboard и го използвате за публичните ендпойнти.",
					0m, null, null, null, createdAt, createdAt
				},
				{
					itemFaq2Id, subscriptionId, compFaqListId,
					"Мога ли да управлявам версии?",
					"Да — съдържанието има статуси (Draft/Published/Archived), което улеснява работата по версии.",
					0m, null, null, null, createdAt, createdAt
				},
				{
					itemFaq3Id, subscriptionId, compFaqListId,
					"Как се интегрира с фронтенд?",
					"Чрез нашия public API: взимате Site/Page/Component/Items и рендерирате в приложението си.",
					0m, null, null, null, createdAt, createdAt
				}
			});

		// Subscriptions cards (Demo / Plus / Pro)
		migrationBuilder.InsertData(
			table: "Items",
			columns: new[] { "Id", "SubscriptionId", "ComponentId", "Name", "Description", "Price", "ImageUrl", "Content", "Metadata", "CreatedAt", "UpdatedAt" },
			values: new object[,]
			{
				{
					itemDemoId, subscriptionId, compSubsGridId,
					"Demo", "Try now!", 0m,
					"https://videos.openai.com/vg-assets/assets%2Ftask_01k5we6drvegjr3f8v9ew4v6vw%2F1758669807_img_0.webp?st=2025-09-23T22%3A16%3A10Z&se=2025-09-29T23%3A16%3A10Z&sks=b&skt=2025-09-23T22%3A16%3A10Z&ske=2025-09-29T23%3A16%3A10Z&sktid=a48cca56-e6da-484e-a814-9c849652bcb3&skoid=fea36edb-a052-425e-a84a-436fdce0a7b4&skv=2019-02-02&sv=2018-11-09&sr=b&sp=r&spr=https%2Chttp&sig=XdCBMkOOqsFu0nY4x96LC0%2BgeyjhOQg%2B3yp2OibWEjk%3D&az=oaivgprodscus",
					null,
                        // onClick -> internal page /subscriptions/demo
                        "{ \"onClick\": \"page\", \"pageSlug\": \"/subscriptions/demo\" }",
					createdAt, createdAt
				},
				{
					itemPlusId, subscriptionId, compSubsGridId,
					"Plus", "Expect soon...", 0m,
					"https://videos.openai.com/vg-assets/assets%2Ftask_01k5wecpfgesqtwrm9d8ch5p31%2F1758670012_img_0.webp?st=2025-09-23T22%3A16%3A10Z&se=2025-09-29T23%3A16%3A10Z&sks=b&skt=2025-09-23T22%3A16%3A10Z&ske=2025-09-29T23%3A16%3A10Z&sktid=a48cca56-e6da-484e-a814-9c849652bcb3&skoid=fea36edb-a052-425e-a84a-436fdce0a7b4&skv=2019-02-02&sv=2018-11-09&sr=b&sp=r&spr=https%2Chttp&sig=feDYUQl4G3AnDgYQgxXHbmxhtjwbvPyfNbjNyDukHW4%3D&az=oaivgprodscus",
					null, null,
					createdAt, createdAt
				},
				{
					itemProId, subscriptionId, compSubsGridId,
					"Pro", "Expect soon...", 0m,
					"https://videos.openai.com/vg-assets/assets%2Ftask_01k5we873dfqxsdrjpe5c0bkxy%2F1758669863_img_0.webp?st=2025-09-23T22%3A16%3A10Z&se=2025-09-29T23%3A16%3A10Z&sks=b&skt=2025-09-23T22%3A16%3A10Z&ske=2025-09-29T23%3A16%3A10Z&sktid=a48cca56-e6da-484e-a814-9c849652bcb3&skoid=fea36edb-a052-425e-a84a-436fdce0a7b4&skv=2019-02-02&sv=2018-11-09&sr=b&sp=r&spr=https%2Chttp&sig=Csp%2BlRVHykR%2FhTK7Pi9PuKSIg5Z3ApIfCsHxE2ySHbY%3D&az=oaivgprodscus",
					null, null,
					createdAt, createdAt
				}
			});

		// Demo page rich text (child page)
		migrationBuilder.InsertData(
			table: "Items",
			columns: new[] { "Id", "SubscriptionId", "ComponentId", "Name", "Description", "Price", "ImageUrl", "Content", "Metadata", "CreatedAt", "UpdatedAt" },
			values: new object[]
			{
				itemDemoTxtId, subscriptionId, compDemoRichId,
				"Възможности в Demo", null, 0m, null,
				"<ul><li>Създаване и публикуване на съдържание</li><li>Йерархия: Site → Pages → Components → Items</li><li>Публичен достъп чрез API Key</li></ul>",
				null, createdAt, createdAt
			});
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		// Delete Items
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")); // about
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")); // faq1
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc")); // faq2
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd")); // faq3
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee")); // demo
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff")); // plus
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee")); // pro
		migrationBuilder.DeleteData(table: "Items", keyColumn: "Id", keyValue: Guid.Parse("bbbbbbbb-aaaa-cccc-dddd-eeeeeeeeeeee")); // demo text

		// Delete Components
		migrationBuilder.DeleteData(table: "Components", keyColumn: "Id", keyValue: Guid.Parse("66666666-6666-6666-6666-666666666666")); // about comp
		migrationBuilder.DeleteData(table: "Components", keyColumn: "Id", keyValue: Guid.Parse("77777777-7777-7777-7777-777777777777")); // faq list
		migrationBuilder.DeleteData(table: "Components", keyColumn: "Id", keyValue: Guid.Parse("88888888-8888-8888-8888-888888888888")); // subs grid
		migrationBuilder.DeleteData(table: "Components", keyColumn: "Id", keyValue: Guid.Parse("99999999-9999-9999-9999-999999999999")); // demo rich

		// Delete Pages
		migrationBuilder.DeleteData(table: "Pages", keyColumn: "Id", keyValue: Guid.Parse("55555555-5555-5555-5555-555555555555")); // subscriptions/demo
		migrationBuilder.DeleteData(table: "Pages", keyColumn: "Id", keyValue: Guid.Parse("22222222-2222-2222-2222-222222222222")); // about
		migrationBuilder.DeleteData(table: "Pages", keyColumn: "Id", keyValue: Guid.Parse("33333333-3333-3333-3333-333333333333")); // faq
		migrationBuilder.DeleteData(table: "Pages", keyColumn: "Id", keyValue: Guid.Parse("44444444-4444-4444-4444-444444444444")); // subscriptions

		// Delete Site
		migrationBuilder.DeleteData(table: "Sites", keyColumn: "Id", keyValue: Guid.Parse("11111111-1111-1111-1111-111111111111"));
	}
}
