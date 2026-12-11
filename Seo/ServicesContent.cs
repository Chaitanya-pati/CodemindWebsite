namespace Website.Seo;

/// <summary>
/// Content for the seven service routes. One entry per page: no shared boilerplate beyond
/// the layout, so each URL answers a different search intent.
/// </summary>
public static class ServicesContent
{
    public static readonly SolutionPage[] All =
    {
        new()
        {
            Slug = "custom-software-development",
            Kind = "service",
            Label = "Custom Software Development",
            Eyebrow = "Service",
            H1 = "Custom Software Development Company in Belgaum",
            Title = "Custom Software Development in Belgaum | CodeMind",
            Description = "Custom software built around your workflow: web portals, desktop systems and integrations. Based in Belgaum (Belagavi), working across Karnataka.",
            Summary = "We build the software your business actually runs on: order and enquiry tracking, approvals, stock movement, production records and the reports management asks for. Everything is written for your process rather than bent out of shape around a template.",
            Highlights = new[]
            {
                "Written from your process, not a demo script",
                "Fixed scope and price agreed before coding starts",
                "You own the source code and the database"
            },
            Problems = "Most businesses in Belgaum and Belagavi do not have a software problem; they have a coordination problem that a spreadsheet has quietly stopped solving.",
            ProblemItems = new[]
            {
                "The same order or enquiry is typed into three files by three people, and the numbers never agree at month end.",
                "Off-the-shelf packages cover 70 percent of the process; the remaining 30 percent is handled in WhatsApp and paper.",
                "Nobody can answer a simple question — what is pending, what shipped, what is owed — without calling someone.",
                "The one person who understands the main spreadsheet is on leave, and work stops."
            },
            Solutions = "We replace the gaps with one system that matches how your team already works, then remove the parallel files once the new system is trusted.",
            SolutionItems = new[]
            {
                "A single record per customer, order, item or job, with a clear owner and status at every step.",
                "Role-based access, so a supervisor sees the shop floor and the accountant sees the ledger.",
                "Approvals and reminders that fire automatically instead of being chased on the phone.",
                "Dashboards and scheduled reports for the handful of numbers management actually reviews."
            },
            Features = new[]
            {
                new SolutionFeature("Process blueprint", "A written map of who does what, which we sign off with you before development starts."),
                new SolutionFeature("Modular build", "Screen-by-screen delivery so you can start using one workflow while the next is still being built."),
                new SolutionFeature("Integrations", "Connections to Tally, GST portals, payment gateways, SMS/WhatsApp and existing databases."),
                new SolutionFeature("Roles and audit trail", "Every edit is attributed and timestamped, which ends arguments about who changed what."),
                new SolutionFeature("Reporting", "Operational and financial reports, exportable to Excel, plus scheduled email summaries."),
                new SolutionFeature("Handover and support", "Documentation, training for your team and a support window after go-live.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core MVC", "SQL Server", "PostgreSQL", "REST APIs", "JavaScript", "Android (Kotlin)", "Python" },
            Process = new[]
            {
                new SolutionStep("Discovery", "We sit with the people who do the work, map the current process and list what must be preserved."),
                new SolutionStep("Blueprint and quote", "You receive the scope, screen list, timeline and fixed price in writing before any code is written."),
                new SolutionStep("Build in slices", "Each slice is demonstrated on your data; feedback is folded into the next slice rather than saved for the end."),
                new SolutionStep("Go-live and support", "Data migration, training, a parallel run where it matters, then a defined support period.")
            },
            Benefits = new[]
            {
                "One version of the truth for orders, stock and payments",
                "Hours per week returned to staff who stop re-keying data",
                "Faster answers to customers because status is visible",
                "A system that changes when your process changes, without a vendor licence renegotiation"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: distributor order desk",
                    "A Belagavi distributor takes orders on the phone and by WhatsApp, writes them in a register and re-keys them into a billing package at night.",
                    "An order portal with a shared status board, so the same order is entered once and the billing export is generated from it. This is a scenario we would scope, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Which services does CodeMind provide in Belgaum?", "Custom software development, ERP and CRM systems, website development, Android app development, AI automation, IoT systems and billing/inventory software. We work with businesses in Belagavi (Belgaum), across Karnataka and remotely with clients in other states."),
                new FaqItem("How much does custom software development cost in Belgaum?", "Cost depends on the number of workflows, users and integrations, so we do not publish a fixed price list. After a discovery session you receive a written scope with a fixed price and payment milestones. Small internal tools start at a lower effort than multi-module ERP systems, and the quote tells you which you are getting."),
                new FaqItem("How long does a custom software project take?", "A single-workflow tool typically runs a few weeks from approved scope; a multi-module system with data migration takes longer and is delivered in slices so you are using part of it early. The blueprint states the delivery dates for each slice."),
                new FaqItem("Do we own the source code?", "Yes. The code, database schema and documentation are handed over to you at the end of the project, and you are free to host and maintain it yourself."),
                new FaqItem("Can you work with our existing software?", "Usually. We integrate with accounting packages, existing databases, payment gateways and messaging providers rather than replacing everything at once.")
            },
            RelatedSlugs = new[] { "erp-software-development", "website-development", "crm-development", "ai-automation" }
        },
        new()
        {
            Slug = "website-development",
            Kind = "service",
            Label = "Website Development",
            Eyebrow = "Service",
            H1 = "Website Development Company in Belgaum",
            Title = "Website Development Company in Belgaum | CodeMind",
            Description = "Fast, mobile-first business websites, e-commerce stores and web portals built on ASP.NET Core, with analytics and enquiry tracking set up.",
            Summary = "A website that loads quickly, reads clearly on a phone and turns visitors into enquiries. We build marketing sites, catalogues, e-commerce stores and customer portals, then measure what they actually do.",
            Highlights = new[]
            {
                "Mobile-first, measured on real phones",
                "Enquiries delivered to your inbox and CRM",
                "Search-friendly structure from the first page"
            },
            Problems = "A website that looks fine on a laptop but loses the visitor on a phone, or never tells you where the enquiries went, is a cost rather than an asset.",
            ProblemItems = new[]
            {
                "Pages take several seconds to appear on a 4G connection, and visitors leave before they read anything.",
                "The site was built years ago and cannot be edited without calling the original developer.",
                "Product or service pages are missing the details customers ask for on the phone anyway.",
                "Enquiries arrive as an email nobody owns, with no record of which page produced them."
            },
            Solutions = "We build the site as a set of pages with a job each, keep the weight down, and connect the enquiry path to something that records it.",
            SolutionItems = new[]
            {
                "Server-rendered pages that appear fast on mid-range Android phones.",
                "A clear page per service, industry and location you genuinely serve, instead of one long page.",
                "Contact forms with validation, spam protection and delivery to email plus your CRM or sheet.",
                "Analytics and conversion tracking configured so you can see which pages earn enquiries."
            },
            Features = new[]
            {
                new SolutionFeature("Responsive layouts", "Checked at phone, tablet and desktop widths, with no horizontal scrolling or clipped text."),
                new SolutionFeature("Content you can edit", "Straightforward templates and a documented structure so text and images can be updated without a developer."),
                new SolutionFeature("E-commerce", "Catalogue, cart, payment gateway and order notifications, with GST-compliant invoices where needed."),
                new SolutionFeature("Customer portals", "Login areas for orders, statements or support tickets when the site needs to do more than describe."),
                new SolutionFeature("Technical SEO", "Unique titles and descriptions, canonicals, sitemap, structured data and clean URLs."),
                new SolutionFeature("Performance budget", "Compressed images, cached stylesheets and no unnecessary scripts on first load.")
            },
            Technologies = new[] { "ASP.NET Core MVC", "Razor", "HTML5", "CSS3", "JavaScript", "SQL Server", "Payment gateway APIs", "Google Analytics 4" },
            Process = new[]
            {
                new SolutionStep("Page plan", "We agree the pages, the search intent behind each and the enquiry path before design starts."),
                new SolutionStep("Design and build", "Layouts are built directly in the browser so you review real pages, not pictures of pages."),
                new SolutionStep("Content and metadata", "Copy, images, titles, descriptions and structured data are completed per page."),
                new SolutionStep("Launch and measure", "Redirects, sitemap, analytics and Search Console verification go live with the site.")
            },
            Benefits = new[]
            {
                "Fewer lost visitors because pages load quickly",
                "Enquiries that reach a named person with the source page attached",
                "Pages that can be updated without a maintenance contract",
                "A structure search engines can crawl and understand"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: service business website",
                    "A local service business has a five-page site with one long services page and a contact form that emails a shared inbox.",
                    "A page per service with pricing context, local FAQs and a form that records the source page in the notification, so the owner can see which service brings work. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("How much does a business website cost in Belgaum?", "It depends on the number of pages, whether there is e-commerce or a login area, and who writes the content. You receive a fixed quote after we agree the page list; a brochure site with a handful of pages costs far less than a store with payments and inventory."),
                new FaqItem("Will the website work on mobile?", "Yes. Layouts are designed mobile-first and checked at phone, tablet and desktop widths before launch."),
                new FaqItem("Can I edit the content myself?", "Yes. Pages use a documented structure, and we show you how to update text and images. If you prefer a full content editor, we can include one."),
                new FaqItem("Do you handle domains and hosting?", "We can register the domain and set up hosting, or work with what you already have. Either way you keep ownership of the domain and the account."),
                new FaqItem("Do you write the content?", "We can draft it from interviews with your team, or optimise content you supply. Pages are not published with placeholder text.")
            },
            RelatedSlugs = new[] { "custom-software-development", "mobile-app-development", "crm-development", "iot-development" }
        },
        new()
        {
            Slug = "mobile-app-development",
            Kind = "service",
            Label = "Mobile App Development",
            Eyebrow = "Service",
            H1 = "Android App Development Company in Belgaum",
            Title = "Android App Development in Belgaum | CodeMind",
            Description = "Native Android apps for field teams, customers and shop floors: offline-first data capture, REST APIs, Play Store release and updates.",
            Summary = "Apps for the people who are not sitting at a desk: sales staff on visits, supervisors on the shop floor, drivers on the road and customers ordering from a phone.",
            Highlights = new[]
            {
                "Works with poor connectivity",
                "Connected to your existing systems",
                "Published and updated on the Play Store"
            },
            Problems = "Field data usually arrives late, incomplete or not at all, because the app that collects it was an afterthought.",
            ProblemItems = new[]
            {
                "Visit reports and stock counts are written on paper and reach the office a day or two later.",
                "Photos, signatures and meter readings are scattered across WhatsApp groups.",
                "The app loses data when the network drops, so staff stop trusting it.",
                "Nobody knows which customer was visited, or what was promised."
            },
            Solutions = "We build the app around the field workflow, assume the network will fail, and sync to a backend you control.",
            SolutionItems = new[]
            {
                "Offline-first storage with a visible sync status, so a dropped connection never loses a record.",
                "Photo, signature, barcode and GPS capture where the workflow needs evidence.",
                "Push notifications for assignments, approvals and reminders.",
                "A web dashboard for managers who need the same data on a larger screen."
            },
            Features = new[]
            {
                new SolutionFeature("Offline capture", "Records are stored locally and synced when the connection returns."),
                new SolutionFeature("Secure sign-in", "Role-based access with device-level session control."),
                new SolutionFeature("Backend APIs", "A documented REST API that the app, website and reports all use."),
                new SolutionFeature("Barcode and QR", "Scanning for stock, assets and delivery confirmation."),
                new SolutionFeature("Play Store release", "Store listing, signing, staged rollout and version updates."),
                new SolutionFeature("Crash visibility", "Error reporting so problems are fixed from evidence, not guesswork.")
            },
            Technologies = new[] { "Android (Kotlin)", "Java", "REST APIs", "SQLite / Room", "ASP.NET Core", "Firebase Cloud Messaging", "Play Console" },
            Process = new[]
            {
                new SolutionStep("Workflow study", "We ride along or interview the field team to see where data is actually created."),
                new SolutionStep("Prototype", "Clickable screens are reviewed on real phones before development."),
                new SolutionStep("Build and pilot", "A small group uses the app on live work while issues are fixed."),
                new SolutionStep("Rollout", "Store release, training and a support window, with a documented update path.")
            },
            Benefits = new[]
            {
                "Field data available the same day, not next week",
                "Fewer disputes because visits carry a timestamp, photo and location",
                "Managers see coverage without calling anyone",
                "One backend feeding the app, the website and reports"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: field sales app",
                    "A distributor's sales staff visit 20 to 30 shops a day and report by phone in the evening.",
                    "An Android app that records the visit, order and stock position offline, syncs when the phone finds a network, and updates the order desk the same hour. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Do you build for iOS as well?", "Our focus is Android, which is what most business users in this region carry. If you need iOS too, we scope a cross-platform build or a separate native app and tell you the trade-offs before you commit."),
                new FaqItem("Will the app work without internet?", "Yes, where the workflow allows it. Records are saved on the device and synced when connectivity returns."),
                new FaqItem("Who publishes the app?", "We publish it under your Play Store developer account, so the listing and its reviews belong to you."),
                new FaqItem("How much does an Android app cost?", "It depends on the number of screens, offline behaviour and integrations. A focused data-capture app costs far less than a customer-facing app with payments and notifications; you get a fixed quote after the workflow study."),
                new FaqItem("Can the app talk to our existing software?", "Yes, through a documented API. If your current system has no API, we build a secure integration layer rather than screen-scraping it.")
            },
            RelatedSlugs = new[] { "custom-software-development", "crm-development", "website-development", "billing-inventory-software" }
        },
        new()
        {
            Slug = "erp-software-development",
            Kind = "service",
            Label = "ERP Software Development",
            Eyebrow = "Service",
            H1 = "ERP Software Development in Belgaum",
            Title = "ERP Software Development in Belgaum | CodeMind",
            Description = "ERP software for manufacturing, trading and service businesses: inventory, purchase, production, billing, payroll and reporting in one system.",
            Summary = "One system for the numbers that currently live in four places: what you bought, what you made, what you sold, what you owe and what it cost. We build ERP around your actual process instead of forcing a template over it.",
            Highlights = new[]
            {
                "Modules you need, not a 200-screen licence",
                "Data migrated from your current files",
                "Reports management already asks for"
            },
            Problems = "ERP projects fail when they model a generic company. Yours has its own units, taxes, job-work rules and approval habits.",
            ProblemItems = new[]
            {
                "Stock records disagree between the godown register, the billing package and the accountant's file.",
                "Purchase, production and dispatch are tracked in separate sheets with no link between them.",
                "Costing is guessed at month end instead of known per job or batch.",
                "A licence-driven package charges for modules nobody opens, and changes need the vendor's queue."
            },
            Solutions = "We build the modules that match your operations and connect them, so a transaction entered once updates everything downstream.",
            SolutionItems = new[]
            {
                "Masters for items, units, parties, taxes and price lists, defined once and reused.",
                "Purchase, sales, inventory and production flows linked to the same transaction trail.",
                "GST-compliant invoicing with e-way bill and e-invoice ready exports.",
                "Role-based dashboards for owner, accounts and stores, plus an audit trail."
            },
            Features = new[]
            {
                new SolutionFeature("Inventory and stores", "Batches, serials, multi-location stock, reorder levels and stock verification."),
                new SolutionFeature("Production", "Bill of materials, job cards, work-in-progress and scrap recording."),
                new SolutionFeature("Purchase and payables", "Indents, purchase orders, GRN, vendor bills and payment scheduling."),
                new SolutionFeature("Billing and receivables", "Invoicing, credit limits, ageing and collection follow-up."),
                new SolutionFeature("Costing", "Per-job and per-batch cost build-up from actual material and labour."),
                new SolutionFeature("MIS and exports", "Scheduled reports, Excel exports and integration with Tally where accounts stay there.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "PostgreSQL", "REST APIs", "Tally integration", "GST e-invoice APIs", "Android (Kotlin)" },
            Process = new[]
            {
                new SolutionStep("Process mapping", "We document current flows, exceptions and the reports used in practice."),
                new SolutionStep("Module plan", "Modules are sequenced so the highest-pain area goes live first."),
                new SolutionStep("Data migration", "Opening masters and balances are loaded and reconciled with your existing records."),
                new SolutionStep("Parallel run", "The old and new systems run together for an agreed period before the switch."),
                new SolutionStep("Support", "A defined support window, with training material your team can revisit.")
            },
            Benefits = new[]
            {
                "Stock and cost figures that reconcile without a month-end hunt",
                "Order-to-dispatch visibility for sales and production together",
                "Faster billing cycles and fewer credit surprises",
                "No per-module licence fees for functions you already paid to build"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: job-work manufacturer",
                    "A Belagavi engineering unit tracks job work in a register and reconciles material with the customer by email.",
                    "Job cards linked to material issues and returns, with a customer-wise reconciliation statement generated from the same data. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Do we have to replace Tally?", "Not necessarily. Many clients keep Tally for statutory accounts and use our ERP for operations, with vouchers pushed across. We agree which system is authoritative for each number before build starts."),
                new FaqItem("Can you migrate our existing data?", "Yes. Masters, opening balances and open orders are loaded and reconciled with your current records as part of the project."),
                new FaqItem("Will it work across multiple branches?", "Yes. Multi-location stock, user roles and consolidated reporting are standard parts of the design when you need them."),
                new FaqItem("How long does an ERP implementation take?", "A focused first module can be live in weeks; a multi-module rollout with migration takes longer and is phased so the business keeps running. The blueprint sets the dates."),
                new FaqItem("What does ERP software cost in Belgaum?", "It scales with modules, users, integrations and migration effort. We quote a fixed price per phase after mapping your process, so you can stop after a phase if the value is not there.")
            },
            RelatedSlugs = new[] { "custom-software-development", "manufacturing-erp-software", "billing-inventory-software", "crm-development" }
        },
        new()
        {
            Slug = "crm-development",
            Kind = "service",
            Label = "CRM Development",
            Eyebrow = "Service",
            H1 = "CRM Software Development in Belgaum",
            Title = "CRM Software Development in Belgaum | CodeMind",
            Description = "A CRM built around your sales process: lead capture, follow-ups, quotations, field visits and dashboards your team will actually use.",
            Summary = "Most CRMs fail because the sales team finds them slower than a notebook. We build a small, fast system that matches how your team sells, then hold the pipeline in it.",
            Highlights = new[]
            {
                "Fits your sales stages, not a generic funnel",
                "WhatsApp and email follow-ups in one place",
                "Field app for outside sales staff"
            },
            Problems = "Enquiries arrive by phone, walk-in and WhatsApp, and the follow-up history lives in individual phones.",
            ProblemItems = new[]
            {
                "Leads are lost when the person who took the call is unavailable.",
                "No one can say how many quotations are pending, or how old they are.",
                "Follow-up dates exist in someone's memory, so warm leads go cold quietly.",
                "Management reports are assembled by asking each salesperson for a list."
            },
            Solutions = "We capture every enquiry at the point it arrives, make the next action obvious, and give management a live view without asking for updates.",
            SolutionItems = new[]
            {
                "Lead capture from the website, phone notes and WhatsApp, with a single owner per lead.",
                "Stages, mandatory fields and reminders that match your actual sales process.",
                "Quotation generation from your price list, with revision history.",
                "Dashboards for pipeline value, ageing, conversion and activity per person."
            },
            Features = new[]
            {
                new SolutionFeature("Lead and enquiry inbox", "One queue with assignment rules, so nothing sits unclaimed."),
                new SolutionFeature("Activity and reminders", "Calls, visits and follow-ups with due dates and escalation."),
                new SolutionFeature("Quotations", "Templates, revisions and approval limits, exportable to PDF."),
                new SolutionFeature("Field app", "Android app for visits, with check-in, notes and photo evidence."),
                new SolutionFeature("Communication log", "Email and WhatsApp history recorded against the contact."),
                new SolutionFeature("Reports", "Conversion by source, stage ageing, win/loss reasons and team activity.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "REST APIs", "WhatsApp Business API", "Android (Kotlin)", "Email (SMTP/IMAP)" },
            Process = new[]
            {
                new SolutionStep("Sales walkthrough", "We follow a week of real enquiries from first call to closure."),
                new SolutionStep("Stage design", "Stages, fields and rules are agreed with the people who will use them."),
                new SolutionStep("Build and import", "Existing leads and customers are imported so the system is useful on day one."),
                new SolutionStep("Adoption", "Training, a short accountability routine and reports the team can see.")
            },
            Benefits = new[]
            {
                "No enquiry left without an owner",
                "Quotation follow-up that happens on time",
                "Forecasts based on recorded stages instead of optimism",
                "Sales activity visible without daily phone calls"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: equipment dealer",
                    "Enquiries come in by phone and walk-in; quotations are typed in Word and filed on one laptop.",
                    "A CRM that logs the enquiry at reception, assigns an owner, generates the quotation and reminds the rep on day three. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Why not just use a ready-made CRM?", "You can, and for a simple pipeline it may be enough. A custom CRM becomes worthwhile when your quotation format, approval limits, field visits or integrations do not fit the standard product without paid add-ons and workarounds."),
                new FaqItem("Can it connect to WhatsApp?", "Yes, through the WhatsApp Business API for approved message templates and logged conversations."),
                new FaqItem("Will our old leads be imported?", "Yes. Existing leads, customers and contact history are imported and de-duplicated during setup."),
                new FaqItem("How is access controlled?", "Each user sees what their role allows: a salesperson sees their leads, a manager sees the team, management sees the pipeline and reports."),
                new FaqItem("What does a custom CRM cost?", "It depends on users, stages, quotation rules and integrations. We quote a fixed price after the sales walkthrough, and phase the build so you can start with lead capture.")
            },
            RelatedSlugs = new[] { "custom-software-development", "mobile-app-development", "erp-software-development", "ai-automation" }
        },
        new()
        {
            Slug = "ai-automation",
            Kind = "service",
            Label = "AI Automation",
            Eyebrow = "Service",
            H1 = "AI Automation for Businesses in Belgaum",
            Title = "AI Automation for Business in Belgaum | CodeMind",
            Description = "Practical AI automation: document data extraction, support assistants, lead qualification and reporting, wired into the systems you already run.",
            Summary = "We use AI where it removes repetitive work: reading supplier bills, answering the same twenty customer questions, sorting enquiries, and summarising what changed. Not a chatbot bolted onto a website.",
            Highlights = new[]
            {
                "Measured against the manual process",
                "Human review where mistakes are costly",
                "Your data stays in systems you control"
            },
            Problems = "AI is easy to demo and hard to trust. The difference is whether it is wired into a process with a check.",
            ProblemItems = new[]
            {
                "Staff retype data from PDFs, scanned bills and order forms into the system all day.",
                "The same customer questions are answered by phone, every time, by someone senior.",
                "Enquiries arrive in an unstructured inbox and are sorted by hand.",
                "Reports are read, not analysed, because nobody has time to summarise them."
            },
            Solutions = "We pick one repetitive task, measure the current cost, automate it with a review step, and keep it only if it holds up.",
            SolutionItems = new[]
            {
                "Document extraction that reads a bill or form and posts structured data into your system for approval.",
                "An assistant trained on your own product and policy documents, with answers linked to the source.",
                "Enquiry triage that classifies, de-duplicates and routes leads to the right owner.",
                "Scheduled summaries of stock, sales or support trends, written in plain language."
            },
            Features = new[]
            {
                new SolutionFeature("Document processing", "Invoice, PO and form extraction with confidence scores and a review queue."),
                new SolutionFeature("Knowledge assistant", "Answers grounded in your documents, with citations and a fallback to a human."),
                new SolutionFeature("Lead qualification", "Enquiry scoring and routing against rules you define."),
                new SolutionFeature("Guardrails", "Allowed topics, refusal behaviour and an audit log of every response."),
                new SolutionFeature("Human in the loop", "Approval screens wherever a wrong value would cost money."),
                new SolutionFeature("Evaluation", "A test set of real examples, scored before and after changes.")
            },
            Technologies = new[] { "Python", ".NET (C#)", "LLM APIs", "REST APIs", "SQL Server", "PostgreSQL", "Vector search", "OCR" },
            Process = new[]
            {
                new SolutionStep("Task selection", "We choose the task with the clearest repetitive cost and a measurable output."),
                new SolutionStep("Baseline", "The current manual process is timed and its error rate recorded."),
                new SolutionStep("Build with review", "Automation runs behind an approval step until it earns trust."),
                new SolutionStep("Measure and decide", "We compare against the baseline and keep, adjust or retire the automation.")
            },
            Benefits = new[]
            {
                "Hours returned from copying data between documents and systems",
                "Faster first response to customer questions",
                "Fewer keying errors because a human reviews exceptions, not everything",
                "A written record of what the automation decided and why"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: purchase bill entry",
                    "An accounts team types 60 supplier bills a week from PDFs into the accounting package.",
                    "Extraction reads the bill, matches the supplier and purchase order, and queues only exceptions for review. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Is this just a chatbot?", "No. The useful work is in the pipeline around the model: reading the right documents, checking the output, writing to the right system and logging the decision. The assistant on this website is one example of the same approach."),
                new FaqItem("What happens when the AI is wrong?", "Every workflow has a defined failure path. High-value outputs go through human approval, and low-confidence results are queued for review rather than posted."),
                new FaqItem("Where does our data go?", "Into the systems you already own. Where an external model provider is used, we agree which data may leave your network and configure retention accordingly."),
                new FaqItem("How do you prove it works?", "We build a test set from your real examples, score accuracy before launch, and monitor it afterwards. A demo that works on five samples proves nothing."),
                new FaqItem("Do we need new hardware?", "Usually not. Most automation runs on existing servers or a small cloud instance alongside your current software.")
            },
            RelatedSlugs = new[] { "custom-software-development", "crm-development", "iot-development", "erp-software-development" }
        },
        new()
        {
            Slug = "iot-development",
            Kind = "service",
            Label = "IoT Development",
            Eyebrow = "Service",
            H1 = "IoT Development Company in Belgaum",
            Title = "IoT Development Company in Belgaum | CodeMind",
            Description = "IoT systems for cold storage, energy metering and production lines: sensor gateways, live dashboards, alerting and historical data you can trust.",
            Summary = "Sensors are the easy part. We build the rest: reliable gateways, dashboards that show what matters, alerts that reach the right person, and history you can audit months later.",
            Highlights = new[]
            {
                "Alerts that actually reach someone",
                "Works on unreliable power and network",
                "History retained for audits and disputes"
            },
            Problems = "Pilots stall because a device reports once and then silently stops, and nobody notices until a customer complains.",
            ProblemItems = new[]
            {
                "Temperature or energy readings are taken manually, so a night-time excursion is discovered the next morning.",
                "Devices drop off the network and the dashboard keeps showing the last value as if it were current.",
                "Alerts go to one person's phone, and stop when that person changes role.",
                "There is no reliable history, so a dispute about a batch or a bill cannot be settled."
            },
            Solutions = "We design for failure: stale data is labelled stale, alerts escalate, and every reading is stored with a timestamp you can defend.",
            SolutionItems = new[]
            {
                "Gateways that buffer locally and re-send after a power or network interruption.",
                "Dashboards that show device health alongside readings, so silence is visible.",
                "Alert rules with escalation to the next responsible person.",
                "Historical storage with export, for compliance and customer disputes."
            },
            Features = new[]
            {
                new SolutionFeature("Device integration", "Modbus, MQTT and common sensor protocols, with vendor SDKs where needed."),
                new SolutionFeature("Edge buffering", "Local storage so readings survive connectivity gaps."),
                new SolutionFeature("Live dashboards", "Current values, trends, thresholds and device health in one view."),
                new SolutionFeature("Alerting", "SMS, WhatsApp and email escalation with acknowledgement."),
                new SolutionFeature("History and reports", "Retained readings, daily summaries and export for audits."),
                new SolutionFeature("Access control", "Separate views for operators, managers and customers.")
            },
            Technologies = new[] { "MQTT", "Modbus", "Raspberry Pi / ESP32", "Python", ".NET (C#)", "Time-series storage", "PostgreSQL", "REST APIs" },
            Process = new[]
            {
                new SolutionStep("Site survey", "We check power, network and sensor placement before choosing hardware."),
                new SolutionStep("Pilot", "A small number of points are instrumented and monitored for real failure modes."),
                new SolutionStep("Rollout", "Remaining points are added with the alert rules agreed per location."),
                new SolutionStep("Operate", "Device health monitoring, alert tuning and a documented maintenance routine.")
            },
            Benefits = new[]
            {
                "Excursions caught at night instead of at delivery",
                "Energy and utility costs attributed to the right line or unit",
                "Evidence for customer and compliance questions",
                "Fewer manual rounds for staff"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: cold storage monitoring",
                    "A cold store records temperatures twice a day on a paper sheet, and a compressor trip is found at the next round.",
                    "Sensors report every few minutes, a stale device raises its own alert, and the history exports as a per-chamber log. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Do we need to buy sensors from you?", "No. We can work with sensors you already have, or recommend hardware you buy directly so you are not locked into us for spares."),
                new FaqItem("What if the internet goes down?", "The gateway keeps collecting and buffering locally, then backfills when the connection returns. The dashboard marks gaps rather than showing false readings."),
                new FaqItem("How many locations can one system handle?", "The design is the same for one site or several; multi-site rollouts add user scoping and consolidated reporting."),
                new FaqItem("Is the data ours?", "Yes. Readings are stored in your database, and you can export or take over the storage at any point."),
                new FaqItem("How long does an IoT pilot take?", "A focused pilot on one process is usually measured in weeks, including hardware lead time. Rollout follows once the alert behaviour is proven.")
            },
            RelatedSlugs = new[] { "custom-software-development", "manufacturing-erp-software", "ai-automation", "erp-software-development" }
        }
    };
}
