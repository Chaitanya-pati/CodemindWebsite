namespace Website.Seo;

public sealed record ArticleSection(string Heading, string[] Paragraphs, string[]? Bullets = null);

public sealed record InsightArticle
{
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required string H1 { get; init; }
    public required string Description { get; init; }
    public required string Summary { get; init; }
    public required string Published { get; init; }
    public required string Updated { get; init; }
    public required int ReadMinutes { get; init; }
    public required ArticleSection[] Sections { get; init; }
    public required string[] RelatedSlugs { get; init; }

    public string Path => "/insights/" + Slug;
}

public static class InsightsCatalog
{
    public static readonly InsightArticle[] All =
    {
        new()
        {
            Slug = "choose-software-company-belgaum",
            Title = "How to Choose a Software Company in Belgaum | CodeMind",
            H1 = "How to choose a software company in Belgaum",
            Description = "A practical checklist for evaluating software vendors in Belgaum and Belagavi: scope, code ownership, support, pricing models and the questions to ask.",
            Summary = "Most software projects fail on scope and ownership, not on technology. Here is what to check before you sign.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 6,
            Sections = new[]
            {
                new ArticleSection(
                    "Start with the process, not the software",
                    new[]
                    {
                        "The first meeting should be about how work moves through your business: who receives the order, who approves it, what happens when a customer changes their mind. If a vendor opens with a product demo, you are about to buy a template and pay to have your process bent around it.",
                        "A serious vendor will ask to see the register, the spreadsheet or the WhatsApp group where the work is recorded today. That artefact is the real specification, and it tells you more than any requirement document written from memory."
                    },
                    new[]
                    {
                        "Which three questions must the system answer instantly for the owner?",
                        "Which decisions are made on paper that should be made on screen?",
                        "What must not change, because staff or customers depend on it?"
                    }),
                new ArticleSection(
                    "Ask who owns the code and the data",
                    new[]
                    {
                        "Ownership is the single most expensive thing to get wrong. If the source code, the database schema and the hosting account are not handed to you, you are renting your own business process. Ask for it in writing, and check that the answer names the code, the database and the domain.",
                        "Data is the second half of the same question. You should be able to export your own records in a usable format at any time, without a support ticket and without a fee."
                    },
                    null),
                new ArticleSection(
                    "Understand how the price is built",
                    new[]
                    {
                        "Quotes in this market usually come in three shapes: a fixed price for a defined scope, an hourly rate against a running list, and a per-user licence. Each is legitimate; the risk is mixing them without noticing.",
                        "A fixed price protects you only if the scope is written down. Ask what happens when a requirement changes mid-build: is it a new quote, an hourly addition, or included? The answer decides whether your budget holds. Be cautious about a vendor who quotes a large system without a discovery session; either the price is a guess, or the scope is a template."
                    },
                    null),
                new ArticleSection(
                    "Check support as carefully as the build",
                    new[]
                    {
                        "Software goes live with problems: a printer that prints half a bill, a report that counts a cancelled order. What matters is the path from problem to fix. Ask for the support window, the response expectation and the name of the person who answers.",
                        "Also ask how updates work. If every change requires the original developer to visit, the cost of ownership is hidden in travel. A well-built system can be updated remotely, with a staging copy to test against before your live data is touched."
                    },
                    null),
                new ArticleSection(
                    "Look at what they have built, and how they talk about it",
                    new[]
                    {
                        "Ask to see a system in production, even a small internal tool. Then ask what they would do differently. Vendors who can describe their own mistakes are usually the ones who will tell you when your idea will not work, which is worth more than enthusiasm.",
                        "References matter more than portfolios. A single call with a customer who has been live for a year tells you about reliability, responsiveness and whether the delivered system actually got used."
                    },
                    null),
                new ArticleSection(
                    "Red flags worth walking away from",
                    new[]
                    {
                        "No written scope, no fixed milestones and no ownership clause are the three that cost the most. Beyond those: a vendor who cannot explain how your data will be migrated, one who promises a large system in a fortnight, and one who will not name the technology stack.",
                        "Finally, check the local detail. If the vendor is in Belgaum or Belagavi, a site visit should be easy to arrange. If the work is remote, agree the review rhythm up front: weekly demonstrations on your own data beat monthly status reports."
                    },
                    null)
            },
            RelatedSlugs = new[] { "custom-software-development", "erp-software-development", "choose-erp-vs-custom" }
        },
        new()
        {
            Slug = "choose-erp-vs-custom",
            Title = "Custom Software or Ready-Made ERP? | CodeMind Insights",
            H1 = "Custom software or ready-made ERP: how to decide",
            Description = "When a packaged ERP is the right call, when custom software pays for itself, and how to run both without duplicating data across systems.",
            Summary = "A packaged ERP is cheaper to start and custom software is cheaper to live with, sometimes. The decision is about how unusual your process really is.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 5,
            Sections = new[]
            {
                new ArticleSection(
                    "The honest default: buy, unless your process is the product",
                    new[]
                    {
                        "For standard accounting, payroll and statutory compliance, a packaged product is almost always the right answer. The rules are fixed by law, the market has converged on them, and building your own version is an expensive way to rediscover them.",
                        "Custom software earns its cost when the process itself is what makes you money: a job-work flow with unusual material reconciliation, a pricing model no package supports, a field process where the app is the only place the data exists. That is where a package forces workarounds, and workarounds are what staff stop using."
                    },
                    null),
                new ArticleSection(
                    "Three tests that settle most cases",
                    new[]
                    {
                        "First, count the workarounds. If the packaged system needs three spreadsheets and a WhatsApp group to complete one cycle, you are already paying for custom software in staff time.",
                        "Second, ask how often the process changes. A stable process fits a package; a process that shifts with customers, seasons or regulations needs software you can change without a vendor's release cycle.",
                        "Third, price the licence honestly over five years, including per-user fees, add-on modules, customisation charges and the annual increase. Compare that with a fixed build and a support arrangement."
                    },
                    new[]
                    {
                        "How many manual steps exist outside the package today?",
                        "What happens when you need a field the package does not have?",
                        "Who holds the data, and can you get it out?"
                    }),
                new ArticleSection(
                    "The hybrid that usually wins",
                    new[]
                    {
                        "Most businesses we work with end up with a split: a packaged system for statutory accounts, and custom software for operations, with vouchers pushed across so nothing is entered twice. Tally stays the book of record for accounts; the operations system owns stock, jobs and dispatch.",
                        "The split only works if you decide which system is authoritative for each number before build starts. If both systems claim to own stock, you have created the reconciliation problem you were trying to remove."
                    },
                    null),
                new ArticleSection(
                    "What a custom build has to include to be worth it",
                    new[]
                    {
                        "A custom system without data migration is a demo. Opening balances, masters and open orders must be loaded and reconciled with your existing records, and the old and new systems should run in parallel long enough to prove the numbers agree.",
                        "Training is part of the deliverable, not an afterthought. A system that only its author understands is a liability, which is why documentation and source code handover belong in the contract."
                    },
                    null)
            },
            RelatedSlugs = new[] { "erp-software-development", "manufacturing-erp-software", "billing-inventory-software" }
        },
        new()
        {
            Slug = "digitise-billing-inventory",
            Title = "Digitising Billing and Inventory in Belgaum | CodeMind",
            H1 = "How local businesses in Belgaum can digitise billing and inventory",
            Description = "A step-by-step approach to moving a shop or distributorship from manual billing and spreadsheets to a single system, without stopping trade.",
            Summary = "The switch does not fail on software. It fails on dirty item masters, untested printers and a cutover planned on the busiest week of the month.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 6,
            Sections = new[]
            {
                new ArticleSection(
                    "Clean the masters before you choose software",
                    new[]
                    {
                        "Every billing system is only as good as its item and party masters. Before evaluating anything, export the current item list and look for duplicates: the same product under two spellings, two units, two tax rates. In most businesses a few hundred items collapse into a much smaller number once duplicates are merged.",
                        "Do the same for customers. Duplicate party names are what make outstanding reports useless, and they are far easier to fix in a spreadsheet than after migration."
                    },
                    new[]
                    {
                        "One item code per physical item, with barcode where the item is scanned",
                        "Units and pack sizes that match how stock is actually received",
                        "Tax rates and HSN codes checked against current rules",
                        "Customer list de-duplicated, with credit limits and opening balances"
                    }),
                new ArticleSection(
                    "Run a stock verification before go-live",
                    new[]
                    {
                        "Opening stock is the number everyone will argue about. Count physical stock for the fastest-moving items, reconcile against the register, and record the variance with a reason. Doing this before cutover turns a month of disputes into one afternoon of counting.",
                        "If full counting is impossible, start with the top items by value or velocity, and mark the rest as unverified so nobody treats the figure as audited."
                    },
                    null),
                new ArticleSection(
                    "Test the counter, not the software",
                    new[]
                    {
                        "Billing speed is decided by the printer, the scanner and the keyboard, in that order. Print a real bill on the real printer, scan real barcodes on real packaging, and time a ten-item sale. If a sale takes longer than the old system, staff will quietly go back to the old one.",
                        "Also test the awkward cases: a return, a price override, a credit customer, a power cut in the middle of a bill."
                    },
                    null),
                new ArticleSection(
                    "Cut over on a quiet day, with the old system still available",
                    new[]
                    {
                        "Plan the switch for a low-volume day, keep the old system readable for a month, and agree in advance how you will handle a bill that must be reissued. Billing software is not a place for a big-bang migration on a Monday morning.",
                        "For multi-counter shops, run one counter on the new system for a week before moving the rest. It surfaces printer and training problems while the queue is short."
                    },
                    null),
                new ArticleSection(
                    "Measure the things that pay for the system",
                    new[]
                    {
                        "Track four numbers for the first month: average billing time, stock variance at the next verification, outstanding dues recovered, and the number of purchase entries typed twice. If those move in the right direction, the system is working. If they do not, the process around it needs attention before more features do.",
                        "Related reading: <a href=\"/billing-inventory-software\">billing and inventory software</a> and <a href=\"/services/erp-software-development\">ERP development</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "billing-inventory-software", "erp-software-development", "manufacturing-erp-software" }
        },
        new()
        {
            Slug = "school-software-features",
            Title = "School Software Features That Save Time | CodeMind",
            H1 = "School management software: the features that actually save time",
            Description = "Which school software modules earn their keep, which ones sit unused, and how to run a first exam cycle without a week of rework.",
            Summary = "Attendance, fees and report cards are where the hours go. Everything else is optional until those three work.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 5,
            Sections = new[]
            {
                new ArticleSection(
                    "Start with the three that consume staff time",
                    new[]
                    {
                        "In most schools the same student data is written at admission, at attendance, at fees and again at exams. Attendance and fee collection generate daily data, so they are the modules that repay their cost first; report cards are the module that saves the most concentrated effort at term end.",
                        "Modules that look impressive in a demo — elaborate dashboards, chat, gamification — are usually the ones nobody opens after the first month. Add them only when a specific person asks for them by name."
                    },
                    null),
                new ArticleSection(
                    "Attendance only works if it is faster than the register",
                    new[]
                    {
                        "A teacher marking attendance on a phone must finish a class in under a minute, or the register stays on the desk. Two design details decide this: a default of all-present with exceptions marked, and one tap per absent student rather than a list of checkboxes.",
                        "Parent notifications should be batched and predictable. A message per period trains parents to ignore messages."
                    },
                    null),
                new ArticleSection(
                    "Fees: receipts are the real requirement",
                    new[]
                    {
                        "Fee software is judged at the counter. A parent paying an instalment needs a printed or messaged receipt in seconds, and the accounts office needs the day's collection to reconcile to the ledger without a manual total.",
                        "Set up fee heads, instalments, concessions and fine rules before the first collection, and test a part payment, a concession and a refund. Those three cases expose most configuration mistakes."
                    },
                    new[]
                    {
                        "Receipt printing or messaging that works at the counter",
                        "Daily collection summary that matches the cash box",
                        "Dues ageing visible to the office, not just the accountant"
                    }),
                new ArticleSection(
                    "Report cards: configure once, run every term",
                    new[]
                    {
                        "Grade rules, subject weightings and the report card template are worth getting exactly right once. Run the first term with a supervisor present, compare a sample of cards against the manual calculation, and fix the template rather than the marks.",
                        "Keep a marks-entry window with a lock date. Without one, marks are edited after printing, and the version in the system stops matching the card in a parent's hand."
                    },
                    null),
                new ArticleSection(
                    "What to defer",
                    new[]
                    {
                        "Transport tracking, library, hostel and inventory modules are useful, but they add configuration and training. Defer them until the core three are running without support calls, then add one module per term. Related reading: <a href=\"/school-management-software\">school management software</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "school-management-software", "mobile-app-development", "custom-software-development" }
        },
        new()
        {
            Slug = "iot-for-small-manufacturers",
            Title = "IoT Monitoring for Small Manufacturers | CodeMind",
            H1 = "IoT monitoring for small manufacturers: where to start",
            Description = "A practical starting point for plant monitoring: pick one process, make stale data visible, and prove the alert before rolling out sensors.",
            Summary = "The failure mode is not the sensor. It is a dashboard showing last night's reading as if it were live, and nobody noticing.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 5,
            Sections = new[]
            {
                new ArticleSection(
                    "Pick one process with a cost attached",
                    new[]
                    {
                        "The right first project is one where a missed reading costs money you can name: a cold room excursion that spoils stock, a compressor running when it should not, a machine idle because nobody saw the stoppage. Temperature, energy and machine run-status are the three most common starting points for good reasons.",
                        "Avoid starting with the whole plant. A pilot on one process produces a real failure mode list, which is what you need before buying sensors at scale."
                    },
                    null),
                new ArticleSection(
                    "Design for the network and power failing",
                    new[]
                    {
                        "In most industrial units the internet link drops and the power blinks. A gateway that buffers locally and backfills after reconnection turns those events into a gap in the chart rather than a hole in the record.",
                        "Check the power path before the sensor: an uninterruptible supply for the gateway costs less than a month of lost data, and it decides whether the system is trusted after the first outage."
                    },
                    new[]
                    {
                        "Local buffering with automatic backfill",
                        "Timestamps from the device, not the server",
                        "Device health shown next to the readings"
                    }),
                new ArticleSection(
                    "Make silence visible",
                    new[]
                    {
                        "A dashboard that shows the last known value is worse than no dashboard, because it looks like data. Every reading should carry its age, and a device that has not reported within its expected interval should raise its own alert.",
                        "Alert routing matters as much as the threshold. An alert that reaches one person's phone stops working when that person changes role, so define an escalation: first the supervisor, then the manager, with acknowledgement recorded."
                    },
                    null),
                new ArticleSection(
                    "Keep the history you will need later",
                    new[]
                    {
                        "Retain raw readings long enough to settle a customer or compliance question: cold-chain logs usually need months, energy data a full year for comparisons. Store them where you can export them, and agree the retention period in writing.",
                        "Related reading: <a href=\"/services/iot-development\">IoT development</a> and <a href=\"/manufacturing-erp-software\">manufacturing ERP</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "iot-development", "manufacturing-erp-software", "ai-automation" }
        },
        new()
        {
            Slug = "why-manufacturing-needs-erp",
            Title = "Why Belagavi Manufacturers Need Custom ERP | CodeMind",
            H1 = "Why manufacturing companies in Belagavi need custom ERP software",
            Description = "Why job-work manufacturers in Belagavi outgrow spreadsheets, where ready-made ERP falls short, and what a first phase should include.",
            Summary = "The spreadsheet does not fail because it is a bad spreadsheet. It fails because three shifts, two godowns and one customer audit all need the same job record at once.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 6,
            Sections = new[]
            {
                new ArticleSection(
                    "One job, many hands",
                    new[]
                    {
                        "A job-work unit in Belagavi typically starts with one register and one person who knows where every job is. Growth breaks that arrangement in a predictable way: the shop floor records progress on a job card, the stores clerk records material on a challan, the office records dispatch in a billing book, and none of the three numbers is ever reconciled in time.",
                        "ERP is not primarily a reporting tool. It is the agreement that every department writes to the same job record, so the office sees the shop floor as it happens instead of asking on Friday."
                    },
                    null),
                new ArticleSection(
                    "Where ready-made ERP stops fitting",
                    new[]
                    {
                        "Packaged ERP handles a standard order-to-invoice flow well. Job work is not standard: customer-supplied material has to be tracked in a separate ledger, rejections and rework change the cost of a job after it is dispatched, and the test certificate the customer demands is specific to your trade.",
                        "Most failed ERP projects we hear about in the Belagavi belt were not failures of the software. They were forced fits: the unit changed its process to match the software, staff worked around it in spreadsheets, and two versions of the truth survived."
                    },
                    new[]
                    {
                        "Customer-supplied material with its own ledger and reconciliation",
                        "Costing from actual material and labour consumed, not estimates",
                        "Dispatch documents and certificates generated from the job record"
                    }),
                new ArticleSection(
                    "What belongs in the first phase",
                    new[]
                    {
                        "Start where the money leaks: job tracking, material issue and return, and dispatch. Those three close the loop between shop floor and invoice, and they produce the data that quality and costing need later.",
                        "Keep phase one small enough to go live in a few months and wide enough that the office stops maintaining a parallel register. A pilot department is a reasonable compromise; a half-migrated process is not."
                    },
                    null),
                new ArticleSection(
                    "How to judge whether it worked",
                    new[]
                    {
                        "Before go-live, write down what you expect to change: time to answer a customer's job status question, material reconciliation disputes per month, days to close dispatch paperwork. Measure them afterwards. If nothing measurable changes, the software is a cost, not an improvement.",
                        "Related reading: <a href=\"/manufacturing-erp-software\">manufacturing ERP software</a> and <a href=\"/insights/choose-erp-vs-custom\">custom software or ready-made ERP</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "manufacturing-erp-software", "erp-software-development", "choose-erp-vs-custom" }
        },
        new()
        {
            Slug = "software-development-cost-belgaum",
            Title = "Custom Software Development Cost in Belgaum | CodeMind",
            H1 = "What custom software development costs in Belgaum",
            Description = "How custom software projects are priced in Belgaum: scope, integrations, data migration and support, and how to compare quotations fairly.",
            Summary = "Two quotations for the same requirement can differ by a factor of three without either being dishonest. Here is what actually moves the price.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 5,
            Sections = new[]
            {
                new ArticleSection(
                    "There is no single price per feature",
                    new[]
                    {
                        "A billing screen built for one counter and a billing module that handles multiple godowns, returns, credit limits and GST reports are both called billing. The difference is in the rules behind the screen, and rules are what you are paying for.",
                        "This is why a serious quotation lists assumptions: number of roles, number of locations, which reports, which existing systems it must talk to, and who supplies and cleans the data."
                    },
                    null),
                new ArticleSection(
                    "What moves the price most",
                    new[]
                    {
                        "Integrations with an existing accounting package, a weighing scale or a payment gateway add work that is invisible in a demo. Data migration from years of spreadsheets adds more, because the old data is rarely as clean as it looks.",
                        "Approval workflows, offline use in a low-signal plant, and multi-language screens each add cost. None of them is unreasonable, but each should be a line item you can see and choose."
                    },
                    new[]
                    {
                        "Number of user roles and locations",
                        "Integrations with existing systems",
                        "Data migration volume and quality",
                        "Offline or low-bandwidth requirements",
                        "Training and post-launch support period"
                    }),
                new ArticleSection(
                    "How to compare two quotations",
                    new[]
                    {
                        "Compare the scope, not the total. One quote may exclude the reports you assumed were included, another may include a year of support the first one charges for. Ask each vendor to state what is out of scope, and what happens when a change request arrives.",
                        "Ask who owns the source code and the database at the end. A lower price that leaves you unable to change vendors is not a lower price."
                    },
                    null),
                new ArticleSection(
                    "Keep the budget honest",
                    new[]
                    {
                        "A fixed price against a written scope is the simplest protection for a first project. Agree a change process in the same document: who approves, how it is quoted, and how the timeline moves.",
                        "Related reading: <a href=\"/services/custom-software-development\">custom software development</a> and <a href=\"/insights/choose-software-company-belgaum\">how to choose a software company in Belgaum</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "custom-software-development", "erp-software-development", "choose-software-company-belgaum" }
        },
        new()
        {
            Slug = "website-vs-web-application",
            Title = "Website or Web Application: Which Do You Need? | CodeMind",
            H1 = "Website or web application? What your business actually needs",
            Description = "The practical difference between a marketing website and a web application, how to tell which you need, and what each costs to run.",
            Summary = "Both live in a browser. One informs visitors, the other runs a process and stores data. Choosing the wrong one is expensive in a quiet way.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 5,
            Sections = new[]
            {
                new ArticleSection(
                    "The difference in one sentence",
                    new[]
                    {
                        "A website publishes information to many visitors and mostly reads; a web application lets specific people log in and change data that other people depend on. If your requirement includes logins, roles, records that must survive a refresh, or reports, you are describing an application.",
                        "Many businesses need both: a public site that explains the offer, and an application behind a login that does the work."
                    },
                    null),
                new ArticleSection(
                    "Signs you have outgrown a website",
                    new[]
                    {
                        "Enquiries arrive by phone and are copied into a spreadsheet. Staff share one login because there is no proper user management. Customers ask for a status that someone has to check manually and reply to.",
                        "At that point a page builder stops helping. What is missing is a data model and permissions, and those are application concerns."
                    },
                    new[]
                    {
                        "More than one person edits the same records",
                        "Different people should see different data",
                        "Reports are rebuilt by hand every month"
                    }),
                new ArticleSection(
                    "What each costs to run",
                    new[]
                    {
                        "A website's running cost is hosting, domain and occasional content changes. An application adds a database, backups, user support and ongoing changes as the process evolves. Budget for the whole life, not only the build.",
                        "The cheapest first version is usually the narrow one: one process, one team, proven useful before it spreads."
                    },
                    null),
                new ArticleSection(
                    "Choosing the first step",
                    new[]
                    {
                        "If the goal is to be found and contacted, fix the website first and add structured content. If the goal is to stop doing a process manually, build the application and keep the website as its front door.",
                        "Related reading: <a href=\"/services/website-development\">website development</a> and <a href=\"/services/custom-software-development\">custom software development</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "website-development", "custom-software-development", "choose-software-company-belgaum" }
        },
        new()
        {
            Slug = "automate-excel-processes",
            Title = "Moving Excel Processes into Real Software | CodeMind",
            H1 = "How to move an Excel-based process into real software",
            Description = "When Excel is the right tool, what breaks as a business grows, and a migration path that keeps the business running during the change.",
            Summary = "Excel is not the problem. Shared, unversioned, person-dependent Excel is. Here is how to replace it without losing the flexibility people liked.",
            Published = "2026-12-11",
            Updated = "2026-12-11",
            ReadMinutes = 5,
            Sections = new[]
            {
                new ArticleSection(
                    "When Excel is the right tool",
                    new[]
                    {
                        "For one person analysing data, Excel is excellent. It is fast, familiar and flexible. Replacing it with software before there is a shared process usually produces a worse tool.",
                        "The signal to move is collaboration: several people entering the same data, a file with three versions in WhatsApp, or a monthly report that exists only because someone remembers to build it."
                    },
                    null),
                new ArticleSection(
                    "What breaks at scale",
                    new[]
                    {
                        "Formulas encode rules that only their author understands. Two copies diverge and nobody knows which is correct. There is no audit trail, so a changed number cannot be traced to a person or a date.",
                        "A database application fixes the structural problems: one record, defined fields, roles, validation and a history. It cannot fix an undefined process, which is why the process has to be written down first."
                    },
                    new[]
                    {
                        "One record instead of many file copies",
                        "Validation at entry instead of correction later",
                        "An audit trail for who changed what",
                        "Reports generated instead of rebuilt"
                    }),
                new ArticleSection(
                    "A migration that keeps the business running",
                    new[]
                    {
                        "Import the current data, keep the old file readable for a defined period, and run the new tool alongside the old process for one cycle. That parallel run is where the missing rules show up.",
                        "Expect to delete some columns. Most spreadsheets carry fields nobody uses; porting them adds cost and confusion."
                    },
                    null),
                new ArticleSection(
                    "What to measure afterwards",
                    new[]
                    {
                        "Pick two numbers before you start: hours spent on the process each week, and errors found after the fact. If neither improves within a quarter, revisit the design rather than adding more features.",
                        "Related reading: <a href=\"/insights/digitise-billing-inventory\">digitising billing and inventory</a> and <a href=\"/services/ai-automation\">AI-powered automation</a>."
                    },
                    null)
            },
            RelatedSlugs = new[] { "custom-software-development", "ai-automation", "digitise-billing-inventory" }
        }
    };

    public static InsightArticle? Find(string? slug) =>
        slug is null ? null : All.FirstOrDefault(article => string.Equals(article.Slug, slug, StringComparison.OrdinalIgnoreCase));
}
