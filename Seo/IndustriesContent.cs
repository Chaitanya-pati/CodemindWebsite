namespace Website.Seo;

/// <summary>
/// Content for the five industry routes. Home-care and logistics pages were removed from the
/// site on purpose and are not part of this catalog.
/// </summary>
public static class IndustriesContent
{
    public static readonly SolutionPage[] All =
    {
        new()
        {
            Slug = "manufacturing-erp-software",
            Kind = "industry",
            Label = "Manufacturing ERP",
            Eyebrow = "Industry",
            H1 = "Manufacturing ERP Software in Belagavi",
            Title = "Manufacturing ERP Software in Belagavi | CodeMind",
            Description = "ERP for manufacturers in Belagavi: bill of materials, job work, production tracking, quality, dispatch, costing and GST invoicing in one system.",
            Summary = "Belagavi's engineering, foundry and fabrication units run on job work, tight material margins and customer audits. We build manufacturing ERP that follows the job from enquiry to dispatch, with the cost visible at every stage. Our clients include units in the Udyambag and Machhe industrial areas and the wider Belagavi belt.",
            Highlights = new[]
            {
                "Job work and material reconciliation",
                "Costing from actual consumption",
                "Dispatch documents customers accept"
            },
            Problems = "Production data lives on the shop floor in registers, and the office learns about it a week later.",
            ProblemItems = new[]
            {
                "Job cards are paper, so progress and rejection rates are known only after the customer asks.",
                "Customer-supplied material is tracked informally, which turns reconciliation into a dispute.",
                "Costing per job is estimated from memory rather than from material and labour actually consumed.",
                "Dispatch paperwork is retyped, and the same job appears under three reference numbers."
            },
            Solutions = "We put one job record behind every stage, so the shop floor records what happened and the office sees it as it happens.",
            SolutionItems = new[]
            {
                "Job cards with operations, machine and operator, updated from a shop-floor screen or Android device.",
                "Material issue and return against the job, including customer-supplied stock with a separate ledger.",
                "Quality checks, rejection reasons and rework recorded where they happen.",
                "Dispatch documents, test certificates and invoices generated from the same job record."
            },
            Features = new[]
            {
                new SolutionFeature("Bill of materials", "Multi-level BOMs with alternatives, scrap allowance and revision control."),
                new SolutionFeature("Production planning", "Job scheduling by machine and capacity, with a visible queue."),
                new SolutionFeature("Job work control", "Challans, in/out material ledgers and customer-wise reconciliation statements."),
                new SolutionFeature("Quality", "In-process and final inspection, rejection codes and rework tracking."),
                new SolutionFeature("Costing", "Per-job cost build-up from material, labour, machine hours and overheads."),
                new SolutionFeature("Dispatch and invoicing", "Packing lists, e-way bill data and GST-compliant invoices.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "PostgreSQL", "Android (Kotlin)", "REST APIs", "GST e-invoice APIs", "Tally integration" },
            Process = new[]
            {
                new SolutionStep("Shop-floor study", "We watch a real job move from enquiry to dispatch and note every handoff."),
                new SolutionStep("Pilot module", "Job cards and material issue go live first, because that is where the data originates."),
                new SolutionStep("Extend", "Quality, costing, dispatch and invoicing follow once the floor is recording."),
                new SolutionStep("Reconcile", "Opening work-in-progress and stock are reconciled with your existing records before the switch.")
            },
            Benefits = new[]
            {
                "Job status answerable in seconds, not by walking to the floor",
                "Material reconciliation that settles disputes with evidence",
                "Costing per job that reflects real consumption",
                "Fewer retyped documents and fewer reference numbers per job"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: fabrication unit",
                    "A unit tracks 40 open jobs in a register, with customer material recorded in a separate notebook.",
                    "Job cards on a shop-floor screen, customer material in its own ledger, and a reconciliation statement per customer at month end. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Does this replace our Tally or accounting package?", "It can work alongside it. Operations run in the ERP and accounting vouchers are pushed to Tally, so your statutory books stay where your accountant expects them."),
                new FaqItem("Can the shop floor use it without training?", "Screens are built for the operations actually performed there, with large controls and few fields. We train the first shift in person and leave a one-page guide at the station."),
                new FaqItem("How do you handle customer-supplied material?", "As a separate ledger per customer and job, with issue, return and balance statements, so reconciliation is a report rather than a meeting."),
                new FaqItem("Does it support GST e-invoicing?", "Yes, invoice data is generated in the format required for e-invoice and e-way bill portals, with the IRN reference stored against the invoice."),
                new FaqItem("How long does a manufacturing ERP rollout take?", "The first module usually goes live in weeks, with the full rollout phased around your production calendar so a busy month is never a cutover month.")
            },
            RelatedSlugs = new[] { "erp-software-development", "billing-inventory-software", "iot-development", "custom-software-development" }
        },
        new()
        {
            Slug = "hospital-management-software",
            Kind = "industry",
            Label = "Hospital Management",
            Eyebrow = "Industry",
            H1 = "Hospital Management Software in Belgaum",
            Title = "Hospital Management Software in Belgaum | CodeMind",
            Description = "Hospital management software for clinics and hospitals in Belgaum: registration, appointments, OPD/IPD, pharmacy, lab, billing and discharge records.",
            Summary = "A hospital system has to survive a busy OPD queue and a midnight admission. We build registration, clinical records, billing, pharmacy and lab workflows that hold up when the queue is long and the staff are tired.",
            Highlights = new[]
            {
                "OPD queue that moves",
                "Billing that matches the treatment",
                "Records that survive a shift change"
            },
            Problems = "The bottleneck is rarely clinical. It is the paper that has to be found, copied and re-entered before a patient can be seen or discharged.",
            ProblemItems = new[]
            {
                "Registration details are written again at every counter, and the file is physically carried around.",
                "Pharmacy and lab charges are added to the bill by hand, and items are missed.",
                "Discharge summaries are dictated or typed twice, delaying the bed and the bill.",
                "There is no reliable view of bed occupancy, pending reports or outstanding payments."
            },
            Solutions = "One patient record from registration onward, with each department adding to it rather than copying it.",
            SolutionItems = new[]
            {
                "Registration with a unique patient ID, and appointment or walk-in queues per department.",
                "Clinical notes, prescriptions and investigations attached to the visit.",
                "Pharmacy stock and lab orders linked to the same patient and bill.",
                "Billing that pulls charges from services, drugs and investigations as they are ordered."
            },
            Features = new[]
            {
                new SolutionFeature("Registration and appointments", "Walk-in and booked queues, with doctor-wise scheduling."),
                new SolutionFeature("OPD and IPD", "Visit notes, admission, bed allocation, nursing notes and discharge summary."),
                new SolutionFeature("Pharmacy", "Stock, batches, expiry, issue against prescription and returns."),
                new SolutionFeature("Laboratory", "Order entry, sample tracking, result entry and printable reports."),
                new SolutionFeature("Billing and payments", "Consolidated bills, advances, insurance or TPA handling and refunds."),
                new SolutionFeature("Reports", "Occupancy, revenue by department, doctor productivity and outstanding dues.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "REST APIs", "Android (Kotlin)", "Thermal and label printing", "Role-based access" },
            Process = new[]
            {
                new SolutionStep("Department walkthrough", "Registration, OPD, pharmacy, lab and billing are observed at their busiest."),
                new SolutionStep("Core first", "Patient records, registration and billing go live before clinical modules."),
                new SolutionStep("Department rollout", "Pharmacy and lab are added with their stock and catalogue data."),
                new SolutionStep("Training by shift", "Each shift is trained on its own screens, with a floor-support week after go-live.")
            },
            Benefits = new[]
            {
                "Shorter registration and billing queues",
                "Fewer missed charges because billing follows the order",
                "Discharge summaries produced from the record, not retyped",
                "Occupancy and dues visible without a manual tally"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: multi-speciality clinic",
                    "A clinic registers patients on paper and adds pharmacy items to the bill manually at the counter.",
                    "A single patient record where the prescription issues stock and the bill is generated with the consultation, with an outstanding-dues view for the front desk. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Can staff with limited computer experience use it?", "Yes. Screens are designed around the counter workflow with keyboard shortcuts, and training happens by shift so each role learns only its own screens."),
                new FaqItem("Does it handle insurance and TPA billing?", "It supports advance, package and insurance-linked billing, with the documents kept against the admission. The exact rules are agreed during the department walkthrough."),
                new FaqItem("Is patient data secure?", "Access is role-based and every record view or change is logged. Data is stored on your own server or a private cloud instance you control, with a documented backup routine."),
                new FaqItem("Can we keep our existing lab equipment?", "Analyser integration depends on the model. Where the equipment supports an interface, results can be pulled directly; otherwise result entry stays manual."),
                new FaqItem("How is the system supported after go-live?", "A defined support window with a named contact, remote support and an on-site visit when required. Escalation steps are documented before go-live.")
            },
            RelatedSlugs = new[] { "custom-software-development", "billing-inventory-software", "mobile-app-development", "erp-software-development" }
        },
        new()
        {
            Slug = "hotel-management-software",
            Kind = "industry",
            Label = "Hotel Management",
            Eyebrow = "Industry",
            H1 = "Hotel Management Software in Belgaum",
            Title = "Hotel Management Software in Belgaum | CodeMind",
            Description = "Hotel management software for hotels and lodges in Belgaum: reservations, front desk, housekeeping, restaurant POS, billing and occupancy reporting.",
            Summary = "Front desk, housekeeping and the restaurant all need the same answer at the same moment. We build hotel software that keeps rooms, bills and staff on one page, including the small properties that do not need an enterprise system.",
            Highlights = new[]
            {
                "Front desk that works at 2 a.m.",
                "Housekeeping status that is current",
                "Restaurant bills on the room or separate"
            },
            Problems = "A double-booked room or a bill that cannot be explained costs more than the software ever will.",
            ProblemItems = new[]
            {
                "Reservations are kept in a diary and on a booking site that do not always agree.",
                "Housekeeping learns about checkouts by phone, so rooms sit empty for hours.",
                "Restaurant charges are written on slips and posted to the room by hand.",
                "Occupancy and revenue are calculated after the month closes."
            },
            Solutions = "One room grid that front desk, housekeeping and management all read from, with charges posted where they are incurred.",
            SolutionItems = new[]
            {
                "Reservation calendar with rate plans, packages and advance handling.",
                "Check-in and check-out with guest documents, ID capture and folio billing.",
                "Housekeeping board with room status and cleaning assignment.",
                "Restaurant POS that posts to the room folio or bills separately."
            },
            Features = new[]
            {
                new SolutionFeature("Reservations", "Availability across room types, rate plans and seasonal pricing."),
                new SolutionFeature("Front desk", "Check-in, check-out, room moves, wake-up calls and guest history."),
                new SolutionFeature("Housekeeping", "Live room status, task assignment and inspection."),
                new SolutionFeature("Restaurant POS", "Table orders, KOT printing, room posting and split bills."),
                new SolutionFeature("Billing", "Folio with all charges, GST slabs and company or travel-agent billing."),
                new SolutionFeature("Reporting", "Occupancy, ARR, revenue by outlet and outstanding balances.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "REST APIs", "Thermal KOT printing", "Payment gateway integration", "Channel manager APIs" },
            Process = new[]
            {
                new SolutionStep("Property walkthrough", "Front desk, housekeeping and restaurant routines are observed across a full day."),
                new SolutionStep("Rooms and rates", "Room types, rate plans and packages are configured before go-live."),
                new SolutionStep("Pilot weekend", "The system runs alongside the existing process on a busy weekend."),
                new SolutionStep("Go-live", "Cutover on a quiet day, with staff training completed beforehand.")
            },
            Benefits = new[]
            {
                "No double bookings from competing records",
                "Rooms cleaned and resold faster because status is visible",
                "Restaurant revenue captured instead of lost on slips",
                "Occupancy and revenue known daily, not monthly"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: 40-room hotel",
                    "A hotel keeps reservations in a diary, with housekeeping informed by intercom and restaurant charges on paper slips.",
                    "A room grid shared by front desk and housekeeping, with the restaurant posting charges to the folio directly. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Does it work for a lodge with few rooms?", "Yes. The same software runs on a smaller room count; you pay for the modules you use, and a lodge can start with reservations, front desk and billing only."),
                new FaqItem("Can it connect to booking sites?", "Where a channel manager or an OTA provides an API, availability and reservations can be synchronised. We confirm which integrations are available for your listings during scoping."),
                new FaqItem("Will restaurant billing work offline?", "The POS is designed to keep billing on the local network even when the internet link is down, syncing when it returns."),
                new FaqItem("Do you support GST invoicing?", "Yes, including the slab structure that applies to room tariffs and restaurant service."),
                new FaqItem("How long does installation take?", "A single property is usually configured and trained within a few weeks; multi-property rollouts are phased by location.")
            },
            RelatedSlugs = new[] { "custom-software-development", "billing-inventory-software", "website-development", "crm-development" }
        },
        new()
        {
            Slug = "school-management-software",
            Kind = "industry",
            Label = "School Management",
            Eyebrow = "Industry",
            H1 = "School Management Software in Belgaum",
            Title = "School Management Software in Belgaum | CodeMind",
            Description = "School management software for schools and colleges in Belgaum: admissions, attendance, fees, exams, report cards, transport and parent communication.",
            Summary = "Schools run on deadlines that cannot slip: fee dates, attendance registers, exam schedules and results. We build software that removes the re-entry between those deadlines and gives parents a straight answer.",
            Highlights = new[]
            {
                "Admissions to report cards in one record",
                "Fee collection with receipts and dues",
                "Parent app for attendance and results"
            },
            Problems = "A school office re-enters the same student data at admission, attendance, exams and fees — and parents still have to visit to ask.",
            ProblemItems = new[]
            {
                "Admission forms are filled on paper and typed again into a register and an exam sheet.",
                "Fee dues are tracked in a ledger, and reminders are made by phone calls.",
                "Report cards are calculated by hand for every section, then checked again.",
                "Parents call the office for attendance, results and fee balance, which consumes staff time."
            },
            Solutions = "One student record that admissions creates and every other process reads from, with a parent-facing view of the same data.",
            SolutionItems = new[]
            {
                "Admissions with document capture and automatic student ID allocation.",
                "Attendance by class and period, with absent notifications to parents.",
                "Fee structures, concessions, receipts, dues and reminders.",
                "Exams, marks entry, grade calculation and printable report cards."
            },
            Features = new[]
            {
                new SolutionFeature("Admissions", "Enquiry tracking, application forms, documents and seat allocation."),
                new SolutionFeature("Attendance", "Daily and period-wise marking, with SMS or app notification to parents."),
                new SolutionFeature("Fees", "Fee heads, instalments, concessions, receipts and ageing of dues."),
                new SolutionFeature("Examinations", "Exam setup, marks entry, grades, ranks and report card templates."),
                new SolutionFeature("Communication", "Circulars, notices and reminders delivered in-app and by SMS."),
                new SolutionFeature("Transport and staff", "Route and stop allocation, vehicle tracking records and staff attendance.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "Android (Kotlin)", "REST APIs", "SMS gateway", "PDF report generation" },
            Process = new[]
            {
                new SolutionStep("Office study", "Admission, accounts and exam-cell routines are observed across one term cycle."),
                new SolutionStep("Data setup", "Classes, sections, subjects, fee heads and staff are configured with your data."),
                new SolutionStep("Term pilot", "Attendance and fees run first, because they create daily data."),
                new SolutionStep("Exam cycle", "Marks entry and report cards are handled in a supervised first cycle.")
            },
            Benefits = new[]
            {
                "Student data entered once and reused everywhere",
                "Fee collection with receipts that reconcile to the ledger",
                "Report cards produced in minutes, not days",
                "Fewer routine calls to the office because parents can check themselves"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: school with 1,200 students",
                    "Attendance is marked in registers, fees in a ledger and results in spreadsheets that are merged by hand.",
                    "Attendance on a teacher app, fees at the counter with instant receipts, and report cards generated from entered marks. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Can teachers mark attendance on a phone?", "Yes. A teacher-facing app or mobile web screen marks attendance by class in a few taps, and parents receive the notification the same day."),
                new FaqItem("How are report cards handled?", "Grade rules and templates are configured for your board and class structure, then generated as printable PDFs from the marks entered."),
                new FaqItem("Does it handle fee concessions and instalments?", "Yes. Fee heads, instalments, concessions and fine rules are configured per class, with receipts and a dues report."),
                new FaqItem("Is parent data protected?", "Access is role-based, and parents see only their own child. Staff actions on records are logged."),
                new FaqItem("What does school management software cost?", "It depends on student count, modules and whether you need a parent app. We quote a fixed price per phase so a school can start with attendance and fees.")
            },
            RelatedSlugs = new[] { "custom-software-development", "mobile-app-development", "website-development", "billing-inventory-software" }
        },
        new()
        {
            Slug = "billing-inventory-software",
            Kind = "industry",
            Label = "Billing & Inventory",
            Eyebrow = "Industry",
            H1 = "Billing and Inventory Software in Belgaum",
            Title = "Billing & Inventory Software in Belgaum | CodeMind",
            Description = "Billing and inventory software for shops, distributors and warehouses in Belgaum: GST invoices, barcode stock control, purchases, dues and reports.",
            Summary = "A billing counter that queues and a stock figure that disagrees with the shelf cost money every day. We build billing and inventory software that keeps the counter fast and the stock honest.",
            Highlights = new[]
            {
                "Counter billing that keeps the queue moving",
                "Stock that matches the shelf",
                "GST invoices and reports without extra work"
            },
            Problems = "The billing package and the stock register are usually two systems with one person reconciling them at night.",
            ProblemItems = new[]
            {
                "Stock is counted monthly, and differences are written off without a cause.",
                "Purchases are entered twice, once in the supplier file and once in the billing software.",
                "Price changes reach some counters and not others.",
                "Outstanding customer dues are known only to the person who maintains the ledger."
            },
            Solutions = "Billing and stock share one database, so every sale, return and purchase moves the same stock figure.",
            SolutionItems = new[]
            {
                "Fast keyboard-driven billing with barcode scanning and item search.",
                "Purchase entry that updates stock, cost and payables in one step.",
                "Multi-counter and multi-branch stock with transfers.",
                "Dues, ageing and collection reports that match the ledger."
            },
            Features = new[]
            {
                new SolutionFeature("GST billing", "Tax invoices, credit notes and returns, with HSN summaries."),
                new SolutionFeature("Barcode and labels", "Barcode generation, label printing and scanning at the counter."),
                new SolutionFeature("Stock control", "Batches, expiry, reorder levels and physical verification."),
                new SolutionFeature("Purchases and payables", "Supplier orders, GRN, returns and payment tracking."),
                new SolutionFeature("Multi-branch", "Counter-wise stock, transfers and consolidated reporting."),
                new SolutionFeature("Offers and pricing", "Price lists, discounts and scheme rules applied consistently.")
            },
            Technologies = new[] { ".NET (C#)", "ASP.NET Core", "SQL Server", "REST APIs", "Barcode scanners", "Thermal receipt printing", "Android (Kotlin)" },
            Process = new[]
            {
                new SolutionStep("Counter observation", "We watch a peak hour at the counter and note every keystroke that slows it."),
                new SolutionStep("Data load", "Item masters, barcodes, opening stock and customer balances are loaded and verified."),
                new SolutionStep("Parallel billing", "The new system bills alongside the old one for an agreed period."),
                new SolutionStep("Cutover", "The old package is retired after stock and dues reconcile.")
            },
            Benefits = new[]
            {
                "Faster billing at peak hours",
                "Stock differences traced to a transaction, not written off",
                "Purchases entered once",
                "Dues collected on time because ageing is visible"
            },
            Scenarios = new[]
            {
                new SolutionScenario(
                    "Illustrative: retail distributor",
                    "A distributor bills from one package and keeps stock in a spreadsheet, reconciled monthly.",
                    "One system where billing moves stock, purchase entry updates cost, and a stock verification report shows the variance by item. Illustrative, not a delivered client project.")
            },
            Faqs = new[]
            {
                new FaqItem("Will it work with our existing barcode scanners and printers?", "Yes. Standard USB or Bluetooth scanners and thermal printers are supported; we test your devices during setup."),
                new FaqItem("Can it run without internet?", "The counter application can run on the local network and sync to the server, so billing continues during an internet outage."),
                new FaqItem("Can we migrate from our current billing software?", "Item masters, customers, opening stock and balances are imported and reconciled before cutover."),
                new FaqItem("Does it support multiple shops?", "Yes, with counter-wise stock, inter-branch transfers and consolidated reports for the owner."),
                new FaqItem("How much does billing software cost in Belgaum?", "It depends on counters, items, branches and integrations. We quote a fixed price after seeing the counter workflow; a single-counter shop needs far less than a multi-branch distributor.")
            },
            RelatedSlugs = new[] { "erp-software-development", "manufacturing-erp-software", "custom-software-development", "hotel-management-software" }
        }
    };
}
