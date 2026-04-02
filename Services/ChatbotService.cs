using System.Text.RegularExpressions;

namespace Website.Services
{
    public class ChatbotService
    {
        private static readonly Random _rng = new Random();

        // ── Service catalogue ────────────────────────────────────────────────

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

        // ── Industry catalogue ───────────────────────────────────────────────

        private static readonly List<IndustryEntry> _industries = new()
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
                new[] { "room booking and reservation systems", "check-in/check-out management", "housekeeping coordination", "restaurant billing (POS)", "guest feedback and review collection" },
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
                new[] { "project management tools", "team collaboration software", "server and infrastructure monitoring", "client portal development", "automated backup and reporting" },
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

        // ── Knowledge: FAQ ───────────────────────────────────────────────────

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

        // ── Entry point ──────────────────────────────────────────────────────

        public string GetResponse(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Could you type your question? I'm here to help!";

            var raw = userMessage.Trim();
            var msg = raw.ToLowerInvariant();

            // 1. Business/scenario queries — HIGHEST PRIORITY
            var bizResponse = TryBusinessScenario(msg, raw);
            if (bizResponse != null) return bizResponse;

            // 2. Pure greeting (only short messages)
            if (raw.Length < 40 && IsMatch(msg, "hello", "hi ", "hey ", "good morning", "good afternoon", "good evening", "howdy", "greetings", "start"))
                return Pick(_greetingsPool);

            // 3. Farewell
            if (IsMatch(msg, "bye", "goodbye", "see you", "later", "thank you bye", "thanks bye"))
                return "Thank you for visiting CodeMind! Feel free to return anytime. Have a great day! 😊";

            // 4. About company
            if (IsMatch(msg, "who are you", "what is codemind", "about codemind", "about you", "tell me about", "what do you do", "your company", "about your company"))
                return AboutCompany();

            // 5. Contact / pricing
            if (IsMatch(msg, "contact", "reach you", "phone", "email", "address", "quote", "price", "cost", "how much", "pricing", "estimate", "budget", "consult", "free consultation"))
                return ContactInfo();

            // 6. Testimonials / clients
            if (IsMatch(msg, "testimonial", "client", "review", "feedback", "success story", "case study", "past work", "portfolio", "who have you worked"))
                return Testimonials();

            // 7. Services list
            if (IsMatch(msg, "what services", "list services", "services you offer", "all services", "what can you build", "what do you offer", "services do you provide"))
                return AllServices();

            // 8. Industries list
            if (IsMatch(msg, "what industries", "which industries", "sectors", "domain", "field", "industries you serve", "industry"))
                return AllIndustries();

            // 9. Specific services
            if (IsMatch(msg, "android", "mobile app", "play store", "smartphone app", "phone app", "android app"))
                return ServiceDetail("android");
            if (IsMatch(msg, "website", "web app", "web development", "web design", "online store site"))
                return ServiceDetail("web");
            if (IsMatch(msg, "desktop", "windows app", "pc software", "desktop app", "computer software"))
                return ServiceDetail("desktop");
            if (IsMatch(msg, "iot", "smart device", "sensor", "remote monitor", "connected device"))
                return ServiceDetail("iot");
            if (IsMatch(msg, "digital marketing", "seo", "social media marketing", "google ranking", "online marketing", "advertising"))
                return ServiceDetail("marketing");

            // 10. Process / timeline
            if (IsMatch(msg, "how does it work", "process", "steps", "how do you build", "timeline", "how long", "duration", "project process", "development process"))
                return HowItWorks();

            // 11. Technology / stack
            if (IsMatch(msg, "technology", "tech stack", "framework", "programming language", "platform", "what technology", "tools you use"))
                return TechnologyInfo();

            // 12. Support / maintenance
            if (IsMatch(msg, "support", "maintenance", "after delivery", "post launch", "bug fix", "update", "upgrade", "warranty"))
                return SupportInfo();

            // 13. Thank you
            if (IsMatch(msg, "thank you", "thanks", "appreciate", "great", "awesome", "perfect", "wonderful", "nice"))
                return "You're welcome! Is there anything else I can help you with? 😊";

            // 14. Help (generic)
            if (IsMatch(msg, "help", "what can you do", "assist", "guide me"))
                return HelpMenu();

            // 15. Fallback
            return FallbackResponse();
        }

        // ── Business scenario engine ─────────────────────────────────────────

