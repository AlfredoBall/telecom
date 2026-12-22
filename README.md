# Telecom

Telecom is a .NET solution for discovering marketplace listings, recording their processing history, identifying products, and estimating resale value. Its current listing pipeline is an early working slice: the persistence model and Service Bus consumers exist, while qualification, itemization, and valuation still use stub logic.

## Solution components

| Project | Current responsibility |
| --- | --- |
| `Telecom.Data` | EF Core `TelecomDbContext` and the SQL Server domain model. |
| `Telecom.Data.Migration` | EF Core migrations and design-time migration support, kept separate from the project that owns the `DbContext`. |
| `Telecom.Contract` | Entity-independent message and AI/source/shipping interfaces, plus record DTOs shared with processing and provider clients. |
| `Telecom.Processing` | Mapperly mappings, callable campaign discovery, quota/idempotency handling, and Wolverine handlers for candidate intake, qualification, itemization, and valuation. |
| `Telecom.Hub` | Aspire-hosted background workers that consume dedicated Service Bus queues and invoke the processing handlers. |
| `Telecom.Aspire.Workflow` / `Telecom.Aspire` | Aspire workflow and AppHost configuration for SQL Server, migrations, the Service Bus emulator, and Hub startup. |
| `Telecom.Provider.Client` | Fake-data LiteLLM listing-discovery adapter; source-interaction, purchase-offer, and shipping contracts live in `Telecom.Contract` pending provider-specific clients. |
| `Telecom.AI.Proxy` | Reserved for LiteLLM proxy configuration/container wiring; it is not a .NET project or the home of `IChatClient` implementations. |
| `Telecom.Message.Processing.Test` | Service-level integration tests for processing logic. |
| `Telecom.Hub.Test` | Aspire-hosted tests that exercise Hub and Service Bus configuration. |

## Listing data model

`Telecom.Data` contains both the listing-processing model and broader commerce domains:

- **Campaign configuration:** `SearchCampaign` stores discovery and valuation instructions. `SearchTarget` holds fuzzy queries and target-specific guidance. `SearchSourceConfig` connects a campaign to an enabled `SourceProvider`; `CampaignQuota` and `CampaignQuotaUsage` model limits and usage.
- **Canonical listing:** `DiscoveredListing` stores shared listing fields and intake status. Craigslist and eBay-specific data have optional one-to-one detail entities. `ListingStatusHistory` records transitions, while `ListingProcessingRun` stores stage, attempt, model, snapshots, outcome, and failure information.
- **Media and itemization:** `ListingMedia` stores image references and optional vision summaries. `ItemizedProduct` records a product guess, quantity, identification confidence, optional source media, and cost snapshots.
- **Product and inventory:** `InventoryProduct` is the shared product catalog, not a physical stock record. `InventoryStockItem` and `InventoryMovement` represent stock separately. Product components, images, pricing proposals, and marketplace draft entities extend these areas.
- **Valuation:** `ListingValuation`, `ListingValuationEvidence`, `MarketComparable`, and comparison-source configuration provide a model for estimates and supporting evidence. The current valuation handler does not yet populate comparable or evidence records.
- **Other modeled domains:** procurement, purchase offers and intake, shipping, sales, receivables, and payment applications are represented in the EF model, but are not part of the current Hub listing-processing flow.

## Current runtime flow

`SearchCampaignWorkflow` provisions SQL Server and the Telecom database, runs the migration container, then starts the Service Bus emulator and Hub. It can also be configured to start only the database and migrations.

`CampaignDiscoveryService` is a callable service, not a Hub background worker. It loads an active campaign with enabled targets and search sources, maps entities to `Telecom.Contract.Record` values, calls `IListingDiscoveryAgent`, enforces configured search/candidate quotas, removes duplicate listings, persists new records and status history, and publishes a `CandidateListingMessage` for each new listing. The current LiteLLM agent is deliberately a fake-data exercise and emits fictitious `example.test` listings; it does not search Craigslist, eBay, or another marketplace.

In the Hub, `CandidateListingsWorker` consumes the `candidate-listings` queue and invokes `CandidateListingHandler`. The handler publishes a `QualifyListingMessage` to `listing-qualification`. The qualification worker invokes `QualifyListingHandler`, which still applies a simple heuristic, updates the listing status, and records a processing run and status-history entry. Qualified listings proceed to itemization on `listing-itemization`. Itemization still writes a placeholder product and itemized row, sets the listing to `Processing`, and publishes a valuation message to `listing-valuation`. Valuation still estimates value from `InventoryProduct.Price`, writes a `ListingValuation` and processing run, then marks the listing `Processed`.

