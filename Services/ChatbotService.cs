using System.Text.RegularExpressions;

namespace Website.Services
{
    public class ChatbotService
    {
        private static readonly Random _rng = new Random();

        // ── knowledge base ──────────────────────────────────────────────────

        private static readonly Dictionary<string, string[]> _services = new(StringComparer.OrdinalIgnoreCase)
        {
            ["android"] = new[]
            {
                "Custom mobile apps for Android phones & tablets",
                "Google Play Store publishing",
                "Easy-to-use, intuitive interfaces",
                "Push notifications to keep users engaged",
                "Offline functionality so apps work without internet"
            },
            ["web"] = new[]
            {
                "Professional websites that look great on all devices",
                "Online presence that helps customers find you",
                "E-commerce stores to sell products online",
                "Fast-loading, SEO-optimised pages",
                "Easy content management system (CMS)"
            },
            ["desktop"] = new[]
            {
                "Custom software for Windows / Mac office computers",
                "Billing and inventory management systems",
                "Automation tools for repetitive daily tasks",
                "Secure applications that protect business data",
                "Integration with hardware like printers & scanners"
            },
            ["iot"] = new[]
            {
                "Smart devices that communicate with each other",
                "Remote monitoring of equipment and sensors",
                "Automated alerts when something needs attention",
                "Control systems from your phone, anywhere",
                "Data collection for better business decisions"
            },
            ["digital marketing"] = new[]
            {
                "More people finding your business on Google (SEO)",
                "Social media management to engage customers",
                "Online advertisements reaching the right audience",
                "Email campaigns to keep customers informed",
                "Analytics to understand what is working"
            }
        };

        private static readonly Dictionary<string, (string Description, string[] Examples)> _industries =
            new(StringComparer.OrdinalIgnoreCase)
        {
            ["education"] = (
                "schools, colleges, and training centers",
                new[] { "Student attendance tracking", "Online exam systems", "Fee management", "Parent-teacher communication apps", "E-learning platforms", "Digital report cards" }
            ),
            ["healthcare"] = (
                "hospitals, clinics, nursing, and care providers",
                new[] { "Patient record management", "Appointment booking systems", "Medicine inventory tracking", "Billing software", "Home nursing coordination apps" }
            ),
            ["hotel"] = (
                "hotels and hospitality businesses",
                new[] { "Room booking and reservation systems", "Check-in / check-out management", "Housekeeping coordination", "Billing and invoicing", "Guest feedback collection" }
            ),
            ["lodging"] = (
                "lodges, guest houses, PGs, and service apartments",
                new[] { "Daily/weekly booking management", "Room availability tracking", "Guest registration", "Payment processing", "Occupancy reports" }
            ),
            ["it"] = (
                "IT companies and tech service providers",
                new[] { "Project management tools", "Team collaboration software", "Server monitoring", "Backup solutions", "Client portal development" }
            ),
            ["ecommerce"] = (
                "online stores and marketplaces",
                new[] { "Online shopping websites", "Product catalog management", "Shopping cart and checkout", "Payment gateway integration", "Order tracking" }
            ),
            ["retail"] = (
                "retail shops and stores",
                new[] { "Billing and POS software", "Inventory tracking", "Barcode scanning", "Customer loyalty programs", "Sales reports" }
            ),
            ["manufacturing"] = (
                "factories and production units",
                new[] { "Production planning software", "Raw material tracking", "Quality control systems", "Worker attendance", "Supplier management" }
            )
        };

        private static readonly string[] _testimonials = new[]
        {
            "Ravi Pujari (Founder, VEDHANTH Home Nursing): \"This software revolutionized our care management. It's intuitive, efficient, and ensures better service delivery for our patients and residents.\"",
            "Junaid (CEO, Yatri Lodge): \"Managing bookings has never been easier. The system is seamless, saving us time and ensuring an excellent experience for our guests.\"",
            "Uttam Devulkar (Founder, Steel Fabrication): \"The solution streamlined our inventory and production tracking, boosting efficiency and giving us better control over operations.\""
        };