        private string? TryBusinessScenario(string msg, string rawMsg)
        {
            // Detect intent signals
            bool hasBusinessIntent =
                ContainsAny(msg, "i have", "i run", "i own", "i manage", "i operate",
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

            // Scan all industries for keyword matches
            var matchedIndustries = new List<IndustryEntry>();
            foreach (var ind in _industries)
            {
                if (ind.MatchesMessage(msg))
                    matchedIndustries.Add(ind);
            }

            // Also do fuzzy word extraction from the message for generic labelling
            if (matchedIndustries.Count == 0 && !hasBusinessIntent)
                return null;

            if (matchedIndustries.Count > 0)
                return BuildSolutionResponse(matchedIndustries, msg);

            // Business intent detected but no industry recognised — smart generic response
            return GenericBusinessResponse(rawMsg);
        }

        private string BuildSolutionResponse(List<IndustryEntry> industries, string msg)
        {
            var sb = new System.Text.StringBuilder();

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
                {
                    sb.AppendLine($"{ind.Emoji} **{ind.Label}** — {string.Join(", ", ind.Examples.Take(3))}");
                }
            }

            // Recommend specific services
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

            // Add pain-point specific insight if certain keywords present
            var insight = GetBusinessInsight(msg, industries);
            if (insight != null)
            {
                sb.AppendLine();
                sb.AppendLine($"💡 **Specifically for you:** {insight}");
            }

            sb.AppendLine();
            sb.AppendLine("📞 Ready to get started? Use our **Contact** section for a **free consultation** and we'll design the perfect solution for your business!");

            return sb.ToString().Trim();
        }

        private string GenericBusinessResponse(string rawMsg)
        {
            return "That sounds like a great business opportunity! CodeMind specialises in building **custom software tailored to each business's unique needs**.\n\n" +
                   "Here's how we typically help businesses like yours:\n" +
                   "✓ **Desktop / Web software** to manage your daily operations (billing, inventory, records)\n" +
                   "✓ **Mobile apps** for your team or customers\n" +
                   "✓ **Automation tools** to reduce manual work and errors\n" +
                   "✓ **Reporting dashboards** so you always know your business status\n" +
                   "✓ **Digital Marketing** to grow your online presence\n\n" +
                   "Could you tell me a bit more about your business? For example:\n" +
                   "• What industry are you in? (manufacturing, retail, healthcare, etc.)\n" +
                   "• What is the main problem you want software to solve?\n" +
                   "• Do you need something for your staff, your customers, or both?\n\n" +
                   "The more details you share, the better I can tailor my recommendation!";
        }

        private string? GetBusinessInsight(string msg, List<IndustryEntry> industries)
        {
            var keys = industries.Select(i => i.Label.ToLower()).ToList();

            if (ContainsAny(msg, "flour mill", "flour milling", "grain mill", "rice mill", "dal mill", "pulse mill", "oil mill"))
                return "For a milling business, we can build a **production tracking system** to monitor daily output, raw material consumption (wheat/grain input vs flour output), packaging, and dispatch — giving you full control of your mill operations digitally.";

            if (ContainsAny(msg, "steel", "iron", "metal", "fabricat"))
                return "For a fabrication/steel business, we can build an **inventory and job-order management system** tracking raw materials, cutting/welding jobs, client orders, and delivery schedules.";

            if (ContainsAny(msg, "restaurant", "cafe", "food"))
                return "For your food business, a **POS + online ordering system** can streamline table billing, kitchen orders, home deliveries, and loyalty rewards all in one place.";

            if (ContainsAny(msg, "hospital", "clinic", "doctor", "nursing"))
                return "For healthcare providers, a **Patient Management System** dramatically reduces paperwork — appointments, records, billing, and medicine inventory are all in one secure digital system.";

            if (ContainsAny(msg, "school", "college", "coaching", "training"))
                return "For an educational institution, we can build a **complete school/institute management system** — attendance, fee collection, exam results, and parent communication, all paperless.";

            if (ContainsAny(msg, "lodge", "hotel", "resort", "pg", "hostel"))
                return "For your accommodation business, a **booking and guest management system** lets you handle reservations, check-ins, billing, and room availability from a single dashboard.";

            if (ContainsAny(msg, "retail", "shop", "grocery", "supermarket"))
                return "For a retail business, a **POS + inventory system** with barcode scanning lets you bill faster, track stock levels, and generate daily sales reports automatically.";

            if (ContainsAny(msg, "transport", "logistics", "fleet", "delivery"))
                return "For a logistics business, **GPS fleet tracking + delivery management** software helps you monitor vehicles in real-time, assign routes, and notify customers of their deliveries.";

            if (ContainsAny(msg, "farm", "agriculture", "crop", "dairy", "poultry"))
                return "For an agribusiness, we can build **farm management software** to track crop schedules, input costs, yield records, and connect you with supply chain partners.";

            if (ContainsAny(msg, "manufactur", "factory", "production", "plant"))
                return "For a manufacturing business, an **ERP system** covering production planning, raw material tracking, quality control, and worker attendance will streamline your entire operation.";

            return null;
        }

