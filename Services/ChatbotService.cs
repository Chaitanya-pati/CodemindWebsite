using System.Text;

namespace Website.Services
{
    // ── Conversation turn ─────────────────────────────────────────────────────

    public class ConversationTurn
    {
        public string Role { get; set; } = "";    // "user" or "bot"
        public string Content { get; set; } = "";
    }

    // ── Session context extracted from history ────────────────────────────────

    public class SessionContext
    {
        public List<IndustryEntry> KnownIndustries { get; set; } = new();
        public List<string> KnownProblems { get; set; } = new();
        public List<string> SuggestedServices { get; set; } = new();
        public string BusinessDescription { get; set; } = "";
        public bool GreetingDone { get; set; }

        public bool HasBusinessContext => KnownIndustries.Count > 0 || !string.IsNullOrEmpty(BusinessDescription);
    }

    // ── Main chatbot service ──────────────────────────────────────────────────

    public class ChatbotService
    {
        private static readonly Random _rng = new Random();

        // ── Service catalogue ─────────────────────────────────────────────────

        private static readonly Dictionary<string, (string Title, string Emoji, string[] Bullets)> _services =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["android"] = ("Android / Mobile App Development", "📱", new[]
                {
                    "Custom mobile apps for Android phones & tablets",
                    "Google Play Store publishing and updates",
                    "User-friendly interfaces anyone can navigate",
                    "Push notifications to keep users engaged",
                    "Offline functionality so apps work without internet"
                }),
                ["web"] = ("Web Development", "🌐", new[]
                {
                    "Professional websites optimised for all devices",
                    "Online presence that helps customers discover you",
                    "E-commerce stores to sell products online",
                    "Fast-loading, SEO-friendly pages",
                    "Easy content management system (CMS)"
                }),
                ["desktop"] = ("Desktop Applications", "🖥️", new[]
                {
                    "Custom software for Windows / Mac office computers",
                    "Billing, invoicing, and inventory management systems",
                    "Automation tools that eliminate repetitive daily work",
                    "Secure applications that protect your business data",
                    "Hardware integration: printers, scanners, barcode readers"
                }),
                ["iot"] = ("IoT Solutions", "📡", new[]
                {
                    "Smart connected devices that talk to each other",
                    "Remote monitoring of machines, sensors, and equipment",
                    "Automated alerts when something needs attention",
                    "Control systems from your phone, anywhere in the world",
                    "Data collection for analytics and better decision-making"
                }),
                ["marketing"] = ("Digital Marketing", "📣", new[]
                {
                    "More people finding your business on Google (SEO)",
                    "Social media management to engage your audience",
                    "Online ads that reach exactly the right customers",
                    "Email campaigns to keep customers informed and coming back",
                    "Detailed analytics so you know what is working"
                })
            };

        // ── Industry catalogue ────────────────────────────────────────────────