        private static readonly string[] _greetings = new[]
        {
            "Hello! I'm CodeMind's virtual assistant. I can help you understand our services, how we can solve your specific business challenges, or connect you with our team. What would you like to know?",
            "Hi there! Welcome to CodeMind Software Solutions. I'm here to help you find the right software solution for your business. What can I assist you with today?",
            "Hey! Great to have you here. I'm CodeMind's AI assistant — ask me anything about our services, the industries we serve, or tell me about your business and I'll suggest how we can help!"
        };

        // ── public entry point ───────────────────────────────────────────────

        public string GetResponse(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "I didn't catch that — could you type your question again?";

            var msg = userMessage.Trim().ToLowerInvariant();

            // greeting
            if (IsMatch(msg, "hello", "hi", "hey", "good morning", "good afternoon", "good evening", "howdy", "greetings", "start", "help"))
                return Pick(_greetings);

            // farewell
            if (IsMatch(msg, "bye", "goodbye", "see you", "later", "thanks bye", "thank you bye"))
                return "Thank you for visiting CodeMind Software Solutions! Feel free to reach out anytime. Have a great day! 😊";

            // about company
            if (IsMatch(msg, "who are you", "what is codemind", "about codemind", "about you", "tell me about", "what do you do", "your company"))
                return AboutCompany();

            // contact / pricing
            if (IsMatch(msg, "contact", "reach you", "phone", "email", "address", "quote", "price", "cost", "how much", "pricing", "estimate", "budget", "consult"))
                return ContactInfo();

            // testimonials / clients
            if (IsMatch(msg, "testimonial", "client", "review", "feedback", "success story", "case study", "who have you worked", "past work", "portfolio"))
                return Testimonials();

            // services list
            if (IsMatch(msg, "what services", "list services", "services you offer", "all services", "service list", "what can you build", "what can you do"))
                return AllServices();

            // industries list
            if (IsMatch(msg, "what industries", "which industries", "industry", "sectors", "domain", "field"))
                return AllIndustries();

            // specific service queries
            if (IsMatch(msg, "android", "mobile app", "android app", "play store", "smartphone app", "phone app"))
                return ServiceDetail("android");

            if (IsMatch(msg, "web", "website", "web app", "webapp", "online store", "ecommerce site", "internet site"))
                return ServiceDetail("web");

            if (IsMatch(msg, "desktop", "windows app", "pc software", "desktop app", "computer software", "billing software"))
                return ServiceDetail("desktop");

            if (IsMatch(msg, "iot", "smart device", "sensor", "automation", "connected device", "remote monitor"))
                return ServiceDetail("iot");

            if (IsMatch(msg, "digital marketing", "seo", "social media", "marketing", "advertise", "google ranking", "online presence"))
                return ServiceDetail("digital marketing");

            // business-scenario questions ("I have a … business")
            var businessResponse = TryBusinessScenario(msg);
            if (businessResponse != null)
                return businessResponse;

            // process / how it works
            if (IsMatch(msg, "how does it work", "process", "steps", "how do you build", "timeline", "how long", "duration", "project process"))
                return HowItWorks();

            // technology / stack
            if (IsMatch(msg, "technology", "tech stack", "framework", "language", "platform", "what technology"))
                return TechnologyInfo();

            // support / maintenance
            if (IsMatch(msg, "support", "maintenance", "after delivery", "post launch", "bug fix", "update", "upgrade"))
                return SupportInfo();

            // thank you
            if (IsMatch(msg, "thank you", "thanks", "appreciate", "great", "awesome", "perfect", "wonderful"))
                return "You're welcome! Is there anything else I can help you with? Feel free to ask anything about our services or how we can help your business. 😊";

            // fallback
            return FallbackResponse(userMessage);
        }

        // ── response builders ────────────────────────────────────────────────