The Aspire workflow also provisions `sourcing` and `draft-generation` queues, but no active worker for either is registered in `Telecom.Hub`. Draft-generation message contracts and data entities exist, but draft generation is not currently handled.

### Messaging configuration notes

Candidate, qualification, itemization, and valuation messages each have an explicit Wolverine queue destination and one corresponding Hub consumer. Dedicated queues replace the previous shared topic/subscription fan-out, so subscription filters are not needed to prevent cross-stage delivery. Any future host that publishes these contracts must configure the same routes. The `draft-generation` queue remains unused until its worker exists.

Quota rows are data-driven and can be campaign-wide or scoped to one search source; both applicable limits are enforced. `SearchRequests` counts one agent call per source/target pair, `CandidateListings` counts newly accepted unique listings, and `ProcessingRuns` counts stage attempts (including retries). Hourly, daily, and weekly windows are UTC-aligned. For search and candidate metrics, `PerRun` is anchored to one `DiscoverAsync` invocation; processing-stage `PerRun` usage is currently anchored per message attempt because a persisted campaign-execution identifier does not exist yet. Deduplication uses source-provider ID plus external listing ID when present, otherwise source-provider ID plus absolute URL with its fragment and trailing path slash removed.

## Diagrams

These diagrams focus on the `Telecom.Data`, `Telecom.Hub`, and `Telecom.Processing` slice. Their Service Bus topology predates the dedicated queue change below and should be refreshed before using it as an operational reference.

- [Listing-processing workflow (SVG)](./Telecom-Listing-Processing-Workflow.svg) · [Mermaid source](./Telecom-Listing-Processing-Workflow.mmd)
- [Listing domain map (SVG)](./Telecom-Listing-Domain-Map.svg) · [Mermaid source](./Telecom-Listing-Domain-Map.mmd)

## Remaining work

- Add provider-specific listing search integrations and a campaign execution trigger. `CampaignDiscoveryService` and its LiteLLM contract are callable, but the current agent only generates fictional test records.
- Replace qualification, itemization, and valuation stubs with AI/image-analysis agents; use external market comparisons and persist valuation evidence. Their output schemas and agent/model assignments still need to be agreed.
- Add the draft-generation worker and its approval/publishing workflow.
- Complete the purchase, stock, shipping, and sales workflows, including transactional inventory/budget updates and concrete provider clients.
- Add the user-facing API/UI and broader end-to-end coverage when those features are in scope.

## LiteLLM configuration stub and design notes

Decision: keep `Telecom.AI.Proxy` as LiteLLM image/configuration wiring for the Aspire workflow, not a .NET project containing a collection of chat-client implementations. The AI contracts belong in `Telecom.Contract/AI`; provider-side HTTP adapters belong in `Telecom.Provider.Client`. `IListingDiscoveryAgent` is the first such contract and adapter. The Aspire proxy resource/config is not wired yet. The Hub appsettings entries are intentionally empty, so discovery throws a configuration error until all required values are supplied.

The Hub settings shape is:

```json
{
  "LiteLLM": {
    "BaseUrl": "http://litellm:4000/",
    "Agents": {
      "ListingDiscovery": {
        "Model": "telecom-listing-discovery",
        "ApiKey": "<LiteLLM virtual key>"
      },
      "Qualification": {
        "Model": "",
        "ApiKey": ""
      },
      "Itemization": {
        "Model": "",
        "ApiKey": ""
      },
      "Valuation": {
        "Model": "",
        "ApiKey": ""
      }
    }
  }
}
```

`BaseUrl` is the proxy root; the client appends `/v1/chat/completions`. `Model` is the LiteLLM model alias for this agent contract. `ApiKey` is a LiteLLM credential, not an upstream provider credential; set it through a user secret or environment variable such as `LiteLLM__Agents__ListingDiscovery__ApiKey`, never commit a real key. A later LiteLLM config must map `telecom-listing-discovery` to the chosen upstream provider/model and resolve that provider's key from a secret environment variable. The upstream provider and marketplace source APIs have not been selected, so no working proxy or marketplace config is included.

The discovery prompt currently instructs the real model call to invent only clearly fictional `example.test` listings. This is suitable for AI-proxy smoke tests, not production discovery. Qualification, itemization, and valuation still use local stubs; their blank configuration entries reserve model/key mappings until their contracts and outputs are agreed. The processing integration test seed uses low per-run quota limits (two search calls and two unique candidates) and returns duplicate AI records to exercise deduplication. Aspire/E2E tests were not run for this change; they will require the proxy, credentials, and fake-response instructions to be configured.
