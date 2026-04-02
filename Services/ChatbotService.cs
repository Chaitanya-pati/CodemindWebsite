using System.Text;
using System.Text.RegularExpressions;

namespace Website.Services
{
    // ── Conversation turn ─────────────────────────────────────────────────────

    public class ConversationTurn
    {
        public string Role { get; set; } = "";
        public string Content { get; set; } = "";
    }

    // ── Detected intent enum ─────────────────────────────────────────────────

    public enum Intent
    {
        Greeting, Farewell, ThankYou, Help,
        BusinessIntro, ProblemReport, FeatureInquiry,
        PriceInquiry, TimelineInquiry, ProcessInquiry,
        ServiceInquiry, IndustryInquiry, TechInquiry,
        SupportInquiry, TestimonialInquiry, AboutCompany,
        ContactInquiry, FollowUp, Unknown
    }

    // ── Session context ───────────────────────────────────────────────────────

    public class SessionContext
    {
        public List<IndustryEntry> KnownIndustries { get; set; } = new();
        public string CombinedUserText { get; set; } = "";
        public List<string> MentionedProblems { get; set; } = new();
        public List<string> SuggestedFeatures { get; set; } = new();
        public int TurnCount { get; set; }
        public bool HasBusinessContext => KnownIndustries.Count > 0;
    }

    // ── Main service ──────────────────────────────────────────────────────────

    public class ChatbotService
    {
        private static readonly Random _rng = new();

        // ── Service catalogue ─────────────────────────────────────────────────

        internal static readonly Dictionary<string, ServiceInfo> Services = new(StringComparer.OrdinalIgnoreCase)
        {
            ["android"] = new("Android / Mobile App Development", "📱", new[]
            {
                "Custom Android apps for phones & tablets",
                "Google Play Store publishing and ongoing updates",
                "Push notifications to engage users in real time",
                "Offline mode — apps work without internet",
                "Integration with cameras, GPS, barcode scanners, and hardware",
                "Role-based access for managers, staff, and customers"
            }),
            ["web"] = new("Web Development & Portals", "🌐", new[]
            {
                "Professional business websites, optimised for all devices",
                "Customer-facing portals (booking, ordering, tracking)",
                "Admin dashboards and management panels",
                "E-commerce stores with secure payment gateways",
                "Fast-loading, SEO-ready pages to rank on Google",
                "CMS so you can update content without needing a developer"
            }),
            ["desktop"] = new("Desktop & ERP Software", "🖥️", new[]
            {
                "Custom billing, invoicing, and POS software",
                "Inventory and stock management systems",
                "ERP covering production, HR, accounts, and procurement",
                "Automated daily/weekly/monthly reports and analytics",
                "Secure multi-user access with audit trails",
                "Integration with printers, scanners, and other hardware"
            }),
            ["iot"] = new("IoT & Automation Solutions", "📡", new[]
            {
                "Smart sensor networks for real-time machine monitoring",
                "Remote control of equipment from phone or dashboard",
                "Automated alerts when parameters go out of range",
                "Data logging for quality control and compliance",
                "GPS-based fleet and asset tracking",
                "Energy monitoring and smart utility management"
            }),
            ["marketing"] = new("Digital Marketing", "📣", new[]
            {
                "Google SEO so customers find you online",
                "Social media management across platforms",
                "Targeted paid advertising (Google Ads, Meta Ads)",
                "Email and WhatsApp marketing campaigns",
                "Brand identity and content creation",
                "Analytics and monthly performance reporting"
            })
        };

        // ── Industry catalogue ────────────────────────────────────────────────