        internal static readonly List<IndustryEntry> Industries = new()
        {
            new("Education", "🎓",
                "schools, colleges, training centres, coaching institutes, and e-learning platforms",
                new[] { "student attendance tracking", "online exam systems", "fee management", "parent-teacher communication apps", "e-learning platforms", "digital report cards" },
                new[] { "school","college","university","coaching","tuition","training center","training centre","institute","education","e-learning","elearning","academy","preschool","kindergarten","daycare","lms" },
                new[] { "android","web","desktop" }),

            new("Healthcare", "🏥",
                "hospitals, clinics, pharmacies, nursing homes, and home care providers",
                new[] { "patient record management", "appointment booking systems", "medicine inventory tracking", "billing and invoicing", "home nursing coordination apps", "telemedicine portals" },
                new[] { "hospital","clinic","pharmacy","doctor","nursing","medical","patient","healthcare","health care","diagnostic","lab","laboratory","dental","physiotherapy","ayurveda","care home","nursing home","home care","wellness","dietician","nutrition" },
                new[] { "android","web","desktop" }),

            new("Hotel & Hospitality", "🏨",
                "hotels, resorts, restaurants, and hospitality businesses",
                new[] { "room booking and reservation systems", "check-in/check-out management", "housekeeping coordination", "restaurant billing (POS)", "guest feedback collection" },
                new[] { "hotel","resort","hospitality","motel","boutique hotel","spa","banquet","catering","event venue","guest house" },
                new[] { "android","web","desktop" }),

            new("Lodging & Accommodation", "🏠",
                "lodges, PGs, guest houses, hostels, and service apartments",
                new[] { "daily/weekly booking management", "room availability tracking", "guest registration", "payment processing", "occupancy reports" },
                new[] { "lodge","lodging","pg","paying guest","hostel","dormitory","service apartment","homestay","airbnb","bed and breakfast","b&b","inn" },
                new[] { "android","web","desktop" }),

            new("Food & Restaurant", "🍽️",
                "restaurants, cafes, bakeries, cloud kitchens, and food businesses",
                new[] { "restaurant POS and order management", "menu and table management", "online food ordering system", "kitchen display system (KDS)", "delivery tracking and management", "customer loyalty programme" },
                new[] { "restaurant","cafe","bakery","food","kitchen","canteen","mess","dhaba","fast food","cloud kitchen","tiffin","catering service","eatery","pizzeria","burger","coffee shop" },
                new[] { "android","web","desktop","marketing" }),

            new("IT & Technology Services", "💻",
                "IT companies, software agencies, and tech service providers",
                new[] { "project management tools", "team collaboration software", "server monitoring", "client portal development", "automated backup and reporting" },
                new[] { "software company","tech company","agency","it company","it services","saas","startup","tech startup","web agency","digital agency","consulting","bpo","kpo" },
                new[] { "web","android","desktop" }),

            new("E-Commerce & Online Retail", "🛒",
                "online stores, marketplaces, and D2C brands",
                new[] { "custom e-commerce website", "product catalogue and inventory management", "shopping cart and secure checkout", "payment gateway integration", "order tracking and delivery management" },
                new[] { "ecommerce","e-commerce","e commerce","online store","online shop","marketplace","d2c","dropship","sell online","amazon seller","flipkart seller","online retail" },
                new[] { "web","android","marketing" }),

            new("Retail & Shop Management", "🏪",
                "retail shops, supermarkets, grocery stores, and boutiques",
                new[] { "billing and POS software", "inventory and stock tracking", "barcode scanning support", "customer loyalty programmes", "daily and monthly sales reports" },
                new[] { "retail","shop","supermarket","grocery","mart","kiosk","boutique","showroom","garment shop","clothing store","electronics shop","hardware store","stationary store" },
                new[] { "desktop","android","marketing" }),

            new("Manufacturing & Production", "🏭",
                "factories, production units, and fabrication workshops",
                new[] { "production planning and scheduling software", "raw material and inventory tracking", "quality control and inspection systems", "worker attendance and payroll", "supplier and purchase order management", "ERP (Enterprise Resource Planning) system" },
                new[] { "manufactur","factory","production","fabricat","plant","workshop","mill","milling","flour","steel","iron","metal","plastic","rubber","chemical","textile","garment","paper","cement","brick","tile","wood","furniture","printing","packaging","foundry","casting","forge","auto part","component","assembly","pharmaceutical","medicine manufacture","food processing","beverag","brewery","distillery","agro processing","rice mill","oil mill","flour mill","pulse","dal mill" },
                new[] { "desktop","iot","android" }),

            new("Agriculture & Farming", "🌾",
                "farms, agribusinesses, and agricultural cooperatives",
                new[] { "crop and field management software", "farm equipment tracking", "livestock management system", "supply chain and logistics tracking", "market price and weather integration" },
                new[] { "farm","farming","agriculture","agri","crop","harvest","livestock","poultry","dairy","fishery","aquaculture","greenhouse","nursery","irrigation","fertilizer","seed","grain","commodity" },
                new[] { "desktop","android","iot" }),

            new("Logistics & Transport", "🚚",
                "logistics companies, transport operators, and delivery services",
                new[] { "fleet and vehicle tracking (GPS)", "delivery route optimisation", "driver management and attendance", "freight and shipment management", "customer delivery notification system" },
                new[] { "logistics","transport","trucking","delivery","courier","fleet","cargo","shipping","freight","warehouse","supply chain","dispatch","driver","vehicle tracking","gps tracking" },
                new[] { "desktop","android","iot" }),

            new("Real Estate", "🏗️",
                "real estate agencies, builders, and property management firms",
                new[] { "property listing and search portal", "lead management and CRM", "rental and lease management", "construction project tracking", "client document management" },
                new[] { "real estate","property","builder","construction","architect","interior design","rental","housing society","apartment","plot","land","broker","agent" },
                new[] { "web","android","desktop","marketing" }),

            new("Finance & Accounting", "💰",
                "financial services, accounting firms, and NBFCs",
                new[] { "accounting and bookkeeping software", "GST billing and tax management", "loan and EMI management system", "financial reporting dashboard", "payroll management" },
                new[] { "finance","accounting","ca firm","chartered accountant","tax","gst","loan","nbfc","microfinance","insurance","wealth management","stock broker","trading","fintech","bookkeeping","payroll" },
                new[] { "desktop","web","android" }),

            new("NGO & Non-Profit", "❤️",
                "NGOs, trusts, and non-profit organisations",
                new[] { "donor and fund management system", "volunteer coordination platform", "beneficiary tracking software", "event and programme management", "impact reporting dashboard" },
                new[] { "ngo","non-profit","nonprofit","trust","charity","foundation","social work","volunteer","donation" },
                new[] { "web","android","desktop" })
        };