        private string AboutCompany() =>
            "🏢 **CodeMind Software Solutions** is a technology company that crafts custom software precisely tailored to each client's needs. We transform business ideas into powerful digital experiences.\n\n" +
            "We specialise in:\n" +
            "• Android & Mobile App Development\n" +
            "• Web Development & E-commerce\n" +
            "• Desktop Applications\n" +
            "• IoT Solutions\n" +
            "• Digital Marketing\n\n" +
            "We have successfully delivered solutions across Education, Healthcare, Hospitality, Retail, Manufacturing, and more. Tell me about your business and I'll show you exactly how we can help!";

        private string ContactInfo() =>
            "📞 **Get in Touch with CodeMind**\n\n" +
            "We offer a **free consultation** to understand your requirements before giving you a quote. Every project is priced based on its scope and complexity.\n\n" +
            "You can reach us through the **Contact section** on this page — just scroll down and fill out the form. Our team will get back to you promptly!\n\n" +
            "Would you like to tell me about your business first? I can help you understand which services would fit best before you reach out.";

        private string Testimonials()
        {
            var list = string.Join("\n\n", _testimonials.Select(t => $"💬 {t}"));
            return $"⭐ **What Our Clients Say**\n\n{list}\n\nWe've built solutions for nursing homes, lodges, manufacturing units, and more. Your business could be next!";
        }

        private string AllServices() =>
            "🛠️ **Services We Offer**\n\n" +
            "1. **Android Development** — Custom mobile apps for your customers\n" +
            "2. **Web Development** — Websites, web apps & e-commerce stores\n" +
            "3. **Desktop Applications** — Windows/Mac software for your office\n" +
            "4. **IoT Solutions** — Smart, connected devices & automation\n" +
            "5. **Digital Marketing** — SEO, social media & online advertising\n\n" +
            "Ask me about any specific service, or tell me about your business and I'll recommend the right solution!";

        private string AllIndustries() =>
            "🏭 **Industries We Serve**\n\n" +
            "• 🎓 Education (schools, colleges, e-learning)\n" +
            "• 🏥 Healthcare (hospitals, clinics, nursing homes)\n" +
            "• 🏨 Hotel (reservations, guest management)\n" +
            "• 🏠 Lodging (lodges, PGs, guest houses)\n" +
            "• 💻 IT Services (tech companies, agencies)\n" +
            "• 🛒 E-Commerce (online stores, marketplaces)\n" +
            "• 🏪 Retail (POS, inventory, billing)\n" +
            "• 🏭 Manufacturing (ERP, production, supply chain)\n\n" +
            "Tell me which industry you're in and I'll describe exactly how we can help your specific business!";

        private string ServiceDetail(string serviceKey)
        {
            if (!_services.TryGetValue(serviceKey, out var bullets))
                return FallbackResponse(serviceKey);

            var title = serviceKey switch
            {
                "android" => "📱 Android / Mobile App Development",
                "web" => "🌐 Web Development",
                "desktop" => "🖥️ Desktop Applications",
                "iot" => "📡 IoT Solutions",
                "digital marketing" => "📣 Digital Marketing",
                _ => serviceKey
            };

            var list = string.Join("\n", bullets.Select(b => $"✓ {b}"));
            return $"{title}\n\n{list}\n\nWant to know if this service fits your specific business? Describe your business and I'll give you a tailored recommendation!";
        }

        private string HowItWorks() =>
            "⚙️ **How We Work**\n\n" +
            "1. **Free Consultation** — We understand your business requirements\n" +
            "2. **Proposal & Planning** — We design a solution and share a clear plan\n" +
            "3. **Development** — Our team builds the software with regular updates\n" +
            "4. **Testing** — Rigorous quality checks before delivery\n" +
            "5. **Delivery & Training** — We deliver and train your team\n" +
            "6. **Ongoing Support** — We're available post-launch for any issues\n\n" +
            "Timeline varies by project complexity — simple apps can take 4–8 weeks, while larger systems may take 3–6 months. Contact us for a precise estimate!";