        internal static readonly List<IndustryEntry> Industries = new()
        {
            new("Education", "🎓",
                "schools, colleges, training centres, coaching institutes, and e-learning platforms",
                new[]
                {
                    "Student attendance and leave management",
                    "Online exam and assignment system",
                    "Fee collection and receipt generation",
                    "Parent-teacher communication app",
                    "Digital marksheets and report cards",
                    "E-learning portal with video lessons and quizzes",
                    "Library management and book tracking",
                    "Staff payroll and timetable scheduling"
                },
                new[] { "school","college","university","coaching","tuition","training center","training centre","institute","education","e-learning","elearning","academy","preschool","kindergarten","daycare","lms","tutorial","classes","teacher","student","admission","batch","lecture","course","exam","curriculum","cbse","icse","board" },
                new[] { "android","web","desktop" }),

            new("Healthcare", "🏥",
                "hospitals, clinics, pharmacies, nursing homes, and home care providers",
                new[]
                {
                    "Patient registration and record management (EMR)",
                    "Doctor appointment booking and scheduling",
                    "Medicine inventory and expiry tracking",
                    "Billing, insurance, and invoice management",
                    "Lab report and diagnostic management",
                    "Home nursing / home care coordination app",
                    "Telemedicine and video consultation portal",
                    "Staff duty roster and attendance tracking"
                },
                new[] { "hospital","clinic","pharmacy","pharma","doctor","nursing","medical","patient","healthcare","health care","diagnostic","lab","laboratory","dental","physiotherapy","ayurveda","care home","nursing home","home care","wellness","dietician","nutrition","surgeon","specialist","opd","ipd","icu","ambulance","medicine","drug","prescription","pathology" },
                new[] { "android","web","desktop" }),

            new("Hotel & Hospitality", "🏨",
                "hotels, resorts, restaurants, and hospitality businesses",
                new[]
                {
                    "Room booking and reservation management",
                    "Check-in / check-out and guest profile system",
                    "Housekeeping and maintenance tracking",
                    "Restaurant POS and room service billing",
                    "Online booking widget for your website",
                    "Guest feedback and review management",
                    "Banquet and event booking management",
                    "Revenue and occupancy analytics"
                },
                new[] { "hotel","resort","hospitality","motel","boutique hotel","spa","banquet","catering","event venue","guest house","accommodation","property management","room","check-in","reservation","reception","front desk","concierge","rms","pms","channel manager" },
                new[] { "android","web","desktop" }),

            new("Lodging & PG", "🏠",
                "lodges, PGs, hostels, guest houses, and service apartments",
                new[]
                {
                    "Daily/monthly booking and bed management",
                    "Room availability and occupancy tracker",
                    "Guest registration and ID verification",
                    "Rent collection and payment reminders",
                    "Occupancy reports and revenue tracking",
                    "Maintenance request and complaint management",
                    "WhatsApp or SMS alerts to guests"
                },
                new[] { "lodge","lodging","pg","paying guest","hostel","dormitory","service apartment","homestay","airbnb","bed and breakfast","b&b","inn","tenant","room rent","mess","boarding","bachelors accommodation" },
                new[] { "android","web","desktop" }),

            new("Food & Restaurant", "🍽️",
                "restaurants, cafes, bakeries, cloud kitchens, and food businesses",
                new[]
                {
                    "Restaurant POS with table and order management",
                    "Online food ordering (website and app)",
                    "Kitchen Display System (KDS) for chefs",
                    "Home delivery and rider tracking",
                    "Menu management and pricing updates",
                    "Customer loyalty and rewards programme",
                    "Daily sales and GST reports",
                    "Inventory tracking for ingredients"
                },
                new[] { "restaurant","cafe","bakery","food","kitchen","canteen","mess","dhaba","fast food","cloud kitchen","tiffin","catering","eatery","pizzeria","burger","coffee shop","sweets","snacks","juice","barbeque","bbq","caterer","dabba","zomato","swiggy","food delivery","qsr" },
                new[] { "android","web","desktop","marketing" }),

            new("IT & Technology", "💻",
                "IT companies, software agencies, startups, and tech service providers",
                new[]
                {
                    "Internal project and task management tool",
                    "Client portal and ticketing system",
                    "Team collaboration and document sharing platform",
                    "Server and infrastructure monitoring dashboard",
                    "Automated reporting and invoicing for clients",
                    "SaaS product development and white-labelling",
                    "DevOps automation and CI/CD setup"
                },
                new[] { "software company","tech company","agency","it company","it services","saas","startup","tech startup","web agency","digital agency","consulting","bpo","kpo","msp","software firm","app company","developer","programmer","coder","product company" },
                new[] { "web","android","desktop" }),

            new("E-Commerce", "🛒",
                "online stores, marketplaces, and D2C brands",
                new[]
                {
                    "Custom e-commerce website with product catalogue",
                    "Inventory sync across online and offline channels",
                    "Secure checkout with multiple payment options",
                    "Order management and delivery tracking",
                    "WhatsApp order management integration",
                    "Customer review and return/refund handling",
                    "Analytics dashboard for sales insights",
                    "SEO and digital ads to drive online traffic"
                },
                new[] { "ecommerce","e-commerce","e commerce","online store","online shop","marketplace","d2c","dropship","sell online","amazon seller","flipkart seller","online retail","meesho","opencart","shopify","woocommerce","magento","catalogue","product listing" },
                new[] { "web","android","marketing" }),

            new("Retail & Shop", "🏪",
                "retail shops, supermarkets, grocery stores, and boutiques",
                new[]
                {
                    "Billing and POS software with barcode scanning",
                    "Real-time inventory and stock management",
                    "GST-compliant invoicing and tax reports",
                    "Customer loyalty and membership system",
                    "Supplier management and purchase orders",
                    "Daily/monthly sales reports and analytics",
                    "Multi-store / multi-branch management",
                    "Scheme and discount management"
                },
                new[] { "retail","shop","supermarket","grocery","mart","kiosk","boutique","showroom","garment shop","clothing store","electronics shop","hardware store","stationary store","stationery","medical store","general store","departmental store","chemist","wholesale","distributor","dealer","merchant","seller","pos","billing","counter","cash register" },
                new[] { "desktop","android","marketing" }),

            new("Manufacturing & Production", "🏭",
                "factories, production units, mills, and fabrication workshops",
                new[]
                {
                    "Production planning and job order management",
                    "Raw material procurement and stock tracking",
                    "Work-in-progress (WIP) tracking by stage",
                    "Quality control and inspection checklists",
                    "Finished goods inventory and dispatch management",
                    "Worker attendance, shifts, and payroll",
                    "Supplier management and purchase orders",
                    "Machine downtime tracking and maintenance schedule",
                    "Full ERP system covering all departments",
                    "Daily production vs target reports"
                },
                new[] { "manufactur","factory","production","fabricat","plant","workshop","mill","milling","flour","steel","iron","metal","plastic","rubber","chemical","textile","garment","paper","cement","brick","tile","wood","furniture","printing","packaging","foundry","casting","forge","auto part","component","assembly","pharmaceutical","medicine manufacture","food processing","beverag","brewery","distillery","agro processing","rice mill","oil mill","flour mill","pulse","dal mill","spinning","weaving","dyeing","processing unit","unit","erp","batch production","make to order","make to stock" },
                new[] { "desktop","iot","android" }),

            new("Agriculture & Farming", "🌾",
                "farms, agribusinesses, and agricultural cooperatives",
                new[]
                {
                    "Crop planning and field activity tracking",
                    "Input cost tracking (seeds, fertiliser, labour)",
                    "Yield and harvest recording per field",
                    "Livestock and poultry management",
                    "Dairy milk collection and payment system",
                    "Farm-to-market supply chain management",
                    "Weather and advisory integration",
                    "Cooperative member and share management"
                },
                new[] { "farm","farming","agriculture","agri","crop","harvest","livestock","poultry","dairy","fishery","aquaculture","greenhouse","nursery","irrigation","fertilizer","seed","grain","commodity","cooperative","fpo","kisan","mandap","mandi","agro","cattle","goat","pig","fish farm","hatchery" },
                new[] { "desktop","android","iot" }),

            new("Logistics & Transport", "🚚",
                "logistics companies, transport operators, and delivery services",
                new[]
                {
                    "Fleet and vehicle tracking with GPS",
                    "Trip sheet and freight billing management",
                    "Driver management and performance tracking",
                    "Delivery order and route optimisation",
                    "Customer shipment tracking portal",
                    "Warehouse inventory management",
                    "Fuel and maintenance expense tracking",
                    "Multi-party billing and lorry receipt management"
                },
                new[] { "logistics","transport","trucking","delivery","courier","fleet","cargo","shipping","freight","warehouse","supply chain","dispatch","driver","vehicle tracking","gps tracking","transporter","lorry","truck","van","bike delivery","last mile","3pl","courier company","dhl","blue dart","parcel" },
                new[] { "desktop","android","iot" }),

            new("Real Estate", "🏗️",
                "real estate agencies, builders, and property management firms",
                new[]
                {
                    "Property listing portal with search and filter",
                    "Lead management and sales CRM",
                    "Construction project milestone tracking",
                    "Rental and lease agreement management",
                    "Society and apartment management system",
                    "Maintenance request and helpdesk for residents",
                    "Client payment and installment tracking",
                    "Digital documentation and e-signature"
                },
                new[] { "real estate","property","builder","construction","architect","interior design","rental","housing society","apartment","plot","land","broker","agent","realty","developer","flat","villa","township","colony","site","project","pg flat","commercial property","co-working" },
                new[] { "web","android","desktop","marketing" }),

            new("Finance & Accounting", "💰",
                "financial services, accounting firms, NBFCs, and fintech businesses",
                new[]
                {
                    "Accounting, bookkeeping, and ledger management",
                    "GST billing and tax return preparation",
                    "Loan and EMI management system",
                    "Chit fund management software",
                    "Payroll and salary management",
                    "Financial reporting and MIS dashboards",
                    "Client and document management for CA firms",
                    "Collections and recovery tracking"
                },
                new[] { "finance","accounting","ca firm","chartered accountant","tax","gst","loan","nbfc","microfinance","insurance","wealth management","stock broker","trading","fintech","bookkeeping","payroll","chit fund","nidhi company","bank","credit","mutual fund","emi","collection","recovery","audit" },
                new[] { "desktop","web","android" }),

            new("Service Business", "🔧",
                "service providers, repair shops, salons, and local service businesses",
                new[]
                {
                    "Customer job card and service request tracking",
                    "Appointment and slot booking system",
                    "Technician / staff job assignment app",
                    "Parts and materials inventory management",
                    "Billing and payment collection software",
                    "Customer history and loyalty programme",
                    "Field service and on-site job management",
                    "Automated service reminders via WhatsApp/SMS"
                },
                new[] { "service","repair","salon","spa","beauty","parlour","tailor","electrician","plumber","mechanic","garage","automobile","car service","bike service","ac repair","tv repair","mobile repair","appliance","home service","handyman","contractor","pest control","cleaning","laundry","dry clean","gym","fitness","yoga","dance","photo studio","event management","wedding planner","security","guard","staffing","manpower" },
                new[] { "android","web","desktop" }),

            new("NGO & Non-Profit", "❤️",
                "NGOs, trusts, foundations, and non-profit organisations",
                new[]
                {
                    "Donor management and fundraising tracker",
                    "Beneficiary database and programme management",
                    "Volunteer coordination and task assignment",
                    "Grant and fund utilisation reporting",
                    "Event and campaign management",
                    "Impact measurement and reporting dashboard",
                    "Online donation portal and payment integration"
                },
                new[] { "ngo","non-profit","nonprofit","trust","charity","foundation","social work","volunteer","donation","beneficiary","csr","grant","ngo","welfare","relief","community","rural development","self help group","shg" },
                new[] { "web","android","desktop" })
        };

