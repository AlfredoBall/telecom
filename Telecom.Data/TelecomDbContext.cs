using Microsoft.EntityFrameworkCore;
using Telecom.Data.Entity.Accounting;
using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Inventory;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Procurement;
using Telecom.Data.Entity.Sales;
using Telecom.Data.Entity.Shipping;
using Telecom.Data.Entity.Source;

namespace Telecom.Data;

public class TelecomDbContext(DbContextOptions<TelecomDbContext> options)
	: DbContext(options)
{
	public DbSet<SearchCampaign> SearchCampaigns => Set<SearchCampaign>();
	public DbSet<SearchTarget> SearchTargets => Set<SearchTarget>();
	public DbSet<SourceProvider> SourceProviders => Set<SourceProvider>();
	public DbSet<SearchSourceConfig> SearchSourceConfigs => Set<SearchSourceConfig>();
	public DbSet<ComparisonSourceConfig> ComparisonSourceConfigs => Set<ComparisonSourceConfig>();
	public DbSet<PurchaseSourceConfig> PurchaseSourceConfigs => Set<PurchaseSourceConfig>();
	public DbSet<ListingSourceConfig> ListingSourceConfigs => Set<ListingSourceConfig>();
	public DbSet<CampaignQuota> CampaignQuotas => Set<CampaignQuota>();
	public DbSet<CampaignQuotaUsage> CampaignQuotaUsages => Set<CampaignQuotaUsage>();
	public DbSet<DiscoveredListing> DiscoveredListings => Set<DiscoveredListing>();
	public DbSet<ListingStatusHistory> ListingStatusHistory => Set<ListingStatusHistory>();
	public DbSet<ListingProcessingRun> ListingProcessingRuns => Set<ListingProcessingRun>();
	public DbSet<ListingMedia> ListingMedia => Set<ListingMedia>();
	public DbSet<ItemizedProduct> ItemizedProducts => Set<ItemizedProduct>();
	public DbSet<CraigslistListingDetails> CraigslistListingDetails => Set<CraigslistListingDetails>();
	public DbSet<EbayListingDetails> EbayListingDetails => Set<EbayListingDetails>();
	public DbSet<MarketComparable> MarketComparables => Set<MarketComparable>();
	public DbSet<ListingValuation> ListingValuations => Set<ListingValuation>();
	public DbSet<ListingValuationEvidence> ListingValuationEvidence => Set<ListingValuationEvidence>();
	public DbSet<MarketplaceListingDraft> MarketplaceListingDrafts => Set<MarketplaceListingDraft>();
	public DbSet<MarketplaceListingDraftLine> MarketplaceListingDraftLines => Set<MarketplaceListingDraftLine>();
	public DbSet<InventoryProduct> InventoryProducts => Set<InventoryProduct>();
	public DbSet<ProductComponent> ProductComponents => Set<ProductComponent>();
	public DbSet<ProductImage> ProductImages => Set<ProductImage>();
	public DbSet<ProductImageGenerationRun> ProductImageGenerationRuns => Set<ProductImageGenerationRun>();
	public DbSet<ProductImageReference> ProductImageReferences => Set<ProductImageReference>();
	public DbSet<InventoryPricingAnalysis> InventoryPricingAnalyses => Set<InventoryPricingAnalysis>();
	public DbSet<InventoryPriceUpdateProposal> InventoryPriceUpdateProposals => Set<InventoryPriceUpdateProposal>();
	public DbSet<InventoryPriceUpdateEvidence> InventoryPriceUpdateEvidence => Set<InventoryPriceUpdateEvidence>();
	public DbSet<InventoryStockItem> InventoryStockItems => Set<InventoryStockItem>();
	public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
	public DbSet<MonthlyPurchaseBudget> MonthlyPurchaseBudgets => Set<MonthlyPurchaseBudget>();
	public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
	public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
	public DbSet<PurchaseOrderPayment> PurchaseOrderPayments => Set<PurchaseOrderPayment>();
	public DbSet<PurchaseWorkflowStep> PurchaseWorkflowSteps => Set<PurchaseWorkflowStep>();
	public DbSet<PurchaseQuestionTemplate> PurchaseQuestionTemplates => Set<PurchaseQuestionTemplate>();
	public DbSet<PurchaseOrderQuestion> PurchaseOrderQuestions => Set<PurchaseOrderQuestion>();
	public DbSet<SellerInteraction> SellerInteractions => Set<SellerInteraction>();
	public DbSet<PurchaseOrderStatusHistory> PurchaseOrderStatusHistory => Set<PurchaseOrderStatusHistory>();
	public DbSet<PurchaseIntake> PurchaseIntakes => Set<PurchaseIntake>();
	public DbSet<PurchaseIntakeLine> PurchaseIntakeLines => Set<PurchaseIntakeLine>();
	public DbSet<PurchaseOffer> PurchaseOffers => Set<PurchaseOffer>();
	public DbSet<PurchaseOfferRevision> PurchaseOfferRevisions => Set<PurchaseOfferRevision>();
	public DbSet<ShippingCarrier> ShippingCarriers => Set<ShippingCarrier>();
	public DbSet<PurchaseShipment> PurchaseShipments => Set<PurchaseShipment>();
	public DbSet<InventorySale> InventorySales => Set<InventorySale>();
	public DbSet<InventorySaleLine> InventorySaleLines => Set<InventorySaleLine>();
	public DbSet<Receivable> Receivables => Set<Receivable>();
	public DbSet<ReceivablePayment> ReceivablePayments => Set<ReceivablePayment>();
	public DbSet<ReceivableApplication> ReceivableApplications => Set<ReceivableApplication>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<SearchCampaign>(entity =>
		{
			entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
			entity.Property(x => x.DiscoveryInstructions).IsRequired();
			entity.Property(x => x.GlobalValuationPrompt).IsRequired();
			entity.Property(x => x.MinimumTargetMargin).HasPrecision(18, 2);
			entity.HasMany(x => x.Targets).WithOne(x => x.SearchCampaign).HasForeignKey(x => x.SearchCampaignId);
			entity.HasMany(x => x.SearchSources).WithOne(x => x.SearchCampaign).HasForeignKey(x => x.SearchCampaignId);
			entity.HasMany(x => x.Quotas).WithOne(x => x.SearchCampaign).HasForeignKey(x => x.SearchCampaignId);
		});

		modelBuilder.Entity<SearchTarget>(entity =>
		{
			entity.Property(x => x.FuzzyQuery).HasMaxLength(250).IsRequired();
			entity.Property(x => x.SearchInstructions).IsRequired();
			entity.Property(x => x.EstimatedResaleValue).HasPrecision(18, 2);
		});

		modelBuilder.Entity<SourceProvider>(entity =>
		{
			entity.Property(x => x.Code).HasMaxLength(50).IsRequired();
			entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
			entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.WebsiteUrl).HasMaxLength(2048);
			entity.HasIndex(x => x.Code).IsUnique();
			entity.HasMany(x => x.SearchConfigs).WithOne(x => x.SourceProvider).HasForeignKey(x => x.SourceProviderId);
			entity.HasMany(x => x.ComparisonConfigs).WithOne(x => x.SourceProvider).HasForeignKey(x => x.SourceProviderId);
			entity.HasMany(x => x.PurchaseConfigs).WithOne(x => x.SourceProvider).HasForeignKey(x => x.SourceProviderId);
			entity.HasMany(x => x.ListingConfigs).WithOne(x => x.SourceProvider).HasForeignKey(x => x.SourceProviderId);
			entity.HasMany(x => x.PurchaseQuestionTemplates).WithOne(x => x.SourceProvider)
				.HasForeignKey(x => x.SourceProviderId);
			entity.HasMany<ReceivablePayment>().WithOne(x => x.SourceProvider)
				.HasForeignKey(x => x.SourceProviderId)
				.OnDelete(DeleteBehavior.SetNull);
			entity.HasData(
				new SourceProvider
				{
					Id = 1,
					Code = "ebay",
					Name = "eBay",
					Type = SourceProviderType.Marketplace,
					WebsiteUrl = "https://www.ebay.com",
					IsEnabled = true
				},
				new SourceProvider
				{
					Id = 2,
					Code = "craigslist",
					Name = "Craigslist",
					Type = SourceProviderType.Classifieds,
					WebsiteUrl = "https://www.craigslist.org",
					IsEnabled = true
				});
		});

		modelBuilder.Entity<SearchSourceConfig>(entity =>
		{
			entity.Property(x => x.SearchEndpoint).HasMaxLength(2048);
			entity.Property(x => x.SearchInstructions).HasMaxLength(2000);
			entity.HasIndex(x => new { x.SearchCampaignId, x.SourceProviderId });
			entity.HasMany(x => x.DiscoveredListings).WithOne(x => x.SearchSourceConfig)
				.HasForeignKey(x => x.SearchSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.Quotas).WithOne(x => x.SearchSourceConfig)
				.HasForeignKey(x => x.SearchSourceConfigId);
		});

		modelBuilder.Entity<ComparisonSourceConfig>(entity =>
		{
			entity.Property(x => x.ComparisonInstructions).HasMaxLength(2000);
			entity.HasMany(x => x.MarketComparables).WithOne(x => x.ComparisonSourceConfig)
				.HasForeignKey(x => x.ComparisonSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.ListingValuationEvidence).WithOne(x => x.ComparisonSourceConfig)
				.HasForeignKey(x => x.ComparisonSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.InventoryPriceUpdateEvidence).WithOne(x => x.ComparisonSourceConfig)
				.HasForeignKey(x => x.ComparisonSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<PurchaseSourceConfig>(entity =>
		{
			entity.Property(x => x.PurchaseInstructions).HasMaxLength(2000);
			entity.HasMany(x => x.PurchaseOrders).WithOne(x => x.PurchaseSourceConfig)
				.HasForeignKey(x => x.PurchaseSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<ListingSourceConfig>(entity =>
		{
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.ListingInstructions).HasMaxLength(2000);
			entity.HasMany(x => x.ListingDrafts).WithOne(x => x.ListingSourceConfig)
				.HasForeignKey(x => x.ListingSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<CampaignQuota>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_CampaignQuota_MaximumUnits",
				"[MaximumUnits] > 0"));
			entity.Property(x => x.Metric).HasConversion<string>().HasMaxLength(40);
			entity.Property(x => x.Window).HasConversion<string>().HasMaxLength(20);
			entity.HasIndex(x => new { x.SearchCampaignId, x.SearchSourceConfigId, x.Metric, x.Window }).IsUnique();
			entity.HasMany(x => x.Usages).WithOne(x => x.CampaignQuota).HasForeignKey(x => x.CampaignQuotaId);
		});

		modelBuilder.Entity<CampaignQuotaUsage>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_CampaignQuotaUsage_UnitsConsumed",
				"[UnitsConsumed] >= 0"));
			entity.HasIndex(x => new { x.CampaignQuotaId, x.WindowStartsAt }).IsUnique();
			entity.Property(x => x.RowVersion).IsRowVersion();
		});

		modelBuilder.Entity<DiscoveredListing>(entity =>
		{
			entity.Property(x => x.ListingUrl).HasMaxLength(2048).IsRequired();
			entity.Property(x => x.RawTitle).HasMaxLength(300).IsRequired();
			entity.Property(x => x.AskingPrice).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.TotalEstimatedResaleValue).HasPrecision(18, 2);
			entity.HasIndex(x => new { x.SearchSourceConfigId, x.ExternalListingId })
				.IsUnique()
				.HasFilter("[ExternalListingId] IS NOT NULL");
			entity.HasIndex(x => new { x.SearchCampaignId, x.Status, x.DiscoveredAt });
			entity.HasMany(x => x.StatusHistory).WithOne(x => x.DiscoveredListing)
				.HasForeignKey(x => x.DiscoveredListingId);
			entity.HasMany(x => x.ProcessingRuns).WithOne(x => x.DiscoveredListing)
				.HasForeignKey(x => x.DiscoveredListingId);
			entity.HasMany(x => x.Media).WithOne(x => x.DiscoveredListing)
				.HasForeignKey(x => x.DiscoveredListingId);
			entity.HasMany(x => x.ItemizedProducts).WithOne(x => x.DiscoveredListing)
				.HasForeignKey(x => x.DiscoveredListingId);
			entity.HasMany(x => x.Valuations).WithOne(x => x.DiscoveredListing)
				.HasForeignKey(x => x.DiscoveredListingId);
			entity.HasMany(x => x.ListingDrafts).WithOne(x => x.DiscoveredListing)
				.HasForeignKey(x => x.DiscoveredListingId);
			entity.HasOne(x => x.CraigslistDetails).WithOne(x => x.DiscoveredListing)
				.HasForeignKey<CraigslistListingDetails>(x => x.DiscoveredListingId);
			entity.HasOne(x => x.EbayDetails).WithOne(x => x.DiscoveredListing)
				.HasForeignKey<EbayListingDetails>(x => x.DiscoveredListingId);
		});

		modelBuilder.Entity<ListingStatusHistory>(entity =>
		{
			entity.Property(x => x.PreviousStatus).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Reason).HasMaxLength(1000);
			entity.HasIndex(x => new { x.DiscoveredListingId, x.ChangedAt });
		});

		modelBuilder.Entity<ListingProcessingRun>(entity =>
		{
			entity.Property(x => x.Stage).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.ModelName).HasMaxLength(100);
			entity.Property(x => x.FailureReason).HasMaxLength(2000);
			entity.HasIndex(x => new { x.DiscoveredListingId, x.Stage, x.Attempt });
		});

		modelBuilder.Entity<ListingMedia>(entity =>
		{
			entity.Property(x => x.ImageUrl).HasMaxLength(2048).IsRequired();
			entity.Property(x => x.MediaType).HasMaxLength(30).IsRequired();
		});

		modelBuilder.Entity<ItemizedProduct>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint("CK_ItemizedProduct_Quantity", "[Quantity] > 0");
				table.HasCheckConstraint(
					"CK_ItemizedProduct_IdentificationConfidence",
					"[IdentificationConfidence] >= 0 AND [IdentificationConfidence] <= 1");
				table.HasCheckConstraint(
					"CK_ItemizedProduct_Cost",
					"([BaselineMaxPurchasePriceSnapshot] IS NULL OR [BaselineMaxPurchasePriceSnapshot] >= 0) AND " +
					"[LotCostAdjustmentFactor] >= 0 AND [LotCostAdjustmentFactor] <= 1 AND " +
					"([EstimatedUnitCost] IS NULL OR [EstimatedUnitCost] >= 0)");
			});
			entity.Property(x => x.GuessedProductName).HasMaxLength(200).IsRequired();
			entity.Property(x => x.GuessedBrandOrModel).HasMaxLength(100);
			entity.Property(x => x.IdentificationConfidence).HasPrecision(5, 4);
			entity.Property(x => x.EstimatedUnitResaleValue).HasPrecision(18, 2);
			entity.Property(x => x.BaselineMaxPurchasePriceSnapshot).HasPrecision(18, 2);
			entity.Property(x => x.LotCostAdjustmentFactor).HasPrecision(9, 4);
			entity.Property(x => x.EstimatedUnitCost).HasPrecision(18, 2);
			entity.HasAlternateKey(x => new { x.Id, x.InventoryProductId });
			entity.HasMany(x => x.MarketComparables).WithOne(x => x.ItemizedProduct)
				.HasForeignKey(x => x.ItemizedProductId);
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.MatchedListings)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.ParentItemizedProduct).WithMany(x => x.Components)
				.HasForeignKey(x => x.ParentItemizedProductId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<CraigslistListingDetails>(entity =>
		{
			entity.HasIndex(x => x.ExternalListingId).IsUnique();
			entity.Property(x => x.Location).HasMaxLength(250);
		});

		modelBuilder.Entity<EbayListingDetails>(entity =>
		{
			entity.HasIndex(x => x.EbayItemId).IsUnique();
			entity.Property(x => x.Condition).HasMaxLength(100);
			entity.Property(x => x.ShippingPrice).HasPrecision(18, 2);
			entity.Property(x => x.SellerFeedbackScore).HasPrecision(5, 2);
		});

		modelBuilder.Entity<MarketComparable>(entity =>
		{
			entity.Property(x => x.SourcePlatform).HasMaxLength(50).IsRequired();
			entity.Property(x => x.ListingUrl).HasMaxLength(2048).IsRequired();
			entity.Property(x => x.Title).HasMaxLength(300).IsRequired();
			entity.Property(x => x.Price).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Condition).HasMaxLength(100);
			entity.HasIndex(x => new { x.ItemizedProductId, x.ObservedAt });
			entity.HasIndex(x => new { x.ComparisonSourceConfigId, x.ExternalListingId })
				.IsUnique()
				.HasFilter("[ExternalListingId] IS NOT NULL");
		});

		modelBuilder.Entity<ListingValuation>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_ListingValuation_Confidence",
				"[Confidence] >= 0 AND [Confidence] <= 1"));
			entity.Property(x => x.EstimatedResaleValue).HasPrecision(18, 2);
			entity.Property(x => x.Confidence).HasPrecision(5, 4);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.HasIndex(x => new { x.DiscoveredListingId, x.EstimatedAt });
			entity.HasMany(x => x.Evidence).WithOne(x => x.ListingValuation)
				.HasForeignKey(x => x.ListingValuationId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<ListingValuationEvidence>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint(
					"CK_ListingValuationEvidence_Source",
					"([SourceType] = 'OwnedInventory' AND [InventoryProductId] IS NOT NULL AND [ComparisonSourceConfigId] IS NULL) OR " +
					"([SourceType] = 'ExternalMarket' AND [ComparisonSourceConfigId] IS NOT NULL AND [InventoryProductId] IS NULL)");
				table.HasCheckConstraint(
					"CK_ListingValuationEvidence_SampleCount",
					"[SampleCount] > 0");
			});
			entity.Property(x => x.SourceType).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Price).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Context).HasMaxLength(2000);
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.ValuationEvidence)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.ComparisonSourceConfig).WithMany(x => x.ListingValuationEvidence)
				.HasForeignKey(x => x.ComparisonSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.ItemizedProduct).WithMany(x => x.ValuationEvidence)
				.HasForeignKey(x => x.ItemizedProductId)
				.OnDelete(DeleteBehavior.SetNull);
			entity.HasIndex(x => new { x.ListingValuationId, x.ItemizedProductId, x.SourceType });
		});

		modelBuilder.Entity<MarketplaceListingDraft>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_MarketplaceListingDraft_Quantity",
				"[Quantity] > 0"));
			entity.Property(x => x.Marketplace).HasMaxLength(50).IsRequired();
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.Title).HasMaxLength(80);
			entity.Property(x => x.AskingPrice).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.HasIndex(x => new { x.DiscoveredListingId, x.Marketplace, x.CreatedAt });
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.ListingDrafts)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.Lines).WithOne(x => x.MarketplaceListingDraft)
				.HasForeignKey(x => x.MarketplaceListingDraftId);
		});

		modelBuilder.Entity<MarketplaceListingDraftLine>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_MarketplaceListingDraftLine_QuantityPerListing",
				"[QuantityPerListing] > 0"));
			entity.HasIndex(x => new { x.MarketplaceListingDraftId, x.InventoryStockItemId }).IsUnique();
			entity.HasOne(x => x.InventoryProduct).WithMany()
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.InventoryStockItem).WithMany()
				.HasForeignKey(x => new { x.InventoryStockItemId, x.InventoryProductId })
				.HasPrincipalKey(x => new { x.Id, x.InventoryProductId })
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<InventoryProduct>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint(
					"CK_InventoryProduct_Prices",
					"[Price] >= 0 AND [BaselineMaxPurchasePrice] >= 0");
				table.HasCheckConstraint(
					"CK_InventoryProduct_LearnedProfitMargin",
					"[LearnedProfitMargin] IS NULL OR ([LearnedProfitMargin] >= 0 AND [LearnedProfitMargin] <= 1)");
				table.HasCheckConstraint(
					"CK_InventoryProduct_Weight",
					"([UnitWeight] IS NULL AND [WeightUnit] IS NULL) OR ([UnitWeight] > 0 AND [WeightUnit] IS NOT NULL)");
			});
			entity.Property(x => x.ProductNumber).HasMaxLength(100).IsRequired();
			entity.Property(x => x.Description).IsRequired();
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Price).HasPrecision(18, 2);
			entity.Property(x => x.BaselineMaxPurchasePrice).HasPrecision(18, 2);
			entity.Property(x => x.LearnedProfitMargin).HasPrecision(9, 4);
			entity.Property(x => x.UnitWeight).HasPrecision(10, 3);
			entity.Property(x => x.WeightUnit).HasConversion<string>().HasMaxLength(20);
			entity.HasIndex(x => x.ProductNumber).IsUnique();
		});

		modelBuilder.Entity<ProductComponent>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_ProductComponent_Quantity",
				"[QuantityPerProduct] > 0 AND [ProductId] <> [ComponentProductId]"));
			entity.HasKey(x => new { x.ProductId, x.ComponentProductId });
			entity.HasOne(x => x.Product).WithMany(x => x.Components)
				.HasForeignKey(x => x.ProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.ComponentProduct).WithMany(x => x.PartOfProducts)
				.HasForeignKey(x => x.ComponentProductId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<ProductImage>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint(
					"CK_ProductImage_KindAndRun",
					"([Kind] = 'Sourced' AND [ProductImageGenerationRunId] IS NULL AND [ApprovalStatus] = 'NotRequired') OR " +
					"([Kind] = 'Generated' AND [ProductImageGenerationRunId] IS NOT NULL AND [ApprovalStatus] <> 'NotRequired')");
				table.HasCheckConstraint(
					"CK_ProductImage_Review",
					"[ApprovalStatus] NOT IN ('Approved', 'Rejected') OR ([ReviewedBy] IS NOT NULL AND [ReviewedAt] IS NOT NULL)");
			});
			entity.Property(x => x.Kind).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.ApprovalStatus).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.ImageUrl).HasMaxLength(2048).IsRequired();
			entity.Property(x => x.ModelName).HasMaxLength(200);
			entity.Property(x => x.ReviewedBy).HasMaxLength(200);
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.Images)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.GenerationRun).WithMany(x => x.Images)
				.HasForeignKey(x => x.ProductImageGenerationRunId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<ProductImageGenerationRun>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_ProductImageGenerationRun_RequestedCount",
				"[RequestedImageCount] BETWEEN 1 AND 3"));
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.ModelName).HasMaxLength(200);
			entity.Property(x => x.FailureReason).HasMaxLength(2000);
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.ImageGenerationRuns)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasIndex(x => new { x.InventoryProductId, x.CreatedAt });
		});

		modelBuilder.Entity<ProductImageReference>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_ProductImageReference_DistinctImages",
				"[GeneratedImageId] <> [SourceImageId]"));
			entity.HasKey(x => new { x.GeneratedImageId, x.SourceImageId });
			entity.Property(x => x.RelevanceNotes).HasMaxLength(1000);
			entity.HasOne(x => x.GeneratedImage).WithMany(x => x.SourceReferences)
				.HasForeignKey(x => x.GeneratedImageId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.SourceImage).WithMany(x => x.ReferencedBy)
				.HasForeignKey(x => x.SourceImageId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<InventoryPricingAnalysis>(entity =>
		{
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.ModelName).HasMaxLength(100);
			entity.Property(x => x.FailureReason).HasMaxLength(2000);
			entity.HasMany(x => x.Proposals).WithOne(x => x.InventoryPricingAnalysis)
				.HasForeignKey(x => x.InventoryPricingAnalysisId);
		});

		modelBuilder.Entity<InventoryPriceUpdateProposal>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint(
					"CK_InventoryPriceUpdateProposal_Prices",
					"[CurrentPrice] >= 0 AND [ProposedPrice] >= 0");
				table.HasCheckConstraint(
					"CK_InventoryPriceUpdateProposal_Difference",
					"[DifferenceAmount] = [ProposedPrice] - [CurrentPrice]");
			});
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.ProductNumberSnapshot).HasMaxLength(100).IsRequired();
			entity.Property(x => x.DescriptionSnapshot).IsRequired();
			entity.Property(x => x.CurrentPrice).HasPrecision(18, 2);
			entity.Property(x => x.ProposedPrice).HasPrecision(18, 2);
			entity.Property(x => x.DifferenceAmount).HasPrecision(18, 2);
			entity.Property(x => x.DifferencePercent).HasPrecision(9, 4);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Reasoning).HasMaxLength(2000).IsRequired();
			entity.Property(x => x.ReviewedBy).HasMaxLength(200);
			entity.Property(x => x.ReviewNotes).HasMaxLength(2000);
			entity.HasIndex(x => new { x.InventoryPricingAnalysisId, x.InventoryProductId }).IsUnique();
			entity.HasIndex(x => new { x.Status, x.ProposedAt });
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.PriceUpdateProposals)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.Evidence).WithOne(x => x.Proposal)
				.HasForeignKey(x => x.InventoryPriceUpdateProposalId);
		});

		modelBuilder.Entity<InventoryPriceUpdateEvidence>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_InventoryPriceUpdateEvidence_SampleCount",
				"[SampleCount] > 0"));
			entity.Property(x => x.AveragePrice).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Summary).HasMaxLength(2000);
			entity.HasIndex(x => new { x.InventoryPriceUpdateProposalId, x.ComparisonSourceConfigId }).IsUnique();
		});

		modelBuilder.Entity<MonthlyPurchaseBudget>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_MonthlyPurchaseBudget_NonNegative",
				"[BudgetAmount] >= 0 AND [ReservedAmount] >= 0 AND [SpentAmount] >= 0"));
			entity.Property(x => x.Month).HasColumnType("date");
			entity.Property(x => x.BudgetAmount).HasPrecision(18, 2);
			entity.Property(x => x.ReservedAmount).HasPrecision(18, 2);
			entity.Property(x => x.SpentAmount).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.RowVersion).IsRowVersion();
			entity.HasIndex(x => x.Month).IsUnique();
			entity.HasMany(x => x.PurchaseOrders).WithOne(x => x.MonthlyPurchaseBudget)
				.HasForeignKey(x => x.MonthlyPurchaseBudgetId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<PurchaseOrder>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint(
					"CK_PurchaseOrder_NonNegativeAmounts",
					"[ItemSubtotal] >= 0 AND [EstimatedShippingCost] >= 0 AND " +
					"[EstimatedInsuranceCost] >= 0 AND [EstimatedTax] >= 0 AND [TotalAmount] >= 0");
				table.HasCheckConstraint(
					"CK_PurchaseOrder_TotalAmount",
					"[TotalAmount] = [ItemSubtotal] + [EstimatedShippingCost] + [EstimatedInsuranceCost] + [EstimatedTax]");
			});
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.ItemSubtotal).HasPrecision(18, 2);
			entity.Property(x => x.EstimatedShippingCost).HasPrecision(18, 2);
			entity.Property(x => x.EstimatedInsuranceCost).HasPrecision(18, 2);
			entity.Property(x => x.EstimatedTax).HasPrecision(18, 2);
			entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
			entity.HasIndex(x => new { x.DiscoveredListingId, x.Status });
			entity.HasOne(x => x.DiscoveredListing).WithMany(x => x.PurchaseOrders)
				.HasForeignKey(x => x.DiscoveredListingId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.PurchaseSourceConfig).WithMany(x => x.PurchaseOrders)
				.HasForeignKey(x => x.PurchaseSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.MonthlyPurchaseBudget).WithMany(x => x.PurchaseOrders)
				.HasForeignKey(x => x.MonthlyPurchaseBudgetId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.Lines).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId);
			entity.HasMany(x => x.Payments).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId);
			entity.HasMany(x => x.Steps).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId);
			entity.HasMany(x => x.Questions).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId);
			entity.HasMany(x => x.SellerInteractions).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.StatusHistory).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId);
			entity.HasMany(x => x.Shipments).WithOne(x => x.PurchaseOrder)
				.HasForeignKey(x => x.PurchaseOrderId);
			entity.HasOne(x => x.Intake).WithOne(x => x.PurchaseOrder)
				.HasForeignKey<PurchaseIntake>(x => x.PurchaseOrderId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.Offer).WithOne(x => x.PurchaseOrder)
				.HasForeignKey<PurchaseOffer>(x => x.PurchaseOrderId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<PurchaseOrderLine>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_PurchaseOrderLine_QuantityAndPrice",
				"[ExpectedQuantity] > 0 AND [AgreedUnitPrice] >= 0"));
			entity.Property(x => x.ProductNumberSnapshot).HasMaxLength(100);
			entity.Property(x => x.ProductDescriptionSnapshot).IsRequired();
			entity.Property(x => x.AgreedUnitPrice).HasPrecision(18, 2);
			entity.HasAlternateKey(x => new { x.Id, x.InventoryProductId });
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.PurchaseOrderLines)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.ItemizedProduct).WithMany()
				.HasForeignKey(x => new { x.ItemizedProductId, x.InventoryProductId })
				.HasPrincipalKey(x => new { x.Id, x.InventoryProductId })
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<PurchaseOrderPayment>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_PurchaseOrderPayment_Amount",
				"[Amount] > 0"));
			entity.Property(x => x.Amount).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.PaymentMethod).HasMaxLength(100);
			entity.Property(x => x.ExternalPaymentId).HasMaxLength(200);
			entity.HasIndex(x => new { x.PurchaseOrderId, x.PaidAt });
		});

		modelBuilder.Entity<PurchaseWorkflowStep>(entity =>
		{
			entity.Property(x => x.Step).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.Instructions).HasMaxLength(2000);
			entity.HasIndex(x => new { x.PurchaseOrderId, x.Sequence }).IsUnique();
		});

		modelBuilder.Entity<PurchaseQuestionTemplate>(entity =>
		{
			entity.Property(x => x.QuestionKey).HasMaxLength(100).IsRequired();
			entity.Property(x => x.QuestionText).HasMaxLength(1000).IsRequired();
			entity.Property(x => x.Step).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Channel).HasConversion<string>().HasMaxLength(30);
			entity.HasIndex(x => new { x.SourceProviderId, x.QuestionKey }).IsUnique();
			entity.HasData(
				new PurchaseQuestionTemplate
				{
					Id = 1,
					SourceProviderId = 1,
					QuestionKey = "condition-quality",
					QuestionText = "How would you describe the item's condition and quality?",
					Step = PurchaseWorkflowStepType.QualityAssessment,
					Channel = SellerInteractionChannel.MarketplaceMessaging,
					IsRequired = true,
					Sequence = 1,
					IsEnabled = true
				},
				new PurchaseQuestionTemplate
				{
					Id = 2,
					SourceProviderId = 1,
					QuestionKey = "known-issues",
					QuestionText = "Are there any known defects, missing parts, or functional issues?",
					Step = PurchaseWorkflowStepType.QualityAssessment,
					Channel = SellerInteractionChannel.MarketplaceMessaging,
					IsRequired = true,
					Sequence = 2,
					IsEnabled = true
				},
				new PurchaseQuestionTemplate
				{
					Id = 3,
					SourceProviderId = 1,
					QuestionKey = "included-items",
					QuestionText = "What accessories or other items are included?",
					Step = PurchaseWorkflowStepType.SellerFollowUp,
					Channel = SellerInteractionChannel.MarketplaceMessaging,
					IsRequired = false,
					Sequence = 3,
					IsEnabled = true
				},
				new PurchaseQuestionTemplate
				{
					Id = 4,
					SourceProviderId = 2,
					QuestionKey = "condition-quality",
					QuestionText = "How would you describe the overall condition and quality of the item or lot?",
					Step = PurchaseWorkflowStepType.QualityAssessment,
					Channel = SellerInteractionChannel.Email,
					IsRequired = true,
					Sequence = 1,
					IsEnabled = true
				},
				new PurchaseQuestionTemplate
				{
					Id = 5,
					SourceProviderId = 2,
					QuestionKey = "known-issues",
					QuestionText = "Are there any known defects, missing parts, or issues with the item or lot?",
					Step = PurchaseWorkflowStepType.QualityAssessment,
					Channel = SellerInteractionChannel.Email,
					IsRequired = true,
					Sequence = 2,
					IsEnabled = true
				},
				new PurchaseQuestionTemplate
				{
					Id = 6,
					SourceProviderId = 2,
					QuestionKey = "reason-for-sale",
					QuestionText = "Why are you selling the item or lot?",
					Step = PurchaseWorkflowStepType.SellerFollowUp,
					Channel = SellerInteractionChannel.Email,
					IsRequired = false,
					Sequence = 3,
					IsEnabled = true
				},
				new PurchaseQuestionTemplate
				{
					Id = 7,
					SourceProviderId = 2,
					QuestionKey = "included-items",
					QuestionText = "What items and accessories are included in the lot?",
					Step = PurchaseWorkflowStepType.SellerFollowUp,
					Channel = SellerInteractionChannel.Email,
					IsRequired = false,
					Sequence = 4,
					IsEnabled = true
				});
		});

		modelBuilder.Entity<PurchaseOrderQuestion>(entity =>
		{
			entity.Property(x => x.QuestionKeySnapshot).HasMaxLength(100).IsRequired();
			entity.Property(x => x.QuestionTextSnapshot).HasMaxLength(1000).IsRequired();
			entity.Property(x => x.Step).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Channel).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
			entity.HasOne(x => x.Template).WithMany()
				.HasForeignKey(x => x.PurchaseQuestionTemplateId)
				.OnDelete(DeleteBehavior.SetNull);
		});

		modelBuilder.Entity<SellerInteraction>(entity =>
		{
			entity.Property(x => x.Channel).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Direction).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.ExternalMessageId).HasMaxLength(200);
			entity.Property(x => x.Subject).HasMaxLength(500);
			entity.Property(x => x.Body).IsRequired();
			entity.HasIndex(x => new { x.PurchaseOrderId, x.OccurredAt });
			entity.HasOne(x => x.PurchaseOrderQuestion).WithMany()
				.HasForeignKey(x => x.PurchaseOrderQuestionId)
				.OnDelete(DeleteBehavior.SetNull);
		});

		modelBuilder.Entity<PurchaseOrderStatusHistory>(entity =>
		{
			entity.Property(x => x.PreviousStatus).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Reason).HasMaxLength(1000);
			entity.HasIndex(x => new { x.PurchaseOrderId, x.ChangedAt });
		});

		modelBuilder.Entity<PurchaseIntake>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_PurchaseIntake_FinalizedAndPaid",
				"[PurchasePaidAtSnapshot] >= [PurchaseFinalizedAtSnapshot]"));
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.HasIndex(x => x.PurchaseOrderId).IsUnique();
			entity.HasMany(x => x.Lines).WithOne(x => x.PurchaseIntake)
				.HasForeignKey(x => x.PurchaseIntakeId);
		});

		modelBuilder.Entity<PurchaseIntakeLine>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_PurchaseIntakeLine_Quantities",
				"[ExpectedQuantity] > 0 AND ([ReceivedQuantity] IS NULL OR [ReceivedQuantity] >= 0) AND " +
				"([InventoryStockItemId] IS NULL OR ([VerificationStatus] = 'Confirmed' AND [ReceivedQuantity] > 0))"));
			entity.Property(x => x.ExpectedDescriptionSnapshot).IsRequired();
			entity.Property(x => x.ReceivedProductNumber).HasMaxLength(100);
			entity.Property(x => x.VerificationStatus).HasConversion<string>().HasMaxLength(30);
			entity.HasIndex(x => x.PurchaseOrderLineId).IsUnique();
			entity.HasOne(x => x.PurchaseOrderLine).WithMany()
				.HasForeignKey(x => new { x.PurchaseOrderLineId, x.InventoryProductId })
				.HasPrincipalKey(x => new { x.Id, x.InventoryProductId })
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.PurchaseIntakeLines)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.ReceivedInventoryProduct).WithMany()
				.HasForeignKey(x => x.ReceivedInventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.InventoryStockItem).WithOne()
				.HasForeignKey<PurchaseIntakeLine>(x => new { x.InventoryStockItemId, x.ReceivedInventoryProductId })
				.HasPrincipalKey<InventoryStockItem>(x => new { x.Id, x.InventoryProductId })
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<PurchaseOffer>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_PurchaseOffer_CurrentRevisionNumber",
				"[CurrentRevisionNumber] >= 0"));
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.ExternalOfferId).HasMaxLength(200);
			entity.HasIndex(x => x.PurchaseOrderId).IsUnique();
			entity.HasMany(x => x.Revisions).WithOne(x => x.PurchaseOffer)
				.HasForeignKey(x => x.PurchaseOfferId);
		});

		modelBuilder.Entity<PurchaseOfferRevision>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint("CK_PurchaseOfferRevision_RevisionNumber", "[RevisionNumber] > 0");
				table.HasCheckConstraint("CK_PurchaseOfferRevision_Amount", "[OfferAmount] >= 0");
				table.HasCheckConstraint(
					"CK_PurchaseOfferRevision_Override",
					"[Action] <> 'UserOverride' OR ([Actor] = 'User' AND [BasedOnRevisionId] IS NOT NULL AND " +
					"[AiSuggestedAmount] IS NOT NULL AND [OverrideReason] IS NOT NULL)");
				table.HasCheckConstraint(
					"CK_PurchaseOfferRevision_AiSuggestion",
					"[Action] <> 'AiSuggested' OR " +
					"([Actor] = 'Ai' AND [AiSuggestedAmount] IS NOT NULL AND [OfferAmount] = [AiSuggestedAmount])");
				table.HasCheckConstraint(
					"CK_PurchaseOfferRevision_Decision",
					"[Action] NOT IN ('Approved', 'Rejected') OR " +
					"([Actor] = 'User' AND [DecisionBy] IS NOT NULL AND [DecidedAt] IS NOT NULL)");
				table.HasCheckConstraint(
					"CK_PurchaseOfferRevision_Submission",
					"[Action] <> 'Submitted' OR ([Actor] = 'System' AND [ExternalOfferId] IS NOT NULL)");
			});
			entity.Property(x => x.Action).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Actor).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.AiSuggestedAmount).HasPrecision(18, 2);
			entity.Property(x => x.OfferAmount).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.Reasoning).HasMaxLength(2000);
			entity.Property(x => x.OverrideReason).HasMaxLength(1000);
			entity.Property(x => x.DecisionBy).HasMaxLength(200);
			entity.Property(x => x.ExternalOfferId).HasMaxLength(200);
			entity.HasIndex(x => new { x.PurchaseOfferId, x.RevisionNumber }).IsUnique();
			entity.HasIndex(x => new { x.PurchaseOfferId, x.RecordedAt });
			entity.HasOne(x => x.BasedOnRevision).WithMany()
				.HasForeignKey(x => new { x.PurchaseOfferId, x.BasedOnRevisionId })
				.HasPrincipalKey(x => new { x.PurchaseOfferId, x.Id })
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<PurchaseShipment>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_PurchaseShipment_Weight",
				"[Weight] > 0"));
			entity.Property(x => x.ServiceCode).HasMaxLength(100);
			entity.Property(x => x.ProviderShipmentId).HasMaxLength(200);
			entity.Property(x => x.ProviderLabelId).HasMaxLength(200);
			entity.Property(x => x.TrackingNumber).HasMaxLength(200);
			entity.Property(x => x.WeightUnit).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.Property(x => x.QuotedCost).HasPrecision(18, 2);
			entity.Property(x => x.ActualCost).HasPrecision(18, 2);
			entity.Property(x => x.InsuranceCost).HasPrecision(18, 2);
			entity.Property(x => x.InsuredValue).HasPrecision(18, 2);
			entity.HasIndex(x => new { x.ShippingCarrierId, x.TrackingNumber });
			entity.HasIndex(x => new { x.ShippingCarrierId, x.ProviderLabelId });
		});

		modelBuilder.Entity<ShippingCarrier>(entity =>
		{
			entity.Property(x => x.Code).HasMaxLength(20).IsRequired();
			entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
			entity.HasIndex(x => x.Code).IsUnique();
			entity.HasData(
				new ShippingCarrier { Id = 1, Code = "usps", Name = "USPS", IsEnabled = true },
				new ShippingCarrier { Id = 2, Code = "ups", Name = "UPS", IsEnabled = true },
				new ShippingCarrier { Id = 3, Code = "fedex", Name = "FedEx", IsEnabled = true });
		});

		modelBuilder.Entity<InventoryStockItem>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint(
					"CK_InventoryStockItem_QuantityOnHand",
					"[QuantityOnHand] >= 0");
				table.HasCheckConstraint(
					"CK_InventoryStockItem_ListingReservation",
					"[QuantityReservedForListings] >= 0 AND [QuantityReservedForListings] <= [QuantityOnHand]");
			});
			entity.Property(x => x.ProductNumberSnapshot).HasMaxLength(100);
			entity.Property(x => x.DescriptionSnapshot).IsRequired();
			entity.Property(x => x.UnitPurchasePrice).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.HasOne(x => x.InventoryProduct).WithMany(x => x.StockItems)
				.HasForeignKey(x => x.InventoryProductId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasMany(x => x.Movements).WithOne(x => x.InventoryStockItem)
				.HasForeignKey(x => x.InventoryStockItemId);
		});

		modelBuilder.Entity<InventoryMovement>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_InventoryMovement_OriginAndDirection",
				"([Type] = 'PurchaseReceived' AND [QuantityChange] > 0 AND [PurchaseIntakeLineId] IS NOT NULL AND [InventorySaleLineId] IS NULL) OR " +
				"([Type] = 'SaleCompleted' AND [QuantityChange] < 0 AND [InventorySaleLineId] IS NOT NULL AND [PurchaseIntakeLineId] IS NULL)"));
			entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
			entity.HasIndex(x => x.PurchaseIntakeLineId).IsUnique().HasFilter("[PurchaseIntakeLineId] IS NOT NULL");
			entity.HasIndex(x => x.InventorySaleLineId).IsUnique().HasFilter("[InventorySaleLineId] IS NOT NULL");
			entity.HasOne(x => x.PurchaseIntakeLine).WithMany()
				.HasForeignKey(x => x.PurchaseIntakeLineId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.InventorySaleLine).WithMany(x => x.Movements)
				.HasForeignKey(x => x.InventorySaleLineId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<InventorySale>(entity =>
		{
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
			entity.Property(x => x.ExternalSaleId).HasMaxLength(200);
			entity.Property(x => x.GrossAmount).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.HasIndex(x => new { x.ListingSourceConfigId, x.ExternalSaleId })
				.IsUnique()
				.HasFilter("[ExternalSaleId] IS NOT NULL");
			entity.HasOne(x => x.ListingSourceConfig).WithMany()
				.HasForeignKey(x => x.ListingSourceConfigId)
				.OnDelete(DeleteBehavior.Restrict);
			entity.HasOne(x => x.MarketplaceListingDraft).WithMany()
				.HasForeignKey(x => x.MarketplaceListingDraftId)
				.OnDelete(DeleteBehavior.SetNull);
			entity.HasMany(x => x.Lines).WithOne(x => x.InventorySale)
				.HasForeignKey(x => x.InventorySaleId);
			entity.HasMany(x => x.Receivables).WithOne(x => x.InventorySale)
				.HasForeignKey(x => x.InventorySaleId);
		});

		modelBuilder.Entity<InventorySaleLine>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_InventorySaleLine_QuantityAndPrice",
				"[Quantity] > 0 AND [UnitSalePrice] >= 0"));
			entity.Property(x => x.UnitSalePrice).HasPrecision(18, 2);
			entity.HasOne(x => x.InventoryStockItem).WithMany()
				.HasForeignKey(x => x.InventoryStockItemId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<Receivable>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_Receivable_AmountDue",
				"[AmountDue] > 0"));
			entity.Property(x => x.AmountDue).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.HasIndex(x => x.InventorySaleId).IsUnique();
			entity.HasMany(x => x.Applications).WithOne(x => x.Receivable)
				.HasForeignKey(x => x.ReceivableId);
		});

		modelBuilder.Entity<ReceivablePayment>(entity =>
		{
			entity.ToTable(table => table.HasCheckConstraint(
				"CK_ReceivablePayment_Amount",
				"[Amount] > 0"));
			entity.Property(x => x.ExternalPaymentId).HasMaxLength(200);
			entity.Property(x => x.Amount).HasPrecision(18, 2);
			entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
			entity.HasIndex(x => new { x.SourceProviderId, x.ExternalPaymentId })
				.IsUnique()
				.HasFilter("[ExternalPaymentId] IS NOT NULL");
			entity.HasMany(x => x.Applications).WithOne(x => x.ReceivablePayment)
				.HasForeignKey(x => x.ReceivablePaymentId);
		});

		modelBuilder.Entity<ReceivableApplication>(entity =>
		{
			entity.ToTable(table =>
			{
				table.HasCheckConstraint("CK_ReceivableApplication_Amount", "[Amount] > 0");
				table.HasCheckConstraint(
					"CK_ReceivableApplication_ApprovalState",
					"([Status] = 'PendingApproval' AND [DecisionBy] IS NULL AND [DecidedAt] IS NULL AND [AppliedAt] IS NULL) OR " +
					"([Status] IN ('Approved', 'Rejected') AND [DecisionBy] IS NOT NULL AND [DecidedAt] IS NOT NULL AND [AppliedAt] IS NULL) OR " +
					"([Status] = 'Applied' AND [DecisionBy] IS NOT NULL AND [DecidedAt] IS NOT NULL AND [AppliedAt] IS NOT NULL)");
			});
			entity.Property(x => x.Amount).HasPrecision(18, 2);
			entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
			entity.Property(x => x.Reasoning).HasMaxLength(2000).IsRequired();
			entity.Property(x => x.DecisionBy).HasMaxLength(200);
			entity.Property(x => x.DecisionNotes).HasMaxLength(1000);
			entity.HasOne(x => x.InventorySaleLine).WithMany()
				.HasForeignKey(x => x.InventorySaleLineId)
				.OnDelete(DeleteBehavior.Restrict);
		});
	}
}