        private string TechnologyInfo() =>
            "💻 **Our Technology Expertise**\n\n" +
            "We choose the best technology for each project:\n\n" +
            "• **Mobile**: Android (Kotlin/Java), Cross-platform (Flutter)\n" +
            "• **Web**: ASP.NET Core, React, HTML/CSS/JavaScript\n" +
            "• **Desktop**: .NET WinForms, WPF, Electron\n" +
            "• **IoT**: Arduino, Raspberry Pi, MQTT, REST APIs\n" +
            "• **Databases**: SQL Server, MySQL, PostgreSQL, SQLite\n" +
            "• **Cloud**: Azure, AWS, hosting & deployment\n\n" +
            "We always recommend the stack that best matches your budget, timeline, and scalability needs.";

        private string SupportInfo() =>
            "🔧 **Support & Maintenance**\n\n" +
            "We don't just build and leave! CodeMind provides:\n\n" +
            "• **Bug fixes** — We resolve issues quickly after delivery\n" +
            "• **Updates** — Add new features as your business grows\n" +
            "• **Training** — We train your staff to use the software\n" +
            "• **Documentation** — Clear user manuals and guides\n" +
            "• **Ongoing support** — Available via call, email, or on-site\n\n" +
            "Support packages are tailored to your needs — from basic coverage to full managed services.";

        // ── business scenario matcher ────────────────────────────────────────

        private string? TryBusinessScenario(string msg)
        {
            // Detect industry keywords in the message
            var matched = new List<string>();
            foreach (var (key, _) in _industries)
            {
                if (msg.Contains(key) ||
                    (key == "ecommerce" && (msg.Contains("ecommerce") || msg.Contains("e commerce") || msg.Contains("online store") || msg.Contains("online shop") || msg.Contains("sell online"))) ||
                    (key == "education" && (msg.Contains("school") || msg.Contains("college") || msg.Contains("university") || msg.Contains("training center") || msg.Contains("coaching") || msg.Contains("e-learning") || msg.Contains("elearning"))) ||
                    (key == "healthcare" && (msg.Contains("hospital") || msg.Contains("clinic") || msg.Contains("pharmacy") || msg.Contains("doctor") || msg.Contains("nursing") || msg.Contains("medical") || msg.Contains("patient"))) ||
                    (key == "hotel" && (msg.Contains("hotel") || msg.Contains("resort") || msg.Contains("hospitality") || msg.Contains("guest"))) ||
                    (key == "lodging" && (msg.Contains("lodge") || msg.Contains("pg") || msg.Contains("paying guest") || msg.Contains("hostel") || msg.Contains("guest house") || msg.Contains("dormitory"))) ||
                    (key == "it" && (msg.Contains("software company") || msg.Contains("tech company") || msg.Contains("agency") || msg.Contains("it company"))) ||
                    (key == "retail" && (msg.Contains("shop") || msg.Contains("store") || msg.Contains("supermarket") || msg.Contains("grocery") || msg.Contains("mart") || msg.Contains("kiosk") || msg.Contains("boutique"))) ||
                    (key == "manufacturing" && (msg.Contains("factory") || msg.Contains("production") || msg.Contains("fabrication") || msg.Contains("manufacturing") || msg.Contains("plant") || msg.Contains("workshop"))))
                {
                    matched.Add(key);
                }
            }

            // Also detect business-framing intent
            bool isBusinessQuery = msg.Contains("i have") || msg.Contains("i run") || msg.Contains("i own") ||
                                   msg.Contains("my business") || msg.Contains("my company") || msg.Contains("we have") ||
                                   msg.Contains("we run") || msg.Contains("our business") || msg.Contains("our company") ||
                                   msg.Contains("how can you help") || msg.Contains("can you help") ||
                                   msg.Contains("what solution") || msg.Contains("what can you do for") ||
                                   msg.Contains("what do you offer for") || msg.Contains("suitable for") ||
                                   msg.Contains("looking for") || msg.Contains("need software") || msg.Contains("need a system") ||
                                   msg.Contains("need an app") || msg.Contains("need a website");

            if (matched.Count == 0 && !isBusinessQuery)
                return null;

            if (matched.Count > 0)
                return BuildIndustrySolutionResponse(matched);

            // Generic business help without a recognised industry
            return
                "That sounds like a great business! CodeMind can help with custom software tailored specifically to your needs.\n\n" +
                "Could you tell me a little more — for example:\n" +
                "• What kind of business do you run? (retail, healthcare, education, hospitality, etc.)\n" +
                "• What problem are you trying to solve or automate?\n" +
                "• Do you need a mobile app, a website, or an internal management system?\n\n" +
                "The more detail you share, the better I can recommend a solution for you!";
        }