        // ── Testimonials ──────────────────────────────────────────────────────

        private static readonly string[] _testimonials =
        {
            "💬 **Ravi Pujari** (Founder, VEDHANTH Home Nursing): \"This software revolutionized our care management. It's intuitive, efficient, and ensures better service delivery for our patients and residents.\"",
            "💬 **Junaid** (CEO, Yatri Lodge): \"Managing bookings has never been easier. The system is seamless, saving us time and ensuring an excellent experience for our guests.\"",
            "💬 **Uttam Devulkar** (Founder, Steel Fabrication): \"The solution streamlined our inventory and production tracking, boosting efficiency and giving us better control over operations.\""
        };

        // ────────────────────────────────────────────────────────────────────
        //  ENTRY POINT
        // ────────────────────────────────────────────────────────────────────

        public string GetResponse(string userMessage, List<ConversationTurn>? history = null)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Could you type your question? I'm here to help!";

            var raw = userMessage.Trim();
            var msg = raw.ToLowerInvariant();
            var ctx = BuildContext(history);

            var intent = ClassifyIntent(msg, ctx);

            return intent switch
            {
                Intent.Greeting       => HandleGreeting(ctx),
                Intent.Farewell       => "Thank you for visiting CodeMind! Feel free to return anytime. Have a great day! 😊",
                Intent.ThankYou       => HandleThankYou(ctx),
                Intent.AboutCompany   => AboutCompany(),
                Intent.ServiceInquiry => HandleServiceInquiry(msg, ctx),
                Intent.IndustryInquiry => AllIndustries(),
                Intent.TestimonialInquiry => Testimonials(),
                Intent.PriceInquiry   => HandlePrice(ctx),
                Intent.TimelineInquiry => HandleTimeline(ctx),
                Intent.ProcessInquiry => HowItWorks(),
                Intent.TechInquiry    => TechnologyInfo(),
                Intent.SupportInquiry => SupportInfo(),
                Intent.ContactInquiry => ContactInfo(),
                Intent.BusinessIntro  => HandleBusinessIntro(msg, raw, ctx),
                Intent.ProblemReport  => HandleProblem(msg, ctx),
                Intent.FeatureInquiry => HandleFeatureInquiry(msg, ctx),
                Intent.FollowUp       => HandleFollowUp(msg, raw, ctx),
                Intent.Help           => HelpMenu(ctx),
                _                     => HandleUnknown(msg, ctx)
            };
        }

        // ────────────────────────────────────────────────────────────────────
        //  INTENT CLASSIFICATION  (scoring-based, not if-else chains)
        // ────────────────────────────────────────────────────────────────────

        private Intent ClassifyIntent(string msg, SessionContext ctx)
        {
            var scores = new Dictionary<Intent, int>
            {
                [Intent.Greeting]          = 0,
                [Intent.Farewell]          = 0,
                [Intent.ThankYou]          = 0,
                [Intent.AboutCompany]      = 0,
                [Intent.ServiceInquiry]    = 0,
                [Intent.IndustryInquiry]   = 0,
                [Intent.TestimonialInquiry]= 0,
                [Intent.PriceInquiry]      = 0,
                [Intent.TimelineInquiry]   = 0,
                [Intent.ProcessInquiry]    = 0,
                [Intent.TechInquiry]       = 0,
                [Intent.SupportInquiry]    = 0,
                [Intent.ContactInquiry]    = 0,
                [Intent.BusinessIntro]     = 0,
                [Intent.ProblemReport]     = 0,
                [Intent.FeatureInquiry]    = 0,
                [Intent.FollowUp]          = 0,
                [Intent.Help]              = 0,
            };

            // ── Greeting ──────────────────────────────────────────────────
            Score(scores, Intent.Greeting, msg, 3, "hello","hi","hey","good morning","good afternoon","good evening","howdy","greetings","namaste","bonjour");
            if (msg.Length < 25 && Has(msg, "hello","hi","hey")) scores[Intent.Greeting] += 4;

            // ── Farewell ──────────────────────────────────────────────────
            Score(scores, Intent.Farewell, msg, 5, "bye","goodbye","see you","later","take care","farewell","good night");

            // ── Thank you ─────────────────────────────────────────────────
            Score(scores, Intent.ThankYou, msg, 4, "thank you","thanks","thank u","thx","tysm","appreciate","grateful","great help","very helpful","nice","awesome","wonderful","perfect","amazing","superb","excellent","brilliant","good response");

            // ── About company ─────────────────────────────────────────────
            Score(scores, Intent.AboutCompany, msg, 3, "who are you","what is codemind","about codemind","about your company","about you","tell me about yourself","what do you do","your company","what kind of company","describe codemind","codemind software");

            // ── Service inquiry ───────────────────────────────────────────
            Score(scores, Intent.ServiceInquiry, msg, 3, "what services","list services","services you offer","all services","what can you build","what do you provide","what do you offer","services","android","mobile app","web development","website","desktop","iot","digital marketing","seo","play store","flutter");
            if (Has(msg, "android","mobile app","web development","website","desktop","desktop app","iot","digital marketing","seo","mobile application","web app"))
                scores[Intent.ServiceInquiry] += 3;

            // ── Industry inquiry ──────────────────────────────────────────
            Score(scores, Intent.IndustryInquiry, msg, 3, "what industries","which industries","industry","sectors","domain","field","industries you serve","which sector","what fields");

            // ── Testimonials ──────────────────────────────────────────────
            Score(scores, Intent.TestimonialInquiry, msg, 4, "testimonial","client review","customer review","feedback","review","success story","case study","past work","portfolio","who have you worked","previous client","client experience","what client say");

            // ── Price inquiry ─────────────────────────────────────────────
            Score(scores, Intent.PriceInquiry, msg, 4, "how much","price","cost","pricing","rate","charges","fee","quotation","quote","budget","affordable","expensive","cheap","tariff","rupee","inr","₹","estimate cost","total cost");

            // ── Timeline inquiry ──────────────────────────────────────────
            Score(scores, Intent.TimelineInquiry, msg, 4, "how long","timeline","duration","how many days","how many weeks","how many months","when will","delivery time","time to build","time to develop","how quickly","fast delivery","quick development","turnaround");

            // ── Process inquiry ───────────────────────────────────────────
            Score(scores, Intent.ProcessInquiry, msg, 4, "how does it work","process","steps","how do you build","development process","how do you work","project flow","workflow","procedure","methodology","how you develop","your process","how you work");

            // ── Tech inquiry ──────────────────────────────────────────────
            Score(scores, Intent.TechInquiry, msg, 4, "technology","tech stack","framework","programming language","platform","tools you use","what technology","built with","developed with","language","react","dotnet",".net","kotlin","flutter","java","python","database","sql","mysql");

            // ── Support inquiry ───────────────────────────────────────────
            Score(scores, Intent.SupportInquiry, msg, 4, "support","maintenance","after delivery","post launch","bug fix","update","upgrade","warranty","after sales","service after","what happens after","ongoing support","lifetime support","annual maintenance");

            // ── Contact inquiry ───────────────────────────────────────────
            Score(scores, Intent.ContactInquiry, msg, 4, "contact","reach you","phone","email","address","get in touch","call you","whatsapp","your number","your email","office","location","where are you","how to contact","consultation","free consultation","book a call","schedule a meeting");

            // ── Business intro ────────────────────────────────────────────
            Score(scores, Intent.BusinessIntro, msg, 4, "i have","i run","i own","i manage","i operate","we have","we run","we own","we manage","we operate","my business","my company","my shop","my store","my factory","our business","our company","i am a","i'm a","i am an","i'm an","we are a","we're a");
            // If the message contains an industry keyword AND a business ownership phrase → strong signal
            if (Industries.Any(i => i.MatchesMessage(msg)) &&
                Has(msg, "i have","i run","i own","my","our","we","i am","i'm","we are","we're"))
                scores[Intent.BusinessIntro] += 5;

            // ── Problem report ────────────────────────────────────────────
            Score(scores, Intent.ProblemReport, msg, 3,
                "problem","issue","challenge","difficulty","struggle","trouble","error",
                "slow","manual","paperwork","lose track","no record","forget","confused",
                "waste time","not efficient","hard to manage","hard to track","difficult",
                "cannot track","can't track","losing data","data loss","no system",
                "no software","outdated","facing","i face","we face","i am facing",
                "we are facing","we have a problem","i have a problem","pain point",
                "not working","doesn't work","annoying","frustrating","tedious",
                "time consuming","repetitive","duplicate","inaccurate","mismatch",
                "shortage","overstock","delay","late","miscommunication","missed","forgot",
                "human error","calculation mistake","loss","leakage","pilferage");

            // ── Feature inquiry ───────────────────────────────────────────
            Score(scores, Intent.FeatureInquiry, msg, 3,
                "feature","functionality","what does it include","what will it have",
                "what is included","tell me more","more details","elaborate","explain",
                "what else","anything else","other features","what about","can you also",
                "more about","expand on","how about","what if","what all","what would",
                "specifications","modules","capabilities","what can the system","does it include","will it have");

            // ── Follow-up (context-dependent) ─────────────────────────────
            if (ctx.HasBusinessContext && ctx.TurnCount > 1)
            {
                scores[Intent.FollowUp] += 2; // Base boost for any message after context established
                if (Has(msg, "yes","sure","ok","okay","alright","go ahead","proceed","sounds good","great","perfect","definitely","of course","absolutely","please","tell me","explain","what about","how about","and","also","also what","what else","can you","could you","would you","should i","do you","is it","are you","will you","how do i","how can i"))
                    scores[Intent.FollowUp] += 3;
                // Short messages after context are almost always follow-ups
                if (msg.Length < 60) scores[Intent.FollowUp] += 2;
            }

            // ── Help ──────────────────────────────────────────────────────
            Score(scores, Intent.Help, msg, 3, "help","what can you do","assist","guide me","i don't know","not sure","confused","where to start","how to begin","what should i ask","what to ask");

            // ── Final decision ────────────────────────────────────────────
            // If pure greeting with no other strong signal, return Greeting
            if (scores[Intent.Greeting] >= 5 && msg.Split(' ').Length <= 3)
                return Intent.Greeting;

            // Pick the highest-scoring intent; fallback if all zero
            var best = scores.OrderByDescending(kv => kv.Value).First();
            return best.Value >= 2 ? best.Key : Intent.Unknown;
        }