        // ── Testimonials ──────────────────────────────────────────────────────

        private static readonly string[] _testimonials = new[]
        {
            "💬 **Ravi Pujari** (Founder, VEDHANTH Home Nursing): \"This software revolutionized our care management. It's intuitive, efficient, and ensures better service delivery for our patients and residents.\"",
            "💬 **Junaid** (CEO, Yatri Lodge): \"Managing bookings has never been easier. The system is seamless, saving us time and ensuring an excellent experience for our guests.\"",
            "💬 **Uttam Devulkar** (Founder, Steel Fabrication): \"The solution streamlined our inventory and production tracking, boosting efficiency and giving us better control over operations.\""
        };

        private static readonly string[] _greetingsPool = new[]
        {
            "Hello! I'm CodeMind's AI assistant. Describe your business and I'll suggest exactly how we can help — or ask me anything about our services, industries, or pricing!",
            "Hi there! Welcome to CodeMind Software Solutions. Tell me about your business and I'll tailor a software recommendation just for you!",
            "Hey! Great to have you here. I'm built to help you find the perfect software solution. What kind of business do you run?"
        };

        // ── Entry point ───────────────────────────────────────────────────────

        public string GetResponse(string userMessage, List<ConversationTurn>? history = null)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Could you type your question? I'm here to help!";

            var raw = userMessage.Trim();
            var msg = raw.ToLowerInvariant();

            // Build context from conversation history
            var ctx = BuildContext(history);

            // 1. Follow-up with existing context takes TOP priority when we already know the business
            //    This prevents a follow-up like "I face an issue with raw material" being re-triggered
            //    as a new industry detection when we already have manufacturing context.
            if (ctx.HasBusinessContext)
            {
                var followUp = TryFollowUpWithContext(msg, raw, ctx);
                if (followUp != null) return followUp;
            }

            // 2. New business / scenario query (no prior context, or new industry introduced)
            var bizResponse = TryBusinessScenario(msg, raw, ctx);
            if (bizResponse != null) return bizResponse;

            // 3. Pure greeting (short messages only)
            if (raw.Length < 40 && ContainsAny(msg, "hello", "hi ", "hey ", "good morning", "good afternoon", "good evening", "howdy", "greetings", "start"))
                return Pick(_greetingsPool);

            // 4. Farewell
            if (ContainsAny(msg, "bye", "goodbye", "see you", "later", "thank you bye", "thanks bye"))
                return "Thank you for visiting CodeMind! Feel free to return anytime. Have a great day! 😊";

            // 5. About company
            if (ContainsAny(msg, "who are you", "what is codemind", "about codemind", "about you", "tell me about", "what do you do", "your company"))
                return AboutCompany();

            // 6. Contact / pricing
            if (ContainsAny(msg, "contact", "reach you", "phone", "email", "address", "quote", "price", "cost", "how much", "pricing", "estimate", "budget", "consult", "free consultation"))
                return ContactInfo();

            // 7. Testimonials
            if (ContainsAny(msg, "testimonial", "client", "review", "feedback", "success story", "past work", "portfolio", "who have you worked"))
                return Testimonials();

            // 8. Services list
            if (ContainsAny(msg, "what services", "list services", "services you offer", "all services", "what can you build", "what do you offer", "services do you provide"))
                return AllServices();

            // 9. Industries list
            if (ContainsAny(msg, "what industries", "which industries", "sectors", "domain", "field", "industries you serve", "industry"))
                return AllIndustries();

            // 10. Specific service
            if (ContainsAny(msg, "android", "mobile app", "play store", "smartphone app", "phone app", "android app"))
                return ServiceDetail("android");
            if (ContainsAny(msg, "website", "web app", "web development", "web design"))
                return ServiceDetail("web");
            if (ContainsAny(msg, "desktop", "windows app", "pc software", "desktop app", "computer software"))
                return ServiceDetail("desktop");
            if (ContainsAny(msg, "iot", "smart device", "sensor", "remote monitor", "connected device"))
                return ServiceDetail("iot");
            if (ContainsAny(msg, "digital marketing", "seo", "social media marketing", "google ranking", "online marketing", "advertising"))
                return ServiceDetail("marketing");

            // 11. Process / timeline
            if (ContainsAny(msg, "how does it work", "process", "steps", "how do you build", "timeline", "how long", "duration", "project process", "development process"))
                return HowItWorks();

            // 12. Technology
            if (ContainsAny(msg, "technology", "tech stack", "framework", "programming language", "platform", "tools you use"))
                return TechnologyInfo();