        private string BuildIndustrySolutionResponse(List<string> keys)
        {
            var parts = new List<string>();

            parts.Add("Great news — CodeMind has hands-on experience in your industry! Here's how we can help:\n");

            foreach (var key in keys.Take(2))
            {
                if (!_industries.TryGetValue(key, out var info)) continue;
                var title = char.ToUpper(key[0]) + key[1..];
                var examples = string.Join(", ", info.Examples.Take(4));
                parts.Add($"🏭 **{title} Business Solutions**\n" +
                           $"We build software for {info.Description}.\n" +
                           $"Examples of what we've delivered: {examples}, and more.\n");
            }

            // Suggest relevant services
            var suggestedServices = new List<string>();
            foreach (var key in keys)
            {
                if (key is "retail" or "ecommerce" or "hotel" or "lodging" or "manufacturing")
                    suggestedServices.Add("Desktop Applications (billing, inventory, booking systems)");
                if (key is "ecommerce" or "education" or "healthcare" or "it")
                    suggestedServices.Add("Web Development (websites, portals, dashboards)");
                if (key is "retail" or "healthcare" or "hotel" or "lodging" or "education")
                    suggestedServices.Add("Android Mobile App (customer-facing or staff apps)");
                if (key is "manufacturing" or "hotel" or "retail")
                    suggestedServices.Add("IoT Solutions (sensors, monitoring, automation)");
                if (key is "ecommerce" or "retail" or "education" or "healthcare")
                    suggestedServices.Add("Digital Marketing (SEO, social media, online growth)");
            }

            if (suggestedServices.Count > 0)
            {
                var unique = suggestedServices.Distinct().Take(3).ToList();
                parts.Add("💡 **Recommended Services for You:**\n" +
                           string.Join("\n", unique.Select(s => $"• {s}")));
            }

            parts.Add("\n📞 Ready to get started? Use our Contact form on this page for a **free consultation** and let's build something great together!");

            return string.Join("\n\n", parts);
        }

        private string FallbackResponse(string userMessage)
        {
            var suggestions = new[]
            {
                "our services (Android, Web, Desktop, IoT, Digital Marketing)",
                "industries we serve (Education, Healthcare, Hotel, Retail, Manufacturing, etc.)",
                "our past client testimonials",
                "how our development process works",
                "pricing and free consultation"
            };
            var pick = suggestions[_rng.Next(suggestions.Length)];

            return $"I'm sorry, I didn't quite understand that. I'm specialised in answering questions about CodeMind Software Solutions.\n\n" +
                   $"You can ask me about:\n" +
                   $"• Our services and what they include\n" +
                   $"• How we can help your specific business\n" +
                   $"• Industries we have experience in\n" +
                   $"• Pricing, process, and support\n\n" +
                   $"Or try describing your business — for example: *\"I run a retail shop, how can you help me?\"* — and I'll give you a tailored recommendation!";
        }

        // ── helpers ──────────────────────────────────────────────────────────

        private static bool IsMatch(string message, params string[] keywords) =>
            keywords.Any(k => message.Contains(k, StringComparison.OrdinalIgnoreCase));

        private static T Pick<T>(T[] items) => items[_rng.Next(items.Length)];
    }
}