        // ── Standard responses ───────────────────────────────────────────────

        private string AboutCompany() =>
            "🏢 **CodeMind Software Solutions** crafts custom software precisely tailored to each client's needs. We transform business ideas into powerful digital experiences.\n\n" +
            "**What we build:**\n" +
            "• 📱 Android & Mobile Apps\n" +
            "• 🌐 Websites & Web Applications\n" +
            "• 🖥️ Desktop & ERP Software\n" +
            "• 📡 IoT & Automation Solutions\n" +
            "• 📣 Digital Marketing\n\n" +
            "**Industries served:** Education, Healthcare, Hospitality, Retail, Manufacturing, Logistics, Agriculture, Finance, and more.\n\n" +
            "Tell me about your business and I'll suggest exactly how we can help!";

        private string ContactInfo() =>
            "📞 **Get in Touch with CodeMind**\n\n" +
            "We offer a **free consultation** — our team will understand your needs and propose the best solution with transparent pricing.\n\n" +
            "👉 Scroll to the **Contact section** on this page and fill in the form — we'll get back to you promptly.\n\n" +
            "**Pricing is based on:**\n" +
            "• Scope and complexity of the project\n" +
            "• Number of features required\n" +
            "• Timeline and support needs\n\n" +
            "Want a rough idea? Tell me about your business and what you need — I can help you understand which type of solution fits before you contact us!";

        private string Testimonials()
        {
            var list = string.Join("\n\n", _testimonials);
            return $"⭐ **What Our Clients Say**\n\n{list}\n\nWe've delivered solutions for nursing homes, lodges, steel fabrication plants, and many more. Your business could be next!";
        }

        private string AllServices() =>
            "🛠️ **Services We Offer**\n\n" +
            "1. 📱 **Android Development** — Custom mobile apps for your customers or team\n" +
            "2. 🌐 **Web Development** — Websites, portals & e-commerce stores\n" +
            "3. 🖥️ **Desktop Applications** — Windows/Mac software, ERP, billing systems\n" +
            "4. 📡 **IoT Solutions** — Smart connected devices and automation\n" +
            "5. 📣 **Digital Marketing** — SEO, social media & online advertising\n\n" +
            "Tell me about your business and I'll recommend which services fit you best!";

        private string AllIndustries() =>
            "🏭 **Industries We Serve**\n\n" +
            "• 🎓 Education (schools, colleges, e-learning)\n" +
            "• 🏥 Healthcare (hospitals, clinics, nursing homes)\n" +
            "• 🏨 Hotel & Hospitality\n" +
            "• 🏠 Lodging (lodges, PGs, guest houses)\n" +
            "• 🍽️ Food & Restaurant\n" +
            "• 💻 IT & Technology Services\n" +
            "• 🛒 E-Commerce & Online Retail\n" +
            "• 🏪 Retail & Shop Management\n" +
            "• 🏭 Manufacturing & Production\n" +
            "• 🌾 Agriculture & Farming\n" +
            "• 🚚 Logistics & Transport\n" +
            "• 🏗️ Real Estate\n" +
            "• 💰 Finance & Accounting\n\n" +
            "Don't see yours? Tell me your industry — we work with **all kinds of businesses**!";

        private string ServiceDetail(string key)
        {
            if (!_services.TryGetValue(key, out var svc))
                return FallbackResponse();
            var bullets = string.Join("\n", svc.Bullets.Select(b => $"✓ {b}"));
            return $"{svc.Emoji} **{svc.Title}**\n\n{bullets}\n\nWant to know if this fits your specific business? Tell me about your business and I'll give you a tailored recommendation!";
        }