        // ────────────────────────────────────────────────────────────────────
        //  CONTEXT BUILDER
        // ────────────────────────────────────────────────────────────────────

        private static SessionContext BuildContext(List<ConversationTurn>? history)
        {
            var ctx = new SessionContext();
            if (history == null || history.Count == 0) return ctx;

            ctx.TurnCount = history.Count;
            var userTexts  = history.Where(h => h.Role == "user").Select(h => h.Content.ToLower()).ToList();
            var allUserMsg = string.Join(" ", userTexts);
            ctx.CombinedUserText = allUserMsg;

            foreach (var ind in Industries)
                if (ind.MatchesMessage(allUserMsg))
                    ctx.KnownIndustries.Add(ind);

            // Collect mentioned problems
            var problemWords = new[] { "problem","issue","challenge","slow","manual","paperwork","track","billing","inventory","staff","attendance","error","mistake","delay","report" };
            foreach (var pw in problemWords)
                if (allUserMsg.Contains(pw)) ctx.MentionedProblems.Add(pw);

            // Collect features already discussed from bot responses
            var botTexts = string.Join(" ", history.Where(h => h.Role == "bot").Select(h => h.Content.ToLower()));
            foreach (var key in Services.Keys)
                if (botTexts.Contains(key)) ctx.SuggestedFeatures.Add(key);

            return ctx;
        }

        // ────────────────────────────────────────────────────────────────────
        //  INTENT HANDLERS
        // ────────────────────────────────────────────────────────────────────

        private string HandleGreeting(SessionContext ctx)
        {
            if (ctx.TurnCount > 0 && ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                return $"Welcome back! We were discussing solutions for your {ind.Emoji} **{ind.Label}** business. How can I help you further? Feel free to ask about features, pricing, timelines, or anything else!";
            }
            return Pick(new[]
            {
                "Hello! I'm CodeMind's AI assistant. Describe your business and I'll suggest the perfect software solution — or ask me anything about our services, industries, or pricing!",
                "Hi there! Welcome to CodeMind Software Solutions. Tell me what kind of business you run and I'll tailor a recommendation just for you!",
                "Hey! Great to have you here. What kind of business are you looking to digitise? I'll suggest exactly what CodeMind can build for you."
            });
        }

