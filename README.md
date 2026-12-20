PostedDate

EndDate (may be indefinite)

There should be a core listing data model, but then it should extend to custom source entity types for craigslist or Ebay, but I don't want to capture absolutely all of the information, only what is needed for processing estimated value.

The workflow should begin with a campaign where I establish fuzzy search instructions that are more than just search terms. Then the agent will use tools to go and find listings that match, then another processing step that does product itemization which will partially involve image identification where a content's of a lot may need image identification with a confidence rating so Jev might be used here. The processor would make a best guess approximation relevant to how much detail is provided in the listing.

I want to capture the evolution of the state along the way. Then another processing step will perform a value estimation based on current ebay listings of the same product and weigh it against my own product inventory of pricing so I also need a basic product inventory schema.

Then another process will generate ebay listings, but that can be stubbed out for now, it will have its own workflow.

I'm thinking of using these tools in front of an AI agent, I will probably generate .NET clients:

Craigslist Apify - kiota

https://developer.ebay.com/develop/api/buy/browse_api

I'm not as concerned with the AI setup right now, but I will have a pool of AI agents that handle specific tasks and I'm going to configure it using LiteLLM.

When I run Aspire, I want the system to start processing. I need to setup a campaign with quotas, and intake should have statuses.

My personal interaction with the data will be its own application with an API and UI but that isn't in scope right now. I'm just concerned with the data capture and configurable schema, not how it gets populated.

Look at my current solution stub and gain an understanding of my approach and flesh it out more, it doesn't need to be complete, just fleshed out and then detail where we can flesh out more.

You don't have to follow what I currently have setup in Telecom.Data, nor do you have to do anything with Telecom.Data.Migration.

Background Service workers are like their own agents but not AI, AI is purely for the processing steps.

## Initial data model

`Telecom.Data` provides the first-pass persistence model:

- A campaign stores discovery instructions and valuation guidance, with fuzzy search targets, search-source configurations, and configurable quotas. A shared source-provider catalog is configured separately for searching, comparison, purchasing, and listing; each provider can participate in any subset of these roles. For example, Craigslist can be search-only, while eBay can be used for searching, comparison, and listing.
- A discovered listing is the canonical record for shared listing data. Craigslist and eBay details live in optional one-to-one extensions, so source-specific fields do not have to be forced into the common listing shape.
- Intake status changes and individual processing runs are recorded separately. Processing runs retain stage, attempt, model, input/output snapshots, and failure details so the listing's evolution can be reconstructed.
- Listing media and itemized product guesses retain image association and identification confidence. Market-comparable snapshots and versioned valuations provide a place to record the evidence and estimate used for each valuation.
- `InventoryProduct` is the shared product catalog/key—not a stock record. It stores reference resale price, an in-house baseline maximum purchase price, learned margin, unit weight, and whether the product can be listed by itself. Product-component rows describe a complete product or package and the required quantities of its parts; parts remain products with their own prices even when they are not independently listable.
- Listing itemization, purchase-order lines, intake lines, and stock lots reference the same catalog product ID. Itemized listings retain the product's baseline purchase-price snapshot, an optional lot adjustment factor, and the estimated per-item cost; these values are separate from the seller's asking price and the resale price. Itemization can group component rows under a complete or incomplete product and retain actual quantities.
- Physical stock is separate from the product catalog and intake records. Stock lots track on-hand and listing-reserved quantities; a database check prevents listing reservations from exceeding on-hand stock. Reservation totals must be maintained transactionally by the listing workflow.
- Product images can be sourced or AI-generated for either an individual part or a packaged product. Generation runs capture an inventory snapshot and request at most three images; each generated image has its own pending/approved/rejected review state and may reference the sourced images used to create it.
- Inventory pricing analysis creates per-product price-update proposals. Each proposal snapshots the current and suggested prices, absolute and percentage differences, brief reasoning, comparison evidence, and approval state. The live inventory price remains unchanged until a proposal is approved and applied.
- Marketplace listing drafts identify the catalog product and listing quantity, with component lines allocated to specific stock lots. Their workflow remains separate from discovery and valuation; actual eBay publication remains out of scope.
- Purchase orders use source-specific seller channels, question templates, seller interactions, workflow steps, payment records, and status history. Craigslist question templates use email and include a conditional “why are you selling?” question; eBay templates use marketplace messaging and omit that question. The templates and provider rows are EF seed data.
- Purchase offers are separate negotiation threads with revision history for AI suggestions, user overrides, approvals/rejections, submissions, and seller counters or decisions. A user override retains the underlying AI suggestion and its own reason; the future submission workflow should require approval before sending an offer to a provider.
- Once a purchase is finalized and paid, it can create a separate purchase intake. Intake lines preserve the itemized expected product and quantity as estimates; receiving records the verified product and quantity. Only verified receipt creates a positive stock movement, and only a sold transaction creates a negative movement. A listing or unpaid order alone never changes on-hand stock.
- Monthly purchase budgets track reserved and spent amounts, with the remaining available amount exposed for purchase decisions. Purchase shipments retain weight, quote/insurance costs, carrier label and tracking identifiers—not full carrier responses. USPS, UPS, and FedEx carrier rows are seeded.
- Sales can create receivables and payments. A receivable application is a reviewable proposal that can be allocated to a sale and optionally a specific inventory sale line; it changes receivable balances only once approved and applied.
- `Telecom.Provider.Client` has separate `Sources` and `Shippers` interfaces for seller conversations, best-offer submission/status, live rate quotes, label purchase, and tracking. Provider-specific API implementations and credential handling are not included yet.

## Follow-up work

This is a schema foundation, not a running persistence workflow. The next steps are to create and review an EF Core migration, add a SQL Server resource and connection configuration to Aspire, and then connect the workers to persistence. Worker behavior still needs idempotent intake, transactional quota enforcement, consistent status-history updates, and transaction-safe stock/budget movements.

Before populating the schema, refine source-provider and role-specific fields against the Craigslist Apify and eBay Browse APIs, decide how media is stored, and define the AI processing-run snapshot/versioning contract. Valuation policy also needs decisions about active versus sold eBay comparables, shipping and fees, condition adjustments, currency conversion, and how inventory pricing affects an estimate. The baseline buy-price and lot adjustment calculations, product-completeness evaluation, transactional listing reservations, generated-image count enforcement, and approval transitions need business logic. The pricing, purchase, receivable, and image approval states are modeled, but their review UI, authorization, and state-transition services remain future work. Carrier and seller API clients also need provider-specific implementations. Campaign creation and review, as well as an approval/publishing workflow for eBay drafts, can be added later with the API/UI.