            // 13. Support / maintenance
            if (ContainsAny(msg, "support", "maintenance", "after delivery", "post launch", "bug fix", "update", "upgrade", "warranty"))
                return SupportInfo();

            // 14. Thank you
            if (ContainsAny(msg, "thank you", "thanks", "appreciate", "great", "awesome", "perfect", "wonderful", "nice"))
                return "You're welcome! Is there anything else I can help you with? 😊";

            // 15. Help
            if (ContainsAny(msg, "help", "what can you do", "assist", "guide me"))
                return HelpMenu();

            // 16. Fallback
            return FallbackResponse();
        }

        // ── Context builder from conversation history ─────────────────────────

        private static SessionContext BuildContext(List<ConversationTurn>? history)
        {
            var ctx = new SessionContext();
            if (history == null || history.Count == 0) return ctx;

            var allUserText = string.Join(" ", history.Where(h => h.Role == "user").Select(h => h.Content.ToLowerInvariant()));
            var allBotText  = string.Join(" ", history.Where(h => h.Role == "bot").Select(h => h.Content.ToLowerInvariant()));

            // Detect industries from all past user messages
            foreach (var ind in Industries)
            {
                if (ind.MatchesMessage(allUserText))
                    ctx.KnownIndustries.Add(ind);
            }

            // Store combined user text as business description
            ctx.BusinessDescription = allUserText;

            // Detect previously suggested services from bot responses
            foreach (var key in new[] { "android", "web", "desktop", "iot", "marketing" })
            {
                if (allBotText.Contains(key, StringComparison.OrdinalIgnoreCase))
                    ctx.SuggestedServices.Add(key);
            }

            // Detect problems/pain points from user messages
            var problemKeywords = new[]
            {
                "problem","issue","challenge","difficulty","struggle","trouble","error","slow","manual","paperwork",
                "lose track","no record","forget","confused","waste time","costly","expensive","not efficient",
                "hard to manage","hard to track","difficult","cannot track","can't track","not organized",
                "losing data","data loss","no system","no software","outdated"
            };
            foreach (var pk in problemKeywords)
                if (allUserText.Contains(pk, StringComparison.OrdinalIgnoreCase))
                    ctx.KnownProblems.Add(pk);

            ctx.GreetingDone = history.Any(h => h.Role == "bot");

            return ctx;
        }

        // ── Follow-up handler (uses remembered context) ───────────────────────

        private string? TryFollowUpWithContext(string msg, string rawMsg, SessionContext ctx)
        {
            // Is this a problem/issue statement?
            bool isProblem = ContainsAny(msg,
                "problem","issue","challenge","difficulty","struggle","trouble","error","slow","manual",
                "paperwork","lose track","no record","forget","confused","waste time","not efficient",
                "hard to manage","hard to track","difficult","cannot track","can't track","losing data",
                "data loss","no system","no software","outdated","pain point","not working","doesn't work",
                "facing","i face","we face","i am facing","we are facing","we have a problem","i have a problem"
            );

            // Is this asking for more info / clarification?
            bool isMoreInfo = ContainsAny(msg,
                "tell me more","more details","elaborate","explain","what else","anything else","other features",
                "what about","can you also","more about","expand on","how about","what if"
            );

            // Is this asking what specifically you can do?
            bool isWhatCan = ContainsAny(msg,
                "what can you do","what can you build","what solution","what features","what would you build",
                "what system","what software","what app","how exactly","what specifically"
            );

            // Is this asking about cost/timeline for the discussed solution?
            bool isCostTimeline = ContainsAny(msg, "how much", "cost", "price", "timeline", "how long", "when", "how many days", "how many weeks");

            if (!isProblem && !isMoreInfo && !isWhatCan && !isCostTimeline) return null;

            var industryNames = ctx.KnownIndustries.Count > 0
                ? string.Join(" & ", ctx.KnownIndustries.Select(i => i.Label))
                : "your business";

            var emoji = ctx.KnownIndustries.Count > 0 ? ctx.KnownIndustries[0].Emoji : "💡";

            var sb = new StringBuilder();

            if (isProblem)
            {
                sb.AppendLine($"{emoji} **Understood! Here's how CodeMind can solve that for your {industryNames} business:**");
                sb.AppendLine();

                // Generic problem-to-solution mapping using context
                var problemSolutions = GetProblemSolutions(msg, ctx);
                foreach (var ps in problemSolutions)
                    sb.AppendLine($"✓ {ps}");

                sb.AppendLine();

                if (ctx.KnownIndustries.Count > 0)
                {
                    var ind = ctx.KnownIndustries[0];
                    sb.AppendLine($"**Specifically for {ind.Label}:**");
                    foreach (var ex in ind.Examples.Take(3))
                        sb.AppendLine($"• {ex}");
                }

                sb.AppendLine();
                sb.AppendLine("📞 Want a detailed solution for this exact problem? Use our **Contact** section for a **free consultation** — our team will design the perfect fix for you!");
            }
            else if (isMoreInfo || isWhatCan)
            {
                sb.AppendLine($"{emoji} **Here's more on what we can build for your {industryNames} business:**");
                sb.AppendLine();

                if (ctx.KnownIndustries.Count > 0)
                {
                    foreach (var ind in ctx.KnownIndustries.Take(2))
                    {
                        sb.AppendLine($"**{ind.Emoji} {ind.Label} — Full feature set:**");
                        foreach (var ex in ind.Examples)
                            sb.AppendLine($"✓ {ex}");
                        sb.AppendLine();
                    }

                    // Add recommended service details
                    var services = ctx.KnownIndustries.SelectMany(i => i.RecommendedServices).Distinct().Take(2);
                    foreach (var key in services)
                    {
                        if (_services.TryGetValue(key, out var svc))
                        {
                            sb.AppendLine($"{svc.Emoji} **{svc.Title}:**");
                            foreach (var b in svc.Bullets.Take(3))
                                sb.AppendLine($"  • {b}");
                            sb.AppendLine();
                        }
                    }
                }

                sb.AppendLine("Would you like to know about pricing, timelines, or a specific feature? Just ask!");
            }
            else if (isCostTimeline)
            {
                sb.AppendLine($"💰 **Pricing & Timeline for Your {industryNames} Solution:**");
                sb.AppendLine();
                sb.AppendLine("Every project is scoped individually, but here's a general guide:");
                sb.AppendLine();
                sb.AppendLine("🖥️ **Desktop / Management Software**");
                sb.AppendLine("  • Simple billing/inventory: 3–5 weeks | Estimated: ₹25,000 – ₹60,000");
                sb.AppendLine("  • Full ERP system: 2–4 months | Estimated: ₹80,000 – ₹3,00,000");
                sb.AppendLine();
                sb.AppendLine("📱 **Mobile App (Android)**");
                sb.AppendLine("  • Basic app: 4–8 weeks | Estimated: ₹40,000 – ₹1,00,000");
                sb.AppendLine("  • Feature-rich app: 3–5 months | Estimated: ₹1,00,000 – ₹3,50,000");
                sb.AppendLine();
                sb.AppendLine("🌐 **Website / Web Portal**");
                sb.AppendLine("  • Business website: 2–4 weeks | Estimated: ₹15,000 – ₹50,000");
                sb.AppendLine("  • E-commerce / portal: 6–12 weeks | Estimated: ₹50,000 – ₹2,00,000");
                sb.AppendLine();
                sb.AppendLine("📞 **For an exact quote** tailored to your specific requirements, please use our **Contact** section — the consultation is completely free!");
            }

            return sb.ToString().Trim();
        }

        // ── Problem-to-solution mapper ────────────────────────────────────────

        private static List<string> GetProblemSolutions(string msg, SessionContext ctx)
        {
            var solutions = new List<string>();

            var hasContext = ctx.KnownIndustries.Count > 0;
            var ind = hasContext ? ctx.KnownIndustries[0].Label.ToLower() : "";

            // Match problem keywords to concrete solutions
            if (ContainsAny(msg, "manual", "paperwork", "paper", "pen", "notebook", "register"))
                solutions.Add("Replace all manual/paper processes with a **digital management system** — no more paper registers, everything is stored safely and searchable");

            if (ContainsAny(msg, "track", "lose track", "cannot track", "can't track", "no record", "record"))
                solutions.Add("Build a **real-time tracking dashboard** so you always know stock levels, orders, production output, or any other key metric at a glance");

            if (ContainsAny(msg, "slow", "slow process", "time consuming", "takes too long", "delay"))
                solutions.Add("Automate slow manual steps so tasks that took hours are completed in minutes — billing, reporting, inventory updates, and more");

            if (ContainsAny(msg, "error", "mistake", "wrong", "incorrect", "mismatch", "discrepancy"))
                solutions.Add("Eliminate human errors with **automated data entry and validation** — the system checks for mistakes before they become problems");

            if (ContainsAny(msg, "stock", "inventory", "raw material", "material", "ingredient", "supply"))
                solutions.Add("**Inventory management system** that tracks every item in real-time, sends low-stock alerts, and generates purchase orders automatically");

            if (ContainsAny(msg, "billing", "invoice", "payment", "collection", "dues", "unpaid"))
                solutions.Add("**Billing and invoicing software** that generates professional bills instantly, tracks paid/unpaid amounts, and sends payment reminders");

            if (ContainsAny(msg, "customer", "client", "buyer", "walk-in"))
                solutions.Add("**Customer management (CRM)** to maintain a complete history of every customer — purchases, preferences, and contact details — so you never lose track");

            if (ContainsAny(msg, "staff", "employee", "worker", "attendance", "salary", "payroll"))
                solutions.Add("**Staff attendance and payroll management** — automatic attendance tracking, salary calculation, and pay-slip generation");

            if (ContainsAny(msg, "report", "analysis", "data", "insight", "decision", "information"))
                solutions.Add("**Business reports and analytics dashboard** — daily, weekly, and monthly reports so you can make data-driven decisions with confidence");

            if (ContainsAny(msg, "delivery", "dispatch", "shipping", "logistics", "transport"))
                solutions.Add("**Delivery and dispatch tracking** — monitor all outgoing orders, assign drivers, and notify customers automatically");

            if (ContainsAny(msg, "communication", "inform", "notify", "alert", "update", "message"))
                solutions.Add("**Automated notifications** via SMS, WhatsApp, or email to keep customers, staff, and suppliers informed in real time");

            if (ContainsAny(msg, "booking", "appointment", "reservation", "schedule", "slot"))
                solutions.Add("**Online booking and appointment system** — customers book their slot themselves, reducing phone calls and double-bookings");

            if (ContainsAny(msg, "online", "website", "digital presence", "internet", "google", "online visibility"))
                solutions.Add("**Professional website and digital marketing** to make your business visible online, reach new customers, and grow your brand");

            if (ContainsAny(msg, "production", "output", "yield", "batch", "order fulfillment"))
                solutions.Add("**Production planning and tracking system** — monitor output per batch, track efficiency, and plan future production based on demand");

            if (ContainsAny(msg, "quality", "defect", "rejection", "inspection", "standard"))
                solutions.Add("**Quality control module** to log inspections, flag defects, and maintain quality standards at every stage of production");

            // If no specific solutions matched, give context-based generic ones
            if (solutions.Count == 0)
            {
                solutions.Add("Build a **custom management system** tailored exactly to your workflow — no off-the-shelf software that almost fits, but doesn't quite");
                solutions.Add("**Automate your daily operations** so your team spends less time on admin and more time on what matters");
                solutions.Add("**Centralise all your data** in one secure, easy-to-use system accessible from your office, phone, or anywhere");
            }

            return solutions.Take(4).ToList();
        }

        // ── Business scenario engine ──────────────────────────────────────────

        private string? TryBusinessScenario(string msg, string rawMsg, SessionContext ctx)
        {
            bool hasBusinessIntent = ContainsAny(msg,
                "i have", "i run", "i own", "i manage", "i operate",
                "we have", "we run", "we own", "we manage", "we operate",
                "my business", "my company", "my shop", "my store", "my factory",
                "our business", "our company", "our shop",
                "i am a ", "i'm a ", "i am an ", "i'm an ",
                "we are a ", "we're a ",
                "how can you help", "can you help me", "how can your service",
                "what solution", "what can you do for", "what do you offer for",
                "suitable for my", "need software", "need a system", "need an app",
                "need a website", "looking for software", "want to build",
                "help me out", "help my business", "help our business");

            var matchedIndustries = new List<IndustryEntry>();
            foreach (var ind in Industries)
            {
                if (ind.MatchesMessage(msg))
                    matchedIndustries.Add(ind);
            }

            if (matchedIndustries.Count == 0 && !hasBusinessIntent) return null;
            if (matchedIndustries.Count > 0) return BuildSolutionResponse(matchedIndustries, msg);

            return GenericBusinessResponse();
        }

        private string BuildSolutionResponse(List<IndustryEntry> industries, string msg)
        {
            var sb = new StringBuilder();

            if (industries.Count == 1)
            {
                var ind = industries[0];
                sb.AppendLine($"{ind.Emoji} **Great! CodeMind has solid experience serving {ind.Label} businesses.**");
                sb.AppendLine();
                sb.AppendLine($"We build custom software for {ind.Description}.");
                sb.AppendLine();
                sb.AppendLine("**Here's what we can build for you:**");
                foreach (var ex in ind.Examples)
                    sb.AppendLine($"✓ {ex}");
            }
            else
            {
                sb.AppendLine("**We serve multiple areas relevant to your business!**");
                sb.AppendLine();
                foreach (var ind in industries.Take(2))
                    sb.AppendLine($"{ind.Emoji} **{ind.Label}** — {string.Join(", ", ind.Examples.Take(3))}");
            }

            var allServiceKeys = industries.SelectMany(i => i.RecommendedServices).Distinct().ToList();
            if (allServiceKeys.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("**Recommended Solutions for Your Business:**");
                foreach (var key in allServiceKeys.Take(3))
                {
                    if (_services.TryGetValue(key, out var svc))
                        sb.AppendLine($"• {svc.Emoji} **{svc.Title}** — {svc.Bullets[0]}");
                }
            }

            var insight = GetBusinessInsight(msg, industries);
            if (insight != null)
            {
                sb.AppendLine();
                sb.AppendLine($"💡 **Specifically for you:** {insight}");
            }

            sb.AppendLine();
            sb.AppendLine("Feel free to tell me about any specific **problem or challenge** you're facing — I'll suggest how we can solve it for your business!");

            return sb.ToString().Trim();
        }

        private string GenericBusinessResponse() =>
            "That sounds like a great business! CodeMind specialises in **custom software tailored to each business's unique needs**.\n\n" +
            "Here's how we typically help:\n" +
            "✓ **Desktop / Web software** to manage daily operations (billing, inventory, records)\n" +
            "✓ **Mobile apps** for your team or customers\n" +
            "✓ **Automation tools** to reduce manual work and errors\n" +
            "✓ **Reporting dashboards** so you always know your business status\n" +
            "✓ **Digital Marketing** to grow your online presence\n\n" +
            "Could you tell me a bit more? For example:\n" +
            "• What industry are you in? (manufacturing, retail, healthcare, etc.)\n" +
            "• What is the main problem you want software to solve?\n\n" +
            "The more you share, the better I can tailor my recommendation!";

        private string? GetBusinessInsight(string msg, List<IndustryEntry> industries)
        {
            if (ContainsAny(msg, "flour mill", "flour milling", "grain mill", "rice mill", "dal mill", "pulse mill", "oil mill"))
                return "For a milling business, we can build a **production tracking system** to monitor daily output, raw material (input vs output), packaging, and dispatch — full digital control of your mill.";
            if (ContainsAny(msg, "steel", "iron", "metal", "fabricat"))
                return "For a fabrication/steel business, we can build an **inventory and job-order management system** tracking raw materials, cutting/welding jobs, client orders, and delivery schedules.";
            if (ContainsAny(msg, "restaurant", "cafe", "food"))
                return "For your food business, a **POS + online ordering system** can streamline table billing, kitchen orders, home deliveries, and loyalty rewards all in one place.";
            if (ContainsAny(msg, "hospital", "clinic", "doctor", "nursing"))
                return "A **Patient Management System** dramatically reduces paperwork — appointments, records, billing, and medicine inventory in one secure digital system.";
            if (ContainsAny(msg, "school", "college", "coaching", "training"))
                return "A **complete institute management system** — attendance, fee collection, exam results, and parent communication, all paperless.";
            if (ContainsAny(msg, "lodge", "hotel", "resort", "pg", "hostel"))
                return "A **booking and guest management system** handles reservations, check-ins, billing, and room availability from a single dashboard.";
            if (ContainsAny(msg, "retail", "shop", "grocery", "supermarket"))
                return "A **POS + inventory system** with barcode scanning lets you bill faster, track stock, and generate daily sales reports automatically.";
            if (ContainsAny(msg, "transport", "logistics", "fleet", "delivery"))
                return "**GPS fleet tracking + delivery management** lets you monitor vehicles in real-time, assign routes, and auto-notify customers.";
            if (ContainsAny(msg, "farm", "agriculture", "crop", "dairy", "poultry"))
                return "**Farm management software** tracks crop schedules, input costs, yield records, and connects you with supply chain partners.";
            if (ContainsAny(msg, "manufactur", "factory", "production", "plant"))
                return "An **ERP system** covering production planning, raw material tracking, quality control, and payroll will streamline your entire operation.";
            return null;
        }

        // ── Standard responses ────────────────────────────────────────────────

        private string AboutCompany() =>
            "🏢 **CodeMind Software Solutions** crafts custom software precisely tailored to each client's needs.\n\n" +
            "**Services:**\n• 📱 Android & Mobile Apps\n• 🌐 Websites & Web Applications\n• 🖥️ Desktop & ERP Software\n• 📡 IoT & Automation\n• 📣 Digital Marketing\n\n" +
            "**Industries:** Education, Healthcare, Hospitality, Retail, Manufacturing, Logistics, Agriculture, Finance, and more.\n\n" +
            "Tell me about your business and I'll suggest exactly how we can help!";

        private string ContactInfo() =>
            "📞 **Get in Touch with CodeMind**\n\n" +
            "We offer a **free consultation** — our team understands your needs and proposes the best solution with transparent pricing.\n\n" +
            "👉 Scroll to the **Contact section** on this page and fill in the form.\n\n" +
            "**Pricing depends on:**\n• Scope and complexity\n• Number of features\n• Timeline and support needs\n\n" +
            "Tell me about your business and I can give you a rough estimate before you reach out!";

        private string Testimonials() =>
            $"⭐ **What Our Clients Say**\n\n{string.Join("\n\n", _testimonials)}\n\nWe've delivered solutions for nursing homes, lodges, steel fabrication plants, and many more. Your business could be next!";

        private string AllServices() =>
            "🛠️ **Services We Offer**\n\n" +
            "1. 📱 **Android Development** — Custom mobile apps\n" +
            "2. 🌐 **Web Development** — Websites, portals & e-commerce\n" +
            "3. 🖥️ **Desktop Applications** — Windows/Mac software, ERP, billing\n" +
            "4. 📡 **IoT Solutions** — Smart connected devices and automation\n" +
            "5. 📣 **Digital Marketing** — SEO, social media & online advertising\n\n" +
            "Tell me about your business and I'll recommend which fits you best!";

        private string AllIndustries() =>
            "🏭 **Industries We Serve**\n\n" +
            "• 🎓 Education  • 🏥 Healthcare  • 🏨 Hotel & Hospitality\n" +
            "• 🏠 Lodging  • 🍽️ Food & Restaurant  • 💻 IT Services\n" +
            "• 🛒 E-Commerce  • 🏪 Retail  • 🏭 Manufacturing\n" +
            "• 🌾 Agriculture  • 🚚 Logistics  • 🏗️ Real Estate\n" +
            "• 💰 Finance & Accounting  • ❤️ NGO / Non-Profit\n\n" +
            "Don't see yours? Tell me your industry — we work with **all kinds of businesses**!";

        private string ServiceDetail(string key)
        {
            if (!_services.TryGetValue(key, out var svc)) return FallbackResponse();
            var bullets = string.Join("\n", svc.Bullets.Select(b => $"✓ {b}"));
            return $"{svc.Emoji} **{svc.Title}**\n\n{bullets}\n\nTell me about your business and I'll show you exactly how this fits your needs!";
        }

        private string HowItWorks() =>
            "⚙️ **How We Work with You**\n\n" +
            "1. **Free Consultation** — We understand your requirements\n" +
            "2. **Proposal & Plan** — Clear solution with timeline and cost\n" +
            "3. **Development** — We build with regular progress updates\n" +
            "4. **Testing & QA** — Rigorous checks before delivery\n" +
            "5. **Delivery & Training** — We hand over and train your team\n" +
            "6. **Ongoing Support** — Available post-launch\n\n" +
            "**Typical timelines:**\n• Simple billing app: 3–6 weeks\n• Mobile app: 6–12 weeks\n• Full ERP/portal: 3–6 months";

        private string TechnologyInfo() =>
            "💻 **Our Technology Stack**\n\n" +
            "• **Mobile**: Android (Kotlin/Java), Flutter\n" +
            "• **Web**: ASP.NET Core, React, HTML/CSS/JS\n" +
            "• **Desktop**: .NET WinForms, WPF\n" +
            "• **IoT**: Arduino, Raspberry Pi, MQTT\n" +
            "• **Databases**: SQL Server, MySQL, PostgreSQL\n" +
            "• **Cloud**: Azure, AWS, VPS hosting";

        private string SupportInfo() =>
            "🔧 **Support & Maintenance**\n\n" +
            "• Bug fixes resolved promptly after delivery\n" +
            "• Feature updates as your business grows\n" +
            "• Staff training and user documentation\n" +
            "• Support via call, email, WhatsApp, or on-site\n\n" +
            "Support packages range from basic cover to fully managed services.";

        private string HelpMenu() =>
            "I'm CodeMind's AI assistant. Here's what I can help with:\n\n" +
            "• **Describe your business** → I'll suggest the right solution\n" +
            "• **Tell me a problem** → I'll explain how we solve it\n" +
            "• Ask about **services**, **industries**, **pricing**, or **timelines**\n" +
            "• Read **client testimonials**\n\n" +
            "💡 *Try: \"I run a flour milling business, how can you help me?\"*";

        private string FallbackResponse() =>
            "I'm here to help with questions about CodeMind's software solutions!\n\n" +
            "• Tell me about your business — I'll recommend a solution\n" +
            "• Describe a problem you face — I'll explain how we solve it\n" +
            "• Ask about a service, industry, pricing, or our process\n\n" +
            "💡 *Example: \"I run a factory and I face issues tracking inventory\"*";

        // ── Helpers ───────────────────────────────────────────────────────────

        private static bool ContainsAny(string message, params string[] keywords) =>
            keywords.Any(k => message.Contains(k, StringComparison.OrdinalIgnoreCase));

        private static T Pick<T>(T[] items) => items[_rng.Next(items.Length)];
    }

    // ── Industry model ────────────────────────────────────────────────────────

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