        private string HandleThankYou(SessionContext ctx)
        {
            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                return $"You're welcome! 😊 If you have more questions about your {ind.Emoji} **{ind.Label}** solution — features, pricing, timelines, or anything else — just ask. We're here to help!";
            }
            return "You're welcome! 😊 Is there anything else I can help you with about our services or solutions?";
        }

        private string HandleBusinessIntro(string msg, string raw, SessionContext ctx)
        {
            var matched = Industries.Where(i => i.MatchesMessage(msg)).ToList();
            if (matched.Count > 0) return BuildSolutionResponse(matched, msg);

            return "That sounds like a great business! CodeMind builds **custom software tailored exactly to your needs**.\n\n" +
                   "To give you the best recommendation, could you tell me:\n" +
                   "• What **industry** or sector are you in?\n" +
                   "• What is the **biggest problem** you want software to solve?\n" +
                   "• Who will use it — your staff, your customers, or both?\n\n" +
                   "The more you share, the better I can tailor my suggestion!";
        }

        private string HandleProblem(string msg, SessionContext ctx)
        {
            var sb = new StringBuilder();
            var industries = ctx.HasBusinessContext ? ctx.KnownIndustries
                           : Industries.Where(i => i.MatchesMessage(msg)).ToList();

            string bizLabel = industries.Count > 0
                ? $"your {industries[0].Emoji} **{industries[0].Label}** business"
                : "your business";

            sb.AppendLine($"🔍 **Understood! Here's how CodeMind can solve that for {bizLabel}:**\n");

            var solutions = ExtractSolutions(msg, industries);
            foreach (var sol in solutions)
                sb.AppendLine($"✓ {sol}");

            if (industries.Count > 0)
            {
                sb.AppendLine($"\n**Related features we build for {industries[0].Label}:**");
                foreach (var ex in industries[0].Examples.Take(4))
                    sb.AppendLine($"• {ex}");
            }

            sb.AppendLine("\nWould you like to know more about any of these features, or shall we talk **pricing** and **timelines**?");
            return sb.ToString().Trim();
        }

        private string HandleFeatureInquiry(string msg, SessionContext ctx)
        {
            if (!ctx.HasBusinessContext)
                return AllServices();

            var sb = new StringBuilder();
            var ind = ctx.KnownIndustries[0];

            sb.AppendLine($"{ind.Emoji} **Complete Feature Set for {ind.Label} Businesses:**\n");
            for (int i = 0; i < ind.Examples.Length; i++)
                sb.AppendLine($"{i + 1}. {ind.Examples[i]}");

            // Add recommended service details
            foreach (var svcKey in ind.RecommendedServices.Take(2))
            {
                if (Services.TryGetValue(svcKey, out var svc))
                {
                    sb.AppendLine($"\n{svc.Emoji} **{svc.Title} features:**");
                    foreach (var b in svc.Bullets.Take(4))
                        sb.AppendLine($"  • {b}");
                }
            }

            sb.AppendLine("\nWant to know about **pricing**, **timelines**, or a specific feature in detail? Just ask!");
            return sb.ToString().Trim();
        }

        private string HandleFollowUp(string msg, string raw, SessionContext ctx)
        {
            // Determine sub-intent of the follow-up
            if (Has(msg, "how much","cost","price","pricing","rate","charges","fee","quote","budget","₹","inr","rupee","affordable","expensive"))
                return HandlePrice(ctx);

            if (Has(msg, "how long","timeline","duration","days","weeks","months","when","delivery","how quickly","fast","quick","turnaround"))
                return HandleTimeline(ctx);

            if (Has(msg, "problem","issue","challenge","difficulty","struggle","trouble","slow","manual","paperwork","track","cannot","can't","lose","losing","error","mistake","delay","late","tedious","repetitive","facing","i face","we face"))
                return HandleProblem(msg, ctx);

            if (Has(msg, "feature","functionality","what does it include","what will it have","tell me more","more details","elaborate","explain","what else","anything else","other features","what about","what all","specifications","modules","capabilities","what can","does it include","will it have"))
                return HandleFeatureInquiry(msg, ctx);

            if (Has(msg, "support","maintenance","after","post","bug","update","upgrade","warranty","service after"))
                return SupportInfo();

            if (Has(msg, "process","how do you","how does","steps","workflow","methodology","how you work","your process"))
                return HowItWorks();

            if (Has(msg, "technology","tech","framework","language","built with","developed with","what technology"))
                return TechnologyInfo();

            if (Has(msg, "testimonial","review","client","feedback","success","case","who have you","past","portfolio"))
                return Testimonials();

            if (Has(msg, "contact","reach","phone","email","call","whatsapp","address","consult","book","schedule","meeting","consultation"))
                return ContactInfo();

            // Generic follow-up — give a contextual summary of what else they can ask
            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                return $"{ind.Emoji} I'm here to help with your **{ind.Label}** business solution!\n\n" +
                       $"You can ask me about:\n" +
                       $"• 📋 **Features** — what exactly will the system include\n" +
                       $"• 💰 **Pricing** — estimated cost for your solution\n" +
                       $"• ⏱️ **Timeline** — how long it takes to build\n" +
                       $"• 🔧 **Problems** — describe a challenge and I'll explain how we solve it\n" +
                       $"• 📞 **Next steps** — how to get started with a free consultation\n\n" +
                       $"What would you like to know?";
            }

            return HandleUnknown(msg, ctx);
        }

        private string HandleServiceInquiry(string msg, SessionContext ctx)
        {
            // Specific service requested
            if (Has(msg, "android","mobile app","play store","smartphone app","phone app","android app","flutter","mobile application"))
                return ServiceDetail("android", ctx);
            if (Has(msg, "website","web app","web development","web design","web portal","online portal","ecommerce website","e-commerce website","webapp"))
                return ServiceDetail("web", ctx);
            if (Has(msg, "desktop","windows app","pc software","desktop app","computer software","erp","billing software","pos software"))
                return ServiceDetail("desktop", ctx);
            if (Has(msg, "iot","smart device","sensor","remote monitor","connected device","automation","smart factory","machine monitoring"))
                return ServiceDetail("iot", ctx);
            if (Has(msg, "digital marketing","seo","social media","marketing","advertise","google ranking","online marketing","google ads","meta ads","instagram"))
                return ServiceDetail("marketing", ctx);

            return AllServices();
        }

        private string HandlePrice(SessionContext ctx)
        {
            var sb = new StringBuilder();

            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                sb.AppendLine($"💰 **Pricing Estimate for Your {ind.Emoji} {ind.Label} Solution:**\n");
            }
            else
            {
                sb.AppendLine("💰 **Pricing Guide — CodeMind Software Solutions:**\n");
            }

            sb.AppendLine("Every project is scoped individually based on features and complexity. Here's a general guide:\n");
            sb.AppendLine("🖥️ **Desktop / ERP / Management Software**");
            sb.AppendLine("  • Basic billing / inventory app: **3–5 weeks | ₹20,000 – ₹60,000**");
            sb.AppendLine("  • Mid-range management system: **6–10 weeks | ₹60,000 – ₹1,50,000**");
            sb.AppendLine("  • Full ERP (multi-module): **3–5 months | ₹1,50,000 – ₹5,00,000**\n");
            sb.AppendLine("📱 **Mobile App (Android)**");
            sb.AppendLine("  • Simple utility app: **4–8 weeks | ₹30,000 – ₹80,000**");
            sb.AppendLine("  • Feature-rich business app: **3–5 months | ₹80,000 – ₹3,00,000**\n");
            sb.AppendLine("🌐 **Website / Web Portal**");
            sb.AppendLine("  • Business website: **2–4 weeks | ₹12,000 – ₹40,000**");
            sb.AppendLine("  • E-commerce store: **6–10 weeks | ₹40,000 – ₹1,50,000**");
            sb.AppendLine("  • Custom web portal / dashboard: **8–16 weeks | ₹80,000 – ₹3,00,000**\n");
            sb.AppendLine("📡 **IoT / Automation**");
            sb.AppendLine("  • Single-device monitoring: **4–8 weeks | ₹40,000 – ₹1,20,000**");
            sb.AppendLine("  • Multi-device + dashboard: **3–6 months | ₹1,00,000 – ₹4,00,000**\n");
            sb.AppendLine("📣 **Digital Marketing** — Monthly retainer from **₹8,000/month**\n");
            sb.AppendLine("📞 **For an exact quote**, use our **Contact section** for a **free consultation** — our team will assess your exact requirements and give you a detailed proposal at no cost!");

            return sb.ToString().Trim();
        }

        private string HandleTimeline(SessionContext ctx)
        {
            var sb = new StringBuilder();

            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                sb.AppendLine($"⏱️ **Typical Timelines for {ind.Emoji} {ind.Label} Solutions:**\n");
            }
            else
            {
                sb.AppendLine("⏱️ **Development Timelines — CodeMind:**\n");
            }

            sb.AppendLine("Timelines depend on scope and feature count. Here's what to expect:\n");
            sb.AppendLine("• **Simple billing / booking system**: 3–5 weeks");
            sb.AppendLine("• **Mobile app (Android)**: 6–12 weeks");
            sb.AppendLine("• **Business website**: 2–4 weeks");
            sb.AppendLine("• **E-commerce store**: 6–10 weeks");
            sb.AppendLine("• **Full management system (multi-module)**: 10–20 weeks");
            sb.AppendLine("• **Full ERP system**: 3–6 months\n");
            sb.AppendLine("**Our delivery process:**");
            sb.AppendLine("1. Free consultation & requirement gathering (1–2 days)");
            sb.AppendLine("2. Proposal + wireframes shared (3–5 days)");
            sb.AppendLine("3. Development with weekly progress updates");
            sb.AppendLine("4. Testing and client review");
            sb.AppendLine("5. Delivery and staff training\n");
            sb.AppendLine("📞 Contact us for an exact timeline for your specific project — consultation is free!");

            return sb.ToString().Trim();
        }

        private string HandleUnknown(string msg, SessionContext ctx)
        {
            // Try to match any industry keyword and give a business response
            var matched = Industries.Where(i => i.MatchesMessage(msg)).ToList();
            if (matched.Count > 0) return BuildSolutionResponse(matched, msg);

            // If context exists, use it
            if (ctx.HasBusinessContext)
                return HandleFollowUp(msg, msg, ctx);

            // Extract any meaningful topic
            string topic = "";
            if (Has(msg, "app","application","software","system","platform","tool","solution","program","programme")) topic = "software solution";
            else if (Has(msg, "online","website","digital","internet")) topic = "web solution";
            else if (Has(msg, "manage","management","track","tracking","monitor")) topic = "management system";
            else if (Has(msg, "automate","automation","automatic")) topic = "automation solution";

            if (!string.IsNullOrEmpty(topic))
                return $"It sounds like you're interested in a **{topic}**! CodeMind specialises in building custom software for all kinds of businesses.\n\n" +
                       "To give you the best recommendation, tell me:\n" +
                       "• What **type of business** do you run?\n" +
                       "• What specific **problem** are you trying to solve?\n\n" +
                       "💡 *Example: \"I run a retail shop and I need a billing and inventory system\"*";

            return "I'm CodeMind's AI assistant, here to help you find the right software solution! 😊\n\n" +
                   "You can ask me:\n" +
                   "• **\"I have a [your business type] business, how can you help?\"**\n" +
                   "• **\"What services do you offer?\"**\n" +
                   "• **\"How much does a billing system cost?\"**\n" +
                   "• **\"I face issues tracking my inventory\"**\n\n" +
                   "Just describe your business or problem and I'll take it from there!";
        }

        // ────────────────────────────────────────────────────────────────────
        //  SOLUTION BUILDER
        // ────────────────────────────────────────────────────────────────────

        private string BuildSolutionResponse(List<IndustryEntry> industries, string msg)
        {
            var sb = new StringBuilder();
            var ind = industries[0];

            sb.AppendLine($"{ind.Emoji} **Great! CodeMind has solid experience in {ind.Label}.**\n");
            sb.AppendLine($"We build custom software for {ind.Description}.\n");
            sb.AppendLine("**Here's what we can build for you:**");
            foreach (var ex in ind.Examples)
                sb.AppendLine($"✓ {ex}");

            // Recommended services
            sb.AppendLine("\n**Recommended Solutions:**");
            foreach (var key in ind.RecommendedServices.Take(3))
            {
                if (Services.TryGetValue(key, out var svc))
                    sb.AppendLine($"• {svc.Emoji} **{svc.Title}** — {svc.Bullets[0]}");
            }

            // Specific insight
            var insight = GetIndustryInsight(msg, ind.Label);
            if (insight != null)
                sb.AppendLine($"\n💡 **Specifically for you:** {insight}");

            sb.AppendLine("\nFeel free to tell me any **specific problem or challenge** you face — or ask about **features**, **pricing**, or **timelines** and I'll give you a detailed answer!");

            return sb.ToString().Trim();
        }

        // ────────────────────────────────────────────────────────────────────
        //  PROBLEM → SOLUTION MAPPER
        // ────────────────────────────────────────────────────────────────────

        private static List<string> ExtractSolutions(string msg, List<IndustryEntry> industries)
        {
            var sols = new List<string>();

            if (Has(msg, "manual","paper","paperwork","register","notebook","pen","handwritten","excel","spreadsheet"))
                sols.Add("Replace paper registers and Excel sheets with a **digital management system** — every record stored safely, searchable instantly");

            if (Has(msg, "track","lose track","cannot track","can't track","no record","record","monitor","visibility"))
                sols.Add("**Real-time tracking dashboard** — see exact stock levels, production output, orders, or any KPI at a glance, from your computer or phone");

            if (Has(msg, "inventory","stock","raw material","material","ingredient","supply","item","product","goods"))
                sols.Add("**Inventory management** — live stock levels, automatic low-stock alerts, purchase order generation, and supplier tracking");

            if (Has(msg, "billing","invoice","payment","collection","dues","unpaid","receipt","gst","tax"))
                sols.Add("**Billing and invoicing software** — generate GST-compliant bills instantly, track paid/pending, send automatic payment reminders");

            if (Has(msg, "production","output","yield","batch","manufacture","make","produce","process"))
                sols.Add("**Production tracking system** — log daily output per batch, compare actual vs planned, track efficiency and wastage");

            if (Has(msg, "quality","defect","rejection","inspection","standard","qc","qa","check"))
                sols.Add("**Quality control module** — digital inspection checklists, defect logging, rejection tracking, and compliance reports");

            if (Has(msg, "staff","employee","worker","labour","labor","attendance","salary","payroll","shift","overtime","leave"))
                sols.Add("**Staff management system** — biometric or manual attendance, shift scheduling, leave tracking, salary calculation, and payslip generation");

            if (Has(msg, "customer","client","buyer","walk-in","lead","enquiry","inquiry","crm","contact","database"))
                sols.Add("**Customer management (CRM)** — complete purchase history, contact details, follow-up reminders, and loyalty tracking for every customer");

            if (Has(msg, "report","analysis","data","insight","decision","information","analytics","dashboard","summary","mis"))
                sols.Add("**Reports and analytics dashboard** — daily, weekly, monthly summaries with charts and trends so you make informed decisions");

            if (Has(msg, "delivery","dispatch","shipping","logistics","transport","order","fulfillment","courier"))
                sols.Add("**Delivery and dispatch tracking** — assign orders to drivers, track delivery status, auto-notify customers, manage returns");

            if (Has(msg, "booking","appointment","reservation","schedule","slot","calendar","availability"))
                sols.Add("**Booking and appointment system** — customers book online themselves, reducing missed appointments and double bookings");

            if (Has(msg, "communication","inform","notify","alert","update","whatsapp","sms","message","reminder"))
                sols.Add("**Automated notifications** — WhatsApp, SMS, or email alerts to customers, staff, and suppliers for important updates");

            if (Has(msg, "supplier","vendor","purchase","procurement","po","order material","raw material order"))
                sols.Add("**Supplier and procurement management** — track purchase orders, compare vendor prices, log GRN, and manage payables");

            if (Has(msg, "machine","equipment","downtime","breakdown","maintenance","asset","service schedule"))
                sols.Add("**Machine and asset maintenance tracker** — schedule preventive maintenance, log breakdowns, track repair history and costs");

            if (Has(msg, "slow","slow process","time consuming","takes too long","delay","late","bottleneck","inefficient"))
                sols.Add("**Process automation** — eliminate manual steps so tasks taking hours complete in minutes; automated workflows reduce delays and errors");

            if (Has(msg, "error","mistake","wrong","incorrect","mismatch","discrepancy","human error","calculation"))
                sols.Add("**Automated data entry and validation** — remove human errors with built-in checks; no more miscalculations or mismatched records");

            if (Has(msg, "online","website","digital","internet","google","visibility","presence","social media","brand"))
                sols.Add("**Digital presence** — professional website + digital marketing to make your business findable online and attract new customers");

            if (Has(msg, "branch","multi location","multi store","multiple","franchise","chain","region"))
                sols.Add("**Multi-branch management** — single dashboard for all locations with consolidated reports, stock transfers, and user access control");

            // Fallback if nothing matched
            if (sols.Count == 0)
            {
                sols.Add("**Custom management system** — tailored exactly to your workflow, eliminating all manual steps and paper-based processes");
                sols.Add("**Centralised data platform** — all your business information in one secure system, accessible from office, home, or phone");
                sols.Add("**Automated reporting** — daily summaries delivered to you automatically, so you always have complete visibility");
                if (industries.Count > 0)
                    sols.Add($"**{industries[0].Label}-specific modules** — built by developers who have already solved these problems for similar businesses");
            }

            return sols.Distinct().Take(5).ToList();
        }

        private static string? GetIndustryInsight(string msg, string industryLabel)
        {
            var label = industryLabel.ToLower();

            if (Has(msg, "flour mill","flour milling","grain mill","rice mill","dal mill","pulse mill","oil mill") || label.Contains("manufactur"))
            {
                if (Has(msg, "flour","milling","grain","rice","dal","pulse","oil mill"))
                    return "For a milling business, we build a **production tracking system** monitoring daily output, raw material (input vs flour/oil output), batch-wise yield, packaging, and dispatch — full digital control of your mill from one screen.";
                return "For manufacturing, an **ERP system** covers production planning, raw material tracking, quality control, worker attendance, and dispatch — all departments in one integrated platform.";
            }
            if (Has(msg, "steel","iron","metal","fabricat")) return "For a fabrication business, we build **job order and material tracking** — log every order, track raw material consumed per job, manage cutting/welding stages, and auto-generate delivery challans.";
            if (Has(msg, "restaurant","cafe","food","dhaba","canteen")) return "A **Restaurant POS + online ordering system** handles table billing, kitchen order display, home delivery management, and daily GST reports — all from one tablet or computer.";
            if (Has(msg, "hospital","clinic","doctor","nursing","medical")) return "A **Patient Management System** digitises appointments, EMR, pharmacy, lab reports, and billing in one platform — reducing paperwork by over 80%.";
            if (Has(msg, "school","college","coaching","training","institute")) return "A **School/Institute Management System** handles admissions, attendance, fee collection, exams, and parent communication — making administration completely paperless.";
            if (Has(msg, "lodge","hotel","resort","pg","hostel")) return "A **Property Management System** handles bookings, check-in/check-out, billing, and housekeeping from a single dashboard — accessible from any device.";
            if (Has(msg, "retail","shop","grocery","supermarket","billing","pos")) return "A **POS + Inventory System** with barcode scanning lets you bill in seconds, track stock, alert for low items, and generate daily sales reports automatically.";
            if (Has(msg, "transport","logistics","fleet","delivery","trucking")) return "**GPS fleet tracking + delivery management** lets you monitor vehicles live, assign routes efficiently, and send auto-updates to customers about their deliveries.";
            if (Has(msg, "farm","agriculture","crop","dairy","poultry")) return "**Farm management software** tracks crop cycles, input costs, yield per field, and connects to supply chain partners for better market access.";
            if (Has(msg, "ecommerce","online store","sell online")) return "A **custom e-commerce platform** with integrated inventory, payment gateway, order management, and digital marketing can take your business from local to national reach.";

            return null;
        }

        // ────────────────────────────────────────────────────────────────────
        //  STATIC RESPONSES
        // ────────────────────────────────────────────────────────────────────

        private string AboutCompany() =>
            "🏢 **CodeMind Software Solutions**\n\n" +
            "We craft **custom software precisely tailored** to each client's needs — transforming business ideas into powerful digital experiences.\n\n" +
            "**What we build:**\n" +
            "• 📱 Android & Mobile Apps\n" +
            "• 🌐 Websites & Web Portals\n" +
            "• 🖥️ Desktop & ERP Software\n" +
            "• 📡 IoT & Automation Solutions\n" +
            "• 📣 Digital Marketing\n\n" +
            "**Industries we serve:** Education, Healthcare, Manufacturing, Retail, Hospitality, Logistics, Agriculture, Finance, Real Estate, and many more.\n\n" +
            "**Our promise:** No off-the-shelf software that almost fits. Every system is built ground-up for your specific workflow.\n\n" +
            "Tell me about your business and I'll suggest exactly how we can help!";

        private string ContactInfo() =>
            "📞 **Get in Touch with CodeMind**\n\n" +
            "We offer a **completely free consultation** — no commitment. Our team will understand your requirements and propose the best solution with clear pricing.\n\n" +
            "👉 **Scroll down** to the Contact section on this page and fill in the form — we'll reach out within 24 hours.\n\n" +
            "**What happens next:**\n" +
            "1. Our team calls/WhatsApps you to understand your requirements\n" +
            "2. We share a detailed proposal with features and pricing\n" +
            "3. You approve and we begin development with regular updates\n\n" +
            "Not ready to contact yet? Tell me your requirements and I can give you a **rough cost estimate** right here!";

        private string Testimonials() =>
            $"⭐ **What Our Clients Say**\n\n{string.Join("\n\n", _testimonials)}\n\n" +
            "We have successfully delivered solutions across **nursing homes, lodges, steel fabrication units, schools, retail shops**, and many more industries. Your business could be next!";

        private string AllServices() =>
            "🛠️ **Our Services**\n\n" +
            "1. 📱 **Android / Mobile App Development**\n" +
            "   Customer apps, staff apps, delivery apps, and more\n\n" +
            "2. 🌐 **Web Development & Portals**\n" +
            "   Business websites, booking portals, e-commerce, dashboards\n\n" +
            "3. 🖥️ **Desktop & ERP Software**\n" +
            "   Billing, inventory, ERP, management systems for Windows/Mac\n\n" +
            "4. 📡 **IoT & Automation Solutions**\n" +
            "   Smart sensors, remote monitoring, machine tracking\n\n" +
            "5. 📣 **Digital Marketing**\n" +
            "   SEO, social media, Google Ads, online brand building\n\n" +
            "Tell me about your business and I'll recommend which combination fits you best!";

        private string AllIndustries() =>
            "🏭 **Industries We Serve**\n\n" +
            "• 🎓 Education (schools, colleges, coaching, e-learning)\n" +
            "• 🏥 Healthcare (hospitals, clinics, pharmacies, nursing homes)\n" +
            "• 🏨 Hotel & Hospitality (hotels, resorts, banquets)\n" +
            "• 🏠 Lodging & PG (lodges, hostels, guest houses, PGs)\n" +
            "• 🍽️ Food & Restaurant (restaurants, cafes, bakeries, cloud kitchens)\n" +
            "• 💻 IT & Technology Services\n" +
            "• 🛒 E-Commerce & Online Retail\n" +
            "• 🏪 Retail & Shop Management\n" +
            "• 🏭 Manufacturing & Production (mills, factories, fabrication)\n" +
            "• 🌾 Agriculture & Farming\n" +
            "• 🚚 Logistics & Transport\n" +
            "• 🏗️ Real Estate & Construction\n" +
            "• 💰 Finance & Accounting\n" +
            "• 🔧 Service Businesses (salons, repair shops, garages)\n" +
            "• ❤️ NGO & Non-Profit\n\n" +
            "Don't see your industry? Tell me your business — we work with **all kinds of businesses** and can build a solution for any workflow!";

        private string ServiceDetail(string key, SessionContext? ctx = null)
        {
            if (!Services.TryGetValue(key, out var svc)) return AllServices();
            var bullets = string.Join("\n", svc.Bullets.Select(b => $"✓ {b}"));
            var suffix = ctx?.HasBusinessContext == true
                ? $"\n\nFor your {ctx.KnownIndustries[0].Emoji} **{ctx.KnownIndustries[0].Label}** business, this would include: {ctx.KnownIndustries[0].Examples[0]}, {ctx.KnownIndustries[0].Examples[1]}, and more."
                : "\n\nTell me about your business and I'll show you exactly how this fits your needs!";
            return $"{svc.Emoji} **{svc.Title}**\n\n{bullets}{suffix}";
        }

        private string HowItWorks() =>
            "⚙️ **How We Work with You**\n\n" +
            "1. 📞 **Free Consultation** — We understand your requirements in detail (no commitment)\n" +
            "2. 📄 **Proposal & Plan** — We share a clear solution proposal with features, timeline, and cost\n" +
            "3. 🔨 **Development** — We build the system with regular updates and demos\n" +
            "4. ✅ **Testing & QA** — Thorough testing before delivery\n" +
            "5. 🎓 **Delivery & Training** — We hand over and train your team to use it confidently\n" +
            "6. 🔧 **Ongoing Support** — We remain available after launch for questions, bugs, and updates\n\n" +
            "We work **collaboratively** — you're involved at every stage so the final product matches exactly what you need.";

        private string TechnologyInfo() =>
            "💻 **Our Technology Stack**\n\n" +
            "We select the right tools for each project:\n\n" +
            "• 📱 **Mobile**: Android (Kotlin/Java), Flutter (cross-platform iOS+Android)\n" +
            "• 🌐 **Web**: ASP.NET Core, React, Next.js, HTML/CSS/JavaScript\n" +
            "• 🖥️ **Desktop**: .NET WinForms, WPF, Electron\n" +
            "• 📡 **IoT**: Arduino, Raspberry Pi, MQTT, REST APIs\n" +
            "• 🗄️ **Databases**: SQL Server, MySQL, PostgreSQL, SQLite, MongoDB\n" +
            "• ☁️ **Cloud**: Azure, AWS, DigitalOcean, VPS hosting\n" +
            "• 🔌 **Integrations**: Payment gateways, WhatsApp API, SMS, barcode, RFID\n\n" +
            "We always recommend the stack that **best fits your budget, timeline, and scalability needs** — not just whatever is trendy.";

        private string SupportInfo() =>
            "🔧 **Support & Maintenance**\n\n" +
            "We don't just build and disappear. CodeMind provides:\n\n" +
            "• **Bug fixes** — Any issues after delivery are resolved promptly\n" +
            "• **Feature updates** — Add new capabilities as your business grows\n" +
            "• **Staff training** — We train your team until they're fully comfortable\n" +
            "• **User documentation** — Clear manuals, video guides, and help files\n" +
            "• **24/7 support options** — Via call, email, WhatsApp, or on-site visits\n" +
            "• **Annual Maintenance Contracts (AMC)** — Fixed yearly fee for ongoing support\n\n" +
            "Our typical warranty period is **6 months** post-delivery, after which AMC plans are available.";

        private string HelpMenu(SessionContext ctx)
        {
            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                return $"I'm discussing a {ind.Emoji} **{ind.Label}** solution with you. Here's what you can ask me next:\n\n" +
                       $"• 📋 **Features** — \"What all features will the system have?\"\n" +
                       $"• 💰 **Pricing** — \"How much will it cost?\"\n" +
                       $"• ⏱️ **Timeline** — \"How long will it take to build?\"\n" +
                       $"• 🔍 **Problem** — Describe any specific challenge you face\n" +
                       $"• 🔧 **Technology** — \"What technology will you use?\"\n" +
                       $"• 📞 **Get Started** — \"How do I contact you?\"";
            }
            return "I'm CodeMind's AI assistant. Here's what I can help with:\n\n" +
                   "• **Describe your business** → I'll recommend the right solution\n" +
                   "• **Tell me a problem you face** → I'll explain how we solve it\n" +
                   "• Ask about **services**, **industries**, **pricing**, or **timelines**\n" +
                   "• Read **client reviews** and success stories\n\n" +
                   "💡 *Try: \"I run a flour milling business, what can you build for me?\"*";
        }

        // ────────────────────────────────────────────────────────────────────
        //  HELPERS
        // ────────────────────────────────────────────────────────────────────

        private static void Score(Dictionary<Intent, int> scores, Intent intent, string msg, int weight, params string[] keywords)
        {
            foreach (var kw in keywords)
                if (msg.Contains(kw, StringComparison.OrdinalIgnoreCase))
                    scores[intent] += weight;
        }

        private static bool Has(string message, params string[] keywords) =>
            keywords.Any(k => message.Contains(k, StringComparison.OrdinalIgnoreCase));

        private static T Pick<T>(T[] items) => items[_rng.Next(items.Length)];
    }

    // ── Supporting models ─────────────────────────────────────────────────────

    public class ServiceInfo
    {
        public string Title { get; }
        public string Emoji { get; }
        public string[] Bullets { get; }
        public ServiceInfo(string title, string emoji, string[] bullets)
        { Title = title; Emoji = emoji; Bullets = bullets; }
    }

    public class IndustryEntry
    {
        public string Label { get; }
        public string Emoji { get; }
        public string Description { get; }
        public string[] Examples { get; }
        public string[] Keywords { get; }
        public string[] RecommendedServices { get; }

        public IndustryEntry(string label, string emoji, string description,
            string[] examples, string[] keywords, string[] recommendedServices)
        {
            Label = label; Emoji = emoji; Description = description;
            Examples = examples; Keywords = keywords; RecommendedServices = recommendedServices;
        }

        public bool MatchesMessage(string lowerMsg) =>
            Keywords.Any(k => lowerMsg.Contains(k, StringComparison.OrdinalIgnoreCase));
    }
}
