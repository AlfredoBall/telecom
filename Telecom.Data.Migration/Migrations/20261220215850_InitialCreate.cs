using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Telecom.Data.Migration.Migrations;

/// <inheritdoc />
public partial class _20261220215850_InitialCreate : Microsoft.EntityFrameworkCore.Migrations.Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InventoryPricingAnalyses",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                FailureReason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryPricingAnalyses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "InventoryProducts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                BaselineMaxPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                LearnedProfitMargin = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                UnitWeight = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                WeightUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                IsIndividuallyListable = table.Column<bool>(type: "bit", nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryProducts", x => x.Id);
                table.CheckConstraint("CK_InventoryProduct_LearnedProfitMargin", "[LearnedProfitMargin] IS NULL OR ([LearnedProfitMargin] >= 0 AND [LearnedProfitMargin] <= 1)");
                table.CheckConstraint("CK_InventoryProduct_Prices", "[Price] >= 0 AND [BaselineMaxPurchasePrice] >= 0");
                table.CheckConstraint("CK_InventoryProduct_Weight", "([UnitWeight] IS NULL AND [WeightUnit] IS NULL) OR ([UnitWeight] > 0 AND [WeightUnit] IS NOT NULL)");
            });

        migrationBuilder.CreateTable(
            name: "MonthlyPurchaseBudgets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Month = table.Column<DateTime>(type: "date", nullable: false),
                BudgetAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                ReservedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                SpentAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MonthlyPurchaseBudgets", x => x.Id);
                table.CheckConstraint("CK_MonthlyPurchaseBudget_NonNegative", "[BudgetAmount] >= 0 AND [ReservedAmount] >= 0 AND [SpentAmount] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "SearchCampaigns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DiscoveryInstructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                GlobalValuationPrompt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MinimumTargetMargin = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SearchCampaigns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ShippingCarriers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShippingCarriers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SourceProviders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                WebsiteUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SourceProviders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "InventoryPriceUpdateProposals",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryPricingAnalysisId = table.Column<int>(type: "int", nullable: false),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ProductNumberSnapshot = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DescriptionSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CurrentPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                ProposedPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                DifferenceAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                DifferencePercent = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                Reasoning = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ProposedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ReviewedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ReviewNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryPriceUpdateProposals", x => x.Id);
                table.CheckConstraint("CK_InventoryPriceUpdateProposal_Difference", "[DifferenceAmount] = [ProposedPrice] - [CurrentPrice]");
                table.CheckConstraint("CK_InventoryPriceUpdateProposal_Prices", "[CurrentPrice] >= 0 AND [ProposedPrice] >= 0");
                table.ForeignKey(
                    name: "FK_InventoryPriceUpdateProposals_InventoryPricingAnalyses_InventoryPricingAnalysisId",
                    column: x => x.InventoryPricingAnalysisId,
                    principalTable: "InventoryPricingAnalyses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InventoryPriceUpdateProposals_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryStockItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ProductNumberSnapshot = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                DescriptionSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                QuantityOnHand = table.Column<int>(type: "int", nullable: false),
                QuantityReservedForListings = table.Column<int>(type: "int", nullable: false),
                UnitPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryStockItems", x => x.Id);
                table.UniqueConstraint("AK_InventoryStockItems_Id_InventoryProductId", x => new { x.Id, x.InventoryProductId });
                table.CheckConstraint("CK_InventoryStockItem_ListingReservation", "[QuantityReservedForListings] >= 0 AND [QuantityReservedForListings] <= [QuantityOnHand]");
                table.CheckConstraint("CK_InventoryStockItem_QuantityOnHand", "[QuantityOnHand] >= 0");
                table.ForeignKey(
                    name: "FK_InventoryStockItems_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProductComponents",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false),
                ComponentProductId = table.Column<int>(type: "int", nullable: false),
                QuantityPerProduct = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductComponents", x => new { x.ProductId, x.ComponentProductId });
                table.CheckConstraint("CK_ProductComponent_Quantity", "[QuantityPerProduct] > 0 AND [ProductId] <> [ComponentProductId]");
                table.ForeignKey(
                    name: "FK_ProductComponents_InventoryProducts_ComponentProductId",
                    column: x => x.ComponentProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ProductComponents_InventoryProducts_ProductId",
                    column: x => x.ProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProductImageGenerationRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                RequestedImageCount = table.Column<int>(type: "int", nullable: false),
                ModelName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                InventorySnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                FailureReason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductImageGenerationRuns", x => x.Id);
                table.CheckConstraint("CK_ProductImageGenerationRun_RequestedCount", "[RequestedImageCount] BETWEEN 1 AND 3");
                table.ForeignKey(
                    name: "FK_ProductImageGenerationRuns_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SearchTargets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                FuzzyQuery = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                SearchInstructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsPartOrComponent = table.Column<bool>(type: "bit", nullable: false),
                EstimatedResaleValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SearchTargets", x => x.Id);
                table.ForeignKey(
                    name: "FK_SearchTargets_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ComparisonSourceConfigs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceProviderId = table.Column<int>(type: "int", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                ComparisonInstructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComparisonSourceConfigs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ComparisonSourceConfigs_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingSourceConfigs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceProviderId = table.Column<int>(type: "int", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                ListingInstructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingSourceConfigs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingSourceConfigs_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseQuestionTemplates",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceProviderId = table.Column<int>(type: "int", nullable: false),
                QuestionKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                QuestionText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Step = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Channel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                IsRequired = table.Column<bool>(type: "bit", nullable: false),
                Sequence = table.Column<int>(type: "int", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseQuestionTemplates", x => x.Id);
                table.ForeignKey(
                    name: "FK_PurchaseQuestionTemplates_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseSourceConfigs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceProviderId = table.Column<int>(type: "int", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                PurchaseInstructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseSourceConfigs", x => x.Id);
                table.ForeignKey(
                    name: "FK_PurchaseSourceConfigs_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReceivablePayments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceProviderId = table.Column<int>(type: "int", nullable: true),
                ExternalPaymentId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReceivablePayments", x => x.Id);
                table.CheckConstraint("CK_ReceivablePayment_Amount", "[Amount] > 0");
                table.ForeignKey(
                    name: "FK_ReceivablePayments_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "SearchSourceConfigs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                SourceProviderId = table.Column<int>(type: "int", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                SearchEndpoint = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                SearchInstructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SearchSourceConfigs", x => x.Id);
                table.ForeignKey(
                    name: "FK_SearchSourceConfigs_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SearchSourceConfigs_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductImages",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ProductImageGenerationRunId = table.Column<int>(type: "int", nullable: true),
                Kind = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                ApprovalStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                ModelName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Prompt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReviewNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ReviewedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductImages", x => x.Id);
                table.CheckConstraint("CK_ProductImage_KindAndRun", "([Kind] = 'Sourced' AND [ProductImageGenerationRunId] IS NULL AND [ApprovalStatus] = 'NotRequired') OR ([Kind] = 'Generated' AND [ProductImageGenerationRunId] IS NOT NULL AND [ApprovalStatus] <> 'NotRequired')");
                table.CheckConstraint("CK_ProductImage_Review", "[ApprovalStatus] NOT IN ('Approved', 'Rejected') OR ([ReviewedBy] IS NOT NULL AND [ReviewedAt] IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_ProductImages_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ProductImages_ProductImageGenerationRuns_ProductImageGenerationRunId",
                    column: x => x.ProductImageGenerationRunId,
                    principalTable: "ProductImageGenerationRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryPriceUpdateEvidence",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryPriceUpdateProposalId = table.Column<int>(type: "int", nullable: false),
                ComparisonSourceConfigId = table.Column<int>(type: "int", nullable: false),
                AveragePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                SampleCount = table.Column<int>(type: "int", nullable: false),
                ObservedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Summary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryPriceUpdateEvidence", x => x.Id);
                table.CheckConstraint("CK_InventoryPriceUpdateEvidence_SampleCount", "[SampleCount] > 0");
                table.ForeignKey(
                    name: "FK_InventoryPriceUpdateEvidence_ComparisonSourceConfigs_ComparisonSourceConfigId",
                    column: x => x.ComparisonSourceConfigId,
                    principalTable: "ComparisonSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryPriceUpdateEvidence_InventoryPriceUpdateProposals_InventoryPriceUpdateProposalId",
                    column: x => x.InventoryPriceUpdateProposalId,
                    principalTable: "InventoryPriceUpdateProposals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CampaignQuotas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                SearchSourceConfigId = table.Column<int>(type: "int", nullable: true),
                Metric = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Window = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                MaximumUnits = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignQuotas", x => x.Id);
                table.CheckConstraint("CK_CampaignQuota_MaximumUnits", "[MaximumUnits] > 0");
                table.ForeignKey(
                    name: "FK_CampaignQuotas_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignQuotas_SearchSourceConfigs_SearchSourceConfigId",
                    column: x => x.SearchSourceConfigId,
                    principalTable: "SearchSourceConfigs",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "DiscoveredListings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                SearchSourceConfigId = table.Column<int>(type: "int", nullable: false),
                ListingUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                ExternalListingId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                RawTitle = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                RawDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                AskingPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                PostedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                EndsAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                StatusChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                SellerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                ContactEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                ContactPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                DirectMessageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeemedValuable = table.Column<bool>(type: "bit", nullable: false),
                AiValuationReasoning = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TotalEstimatedResaleValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                DiscoveredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiscoveredListings", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiscoveredListings_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DiscoveredListings_SearchSourceConfigs_SearchSourceConfigId",
                    column: x => x.SearchSourceConfigId,
                    principalTable: "SearchSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProductImageReferences",
            columns: table => new
            {
                GeneratedImageId = table.Column<int>(type: "int", nullable: false),
                SourceImageId = table.Column<int>(type: "int", nullable: false),
                RelevanceNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductImageReferences", x => new { x.GeneratedImageId, x.SourceImageId });
                table.CheckConstraint("CK_ProductImageReference_DistinctImages", "[GeneratedImageId] <> [SourceImageId]");
                table.ForeignKey(
                    name: "FK_ProductImageReferences_ProductImages_GeneratedImageId",
                    column: x => x.GeneratedImageId,
                    principalTable: "ProductImages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ProductImageReferences_ProductImages_SourceImageId",
                    column: x => x.SourceImageId,
                    principalTable: "ProductImages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CampaignQuotaUsages",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CampaignQuotaId = table.Column<int>(type: "int", nullable: false),
                WindowStartsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UnitsConsumed = table.Column<int>(type: "int", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignQuotaUsages", x => x.Id);
                table.CheckConstraint("CK_CampaignQuotaUsage_UnitsConsumed", "[UnitsConsumed] >= 0");
                table.ForeignKey(
                    name: "FK_CampaignQuotaUsages_CampaignQuotas_CampaignQuotaId",
                    column: x => x.CampaignQuotaId,
                    principalTable: "CampaignQuotas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CraigslistListingDetails",
            columns: table => new
            {
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                ExternalListingId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Location = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                IsNegotiable = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CraigslistListingDetails", x => x.DiscoveredListingId);
                table.ForeignKey(
                    name: "FK_CraigslistListingDetails_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EbayListingDetails",
            columns: table => new
            {
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                EbayItemId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Condition = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ShippingPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                SellerFeedbackScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                IsAuction = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EbayListingDetails", x => x.DiscoveredListingId);
                table.ForeignKey(
                    name: "FK_EbayListingDetails_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingMedia",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                MediaType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VisionAnalysisSummary = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingMedia", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingMedia_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingProcessingRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                Stage = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Attempt = table.Column<int>(type: "int", nullable: false),
                ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                InputSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OutputSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FailureReason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingProcessingRuns", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingProcessingRuns_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingStatusHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                PreviousStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingStatusHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingStatusHistory_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingValuations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                EstimatedResaleValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Confidence = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                Reasoning = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EstimatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingValuations", x => x.Id);
                table.CheckConstraint("CK_ListingValuation_Confidence", "[Confidence] >= 0 AND [Confidence] <= 1");
                table.ForeignKey(
                    name: "FK_ListingValuations_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MarketplaceListingDrafts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: true),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ListingSourceConfigId = table.Column<int>(type: "int", nullable: false),
                Marketplace = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AskingPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                PublishedUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MarketplaceListingDrafts", x => x.Id);
                table.CheckConstraint("CK_MarketplaceListingDraft_Quantity", "[Quantity] > 0");
                table.ForeignKey(
                    name: "FK_MarketplaceListingDrafts_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_MarketplaceListingDrafts_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MarketplaceListingDrafts_ListingSourceConfigs_ListingSourceConfigId",
                    column: x => x.ListingSourceConfigId,
                    principalTable: "ListingSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOrders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                PurchaseSourceConfigId = table.Column<int>(type: "int", nullable: false),
                MonthlyPurchaseBudgetId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                ItemSubtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                EstimatedShippingCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                EstimatedInsuranceCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                EstimatedTax = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                FinalizedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOrders", x => x.Id);
                table.CheckConstraint("CK_PurchaseOrder_NonNegativeAmounts", "[ItemSubtotal] >= 0 AND [EstimatedShippingCost] >= 0 AND [EstimatedInsuranceCost] >= 0 AND [EstimatedTax] >= 0 AND [TotalAmount] >= 0");
                table.CheckConstraint("CK_PurchaseOrder_TotalAmount", "[TotalAmount] = [ItemSubtotal] + [EstimatedShippingCost] + [EstimatedInsuranceCost] + [EstimatedTax]");
                table.ForeignKey(
                    name: "FK_PurchaseOrders_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseOrders_MonthlyPurchaseBudgets_MonthlyPurchaseBudgetId",
                    column: x => x.MonthlyPurchaseBudgetId,
                    principalTable: "MonthlyPurchaseBudgets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseOrders_PurchaseSourceConfigs_PurchaseSourceConfigId",
                    column: x => x.PurchaseSourceConfigId,
                    principalTable: "PurchaseSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ItemizedProducts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiscoveredListingId = table.Column<int>(type: "int", nullable: false),
                ListingMediaId = table.Column<int>(type: "int", nullable: true),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ParentItemizedProductId = table.Column<int>(type: "int", nullable: true),
                GuessedProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                GuessedBrandOrModel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Quantity = table.Column<int>(type: "int", nullable: false),
                IdentificationConfidence = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                InferredFromImage = table.Column<bool>(type: "bit", nullable: false),
                EstimatedUnitResaleValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                BaselineMaxPurchasePriceSnapshot = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                LotCostAdjustmentFactor = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                EstimatedUnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                IsPricedSeparately = table.Column<bool>(type: "bit", nullable: false),
                IsCompleteProduct = table.Column<bool>(type: "bit", nullable: true),
                ConditionNotes = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ItemizedProducts", x => x.Id);
                table.UniqueConstraint("AK_ItemizedProducts_Id_InventoryProductId", x => new { x.Id, x.InventoryProductId });
                table.CheckConstraint("CK_ItemizedProduct_Cost", "([BaselineMaxPurchasePriceSnapshot] IS NULL OR [BaselineMaxPurchasePriceSnapshot] >= 0) AND [LotCostAdjustmentFactor] >= 0 AND [LotCostAdjustmentFactor] <= 1 AND ([EstimatedUnitCost] IS NULL OR [EstimatedUnitCost] >= 0)");
                table.CheckConstraint("CK_ItemizedProduct_IdentificationConfidence", "[IdentificationConfidence] >= 0 AND [IdentificationConfidence] <= 1");
                table.CheckConstraint("CK_ItemizedProduct_Quantity", "[Quantity] > 0");
                table.ForeignKey(
                    name: "FK_ItemizedProducts_DiscoveredListings_DiscoveredListingId",
                    column: x => x.DiscoveredListingId,
                    principalTable: "DiscoveredListings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ItemizedProducts_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ItemizedProducts_ItemizedProducts_ParentItemizedProductId",
                    column: x => x.ParentItemizedProductId,
                    principalTable: "ItemizedProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ItemizedProducts_ListingMedia_ListingMediaId",
                    column: x => x.ListingMediaId,
                    principalTable: "ListingMedia",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "InventorySales",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ListingSourceConfigId = table.Column<int>(type: "int", nullable: false),
                MarketplaceListingDraftId = table.Column<int>(type: "int", nullable: true),
                ExternalSaleId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                GrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                SoldAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventorySales", x => x.Id);
                table.ForeignKey(
                    name: "FK_InventorySales_ListingSourceConfigs_ListingSourceConfigId",
                    column: x => x.ListingSourceConfigId,
                    principalTable: "ListingSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventorySales_MarketplaceListingDrafts_MarketplaceListingDraftId",
                    column: x => x.MarketplaceListingDraftId,
                    principalTable: "MarketplaceListingDrafts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "MarketplaceListingDraftLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MarketplaceListingDraftId = table.Column<int>(type: "int", nullable: false),
                InventoryStockItemId = table.Column<int>(type: "int", nullable: false),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                QuantityPerListing = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MarketplaceListingDraftLines", x => x.Id);
                table.CheckConstraint("CK_MarketplaceListingDraftLine_QuantityPerListing", "[QuantityPerListing] > 0");
                table.ForeignKey(
                    name: "FK_MarketplaceListingDraftLines_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MarketplaceListingDraftLines_InventoryStockItems_InventoryStockItemId_InventoryProductId",
                    columns: x => new { x.InventoryStockItemId, x.InventoryProductId },
                    principalTable: "InventoryStockItems",
                    principalColumns: new[] { "Id", "InventoryProductId" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MarketplaceListingDraftLines_MarketplaceListingDrafts_MarketplaceListingDraftId",
                    column: x => x.MarketplaceListingDraftId,
                    principalTable: "MarketplaceListingDrafts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseIntakes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                PurchaseFinalizedAtSnapshot = table.Column<DateTime>(type: "datetime2", nullable: false),
                PurchasePaidAtSnapshot = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseIntakes", x => x.Id);
                table.CheckConstraint("CK_PurchaseIntake_FinalizedAndPaid", "[PurchasePaidAtSnapshot] >= [PurchaseFinalizedAtSnapshot]");
                table.ForeignKey(
                    name: "FK_PurchaseIntakes_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOffers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CurrentRevisionNumber = table.Column<int>(type: "int", nullable: false),
                ExternalOfferId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOffers", x => x.Id);
                table.CheckConstraint("CK_PurchaseOffer_CurrentRevisionNumber", "[CurrentRevisionNumber] >= 0");
                table.ForeignKey(
                    name: "FK_PurchaseOffers_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOrderPayments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ExternalPaymentId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOrderPayments", x => x.Id);
                table.CheckConstraint("CK_PurchaseOrderPayment_Amount", "[Amount] > 0");
                table.ForeignKey(
                    name: "FK_PurchaseOrderPayments_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOrderQuestions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                PurchaseQuestionTemplateId = table.Column<int>(type: "int", nullable: true),
                QuestionKeySnapshot = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                QuestionTextSnapshot = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Step = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Channel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Answer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AskedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                AnsweredAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOrderQuestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_PurchaseOrderQuestions_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PurchaseOrderQuestions_PurchaseQuestionTemplates_PurchaseQuestionTemplateId",
                    column: x => x.PurchaseQuestionTemplateId,
                    principalTable: "PurchaseQuestionTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOrderStatusHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                PreviousStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOrderStatusHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_PurchaseOrderStatusHistory_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseShipments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                ShippingCarrierId = table.Column<int>(type: "int", nullable: false),
                ServiceCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ProviderShipmentId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ProviderLabelId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                TrackingNumber = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Weight = table.Column<decimal>(type: "decimal(9,3)", nullable: false),
                WeightUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Length = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                Width = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                Height = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                QuotedCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                ActualCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                InsuranceCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                InsuredValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                LabelCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastTrackingUpdateAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseShipments", x => x.Id);
                table.CheckConstraint("CK_PurchaseShipment_Weight", "[Weight] > 0");
                table.ForeignKey(
                    name: "FK_PurchaseShipments_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PurchaseShipments_ShippingCarriers_ShippingCarrierId",
                    column: x => x.ShippingCarrierId,
                    principalTable: "ShippingCarriers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseWorkflowSteps",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                Step = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Sequence = table.Column<int>(type: "int", nullable: false),
                Instructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseWorkflowSteps", x => x.Id);
                table.ForeignKey(
                    name: "FK_PurchaseWorkflowSteps_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingValuationEvidence",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ListingValuationId = table.Column<int>(type: "int", nullable: false),
                ItemizedProductId = table.Column<int>(type: "int", nullable: true),
                SourceType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                InventoryProductId = table.Column<int>(type: "int", nullable: true),
                ComparisonSourceConfigId = table.Column<int>(type: "int", nullable: true),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                SampleCount = table.Column<int>(type: "int", nullable: false),
                ObservedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Context = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingValuationEvidence", x => x.Id);
                table.CheckConstraint("CK_ListingValuationEvidence_SampleCount", "[SampleCount] > 0");
                table.CheckConstraint("CK_ListingValuationEvidence_Source", "([SourceType] = 'OwnedInventory' AND [InventoryProductId] IS NOT NULL AND [ComparisonSourceConfigId] IS NULL) OR ([SourceType] = 'ExternalMarket' AND [ComparisonSourceConfigId] IS NOT NULL AND [InventoryProductId] IS NULL)");
                table.ForeignKey(
                    name: "FK_ListingValuationEvidence_ComparisonSourceConfigs_ComparisonSourceConfigId",
                    column: x => x.ComparisonSourceConfigId,
                    principalTable: "ComparisonSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ListingValuationEvidence_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ListingValuationEvidence_ItemizedProducts_ItemizedProductId",
                    column: x => x.ItemizedProductId,
                    principalTable: "ItemizedProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ListingValuationEvidence_ListingValuations_ListingValuationId",
                    column: x => x.ListingValuationId,
                    principalTable: "ListingValuations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MarketComparables",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemizedProductId = table.Column<int>(type: "int", nullable: false),
                ComparisonSourceConfigId = table.Column<int>(type: "int", nullable: false),
                SourcePlatform = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ExternalListingId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ListingUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                Condition = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                ObservedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MarketComparables", x => x.Id);
                table.ForeignKey(
                    name: "FK_MarketComparables_ComparisonSourceConfigs_ComparisonSourceConfigId",
                    column: x => x.ComparisonSourceConfigId,
                    principalTable: "ComparisonSourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MarketComparables_ItemizedProducts_ItemizedProductId",
                    column: x => x.ItemizedProductId,
                    principalTable: "ItemizedProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOrderLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ItemizedProductId = table.Column<int>(type: "int", nullable: true),
                ProductNumberSnapshot = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ProductDescriptionSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpectedQuantity = table.Column<int>(type: "int", nullable: false),
                AgreedUnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOrderLines", x => x.Id);
                table.UniqueConstraint("AK_PurchaseOrderLines_Id_InventoryProductId", x => new { x.Id, x.InventoryProductId });
                table.CheckConstraint("CK_PurchaseOrderLine_QuantityAndPrice", "[ExpectedQuantity] > 0 AND [AgreedUnitPrice] >= 0");
                table.ForeignKey(
                    name: "FK_PurchaseOrderLines_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseOrderLines_ItemizedProducts_ItemizedProductId_InventoryProductId",
                    columns: x => new { x.ItemizedProductId, x.InventoryProductId },
                    principalTable: "ItemizedProducts",
                    principalColumns: new[] { "Id", "InventoryProductId" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseOrderLines_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InventorySaleLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventorySaleId = table.Column<int>(type: "int", nullable: false),
                InventoryStockItemId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitSalePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventorySaleLines", x => x.Id);
                table.CheckConstraint("CK_InventorySaleLine_QuantityAndPrice", "[Quantity] > 0 AND [UnitSalePrice] >= 0");
                table.ForeignKey(
                    name: "FK_InventorySaleLines_InventorySales_InventorySaleId",
                    column: x => x.InventorySaleId,
                    principalTable: "InventorySales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InventorySaleLines_InventoryStockItems_InventoryStockItemId",
                    column: x => x.InventoryStockItemId,
                    principalTable: "InventoryStockItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Receivables",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventorySaleId = table.Column<int>(type: "int", nullable: false),
                AmountDue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Receivables", x => x.Id);
                table.CheckConstraint("CK_Receivable_AmountDue", "[AmountDue] > 0");
                table.ForeignKey(
                    name: "FK_Receivables_InventorySales_InventorySaleId",
                    column: x => x.InventorySaleId,
                    principalTable: "InventorySales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseOfferRevisions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOfferId = table.Column<int>(type: "int", nullable: false),
                RevisionNumber = table.Column<int>(type: "int", nullable: false),
                Action = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Actor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                BasedOnRevisionId = table.Column<int>(type: "int", nullable: true),
                AiSuggestedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                OfferAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                Reasoning = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                OverrideReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                DecisionBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ExternalOfferId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseOfferRevisions", x => x.Id);
                table.UniqueConstraint("AK_PurchaseOfferRevisions_PurchaseOfferId_Id", x => new { x.PurchaseOfferId, x.Id });
                table.CheckConstraint("CK_PurchaseOfferRevision_AiSuggestion", "[Action] <> 'AiSuggested' OR ([Actor] = 'Ai' AND [AiSuggestedAmount] IS NOT NULL AND [OfferAmount] = [AiSuggestedAmount])");
                table.CheckConstraint("CK_PurchaseOfferRevision_Amount", "[OfferAmount] >= 0");
                table.CheckConstraint("CK_PurchaseOfferRevision_Decision", "[Action] NOT IN ('Approved', 'Rejected') OR ([Actor] = 'User' AND [DecisionBy] IS NOT NULL AND [DecidedAt] IS NOT NULL)");
                table.CheckConstraint("CK_PurchaseOfferRevision_Override", "[Action] <> 'UserOverride' OR ([Actor] = 'User' AND [BasedOnRevisionId] IS NOT NULL AND [AiSuggestedAmount] IS NOT NULL AND [OverrideReason] IS NOT NULL)");
                table.CheckConstraint("CK_PurchaseOfferRevision_RevisionNumber", "[RevisionNumber] > 0");
                table.CheckConstraint("CK_PurchaseOfferRevision_Submission", "[Action] <> 'Submitted' OR ([Actor] = 'System' AND [ExternalOfferId] IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_PurchaseOfferRevisions_PurchaseOfferRevisions_PurchaseOfferId_BasedOnRevisionId",
                    columns: x => new { x.PurchaseOfferId, x.BasedOnRevisionId },
                    principalTable: "PurchaseOfferRevisions",
                    principalColumns: new[] { "PurchaseOfferId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseOfferRevisions_PurchaseOffers_PurchaseOfferId",
                    column: x => x.PurchaseOfferId,
                    principalTable: "PurchaseOffers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SellerInteractions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                PurchaseOrderQuestionId = table.Column<int>(type: "int", nullable: true),
                Channel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Direction = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                ExternalMessageId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SellerInteractions", x => x.Id);
                table.ForeignKey(
                    name: "FK_SellerInteractions_PurchaseOrderQuestions_PurchaseOrderQuestionId",
                    column: x => x.PurchaseOrderQuestionId,
                    principalTable: "PurchaseOrderQuestions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_SellerInteractions_PurchaseOrders_PurchaseOrderId",
                    column: x => x.PurchaseOrderId,
                    principalTable: "PurchaseOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseIntakeLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseIntakeId = table.Column<int>(type: "int", nullable: false),
                PurchaseOrderLineId = table.Column<int>(type: "int", nullable: false),
                InventoryProductId = table.Column<int>(type: "int", nullable: false),
                ReceivedInventoryProductId = table.Column<int>(type: "int", nullable: true),
                ExpectedDescriptionSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpectedQuantity = table.Column<int>(type: "int", nullable: false),
                ReceivedProductNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ReceivedDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReceivedQuantity = table.Column<int>(type: "int", nullable: true),
                VerificationStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                InventoryStockItemId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseIntakeLines", x => x.Id);
                table.CheckConstraint("CK_PurchaseIntakeLine_Quantities", "[ExpectedQuantity] > 0 AND ([ReceivedQuantity] IS NULL OR [ReceivedQuantity] >= 0) AND ([InventoryStockItemId] IS NULL OR ([VerificationStatus] = 'Confirmed' AND [ReceivedQuantity] > 0))");
                table.ForeignKey(
                    name: "FK_PurchaseIntakeLines_InventoryProducts_InventoryProductId",
                    column: x => x.InventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseIntakeLines_InventoryProducts_ReceivedInventoryProductId",
                    column: x => x.ReceivedInventoryProductId,
                    principalTable: "InventoryProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseIntakeLines_InventoryStockItems_InventoryStockItemId_ReceivedInventoryProductId",
                    columns: x => new { x.InventoryStockItemId, x.ReceivedInventoryProductId },
                    principalTable: "InventoryStockItems",
                    principalColumns: new[] { "Id", "InventoryProductId" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseIntakeLines_PurchaseIntakes_PurchaseIntakeId",
                    column: x => x.PurchaseIntakeId,
                    principalTable: "PurchaseIntakes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PurchaseIntakeLines_PurchaseOrderLines_PurchaseOrderLineId_InventoryProductId",
                    columns: x => new { x.PurchaseOrderLineId, x.InventoryProductId },
                    principalTable: "PurchaseOrderLines",
                    principalColumns: new[] { "Id", "InventoryProductId" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ReceivableApplications",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReceivableId = table.Column<int>(type: "int", nullable: false),
                ReceivablePaymentId = table.Column<int>(type: "int", nullable: false),
                InventorySaleLineId = table.Column<int>(type: "int", nullable: true),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Reasoning = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                DecisionBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ProposedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                DecisionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReceivableApplications", x => x.Id);
                table.CheckConstraint("CK_ReceivableApplication_Amount", "[Amount] > 0");
                table.CheckConstraint("CK_ReceivableApplication_ApprovalState", "([Status] = 'PendingApproval' AND [DecisionBy] IS NULL AND [DecidedAt] IS NULL AND [AppliedAt] IS NULL) OR ([Status] IN ('Approved', 'Rejected') AND [DecisionBy] IS NOT NULL AND [DecidedAt] IS NOT NULL AND [AppliedAt] IS NULL) OR ([Status] = 'Applied' AND [DecisionBy] IS NOT NULL AND [DecidedAt] IS NOT NULL AND [AppliedAt] IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_ReceivableApplications_InventorySaleLines_InventorySaleLineId",
                    column: x => x.InventorySaleLineId,
                    principalTable: "InventorySaleLines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ReceivableApplications_ReceivablePayments_ReceivablePaymentId",
                    column: x => x.ReceivablePaymentId,
                    principalTable: "ReceivablePayments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ReceivableApplications_Receivables_ReceivableId",
                    column: x => x.ReceivableId,
                    principalTable: "Receivables",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InventoryMovements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryStockItemId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                QuantityChange = table.Column<int>(type: "int", nullable: false),
                PurchaseIntakeLineId = table.Column<int>(type: "int", nullable: true),
                InventorySaleLineId = table.Column<int>(type: "int", nullable: true),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryMovements", x => x.Id);
                table.CheckConstraint("CK_InventoryMovement_OriginAndDirection", "([Type] = 'PurchaseReceived' AND [QuantityChange] > 0 AND [PurchaseIntakeLineId] IS NOT NULL AND [InventorySaleLineId] IS NULL) OR ([Type] = 'SaleCompleted' AND [QuantityChange] < 0 AND [InventorySaleLineId] IS NOT NULL AND [PurchaseIntakeLineId] IS NULL)");
                table.ForeignKey(
                    name: "FK_InventoryMovements_InventorySaleLines_InventorySaleLineId",
                    column: x => x.InventorySaleLineId,
                    principalTable: "InventorySaleLines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryMovements_InventoryStockItems_InventoryStockItemId",
                    column: x => x.InventoryStockItemId,
                    principalTable: "InventoryStockItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InventoryMovements_PurchaseIntakeLines_PurchaseIntakeLineId",
                    column: x => x.PurchaseIntakeLineId,
                    principalTable: "PurchaseIntakeLines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "ShippingCarriers",
            columns: new[] { "Id", "Code", "IsEnabled", "Name" },
            values: new object[,]
            {
                { 1, "usps", true, "USPS" },
                { 2, "ups", true, "UPS" },
                { 3, "fedex", true, "FedEx" }
            });

        migrationBuilder.InsertData(
            table: "SourceProviders",
            columns: new[] { "Id", "Code", "IsEnabled", "Name", "Type", "WebsiteUrl" },
            values: new object[,]
            {
                { 1, "ebay", true, "eBay", "Marketplace", "https://www.ebay.com" },
                { 2, "craigslist", true, "Craigslist", "Classifieds", "https://www.craigslist.org" }
            });

        migrationBuilder.InsertData(
            table: "PurchaseQuestionTemplates",
            columns: new[] { "Id", "Channel", "IsEnabled", "IsRequired", "QuestionKey", "QuestionText", "Sequence", "SourceProviderId", "Step" },
            values: new object[,]
            {
                { 1, "MarketplaceMessaging", true, true, "condition-quality", "How would you describe the item's condition and quality?", 1, 1, "QualityAssessment" },
                { 2, "MarketplaceMessaging", true, true, "known-issues", "Are there any known defects, missing parts, or functional issues?", 2, 1, "QualityAssessment" },
                { 3, "MarketplaceMessaging", true, false, "included-items", "What accessories or other items are included?", 3, 1, "SellerFollowUp" },
                { 4, "Email", true, true, "condition-quality", "How would you describe the overall condition and quality of the item or lot?", 1, 2, "QualityAssessment" },
                { 5, "Email", true, true, "known-issues", "Are there any known defects, missing parts, or issues with the item or lot?", 2, 2, "QualityAssessment" },
                { 6, "Email", true, false, "reason-for-sale", "Why are you selling the item or lot?", 3, 2, "SellerFollowUp" },
                { 7, "Email", true, false, "included-items", "What items and accessories are included in the lot?", 4, 2, "SellerFollowUp" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignQuotas_SearchCampaignId_SearchSourceConfigId_Metric_Window",
            table: "CampaignQuotas",
            columns: new[] { "SearchCampaignId", "SearchSourceConfigId", "Metric", "Window" },
            unique: true,
            filter: "[SearchSourceConfigId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignQuotas_SearchSourceConfigId",
            table: "CampaignQuotas",
            column: "SearchSourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignQuotaUsages_CampaignQuotaId_WindowStartsAt",
            table: "CampaignQuotaUsages",
            columns: new[] { "CampaignQuotaId", "WindowStartsAt" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ComparisonSourceConfigs_SourceProviderId",
            table: "ComparisonSourceConfigs",
            column: "SourceProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_CraigslistListingDetails_ExternalListingId",
            table: "CraigslistListingDetails",
            column: "ExternalListingId",
            unique: true,
            filter: "[ExternalListingId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_DiscoveredListings_SearchCampaignId_Status_DiscoveredAt",
            table: "DiscoveredListings",
            columns: new[] { "SearchCampaignId", "Status", "DiscoveredAt" });

        migrationBuilder.CreateIndex(
            name: "IX_DiscoveredListings_SearchSourceConfigId_ExternalListingId",
            table: "DiscoveredListings",
            columns: new[] { "SearchSourceConfigId", "ExternalListingId" },
            unique: true,
            filter: "[ExternalListingId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_EbayListingDetails_EbayItemId",
            table: "EbayListingDetails",
            column: "EbayItemId",
            unique: true,
            filter: "[EbayItemId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_InventorySaleLineId",
            table: "InventoryMovements",
            column: "InventorySaleLineId",
            unique: true,
            filter: "[InventorySaleLineId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_InventoryStockItemId",
            table: "InventoryMovements",
            column: "InventoryStockItemId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_PurchaseIntakeLineId",
            table: "InventoryMovements",
            column: "PurchaseIntakeLineId",
            unique: true,
            filter: "[PurchaseIntakeLineId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryPriceUpdateEvidence_ComparisonSourceConfigId",
            table: "InventoryPriceUpdateEvidence",
            column: "ComparisonSourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryPriceUpdateEvidence_InventoryPriceUpdateProposalId_ComparisonSourceConfigId",
            table: "InventoryPriceUpdateEvidence",
            columns: new[] { "InventoryPriceUpdateProposalId", "ComparisonSourceConfigId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InventoryPriceUpdateProposals_InventoryPricingAnalysisId_InventoryProductId",
            table: "InventoryPriceUpdateProposals",
            columns: new[] { "InventoryPricingAnalysisId", "InventoryProductId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InventoryPriceUpdateProposals_InventoryProductId",
            table: "InventoryPriceUpdateProposals",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryPriceUpdateProposals_Status_ProposedAt",
            table: "InventoryPriceUpdateProposals",
            columns: new[] { "Status", "ProposedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_InventoryProducts_ProductNumber",
            table: "InventoryProducts",
            column: "ProductNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InventorySaleLines_InventorySaleId",
            table: "InventorySaleLines",
            column: "InventorySaleId");

        migrationBuilder.CreateIndex(
            name: "IX_InventorySaleLines_InventoryStockItemId",
            table: "InventorySaleLines",
            column: "InventoryStockItemId");

        migrationBuilder.CreateIndex(
            name: "IX_InventorySales_ListingSourceConfigId_ExternalSaleId",
            table: "InventorySales",
            columns: new[] { "ListingSourceConfigId", "ExternalSaleId" },
            unique: true,
            filter: "[ExternalSaleId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_InventorySales_MarketplaceListingDraftId",
            table: "InventorySales",
            column: "MarketplaceListingDraftId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStockItems_InventoryProductId",
            table: "InventoryStockItems",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemizedProducts_DiscoveredListingId",
            table: "ItemizedProducts",
            column: "DiscoveredListingId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemizedProducts_InventoryProductId",
            table: "ItemizedProducts",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemizedProducts_ListingMediaId",
            table: "ItemizedProducts",
            column: "ListingMediaId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemizedProducts_ParentItemizedProductId",
            table: "ItemizedProducts",
            column: "ParentItemizedProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingMedia_DiscoveredListingId",
            table: "ListingMedia",
            column: "DiscoveredListingId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingProcessingRuns_DiscoveredListingId_Stage_Attempt",
            table: "ListingProcessingRuns",
            columns: new[] { "DiscoveredListingId", "Stage", "Attempt" });

        migrationBuilder.CreateIndex(
            name: "IX_ListingSourceConfigs_SourceProviderId",
            table: "ListingSourceConfigs",
            column: "SourceProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingStatusHistory_DiscoveredListingId_ChangedAt",
            table: "ListingStatusHistory",
            columns: new[] { "DiscoveredListingId", "ChangedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuationEvidence_ComparisonSourceConfigId",
            table: "ListingValuationEvidence",
            column: "ComparisonSourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuationEvidence_InventoryProductId",
            table: "ListingValuationEvidence",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuationEvidence_ItemizedProductId",
            table: "ListingValuationEvidence",
            column: "ItemizedProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuationEvidence_ListingValuationId_ItemizedProductId_SourceType",
            table: "ListingValuationEvidence",
            columns: new[] { "ListingValuationId", "ItemizedProductId", "SourceType" });

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuations_DiscoveredListingId_EstimatedAt",
            table: "ListingValuations",
            columns: new[] { "DiscoveredListingId", "EstimatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_MarketComparables_ComparisonSourceConfigId_ExternalListingId",
            table: "MarketComparables",
            columns: new[] { "ComparisonSourceConfigId", "ExternalListingId" },
            unique: true,
            filter: "[ExternalListingId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MarketComparables_ItemizedProductId_ObservedAt",
            table: "MarketComparables",
            columns: new[] { "ItemizedProductId", "ObservedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_MarketplaceListingDraftLines_InventoryProductId",
            table: "MarketplaceListingDraftLines",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_MarketplaceListingDraftLines_InventoryStockItemId_InventoryProductId",
            table: "MarketplaceListingDraftLines",
            columns: new[] { "InventoryStockItemId", "InventoryProductId" });

        migrationBuilder.CreateIndex(
            name: "IX_MarketplaceListingDraftLines_MarketplaceListingDraftId_InventoryStockItemId",
            table: "MarketplaceListingDraftLines",
            columns: new[] { "MarketplaceListingDraftId", "InventoryStockItemId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MarketplaceListingDrafts_DiscoveredListingId_Marketplace_CreatedAt",
            table: "MarketplaceListingDrafts",
            columns: new[] { "DiscoveredListingId", "Marketplace", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_MarketplaceListingDrafts_InventoryProductId",
            table: "MarketplaceListingDrafts",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_MarketplaceListingDrafts_ListingSourceConfigId",
            table: "MarketplaceListingDrafts",
            column: "ListingSourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_MonthlyPurchaseBudgets_Month",
            table: "MonthlyPurchaseBudgets",
            column: "Month",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductComponents_ComponentProductId",
            table: "ProductComponents",
            column: "ComponentProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductImageGenerationRuns_InventoryProductId_CreatedAt",
            table: "ProductImageGenerationRuns",
            columns: new[] { "InventoryProductId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_ProductImageReferences_SourceImageId",
            table: "ProductImageReferences",
            column: "SourceImageId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductImages_InventoryProductId",
            table: "ProductImages",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductImages_ProductImageGenerationRunId",
            table: "ProductImages",
            column: "ProductImageGenerationRunId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakeLines_InventoryProductId",
            table: "PurchaseIntakeLines",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakeLines_InventoryStockItemId_ReceivedInventoryProductId",
            table: "PurchaseIntakeLines",
            columns: new[] { "InventoryStockItemId", "ReceivedInventoryProductId" },
            unique: true,
            filter: "[InventoryStockItemId] IS NOT NULL AND [ReceivedInventoryProductId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakeLines_PurchaseIntakeId",
            table: "PurchaseIntakeLines",
            column: "PurchaseIntakeId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakeLines_PurchaseOrderLineId",
            table: "PurchaseIntakeLines",
            column: "PurchaseOrderLineId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakeLines_PurchaseOrderLineId_InventoryProductId",
            table: "PurchaseIntakeLines",
            columns: new[] { "PurchaseOrderLineId", "InventoryProductId" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakeLines_ReceivedInventoryProductId",
            table: "PurchaseIntakeLines",
            column: "ReceivedInventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseIntakes_PurchaseOrderId",
            table: "PurchaseIntakes",
            column: "PurchaseOrderId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOfferRevisions_PurchaseOfferId_BasedOnRevisionId",
            table: "PurchaseOfferRevisions",
            columns: new[] { "PurchaseOfferId", "BasedOnRevisionId" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOfferRevisions_PurchaseOfferId_RecordedAt",
            table: "PurchaseOfferRevisions",
            columns: new[] { "PurchaseOfferId", "RecordedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOfferRevisions_PurchaseOfferId_RevisionNumber",
            table: "PurchaseOfferRevisions",
            columns: new[] { "PurchaseOfferId", "RevisionNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOffers_PurchaseOrderId",
            table: "PurchaseOffers",
            column: "PurchaseOrderId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderLines_InventoryProductId",
            table: "PurchaseOrderLines",
            column: "InventoryProductId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderLines_ItemizedProductId_InventoryProductId",
            table: "PurchaseOrderLines",
            columns: new[] { "ItemizedProductId", "InventoryProductId" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderLines_PurchaseOrderId",
            table: "PurchaseOrderLines",
            column: "PurchaseOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderPayments_PurchaseOrderId_PaidAt",
            table: "PurchaseOrderPayments",
            columns: new[] { "PurchaseOrderId", "PaidAt" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderQuestions_PurchaseOrderId",
            table: "PurchaseOrderQuestions",
            column: "PurchaseOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderQuestions_PurchaseQuestionTemplateId",
            table: "PurchaseOrderQuestions",
            column: "PurchaseQuestionTemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrders_DiscoveredListingId_Status",
            table: "PurchaseOrders",
            columns: new[] { "DiscoveredListingId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrders_MonthlyPurchaseBudgetId",
            table: "PurchaseOrders",
            column: "MonthlyPurchaseBudgetId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrders_PurchaseSourceConfigId",
            table: "PurchaseOrders",
            column: "PurchaseSourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseOrderStatusHistory_PurchaseOrderId_ChangedAt",
            table: "PurchaseOrderStatusHistory",
            columns: new[] { "PurchaseOrderId", "ChangedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseQuestionTemplates_SourceProviderId_QuestionKey",
            table: "PurchaseQuestionTemplates",
            columns: new[] { "SourceProviderId", "QuestionKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseShipments_PurchaseOrderId",
            table: "PurchaseShipments",
            column: "PurchaseOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseShipments_ShippingCarrierId_ProviderLabelId",
            table: "PurchaseShipments",
            columns: new[] { "ShippingCarrierId", "ProviderLabelId" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseShipments_ShippingCarrierId_TrackingNumber",
            table: "PurchaseShipments",
            columns: new[] { "ShippingCarrierId", "TrackingNumber" });

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseSourceConfigs_SourceProviderId",
            table: "PurchaseSourceConfigs",
            column: "SourceProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseWorkflowSteps_PurchaseOrderId_Sequence",
            table: "PurchaseWorkflowSteps",
            columns: new[] { "PurchaseOrderId", "Sequence" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ReceivableApplications_InventorySaleLineId",
            table: "ReceivableApplications",
            column: "InventorySaleLineId");

        migrationBuilder.CreateIndex(
            name: "IX_ReceivableApplications_ReceivableId",
            table: "ReceivableApplications",
            column: "ReceivableId");

        migrationBuilder.CreateIndex(
            name: "IX_ReceivableApplications_ReceivablePaymentId",
            table: "ReceivableApplications",
            column: "ReceivablePaymentId");

        migrationBuilder.CreateIndex(
            name: "IX_ReceivablePayments_SourceProviderId_ExternalPaymentId",
            table: "ReceivablePayments",
            columns: new[] { "SourceProviderId", "ExternalPaymentId" },
            unique: true,
            filter: "[ExternalPaymentId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Receivables_InventorySaleId",
            table: "Receivables",
            column: "InventorySaleId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SearchSourceConfigs_SearchCampaignId_SourceProviderId",
            table: "SearchSourceConfigs",
            columns: new[] { "SearchCampaignId", "SourceProviderId" });

        migrationBuilder.CreateIndex(
            name: "IX_SearchSourceConfigs_SourceProviderId",
            table: "SearchSourceConfigs",
            column: "SourceProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_SearchTargets_SearchCampaignId",
            table: "SearchTargets",
            column: "SearchCampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_SellerInteractions_PurchaseOrderId_OccurredAt",
            table: "SellerInteractions",
            columns: new[] { "PurchaseOrderId", "OccurredAt" });

        migrationBuilder.CreateIndex(
            name: "IX_SellerInteractions_PurchaseOrderQuestionId",
            table: "SellerInteractions",
            column: "PurchaseOrderQuestionId");

        migrationBuilder.CreateIndex(
            name: "IX_ShippingCarriers_Code",
            table: "ShippingCarriers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SourceProviders_Code",
            table: "SourceProviders",
            column: "Code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CampaignQuotaUsages");

        migrationBuilder.DropTable(
            name: "CraigslistListingDetails");

        migrationBuilder.DropTable(
            name: "EbayListingDetails");

        migrationBuilder.DropTable(
            name: "InventoryMovements");

        migrationBuilder.DropTable(
            name: "InventoryPriceUpdateEvidence");

        migrationBuilder.DropTable(
            name: "ListingProcessingRuns");

        migrationBuilder.DropTable(
            name: "ListingStatusHistory");

        migrationBuilder.DropTable(
            name: "ListingValuationEvidence");

        migrationBuilder.DropTable(
            name: "MarketComparables");

        migrationBuilder.DropTable(
            name: "MarketplaceListingDraftLines");

        migrationBuilder.DropTable(
            name: "ProductComponents");

        migrationBuilder.DropTable(
            name: "ProductImageReferences");

        migrationBuilder.DropTable(
            name: "PurchaseOfferRevisions");

        migrationBuilder.DropTable(
            name: "PurchaseOrderPayments");

        migrationBuilder.DropTable(
            name: "PurchaseOrderStatusHistory");

        migrationBuilder.DropTable(
            name: "PurchaseShipments");

        migrationBuilder.DropTable(
            name: "PurchaseWorkflowSteps");

        migrationBuilder.DropTable(
            name: "ReceivableApplications");

        migrationBuilder.DropTable(
            name: "SearchTargets");

        migrationBuilder.DropTable(
            name: "SellerInteractions");

        migrationBuilder.DropTable(
            name: "CampaignQuotas");

        migrationBuilder.DropTable(
            name: "PurchaseIntakeLines");

        migrationBuilder.DropTable(
            name: "InventoryPriceUpdateProposals");

        migrationBuilder.DropTable(
            name: "ListingValuations");

        migrationBuilder.DropTable(
            name: "ComparisonSourceConfigs");

        migrationBuilder.DropTable(
            name: "ProductImages");

        migrationBuilder.DropTable(
            name: "PurchaseOffers");

        migrationBuilder.DropTable(
            name: "ShippingCarriers");

        migrationBuilder.DropTable(
            name: "InventorySaleLines");

        migrationBuilder.DropTable(
            name: "ReceivablePayments");

        migrationBuilder.DropTable(
            name: "Receivables");

        migrationBuilder.DropTable(
            name: "PurchaseOrderQuestions");

        migrationBuilder.DropTable(
            name: "PurchaseIntakes");

        migrationBuilder.DropTable(
            name: "PurchaseOrderLines");

        migrationBuilder.DropTable(
            name: "InventoryPricingAnalyses");

        migrationBuilder.DropTable(
            name: "ProductImageGenerationRuns");

        migrationBuilder.DropTable(
            name: "InventoryStockItems");

        migrationBuilder.DropTable(
            name: "InventorySales");

        migrationBuilder.DropTable(
            name: "PurchaseQuestionTemplates");

        migrationBuilder.DropTable(
            name: "ItemizedProducts");

        migrationBuilder.DropTable(
            name: "PurchaseOrders");

        migrationBuilder.DropTable(
            name: "MarketplaceListingDrafts");

        migrationBuilder.DropTable(
            name: "ListingMedia");

        migrationBuilder.DropTable(
            name: "MonthlyPurchaseBudgets");

        migrationBuilder.DropTable(
            name: "PurchaseSourceConfigs");

        migrationBuilder.DropTable(
            name: "InventoryProducts");

        migrationBuilder.DropTable(
            name: "ListingSourceConfigs");

        migrationBuilder.DropTable(
            name: "DiscoveredListings");

        migrationBuilder.DropTable(
            name: "SearchSourceConfigs");

        migrationBuilder.DropTable(
            name: "SearchCampaigns");

        migrationBuilder.DropTable(
            name: "SourceProviders");
    }
}