        private string HowItWorks() =>
            "⚙️ **How We Work with You**\n\n" +
            "1. **Free Consultation** — We understand your requirements (no commitment)\n" +
            "2. **Proposal & Plan** — We design a solution with clear timeline and cost\n" +
            "3. **Development** — We build with regular progress updates\n" +
            "4. **Testing & QA** — Rigorous checks before delivery\n" +
            "5. **Delivery & Training** — We hand over and train your team\n" +
            "6. **Ongoing Support** — We stay available post-launch\n\n" +
            "**Typical timelines:**\n" +
            "• Simple billing/inventory app: 3–6 weeks\n" +
            "• Mobile app: 6–12 weeks\n" +
            "• Full ERP / web platform: 3–6 months\n\n" +
            "Contact us for a precise estimate for your project!";

        private string TechnologyInfo() =>
            "💻 **Our Technology Stack**\n\n" +
            "We select the best tools for each project:\n\n" +
            "• **Mobile**: Android (Kotlin/Java), Flutter (cross-platform)\n" +
            "• **Web**: ASP.NET Core, React, HTML/CSS/JavaScript\n" +
            "• **Desktop**: .NET WinForms, WPF, Electron\n" +
            "• **IoT**: Arduino, Raspberry Pi, MQTT, REST APIs\n" +
            "• **Databases**: SQL Server, MySQL, PostgreSQL, SQLite\n" +
            "• **Cloud**: Azure, AWS, VPS hosting and deployment\n\n" +
            "We always recommend what best fits your budget, timeline, and scalability needs.";

        private string SupportInfo() =>
            "🔧 **Support & Maintenance**\n\n" +
            "We don't just build and disappear! CodeMind provides:\n\n" +
            "• **Bug fixes** — Resolved promptly after delivery\n" +
            "• **Feature updates** — Add new capabilities as your business grows\n" +
            "• **Staff training** — We train your team to use the software confidently\n" +
            "• **User documentation** — Clear manuals and guides\n" +
            "• **Ongoing support** — Via call, email, WhatsApp, or on-site\n\n" +
            "Support packages range from basic cover to fully managed services — we tailor it to your needs.";

        private string HelpMenu() =>
            "I'm CodeMind's AI assistant. Here's what I can help you with:\n\n" +
            "• **Describe your business** — I'll suggest exactly which software solution fits\n" +
            "• Ask about our **services** (mobile apps, websites, desktop software, IoT, marketing)\n" +
            "• Ask about **industries** we work with\n" +
            "• Learn about our **development process** and timelines\n" +
            "• Understand our **pricing** and consultation process\n" +
            "• Read **client testimonials**\n\n" +
            "💡 *Try saying: \"I have a flour milling business, how can you help me?\"*";

        private string FallbackResponse() =>
            "I'm here to help with questions about CodeMind's software solutions! Here's what you can ask me:\n\n" +
            "• Tell me about your business — I'll recommend a solution\n" +
            "• Ask about a specific service (mobile app, website, desktop software, etc.)\n" +
            "• Ask which industries we work with\n" +
            "• Ask about pricing, timelines, or our development process\n\n" +
            "💡 *Example: \"I run a flour milling factory, what can you build for me?\"*";

        // ── Helpers ──────────────────────────────────────────────────────────

        private static bool IsMatch(string message, params string[] keywords) =>
            keywords.Any(k => message.Contains(k, StringComparison.OrdinalIgnoreCase));

        private static bool ContainsAny(string message, params string[] keywords) =>
            keywords.Any(k => message.Contains(k, StringComparison.OrdinalIgnoreCase));

        private static T Pick<T>(T[] items) => items[_rng.Next(items.Length)];
    }

    // ── Model ─────────────────────────────────────────────────────────────────

    public class IndustryEntry
    {
        public string Label { get; }
        public string Emoji { get; }
        public string Description { get; }
        public string[] Examples { get; }
        public string[] Keywords { get; }
        public string[] RecommendedServices { get; }

        public IndustryEntry(string label, string emoji, string description, string[] examples, string[] keywords, string[] recommendedServices)
        {
            Label = label;
            Emoji = emoji;
            Description = description;
            Examples = examples;
            Keywords = keywords;
            RecommendedServices = recommendedServices;
        }

        public bool MatchesMessage(string lowerMsg) =>
            Keywords.Any(k => lowerMsg.Contains(k, StringComparison.OrdinalIgnoreCase));
    }
}
