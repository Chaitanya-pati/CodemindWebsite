using System.Text;
using System.Text.RegularExpressions;
using FuzzySharp;

namespace Website.Services
{
    // ─────────────────────────────────────────────────────────────────────────
    //  DATA MODELS
    // ─────────────────────────────────────────────────────────────────────────

    public class ConversationTurn
    {
        public string Role { get; set; } = "";
        public string Content { get; set; } = "";
    }

    public enum Intent
    {
        Greeting, Farewell, ThankYou, Help,
        BusinessIntro, ProblemReport, FeatureInquiry,
        PriceInquiry, TimelineInquiry, ProcessInquiry,
        ServiceInquiry, IndustryInquiry, TechInquiry,
        SupportInquiry, TestimonialInquiry, AboutCompany,
        ContactInquiry, FollowUp, Unknown
    }

    /// <summary>
    /// Rich session context rebuilt from the full conversation history on every turn.
    /// </summary>
    public class SessionContext
    {
        public List<IndustryEntry> KnownIndustries { get; set; } = new();
        public List<string> MentionedModules { get; set; } = new();
        public List<string> MentionedProblems { get; set; } = new();
        public List<string> SuggestedServices { get; set; } = new();
        public string CombinedUserText { get; set; } = "";
        public int TurnCount { get; set; }
        public int ScopePoints { get; set; }
        public bool PriceAlreadyGiven { get; set; }
        public string BusinessScale { get; set; } = "small";
        public List<int> MentionedNumbers { get; set; } = new();

        // Conversation thread tracking
        public string LastBotMessage { get; set; } = "";
        public bool BotWasAskingIndustry { get; set; }
        public bool BotWasAskingFeatures { get; set; }
        public bool BotJustGaveEstimate { get; set; }
        public bool BotJustGaveFeatureList { get; set; }
        public bool BotJustGreeted { get; set; }
        public string LastUserMessage { get; set; } = "";

        public bool HasBusinessContext => KnownIndustries.Count > 0 || MentionedModules.Count > 0;

        // ── Intelligence memory fields ───────────────────────────────────────
        public string ConversationStage { get; set; } = "discovery";
        public string UserIntentSummary { get; set; } = "";
        public string LastDecision      { get; set; } = "";
        public string LastSuggestion    { get; set; } = "";
        public bool PriceDiscussed      { get; set; }
        public bool ScopeReduced        { get; set; }

        // ── Intent lock + anti-loop ──────────────────────────────────────────
        public IntentState IntentState       { get; set; } = new();
        public List<string> LastBotResponses { get; set; } = new();
        public string LockedIndustry         { get; set; } = "";
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  INTENT STATE — tracks repeated intent for locking
    // ─────────────────────────────────────────────────────────────────────────

    public class IntentState
    {
        public string PrimaryIntent  { get; set; } = "";
        public bool   IsLocked       { get; set; }
        public int    RepetitionCount { get; set; }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  INTENT OVERRIDE — latest user intent always beats old context
    // ─────────────────────────────────────────────────────────────────────────

    public class IntentOverride
    {
        public bool ForceSimpleWebsite  { get; set; }
        public bool ForceSimpleBilling  { get; set; }
        public bool RejectComplexSystem { get; set; }
        public bool ForceMinimalScope   { get; set; }
        public bool DirectionChanged    { get; set; }
        public string ForcedTopic       { get; set; } = "";
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  THINKING LAYER — models what the AI "thinks" before responding
    // ─────────────────────────────────────────────────────────────────────────

    public class AIThought
    {
        public string UserGoal           { get; set; } = "";
        // discovery | clarification | solution | pricing | negotiation | closing
        public string ConversationStage  { get; set; } = "discovery";
        // curious | confused | serious | hesitant | price_sensitive | ready
        public string UserEmotion        { get; set; } = "curious";
        // first_timer | researcher | decision_maker | price_hunter | enterprise
        public string UserType           { get; set; } = "first_timer";
        public bool HasBudgetConcern     { get; set; }
        public bool WantsMinimalSolution { get; set; }
        public bool IsComparing          { get; set; }
        public bool IsSerious            { get; set; }
        public bool IsExploring          { get; set; }
        public bool IsReadyToBuy         { get; set; }
        // low | medium | high
        public string RiskLevel          { get; set; } = "low";
        // low | medium | high
        public string OpportunityLevel   { get; set; } = "medium";
        public string MissingInfo        { get; set; } = "";
        public string BestNextAction     { get; set; } = "";
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  USER PROFILE
    // ─────────────────────────────────────────────────────────────────────────

    public class UserProfile
    {
        public string BusinessType    { get; set; } = "";
        // low | medium | high
        public string BudgetLevel     { get; set; } = "medium";
        // basic | intermediate | advanced
        public string TechLevel       { get; set; } = "basic";
        // cold | warm | hot
        public string BuyingIntent    { get; set; } = "cold";
        // exploring | serious | price_hunting | converting
        public string BehaviorPattern { get; set; } = "exploring";
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  CONVERSION STATE
    // ─────────────────────────────────────────────────────────────────────────

    public class ConversionState
    {
        public int  Score     { get; set; }   // 0–100
        public bool IsHotLead { get; set; }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  SALES STRATEGY + PERSONALITY
    // ─────────────────────────────────────────────────────────────────────────

    public enum SalesStrategy
    {
        Educate, Simplify, BuildValue, ReduceScope, Close, ReEngage
    }

    public enum Personality
    {
        Friendly, Consultant, AggressiveSales, Minimalist
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  CONVERSATION LOG (learning system)
    // ─────────────────────────────────────────────────────────────────────────

    public class ConversationLog
    {
        public string UserMessage { get; set; } = "";
        public string BotResponse { get; set; } = "";
        // success | drop | convert
        public string Outcome     { get; set; } = "success";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Strategy    { get; set; } = "";
        public int ConversionScore{ get; set; }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  PROFILING ENGINE — builds UserProfile from conversation context
    // ─────────────────────────────────────────────────────────────────────────

    public static class ProfilingEngine
    {
        public static UserProfile Build(string msg, SessionContext ctx, List<ConversationTurn>? history)
        {
            var p = new UserProfile();
            string full = ctx.CombinedUserText;

            // Business type
            p.BusinessType = ctx.KnownIndustries.FirstOrDefault()?.Label ?? "unknown";

            // Budget level
            bool lowBudget  = Has(full, "cheap", "low budget", "tight budget", "too expensive",
                                  "affordable", "small budget", "not too much", "less cost", "cheaper");
            bool highBudget = Has(full, "enterprise", "large", "chain", "national", "premium", "best",
                                  "full erp", "advanced", "comprehensive");
            p.BudgetLevel = lowBudget ? "low" : highBudget ? "high" : "medium";

            // Tech level
            bool techSavvy = Has(full, "api", "integration", "cloud", "saas", "react", "dotnet",
                                  "flutter", "kotlin", "sql", "database", "backend", "server",
                                  "microservice", "tech stack", "framework");
            p.TechLevel = techSavvy ? "advanced" : ctx.TurnCount > 4 ? "intermediate" : "basic";

            // Buying intent
            bool hotIntent = Has(msg, "let's start", "go ahead", "proceed", "contact", "book",
                                  "get started", "i'm in", "yes start", "sign up", "reach out");
            bool warmIntent = Has(full, "how much", "price", "cost", "timeline", "how long",
                                   "estimate", "quote") && ctx.TurnCount > 1;
            p.BuyingIntent = hotIntent ? "hot" : warmIntent ? "warm" : "cold";

            // Behavior pattern
            bool comparing    = Has(full, "compare", "vs", "other company", "alternative",
                                    "another vendor", "competitor", "better than");
            bool priceHunting = Has(full, "cheapest", "lowest", "minimum cost", "best price",
                                    "discount", "offer", "negotiate");
            p.BehaviorPattern = comparing    ? "comparing"    :
                                priceHunting ? "price_hunting" :
                                hotIntent    ? "converting"   :
                                warmIntent   ? "serious"      : "exploring";

            return p;
        }

        private static bool Has(string text, params string[] kws) =>
            kws.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  CONVERSION ENGINE — scores lead 0–100 based on signals
    // ─────────────────────────────────────────────────────────────────────────

    public static class ConversionEngine
    {
        public static ConversionState Score(string msg, SessionContext ctx,
            AIThought thought, UserProfile profile)
        {
            int score = 0;

            // Positive signals
            if (Has(msg, "how much", "price", "cost", "₹", "estimate", "quote", "budget"))
                score += 15;
            if (Has(msg, "how long", "timeline", "when", "duration", "weeks", "delivery"))
                score += 10;
            if (Has(msg, "ok", "okay", "yes", "sure", "sounds good", "great", "perfect",
                       "interesting", "makes sense", "nice", "good"))
                score += 10;
            if (Has(msg, "let's start", "go ahead", "proceed", "contact", "book a call",
                       "get started", "i'm in", "sign up", "reach out"))
                score += 25;
            if (Has(msg, "feature", "include", "modules", "what else", "what about"))
                score += 8;

            // Turn count bonus — more engaged = higher intent
            score += Math.Min(ctx.TurnCount * 3, 20);

            // Business context adds confidence
            if (ctx.HasBusinessContext)     score += 10;
            if (ctx.MentionedModules.Count >= 3) score += 5;
            if (ctx.PriceDiscussed)         score += 5;

            // Budget concern reduces but doesn't kill lead — still engaged
            if (thought.HasBudgetConcern)   score -= 5;

            // Profile bonuses
            if (profile.BuyingIntent == "hot")  score += 15;
            if (profile.BuyingIntent == "warm") score += 8;
            if (profile.BudgetLevel == "high")  score += 5;

            score = Math.Clamp(score, 0, 100);
            return new ConversionState { Score = score, IsHotLead = score >= 70 };
        }

        private static bool Has(string text, params string[] kws) =>
            kws.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  STRATEGY ENGINE — picks the right sales strategy
    // ─────────────────────────────────────────────────────────────────────────

    public static class StrategyEngine
    {
        public static SalesStrategy Decide(AIThought thought, ConversionState conv, UserProfile profile)
        {
            if (conv.IsHotLead || thought.IsReadyToBuy)
                return SalesStrategy.Close;

            if (thought.HasBudgetConcern || thought.WantsMinimalSolution)
                return SalesStrategy.ReduceScope;

            if (thought.UserEmotion == "hesitant")
                return SalesStrategy.BuildValue;

            if (thought.IsExploring || conv.Score < 25)
                return SalesStrategy.Educate;

            if (thought.UserEmotion is "confused" or "price_sensitive")
                return SalesStrategy.Simplify;

            if (profile.BehaviorPattern == "comparing")
                return SalesStrategy.BuildValue;

            // Short or disengaged response detection → re-engage
            if (thought.MissingInfo != "none" && conv.Score < 40)
                return SalesStrategy.ReEngage;

            return SalesStrategy.BuildValue;
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  PERSONALITY ENGINE — picks tone/style based on user profile + emotion
    // ─────────────────────────────────────────────────────────────────────────

    public static class PersonalityEngine
    {
        public static Personality Pick(AIThought thought, UserProfile profile, SalesStrategy strategy)
        {
            if (strategy == SalesStrategy.Close && profile.BuyingIntent == "hot")
                return Personality.AggressiveSales;

            if (thought.HasBudgetConcern || thought.WantsMinimalSolution || profile.BudgetLevel == "low")
                return Personality.Minimalist;

            if (thought.UserEmotion is "confused" or "hesitant" || thought.IsExploring)
                return Personality.Friendly;

            if (thought.IsSerious || profile.BehaviorPattern is "serious" or "converting")
                return Personality.Consultant;

            return Personality.Friendly;
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  MULTI-AGENT ROUTER — routes to specialist agent role
    // ─────────────────────────────────────────────────────────────────────────

    public static class MultiAgentRouter
    {
        // ConsultantAgent → business understanding + solution design
        // SalesAgent      → pricing, objections, closing
        // SupportAgent    → tech, process, post-delivery queries
        public static string Route(AIThought thought, Intent intent, ConversionState conv)
        {
            // Sales agent handles pricing stage + objections + closing
            if (thought.ConversationStage is "pricing" or "negotiation" or "closing")
                return "SalesAgent";
            if (thought.HasBudgetConcern || thought.WantsMinimalSolution || conv.IsHotLead)
                return "SalesAgent";
            if (intent is Intent.PriceInquiry or Intent.ContactInquiry)
                return "SalesAgent";

            // Support agent handles technical and process questions
            if (intent is Intent.TechInquiry or Intent.SupportInquiry or Intent.ProcessInquiry)
                return "SupportAgent";

            // Consultant agent handles everything else
            return "ConsultantAgent";
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  SEMANTIC MEMORY — stores past exchanges for similarity reuse
    // ─────────────────────────────────────────────────────────────────────────

    public class SemanticMemory
    {
        public string UserMessage { get; set; } = "";
        public string BotResponse { get; set; } = "";
        public string Intent      { get; set; } = "";
        public int    Score       { get; set; }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  LEARNING ENGINE — in-memory log of outcomes for pattern analysis
    // ─────────────────────────────────────────────────────────────────────────

    public static class LearningEngine
    {
        private static readonly List<ConversationLog> _logs = new();
        private static readonly object _lock = new();

        // ── Semantic Memory store (file-backed) ──────────────────────────────
        private static readonly string _memoryFilePath =
            Path.Combine("wwwroot", "semantic_memory.json");

        public static readonly List<SemanticMemory> Memory = LoadMemoryFromFile();
        private static readonly object _memLock = new();

        private static List<SemanticMemory> LoadMemoryFromFile()
        {
            try
            {
                if (File.Exists(_memoryFilePath))
                {
                    var json = File.ReadAllText(_memoryFilePath);
                    var loaded = System.Text.Json.JsonSerializer.Deserialize<List<SemanticMemory>>(json);
                    return loaded ?? new();
                }
            }
            catch { /* corrupt file — start fresh */ }
            return new();
        }

        private static void SaveMemoryToFile()
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(Memory,
                    new System.Text.Json.JsonSerializerOptions { WriteIndented = false });
                File.WriteAllText(_memoryFilePath, json);
            }
            catch { /* ignore write errors — in-memory still works */ }
        }

        public static void StoreMemory(string userMessage, string botResponse,
            string intent, int convScore)
        {
            lock (_memLock)
            {
                Memory.Add(new SemanticMemory
                {
                    UserMessage = userMessage,
                    BotResponse = botResponse,
                    Intent      = intent,
                    Score       = convScore
                });
                if (Memory.Count > 500)
                    Memory.RemoveAt(0);

                SaveMemoryToFile();
            }
        }

        public static int GetScore(string responseType)
        {
            lock (_memLock)
            {
                var matches = Memory.Where(m => m.Intent == responseType).ToList();
                return matches.Count == 0 ? 0 : (int)matches.Average(m => m.Score);
            }
        }

        public static void Log(string userMsg, string botResponse,
            SalesStrategy strategy, int convScore)
        {
            string outcome = convScore >= 70 ? "convert" :
                             convScore >= 35 ? "success" : "drop";

            lock (_lock)
            {
                _logs.Add(new ConversationLog
                {
                    UserMessage     = userMsg,
                    BotResponse     = botResponse,
                    Strategy        = strategy.ToString(),
                    ConversionScore = convScore,
                    Outcome         = outcome
                });
                // Keep last 500 logs in memory
                if (_logs.Count > 500) _logs.RemoveAt(0);
            }
        }

        // Dashboard data — safe snapshot
        public static AdminDashboardData GetDashboard()
        {
            lock (_lock)
            {
                var logs = _logs.ToList();
                return new AdminDashboardData
                {
                    TotalConversations  = logs.Count,
                    ConversionRate      = logs.Count == 0 ? 0 :
                        Math.Round(logs.Count(l => l.Outcome == "convert") * 100.0 / logs.Count, 1),
                    DropRate            = logs.Count == 0 ? 0 :
                        Math.Round(logs.Count(l => l.Outcome == "drop")    * 100.0 / logs.Count, 1),
                    AvgConversionScore  = logs.Count == 0 ? 0 :
                        (int)logs.Average(l => l.ConversionScore),
                    TopStrategy         = logs.GroupBy(l => l.Strategy)
                                             .OrderByDescending(g => g.Count())
                                             .FirstOrDefault()?.Key ?? "none",
                    RecentLogs          = logs.TakeLast(10)
                                             .Select(l => $"[{l.Outcome.ToUpper()}] {l.Strategy} | score:{l.ConversionScore}")
                                             .ToList()
                };
            }
        }
    }

    public class AdminDashboardData
    {
        public int    TotalConversations { get; set; }
        public double ConversionRate     { get; set; }
        public double DropRate           { get; set; }
        public int    AvgConversionScore { get; set; }
        public string TopStrategy        { get; set; } = "";
        public List<string> RecentLogs   { get; set; } = new();
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  PRICING ENGINE
    // ─────────────────────────────────────────────────────────────────────────

    public static class PricingEngine
    {
        // (Label, MinK ₹000, MaxK ₹000, DevWeeks)
        public static readonly Dictionary<string, (string Label, int MinK, int MaxK, double Weeks)> Modules
            = new(StringComparer.OrdinalIgnoreCase)
            {
                // Platforms
                ["basic_website"] = ("Basic Business Website", 12, 30, 2.5),
                ["ecommerce_website"] = ("E-Commerce Website", 40, 150, 8),
                ["booking_portal"] = ("Online Booking / Reservation Portal", 35, 100, 7),
                ["admin_dashboard"] = ("Admin / Management Dashboard", 25, 80, 6),
                ["android_basic"] = ("Android App (basic)", 30, 70, 6),
                ["android_advanced"] = ("Android App (feature-rich)", 80, 300, 16),
                ["desktop_basic"] = ("Desktop / Billing Software", 20, 60, 4),
                ["desktop_erp"] = ("Full Desktop ERP System", 150, 500, 20),
                ["iot_single"] = ("IoT – Single Device Monitoring", 40, 120, 7),
                ["iot_multi"] = ("IoT – Multi-Device + Dashboard", 100, 400, 18),
                ["digital_mktg"] = ("Digital Marketing (per month)", 8, 25, 0),
                // Add-on modules
                ["billing"] = ("Billing & Invoicing Module", 8, 20, 1.5),
                ["inventory"] = ("Inventory / Stock Management", 10, 25, 2),
                ["attendance"] = ("Staff Attendance & Leave", 6, 18, 1.5),
                ["payroll"] = ("Payroll & Salary Processing", 8, 22, 2),
                ["crm"] = ("Customer / CRM Module", 8, 20, 2),
                ["reports"] = ("Reports & Analytics Dashboard", 8, 20, 1.5),
                ["pos"] = ("POS / Point-of-Sale Terminal", 10, 25, 2),
                ["booking_module"] = ("Appointment / Booking Module", 8, 20, 2),
                ["gps_tracking"] = ("GPS / Fleet Tracking", 15, 40, 3),
                ["payment_gateway"] = ("Payment Gateway Integration", 5, 15, 1),
                ["whatsapp_sms"] = ("WhatsApp / SMS Notifications", 5, 12, 1),
                ["multi_branch"] = ("Multi-Branch / Multi-Location", 15, 35, 2.5),
                ["mobile_companion"] = ("Mobile Companion App", 25, 70, 6),
                ["lab_diagnostic"] = ("Lab / Diagnostic Module", 12, 30, 2.5),
                ["online_ordering"] = ("Online Food Ordering System", 20, 50, 4),
                ["production_tracking"] = ("Production / Job Order Tracking", 12, 30, 2.5),
                ["quality_control"] = ("Quality Control Module", 8, 20, 2),
                ["supplier_mgmt"] = ("Supplier / Procurement Management", 10, 25, 2),
                ["loan_emi"] = ("Loan / EMI Management", 15, 35, 3),
                ["fee_management"] = ("Fee / Payment Collection", 10, 25, 2),
                ["emr_records"] = ("Patient / EMR Records", 12, 30, 2.5),
                ["route_optimisation"] = ("Route Optimisation & Dispatch", 15, 35, 3),
            };

        public static (string Text, int MinK, int MaxK, double Weeks)
            BuildEstimate(List<string> lineItems, SessionContext ctx)
        {
            if (lineItems.Count == 0) return ("", 0, 0, 0);

            var selected = lineItems
                .Where(k => Modules.ContainsKey(k))
                .Select(k => (Key: k, Info: Modules[k]))
                .ToList();

            if (selected.Count == 0) return ("", 0, 0, 0);

            double scaleMult = ctx.BusinessScale switch
            {
                "medium" => 1.35,
                "large" => 1.75,
                _ => 1.0
            };

            int branches = ctx.MentionedNumbers.Where(n => n is >= 2 and <= 20).DefaultIfEmpty(1).Max();
            double branchMult = 1 + (Math.Max(0, branches - 1) * 0.18);

            int totalMin = 0, totalMax = 0;
            double totalWeeks = 0;
            var lines = new StringBuilder();

            foreach (var (key, info) in selected)
            {
                int mn = (int)(info.MinK * scaleMult * branchMult);
                int mx = (int)(info.MaxK * scaleMult * branchMult);
                double wk = info.Weeks;

                if (key == "digital_mktg")
                    lines.AppendLine($"{info.Label}|₹{mn}K–₹{mx}K/month|Ongoing");
                else
                {
                    lines.AppendLine($"{info.Label}|₹{mn}K–₹{mx}K|{(wk < 1 ? "<1" : wk.ToString("0.#"))} weeks");
                    totalMin += mn;
                    totalMax += mx;
                    totalWeeks = Math.Max(totalWeeks, wk);
                    totalWeeks += wk * 0.3;
                }
            }

            return (lines.ToString().Trim(), totalMin, totalMax, Math.Round(totalWeeks, 0));
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  MODULE DETECTOR
    // ─────────────────────────────────────────────────────────────────────────

    public static class ModuleDetector
    {
        private static readonly (string[] Keywords, string ModuleKey)[] _rules =
        {
            (new[]{"billing","invoice","receipt","gst bill","bill generat","invoic"}, "billing"),
            (new[]{"inventory","stock","item","raw material","ingredient","material management","stock management"}, "inventory"),
            (new[]{"attendance","leave","check-in","check in","punch","biometric","time track"}, "attendance"),
            (new[]{"payroll","salary","pay slip","payslip","wage","staff payment"}, "payroll"),
            (new[]{"customer","client","crm","lead","enquiry","inquiry","contact management","customer record"}, "crm"),
            (new[]{"report","analytics","dashboard","mis","summary","analysis","insight","chart"}, "reports"),
            (new[]{"pos","point of sale","counter","cash register","retail billing"}, "pos"),
            (new[]{"appointment","booking","reservation","slot","schedule","calendar"}, "booking_module"),
            (new[]{"gps","fleet","vehicle","truck","lorry","driver tracking","delivery tracking"}, "gps_tracking"),
            (new[]{"payment","online pay","upi","razorpay","paytm","gateway"}, "payment_gateway"),
            (new[]{"whatsapp","sms","notification","alert","reminder"}, "whatsapp_sms"),
            (new[]{"branch","multiple location","multi store","multi branch","chain","franchise"}, "multi_branch"),
            (new[]{"mobile app","android app","phone app","app for customer","smartphone"}, "android_basic"),
            (new[]{"lab","diagnostic","test result","pathology","sample"}, "lab_diagnostic"),
            (new[]{"online order","food order","delivery app","zomato","swiggy","order online"}, "online_ordering"),
            (new[]{"production","job order","work order","batch","output tracking","manufacture track"}, "production_tracking"),
            (new[]{"quality","qc","qa","defect","inspection","rejection","standard"}, "quality_control"),
            (new[]{"supplier","vendor","purchase order","procurement","po generation"}, "supplier_mgmt"),
            (new[]{"loan","emi","installment","lending","credit","recovery"}, "loan_emi"),
            (new[]{"fee","fees","tuition fee","collection","school fee"}, "fee_management"),
            (new[]{"patient","emr","medical record","clinical","opd","ipd"}, "emr_records"),
            (new[]{"route","dispatch","optimize","optimise","delivery route"}, "route_optimisation"),
        };

        public static List<string> DetectModules(string combinedText)
        {
            var result = new List<string>();
            foreach (var (kws, key) in _rules)
                if (kws.Any(k => combinedText.Contains(k, StringComparison.OrdinalIgnoreCase)))
                    result.Add(key);
            return result.Distinct().ToList();
        }

        public static List<string> DetectPlatformKeys(string combinedText, List<IndustryEntry> industries, List<string> moduleKeys)
        {
            var platforms = new List<string>();

            bool wantsAndroid   = Has(combinedText, "android", "mobile app", "phone app", "app for customer", "play store", "smartphone app", "flutter");
            bool wantsEcommerce = Has(combinedText, "ecommerce", "e-commerce", "e commerce", "online store", "online shop", "sell online", "ecommerce website", "online selling", "sell products online");
            bool wantsWeb       = Has(combinedText, "website", "web portal", "online portal", "web app", "booking website", "web-based");
            bool wantsDesktop   = Has(combinedText, "desktop", "computer software", "windows", "erp", "billing software", "pc software", "offline software", "installed software");
            bool wantsIoT       = Has(combinedText, "iot", "sensor", "machine monitor", "remote monitor", "smart device", "automation", "connected device");
            bool wantsMarketing = Has(combinedText, "seo", "digital marketing", "social media", "google ads", "marketing", "google ranking");

            bool hasBilling = moduleKeys.Contains("billing") || moduleKeys.Contains("pos");
            bool hasOnline  = moduleKeys.Contains("online_ordering") || moduleKeys.Contains("booking_module") || moduleKeys.Contains("payment_gateway");
            bool hasField   = moduleKeys.Contains("gps_tracking") || moduleKeys.Contains("route_optimisation");

            if (wantsAndroid || (hasField && !wantsDesktop))
                platforms.Add(hasBilling ? "android_advanced" : "android_basic");

            // E-Commerce always gets its own dedicated module — never a booking portal
            if (wantsEcommerce)
                platforms.Add("ecommerce_website");
            else if (wantsWeb || hasOnline)
                platforms.Add(moduleKeys.Contains("payment_gateway") ? "ecommerce_website" : "booking_portal");
            if (wantsDesktop || (hasBilling && !wantsWeb && !wantsAndroid))
                platforms.Add(moduleKeys.Count >= 5 ? "desktop_erp" : "desktop_basic");
            if (wantsIoT)
                platforms.Add(moduleKeys.Count >= 3 ? "iot_multi" : "iot_single");
            if (wantsMarketing)
                platforms.Add("digital_mktg");

            // Fallback from industry recommendation
            if (platforms.Count == 0 && industries.Count > 0)
            {
                var rec = industries[0].RecommendedServices.FirstOrDefault() ?? "desktop_basic";
                platforms.Add(rec switch
                {
                    "android" => "android_basic",
                    "web" => "basic_website",
                    "desktop" => "desktop_basic",
                    "iot" => "iot_single",
                    "marketing" => "digital_mktg",
                    _ => "desktop_basic"
                });
            }

            return platforms.Distinct().ToList();
        }

        private static bool Has(string text, params string[] kws) =>
            kws.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  CHATBOT SERVICE
    // ─────────────────────────────────────────────────────────────────────────

    public class ChatbotService
    {
        private static readonly Random _rng = new();

        internal static readonly Dictionary<string, ServiceInfo> Services =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["android"] = new("Android / Mobile App Development", "📱", new[]
            {
                "Custom Android apps for phones & tablets",
                "Google Play Store publishing and ongoing updates",
                "Push notifications for real-time engagement",
                "Offline mode — works without internet",
                "Hardware integration (camera, GPS, barcode, RFID)",
                "Role-based access for managers, staff, and customers"
            }),
                ["web"] = new("Web Development & Portals", "🌐", new[]
            {
                "Professional websites optimised for all devices",
                "Customer-facing portals (booking, ordering, tracking)",
                "Admin dashboards and management panels",
                "E-commerce stores with secure payment gateways",
                "Fast-loading, SEO-ready pages to rank on Google",
                "CMS so you can update content without a developer"
            }),
                ["desktop"] = new("Desktop & ERP Software", "🖥️", new[]
            {
                "Custom billing, invoicing, and POS software",
                "Inventory and stock management systems",
                "Full ERP covering production, HR, accounts, procurement",
                "Automated daily/weekly/monthly reports",
                "Secure multi-user access with audit trails",
                "Printer, scanner, and hardware integration"
            }),
                ["iot"] = new("IoT & Automation Solutions", "📡", new[]
            {
                "Smart sensor networks for real-time monitoring",
                "Remote equipment control from phone or dashboard",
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
                "Monthly performance analytics and reporting"
            })
            };

        internal static readonly List<IndustryEntry> Industries = new()
        {
            new("Education", "🎓",
                "schools, colleges, training centres, and e-learning platforms",
                new[]{ "Student attendance and leave management", "Online exam and assignment system",
                       "Fee collection and receipt generation", "Parent-teacher communication app",
                       "Digital marksheets and report cards", "E-learning portal with video lessons",
                       "Library management", "Staff payroll and timetable scheduling" },
                new[]{ "school","college","university","coaching","tuition","training center","training centre",
                       "institute","education","e-learning","elearning","academy","preschool","kindergarten",
                       "daycare","lms","tutorial","classes","teacher","student","admission","batch","lecture",
                       "course","exam","curriculum","cbse","icse" },
                new[]{ "android","web","desktop" }),

            new("Healthcare", "🏥",
                "hospitals, clinics, pharmacies, and care providers",
                new[]{ "Patient registration and EMR", "Doctor appointment scheduling",
                       "Medicine inventory and expiry tracking", "Billing and insurance management",
                       "Lab report and diagnostic management", "Home nursing coordination app",
                       "Telemedicine portal", "Staff duty roster" },
                new[]{ "hospital","clinic","pharmacy","pharma","doctor","nursing","medical","patient",
                       "healthcare","health care","diagnostic","lab","laboratory","dental","physiotherapy",
                       "ayurveda","care home","nursing home","home care","wellness","dietician","surgeon",
                       "specialist","opd","ipd","icu","medicine","drug","prescription","pathology" },
                new[]{ "android","web","desktop" }),

            new("Hotel & Hospitality", "🏨",
                "hotels, resorts, and hospitality businesses",
                new[]{ "Room booking and reservation management", "Check-in/check-out system",
                       "Housekeeping and maintenance tracking", "Restaurant POS and room service billing",
                       "Online booking widget", "Guest feedback management",
                       "Banquet and event booking", "Revenue and occupancy analytics" },
                new[]{ "hotel","resort","hospitality","motel","boutique hotel","spa","banquet","catering",
                       "event venue","accommodation","room","check-in","reservation","reception","front desk",
                       "concierge","rms","pms","channel manager" },
                new[]{ "android","web","desktop" }),

            new("Lodging & PG", "🏠",
                "lodges, PGs, hostels, and guest houses",
                new[]{ "Daily/monthly booking and bed management", "Room availability tracker",
                       "Guest registration and ID verification", "Rent collection and reminders",
                       "Occupancy reports", "Maintenance request management",
                       "WhatsApp/SMS alerts to guests" },
                new[]{ "lodge","lodging","pg","paying guest","hostel","dormitory","service apartment",
                       "homestay","airbnb","bed and breakfast","b&b","inn","tenant","room rent",
                       "mess","boarding","bachelors accommodation" },
                new[]{ "android","web","desktop" }),

            new("Food & Restaurant", "🍽️",
                "restaurants, cafes, bakeries, and cloud kitchens",
                new[]{ "Restaurant POS with table and order management", "Online food ordering",
                       "Kitchen Display System (KDS)", "Home delivery and rider tracking",
                       "Menu management", "Customer loyalty programme",
                       "Daily sales and GST reports", "Ingredient inventory" },
                new[]{ "restaurant","cafe","bakery","food","kitchen","canteen","mess","dhaba","fast food",
                       "cloud kitchen","tiffin","catering","eatery","pizzeria","burger","coffee shop",
                       "sweets","snacks","juice","barbeque","bbq","caterer","qsr","food delivery" },
                new[]{ "android","web","desktop","marketing" }),

            new("IT & Technology", "💻",
                "IT companies, startups, and agencies",
                new[]{ "Project and task management tool", "Client portal and ticketing system",
                       "Team collaboration platform", "Server monitoring dashboard",
                       "Automated reporting and invoicing", "SaaS product development" },
                new[]{ "software company","tech company","agency","it company","it services","saas","startup",
                       "tech startup","web agency","digital agency","consulting","bpo","kpo","msp",
                       "software firm","app company","developer","programmer" },
                new[]{ "web","android","desktop" }),

            new("E-Commerce", "🛒",
                "online stores, marketplaces, and D2C brands",
                new[]{ "Custom e-commerce website", "Inventory sync across channels",
                       "Secure checkout with multiple payment options", "Order management and tracking",
                       "WhatsApp order management", "Customer review and return handling",
                       "Sales analytics dashboard", "SEO and digital ads" },
                new[]{ "ecommerce","e-commerce","e commerce","online store","online shop","marketplace",
                       "d2c","dropship","sell online","amazon seller","flipkart seller","online retail",
                       "meesho","opencart","shopify","woocommerce","catalogue","product listing" },
                new[]{ "web","android","marketing" }),

            new("Retail & Shop", "🏪",
                "retail shops, supermarkets, and boutiques",
                new[]{ "Billing and POS with barcode scanning", "Real-time inventory management",
                       "GST-compliant invoicing", "Customer loyalty system",
                       "Supplier and purchase management", "Daily/monthly sales reports",
                       "Multi-store management", "Discount and scheme management" },
                new[]{ "retail","shop","supermarket","grocery","mart","kiosk","boutique","showroom",
                       "garment shop","clothing store","electronics shop","hardware store","stationery",
                       "medical store","general store","departmental store","chemist","wholesale",
                       "distributor","dealer","merchant","seller","pos","billing","counter" },
                new[]{ "desktop","android","marketing" }),

            new("Manufacturing & Production", "🏭",
                "factories, production units, mills, and fabrication workshops",
                new[]{ "Production planning and job order management", "Raw material procurement and tracking",
                       "Work-in-progress (WIP) tracking", "Quality control and inspection",
                       "Finished goods and dispatch management", "Worker attendance and payroll",
                       "Supplier management", "Machine maintenance schedule",
                       "Full ERP system", "Daily production vs target reports" },
                new[]{ "manufactur","factory","production","fabricat","plant","workshop","mill","milling",
                       "flour","steel","iron","metal","plastic","rubber","chemical","textile","garment",
                       "paper","cement","brick","tile","wood","furniture","printing","packaging","foundry",
                       "casting","forge","auto part","component","assembly","pharmaceutical","food processing",
                       "rice mill","oil mill","flour mill","pulse","dal mill","spinning","weaving","dyeing",
                       "processing unit","erp","batch production" },
                new[]{ "desktop","iot","android" }),

            new("Agriculture & Farming", "🌾",
                "farms, agribusinesses, and cooperatives",
                new[]{ "Crop planning and field tracking", "Input cost tracking",
                       "Yield and harvest recording", "Livestock/poultry management",
                       "Dairy milk collection and payment", "Farm-to-market supply chain",
                       "Cooperative member management" },
                new[]{ "farm","farming","agriculture","agri","crop","harvest","livestock","poultry","dairy",
                       "fishery","aquaculture","greenhouse","nursery","irrigation","fertilizer","seed",
                       "grain","cooperative","fpo","kisan","mandi","agro","cattle","goat","fish farm" },
                new[]{ "desktop","android","iot" }),

            new("Logistics & Transport", "🚚",
                "logistics companies and transport operators",
                new[]{ "Fleet and GPS vehicle tracking", "Trip sheet and freight billing",
                       "Driver management", "Delivery order and route optimisation",
                       "Customer shipment tracking portal", "Warehouse inventory",
                       "Fuel and maintenance tracking", "Multi-party billing" },
                new[]{ "logistics","transport","trucking","delivery","courier","fleet","cargo","shipping",
                       "freight","warehouse","supply chain","dispatch","driver","vehicle tracking",
                       "gps tracking","transporter","lorry","truck","van","bike delivery","last mile","parcel" },
                new[]{ "desktop","android","iot" }),

            new("Real Estate", "🏗️",
                "builders, agencies, and property managers",
                new[]{ "Property listing portal", "Lead management and CRM",
                       "Construction project tracking", "Rental and lease management",
                       "Society and apartment management", "Client payment tracking",
                       "Digital documentation" },
                new[]{ "real estate","property","builder","construction","architect","interior design",
                       "rental","housing society","apartment","plot","land","broker","agent","realty",
                       "developer","flat","villa","township","colony","co-working" },
                new[]{ "web","android","desktop","marketing" }),

            new("Finance & Accounting", "💰",
                "CA firms, NBFCs, and financial businesses",
                new[]{ "Accounting and bookkeeping", "GST billing and tax filing",
                       "Loan and EMI management", "Chit fund software",
                       "Payroll management", "Financial MIS dashboards",
                       "Client document management", "Collections tracking" },
                new[]{ "finance","accounting","ca firm","chartered accountant","tax","gst","loan","nbfc",
                       "microfinance","insurance","wealth management","stock broker","fintech","bookkeeping",
                       "payroll","chit fund","nidhi company","bank","credit","mutual fund","emi","audit" },
                new[]{ "desktop","web","android" }),

            new("Service Business", "🔧",
                "repair shops, salons, garages, and service providers",
                new[]{ "Customer job card and service tracking", "Appointment booking system",
                       "Technician job assignment app", "Parts inventory management",
                       "Billing and payment collection", "Customer history and loyalty",
                       "Field service management", "WhatsApp service reminders" },
                new[]{ "service","repair","salon","spa","beauty","parlour","tailor","electrician","plumber",
                       "mechanic","garage","automobile","car service","bike service","ac repair","tv repair",
                       "mobile repair","appliance","home service","handyman","contractor","pest control",
                       "cleaning","laundry","dry clean","gym","fitness","yoga","dance","event management",
                       "wedding planner","security","staffing","manpower" },
                new[]{ "android","web","desktop" }),

            new("NGO & Non-Profit", "❤️",
                "NGOs, trusts, and non-profits",
                new[]{ "Donor management and fundraising", "Beneficiary database",
                       "Volunteer coordination", "Grant and fund utilisation reporting",
                       "Online donation portal" },
                new[]{ "ngo","non-profit","nonprofit","trust","charity","foundation","social work",
                       "volunteer","donation","beneficiary","csr","grant","welfare","relief","community",
                       "self help group","shg" },
                new[]{ "web","android","desktop" })
        };

        private static readonly string[] _testimonials =
        {
            "💬 **Ravi Pujari** (Founder, VEDHANTH Home Nursing): \"This software revolutionized our care management — intuitive, efficient, better service for patients.\"",
            "💬 **Junaid** (CEO, Yatri Lodge): \"Managing bookings has never been easier. The system is seamless and saves so much time.\"",
            "💬 **Uttam Devulkar** (Founder, Steel Fabrication): \"Streamlined our inventory and production tracking — better control over all operations.\""
        };

        // ─────────────────────────────────────────────────────────────────────
        //  ENTRY POINT
        // ─────────────────────────────────────────────────────────────────────

        public string GetResponse(string userMessage, List<ConversationTurn>? history = null)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Could you type your question? I'm here to help!";

            var raw = userMessage.Trim();
            var msg = raw.ToLowerInvariant();
            var ctx = BuildContext(history, msg);

            // ── INTENT LOCK — track repeated intent signals ───────────────────
            UpdateIntentLock(msg, ctx);

            // Short-circuit: locked intent overrides everything
            if (ctx.IntentState.IsLocked)
            {
                if (ctx.IntentState.PrimaryIntent == "website")
                    return WebsiteLockedResponse(ctx);
                if (ctx.IntentState.PrimaryIntent == "billing")
                    return BillingLockedResponse(ctx);
            }

            // ── INTENT OVERRIDE — detect direction changes, apply context reset ─
            var ov = DetectIntentOverride(msg, ctx);
            if (ov.RejectComplexSystem || ov.ForceMinimalScope)
            {
                ctx.MentionedModules.Clear();
                ctx.SuggestedServices.Clear();
                ctx.ScopeReduced = true;
            }
            if (ov.DirectionChanged)
            {
                ctx.MentionedModules.Clear();
                ctx.SuggestedServices.Clear();
                ctx.KnownIndustries.Clear();
            }

            // Short-circuit: if override forces a simple response, handle it directly
            if (ov.ForceSimpleWebsite)
                return HandleSimpleWebsite(msg, ctx);
            if (ov.ForceSimpleBilling)
                return HandleSimpleBilling(msg, ctx);

            // ── LAYER 1: THINKING ENGINE ─────────────────────────────────────
            var thought = Think(msg, ctx);
            ctx.ConversationStage = thought.ConversationStage;
            ctx.UserIntentSummary = thought.UserGoal;

            // ── LAYER 2: USER PROFILING ENGINE ───────────────────────────────
            var profile = ProfilingEngine.Build(msg, ctx, history);

            // ── LAYER 3: CONVERSION ENGINE ───────────────────────────────────
            var conv = ConversionEngine.Score(msg, ctx, thought, profile);

            // ── LAYER 4: STRATEGY ENGINE ─────────────────────────────────────
            var strategy = StrategyEngine.Decide(thought, conv, profile);

            // ── LAYER 5: PERSONALITY ENGINE ──────────────────────────────────
            var personality = PersonalityEngine.Pick(thought, profile, strategy);

            // ── LAYER 6: INTENT CLASSIFICATION (keyword-assisted) ────────────
            var intent = ClassifyIntent(msg, ctx);

            // ── LAYER 7: MULTI-AGENT ROUTER ──────────────────────────────────
            var agent = MultiAgentRouter.Route(thought, intent, conv);

            // ── LAYER 8: DECISION ENGINE (thought + intent → response type) ──
            var responseType = Decide(thought, intent, ctx);

            // ── SEMANTIC MEMORY CHECK — only reuse when there is no conversation yet ─
            if (ctx.TurnCount == 0)
            {
                var similar = FindBestMatch(msg);
                if (similar != null && similar.Score > 75)
                    return similar.BotResponse;
            }

            // ── MEMORY-AWARE REASONING — only nudge on fully unknown responses ─
            if (responseType == "unknown")
            {
                var learnedType = ReasonResponse(msg, ctx);
                if (LearningEngine.GetScore(learnedType) > 40)
                    responseType = learnedType;
            }

            // ── RAW RESPONSE FROM EXISTING HANDLERS ─────────────────────────
            var raw2 = responseType switch
            {
                "farewell"    => Pick(new[]
                {
                    "Alright, thanks for the chat! Come back anytime — happy to help whenever you're ready.",
                    "Great talking with you! If questions come up later, I'm always here. Take care!",
                    "Thanks for stopping by! Reach out whenever you want to explore this further. 👋"
                }),
                "greeting"    => HandleGreeting(ctx),
                "thankyou"    => HandleThankYou(ctx),
                "about"       => AboutCompany(),
                "service"     => HandleServiceInquiry(msg, ctx),
                "industry"    => AllIndustries(),
                "testimonial" => Testimonials(),
                "price"       => HandlePrice(msg, ctx),
                "timeline"    => HandleTimeline(ctx),
                "process"     => HowItWorks(),
                "tech"        => TechnologyInfo(),
                "support"     => SupportInfo(),
                "contact"     => ContactInfo(),
                "intro"       => HandleBusinessIntro(msg, ctx),
                "problem"     => HandleProblem(msg, ctx),
                "feature"     => HandleFeatureInquiry(msg, ctx),
                "followup"    => HandleFollowUp(msg, ctx),
                "help"        => HelpMenu(ctx),
                // ── New intelligent handlers ──────────────────────────────────
                "negotiation" => HandleNegotiation(msg, ctx),
                "minimal"     => HandleMinimalSolution(msg, ctx),
                "closing"     => HandleClosing(ctx),
                "reassure"    => HandleReassure(ctx),
                _             => HandleUnknown(msg, ctx)
            };

            ctx.LastDecision = responseType;

            // ── LAYER 9: HUMAN RESPONSE GENERATOR ───────────────────────────
            var finalResponse = HumanizeResponse(raw2, thought, responseType, strategy, personality);

            // ── ANTI-LOOP GUARD — vary response if bot is about to repeat itself ─
            if (ctx.LastBotResponses.Contains(finalResponse))
                finalResponse = AddVariation(finalResponse);

            ctx.LastBotResponses.Add(finalResponse);
            if (ctx.LastBotResponses.Count > 5)
                ctx.LastBotResponses.RemoveAt(0);

            // ── LAYER 10: LEARNING ENGINE — log for pattern analysis ─────────
            LearningEngine.Log(userMessage, finalResponse, strategy, conv.Score);

            // ── SEMANTIC MEMORY — store for future similarity matching ────────
            LearningEngine.StoreMemory(userMessage, finalResponse, responseType, conv.Score);

            return finalResponse;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  CONTEXT BUILDER
        // ─────────────────────────────────────────────────────────────────────

        private static SessionContext BuildContext(List<ConversationTurn>? history, string currentMsg)
        {
            var ctx = new SessionContext();

            var hist = history ?? new();

            var userTexts = hist
                .Where(h => h.Role == "user")
                .Select(h => h.Content.ToLower())
                .ToList();
            userTexts.Add(currentMsg);
            ctx.CombinedUserText = string.Join(" ", userTexts);
            ctx.TurnCount = hist.Count;
            ctx.LastUserMessage = currentMsg;

            // ── Last bot message thread tracking ──
            var lastBot = hist.LastOrDefault(h => h.Role == "bot");
            ctx.LastBotMessage = lastBot?.Content?.ToLower() ?? "";

            ctx.BotWasAskingIndustry =
                ctx.LastBotMessage.Contains("what type of business") ||
                ctx.LastBotMessage.Contains("what kind of business") ||
                ctx.LastBotMessage.Contains("industry are you in") ||
                ctx.LastBotMessage.Contains("what does your business do") ||
                ctx.LastBotMessage.Contains("describe it in a few words") ||
                ctx.LastBotMessage.Contains("what do you run");

            ctx.BotWasAskingFeatures =
                ctx.LastBotMessage.Contains("main thing") ||
                ctx.LastBotMessage.Contains("which features") ||
                ctx.LastBotMessage.Contains("which of these") ||
                ctx.LastBotMessage.Contains("pick one") ||
                ctx.LastBotMessage.Contains("what would you like the system") ||
                ctx.LastBotMessage.Contains("that'll let me give you") ||
                ctx.LastBotMessage.Contains("what's the single most important");

            ctx.BotJustGaveEstimate =
                ctx.LastBotMessage.Contains("₹") &&
                (ctx.LastBotMessage.Contains("looking at") ||
                 ctx.LastBotMessage.Contains("total investment") ||
                 ctx.LastBotMessage.Contains("rough estimate") ||
                 ctx.LastBotMessage.Contains("ballpark") ||
                 ctx.LastBotMessage.Contains("estimate"));

            ctx.BotJustGaveFeatureList =
                ctx.LastBotMessage.Contains("would typically include") ||
                ctx.LastBotMessage.Contains("full feature set") ||
                ctx.LastBotMessage.Contains("here's what we'd build") ||
                ctx.LastBotMessage.Contains("system for your business would cover");

            ctx.BotJustGreeted =
                hist.Count(h => h.Role == "bot") <= 1 &&
                (ctx.LastBotMessage.Contains("tell me about your business") ||
                 ctx.LastBotMessage.Contains("what kind of business") ||
                 ctx.LastBotMessage.Contains("what does your business do"));

            ctx.MentionedNumbers = Regex.Matches(ctx.CombinedUserText, @"\b(\d{1,4})\b")
                .Select(m => int.TryParse(m.Value, out int n) ? n : 0)
                .Where(n => n > 0).ToList();

            foreach (var ind in Industries)
                if (ind.MatchesMessage(ctx.CombinedUserText))
                    ctx.KnownIndustries.Add(ind);

            // ── INDUSTRY LOCK — pin the first detected industry so it doesn't drift ─
            if (ctx.KnownIndustries.Count > 0 && string.IsNullOrEmpty(ctx.LockedIndustry))
                ctx.LockedIndustry = ctx.KnownIndustries[0].Label;

            if (!string.IsNullOrEmpty(ctx.LockedIndustry))
                ctx.KnownIndustries = Industries
                    .Where(i => i.Label == ctx.LockedIndustry)
                    .ToList();

            ctx.MentionedModules = ModuleDetector.DetectModules(ctx.CombinedUserText);

            if (Has(ctx.CombinedUserText, "large", "enterprise", "big", "multi branch", "50 staff", "100 staff", "200", "500", "chain", "national"))
                ctx.BusinessScale = "large";
            else if (Has(ctx.CombinedUserText, "medium", "mid", "growing", "15 staff", "20 staff", "30 staff", "40 staff", "multiple branch", "2 branch", "3 branch"))
                ctx.BusinessScale = "medium";

            ctx.ScopePoints = ctx.MentionedModules.Count * 2 + ctx.KnownIndustries.Count +
                              (ctx.BusinessScale == "large" ? 5 : ctx.BusinessScale == "medium" ? 2 : 0);

            ctx.PriceAlreadyGiven = hist
                .Where(h => h.Role == "bot")
                .Any(h => h.Content.Contains("₹") &&
                     (h.Content.Contains("estimate", StringComparison.OrdinalIgnoreCase) ||
                      h.Content.Contains("investment", StringComparison.OrdinalIgnoreCase) ||
                      h.Content.Contains("looking at", StringComparison.OrdinalIgnoreCase)));

            ctx.PriceDiscussed = ctx.PriceAlreadyGiven;

            // Detect if user has expressed scope reduction intent anywhere in history
            ctx.ScopeReduced = Has(ctx.CombinedUserText,
                "only billing", "just billing", "simple", "basic", "cheap", "low cost", "minimum",
                "start small", "phase", "phased", "affordable", "budget", "not too much", "small budget");

            var botText = string.Join(" ", hist.Where(h => h.Role == "bot").Select(h => h.Content.ToLower()));
            foreach (var k in Services.Keys)
                if (botText.Contains(k)) ctx.SuggestedServices.Add(k);

            // Track last suggestion from bot
            var lastBotFull = hist.LastOrDefault(h => h.Role == "bot");
            ctx.LastSuggestion = lastBotFull?.Content ?? "";

            return ctx;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  INTENT CLASSIFIER
        // ─────────────────────────────────────────────────────────────────────

        private Intent ClassifyIntent(string msg, SessionContext ctx)
        {
            var scores = new Dictionary<Intent, int>();
            foreach (Intent i in Enum.GetValues<Intent>()) scores[i] = 0;

            Score(scores, Intent.Greeting, msg, 3, "hello", "hi", "hey", "good morning", "good afternoon", "good evening", "howdy", "greetings", "namaste");
            Score(scores, Intent.Farewell, msg, 5, "bye", "goodbye", "see you", "later", "take care", "farewell", "good night");
            Score(scores, Intent.ThankYou, msg, 4, "thank you", "thanks", "thx", "tysm", "appreciate", "grateful", "great help", "very helpful", "nice", "awesome", "wonderful", "perfect", "amazing", "superb", "excellent", "brilliant");
            Score(scores, Intent.AboutCompany, msg, 3, "who are you", "what is codemind", "about codemind", "about your company", "about you", "tell me about yourself", "what do you do", "your company", "codemind software");
            Score(scores, Intent.ServiceInquiry, msg, 3, "what services", "list services", "services you offer", "all services", "what can you build", "what do you provide", "what do you offer", "android", "mobile app", "web development", "website", "desktop", "iot", "digital marketing", "seo", "flutter");
            Score(scores, Intent.IndustryInquiry, msg, 3, "what industries", "which industries", "industry", "sectors", "domain", "field", "industries you serve", "which sector");
            Score(scores, Intent.TestimonialInquiry, msg, 4, "testimonial", "client review", "customer review", "feedback", "review", "success story", "case study", "past work", "portfolio", "who have you worked", "previous client");
            Score(scores, Intent.PriceInquiry, msg, 4, "how much", "price", "cost", "pricing", "rate", "charges", "fee", "quotation", "quote", "budget", "affordable", "expensive", "cheap", "rupee", "inr", "₹", "estimate", "total cost", "ballpark", "investment", "breakdown", "itemis", "itemiz");
            Score(scores, Intent.TimelineInquiry, msg, 4, "how long", "timeline", "duration", "how many days", "how many weeks", "how many months", "when will", "delivery time", "time to build", "time to develop", "how quickly", "fast delivery", "turnaround");
            Score(scores, Intent.ProcessInquiry, msg, 4, "how does it work", "process", "steps", "how do you build", "development process", "how do you work", "project flow", "workflow", "procedure", "methodology");
            Score(scores, Intent.TechInquiry, msg, 4, "technology", "tech stack", "framework", "programming language", "platform", "tools you use", "what technology", "built with", "developed with", "language", "react", "dotnet", ".net", "kotlin", "flutter", "java", "python", "database", "sql", "mysql");
            Score(scores, Intent.SupportInquiry, msg, 4, "support", "maintenance", "after delivery", "post launch", "bug fix", "update", "upgrade", "warranty", "after sales", "service after", "what happens after", "ongoing support", "annual maintenance", "amc");
            Score(scores, Intent.ContactInquiry, msg, 4, "contact", "reach you", "phone", "email", "address", "get in touch", "call you", "whatsapp", "your number", "your email", "office", "location", "where are you", "how to contact", "consultation", "free consultation", "book a call", "schedule");
            Score(scores, Intent.BusinessIntro, msg, 4, "i have", "i run", "i own", "i manage", "i operate", "we have", "we run", "we own", "we manage", "we operate", "my business", "my company", "my shop", "my store", "my factory", "our business", "our company", "i am a", "i'm a", "i am an", "i'm an", "we are a", "we're a");
            Score(scores, Intent.ProblemReport, msg, 3, "problem", "issue", "challenge", "difficulty", "struggle", "trouble", "slow", "manual", "paperwork", "lose track", "no record", "forget", "confused", "waste time", "not efficient", "hard to manage", "hard to track", "difficult", "cannot track", "can't track", "losing data", "no system", "no software", "outdated", "facing", "i face", "we face", "pain point", "not working", "annoying", "frustrating", "tedious", "time consuming", "repetitive", "duplicate", "inaccurate", "mismatch", "shortage", "overstock", "delay", "late", "human error", "calculation mistake");
            Score(scores, Intent.FeatureInquiry, msg, 3, "feature", "functionality", "what does it include", "what will it have", "what is included", "tell me more", "more details", "elaborate", "explain", "what else", "anything else", "other features", "what about", "can you also", "more about", "expand on", "what if", "what all", "specifications", "modules", "capabilities", "does it include", "will it have");
            Score(scores, Intent.Help, msg, 3, "help", "what can you do", "assist", "guide me", "i don't know", "not sure", "confused", "where to start", "how to begin", "what should i ask");

            if (Industries.Any(i => i.MatchesMessage(msg)) &&
                Has(msg, "i have", "i run", "i own", "my", "our", "we", "i am", "i'm", "we are", "we're", "i operate", "we operate"))
                scores[Intent.BusinessIntro] += 5;

            // ── Thread-aware boosts ──────────────────────────────────────────
            // If bot was asking what industry, and user is now describing it → BusinessIntro
            if (ctx.BotWasAskingIndustry)
            {
                if (Industries.Any(i => i.MatchesMessage(msg)))
                    scores[Intent.BusinessIntro] += 10;
                else if (msg.Length > 3)
                    scores[Intent.BusinessIntro] += 4; // still treat as a business description
            }

            // If bot was asking for features → treat as feature/problem description
            if (ctx.BotWasAskingFeatures)
            {
                scores[Intent.FeatureInquiry] += 6;
                scores[Intent.ProblemReport] += 3;
            }

            // If bot just gave estimate → affirmation / yes / next steps → FollowUp
            if (ctx.BotJustGaveEstimate && Has(msg, "yes", "ok", "okay", "sure", "sounds good", "great", "perfect",
                "alright", "go ahead", "start", "get started", "proceed", "contact", "reach", "call", "whatsapp"))
                scores[Intent.ContactInquiry] += 8;

            // If bot just gave feature list and user asks price → price
            if (ctx.BotJustGaveFeatureList && Has(msg, "how much", "cost", "price", "₹", "estimate", "budget", "quote"))
                scores[Intent.PriceInquiry] += 8;

            // Short message with existing context → almost always a follow-up in that context
            if (ctx.HasBusinessContext && ctx.TurnCount > 1)
            {
                scores[Intent.FollowUp] += 2;
                if (Has(msg, "yes", "sure", "ok", "okay", "alright", "go ahead", "proceed", "sounds good",
                    "great", "perfect", "definitely", "of course", "absolutely", "please", "tell me",
                    "explain", "what about", "how about", "and", "also", "what else", "can you",
                    "could you", "would you", "should i", "do you", "is it", "are you", "will you"))
                    scores[Intent.FollowUp] += 3;
                if (msg.Length < 60) scores[Intent.FollowUp] += 2;
            }

            // Very short message (≤ 4 words) that has context → strong FollowUp
            if (msg.Split(' ').Length <= 4 && ctx.TurnCount > 0 && ctx.HasBusinessContext)
                scores[Intent.FollowUp] += 3;

            if (scores[Intent.Greeting] >= 5 && msg.Split(' ').Length <= 3)
                return Intent.Greeting;

            var best = scores.OrderByDescending(kv => kv.Value).First();
            return best.Value >= 2 ? best.Key : Intent.Unknown;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HANDLERS
        // ─────────────────────────────────────────────────────────────────────

        private string HandleGreeting(SessionContext ctx)
        {
            if (ctx.TurnCount > 0 && ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries.FirstOrDefault();
                if (ind != null)
                    return $"Welcome back! We were talking about a solution for your {ind.Emoji} **{ind.Label}** business. Want to continue — features, pricing, or ready to get started?";
                return "Welcome back! How can I help you further?";
            }
            return Pick(new[]
            {
                "Hey! I'm CodeMind's assistant. Tell me about your business and I'll give you a tailored software recommendation — with real pricing, not just a generic range.",
                "Hello! Welcome to CodeMind. What kind of business do you run? Describe it in a few words and I'll suggest the right solution with a cost estimate.",
                "Hi there! I help business owners figure out what software they need and what it'll cost. What does your business do?",
                "Hey, good to have you here! Tell me about your business — I'll recommend the right system and give you a rough budget on the spot."
            });
        }

        private string HandleThankYou(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            if (ind != null)
                return $"Happy to help! 😊 If you want, I can also give you a full itemised breakdown for your {ind.Emoji} **{ind.Label}** solution, or answer anything else on your mind.";
            return Pick(new[]
            {
                "You're welcome! Anything else I can help you with? 😊",
                "Glad I could help! Feel free to ask anything — about services, pricing, timelines, whatever.",
                "Of course! Is there anything specific you'd like to explore further?"
            });
        }

        private string HandleBusinessIntro(string msg, SessionContext ctx)
        {
            var matched = Industries.Where(i => i.MatchesMessage(msg)).ToList();
            if (matched.Count > 0) return BuildSolutionResponse(matched, msg, ctx);

            // Industry not detected — ask the single most useful clarifying question
            return SmartClarification(msg, ctx);
        }

        private string HandleProblem(string msg, SessionContext ctx)
        {
            var industries = ctx.HasBusinessContext ? ctx.KnownIndustries
                           : Industries.Where(i => i.MatchesMessage(msg)).ToList();

            string bizLabel = industries.Count > 0
                ? $"your {industries[0].Emoji} **{industries[0].Label}** business"
                : "your business";

            var sb = new StringBuilder();
            sb.AppendLine($"That's a common challenge — and exactly what we build software to solve for {bizLabel}.\n");

            var solutions = ExtractSolutions(msg, industries);
            if (solutions.Count > 0)
            {
                sb.AppendLine("Here's what a custom system would do for you:\n");
                foreach (var sol in solutions)
                    sb.AppendLine($"✓ {sol}");
            }

            if (industries.Count > 0)
            {
                var ind = industries[0];
                var insight = GetIndustryInsight(msg, ind.Label);
                if (insight != null)
                    sb.AppendLine($"\n💡 {insight}");
                else
                {
                    sb.AppendLine($"\nFor a {ind.Label} business like yours, we'd typically include:");
                    foreach (var ex in ind.Examples.Take(3))
                        sb.AppendLine($"• {ex}");
                }
            }

            var detectedModules = ModuleDetector.DetectModules(msg + " " + ctx.CombinedUserText);
            if (detectedModules.Count >= 2 && !ctx.PriceAlreadyGiven)
            {
                sb.AppendLine("\n" + BuildInlineEstimate(detectedModules, industries, ctx));
            }
            else if (!ctx.PriceAlreadyGiven)
            {
                sb.AppendLine($"\n{SmartClarification(msg, ctx, oneLiner: true)}");
            }
            else
            {
                sb.AppendLine("\nWant me to refine the estimate, or are you ready to talk to our team?");
            }

            return sb.ToString().Trim();
        }

        private string HandleFeatureInquiry(string msg, SessionContext ctx)
        {
            // If user has locked onto website intent, list website features — not app features
            if (ctx.IntentState.IsLocked && ctx.IntentState.PrimaryIntent == "website")
                return HandleWebsiteFeatureInquiry(ctx);

            // Check if recent conversation shows they want a website
            bool wantsWebsite = Has(ctx.CombinedUserText,
                "website", "web site", "i want a website", "i need a website", "just website", "only website");
            bool wantsApp = Has(ctx.CombinedUserText,
                "android app", "mobile app", "ios app", "play store", "flutter app");
            if (wantsWebsite && !wantsApp)
                return HandleWebsiteFeatureInquiry(ctx);

            if (!ctx.HasBusinessContext) return AllServices();

            var ind = ctx.KnownIndustries[0];
            var sb = new StringBuilder();

            sb.AppendLine($"{ind.Emoji} **Here's what we'd build for your {ind.Label} business:**\n");
            for (int i = 0; i < ind.Examples.Length; i++)
                sb.AppendLine($"{i + 1}. {ind.Examples[i]}");

            var detectedModules = ctx.MentionedModules.Count > 0
                ? ctx.MentionedModules
                : ModuleDetector.DetectModules(ctx.CombinedUserText);

            if (detectedModules.Count >= 2 && !ctx.PriceAlreadyGiven)
            {
                sb.AppendLine("\n" + BuildInlineEstimate(detectedModules, ctx.KnownIndustries, ctx));
            }
            else if (!ctx.PriceAlreadyGiven)
            {
                sb.AppendLine("\nWant me to give you a **full cost breakdown** for all of this? Just say \"how much\" and I'll calculate it.");
            }
            else
            {
                sb.AppendLine("\nWant to add or remove anything from this list, or are you ready to get a final quote from our team?");
            }

            return sb.ToString().Trim();
        }

        private string HandleWebsiteFeatureInquiry(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string bizLabel = ind != null ? $"your {ind.Emoji} **{ind.Label}** business" : "your business";
            string indLabel  = ind?.Label.ToLower() ?? "";

            string extras = indLabel switch
            {
                var l when l.Contains("dairy") || l.Contains("farm") || l.Contains("agricult") || l.Contains("poultry") || l.Contains("milk")
                    => "• Products page — milk, ghee, butter, eggs with photos and prices\n• Enquiry form — so buyers can contact you directly\n• Delivery area map — show where you supply",
                var l when l.Contains("restaurant") || l.Contains("cafe") || l.Contains("food") || l.Contains("hotel") && l.Contains("food")
                    => "• Digital menu — items with photos and prices\n• Online order form or link to Zomato/Swiggy\n• Table reservation form",
                var l when l.Contains("clinic") || l.Contains("hospital") || l.Contains("medical") || l.Contains("health") || l.Contains("doctor")
                    => "• Doctor profile and specialisations\n• Online appointment booking form\n• Patient FAQ section\n• Timings and charges page",
                var l when l.Contains("school") || l.Contains("coaching") || l.Contains("college") || l.Contains("educati")
                    => "• Courses and classes page\n• Online admission or enquiry form\n• Gallery of students and events\n• Fee structure page",
                var l when l.Contains("hotel") || l.Contains("lodge") || l.Contains("resort") || l.Contains("pg")
                    => "• Room photos and pricing\n• Online booking enquiry form\n• Reviews section\n• Nearby attractions page",
                var l when l.Contains("retail") || l.Contains("shop") || l.Contains("store") || l.Contains("kirana")
                    => "• Product catalogue with photos and prices\n• WhatsApp order button\n• Store location and timings\n• Special offers section",
                var l when l.Contains("transport") || l.Contains("logistics") || l.Contains("courier") || l.Contains("taxi")
                    => "• Services and routes page\n• Booking or enquiry form\n• Fleet photos\n• Contact and tracking info",
                var l when l.Contains("manufactur") || l.Contains("factory") || l.Contains("fabricat")
                    => "• Products and capabilities page\n• Client enquiry form\n• Certifications and quality section\n• Photo gallery of your facility",
                _
                    => "• Products or Services page — what you offer with photos\n• Enquiry or Contact form — customers can reach you\n• WhatsApp chat button — instant connect"
            };

            return $"Sure! Here's what a website for {bizLabel} would include:\n\n" +
                   "**Pages every business website gets:**\n" +
                   "• Home page — your brand, tagline, and what you do\n" +
                   "• About Us — your story and how you work\n" +
                   "• Services / Products page — what you offer\n" +
                   "• Contact page — phone number, address, Google Maps\n" +
                   "• WhatsApp chat button — customers can reach you in one tap\n" +
                   "• Mobile-friendly design — works on all phones perfectly\n\n" +
                   $"**Extra features suited for {ind?.Label ?? "your"} businesses:**\n" +
                   extras + "\n\n" +
                   "All of this comes to around **₹12K–₹30K** depending on design style.\n\n" +
                   "Do you want a clean simple design or something more modern and premium?";
        }

        // ── Contextual intelligent price handler ─────────────────────────────

        private string HandlePrice(string msg, SessionContext ctx)
        {
            var allModules = ctx.MentionedModules.Count > 0
                ? ctx.MentionedModules
                : ModuleDetector.DetectModules(ctx.CombinedUserText);

            var platformKeys = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, allModules);
            var lineItems = platformKeys.Concat(allModules).Distinct().ToList();

            if (lineItems.Count >= 1 && ctx.HasBusinessContext)
                return BuildDetailedEstimate(lineItems, ctx);

            if (ctx.KnownIndustries.Count > 0 && allModules.Count == 0)
                return AskForFeaturesClarification(ctx);

            return GenericPricingGuide();
        }

        private string BuildDetailedEstimate(List<string> lineItems, SessionContext ctx)
        {
            var sb = new StringBuilder();
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string bizLabel = ind != null ? $"{ind.Emoji} {ind.Label}" : "your business";

            sb.AppendLine($"Alright — based on everything you've told me about **{bizLabel}**, here's my estimate:\n");

            if (ctx.BusinessScale != "small")
                sb.AppendLine($"*(Adjusted for a {ctx.BusinessScale}-scale operation.)*\n");

            int branches = ctx.MentionedNumbers.Where(n => n is >= 2 and <= 20).DefaultIfEmpty(1).Max();
            if (branches > 1)
                sb.AppendLine($"*(Includes multi-branch support for {branches} locations.)*\n");

            var (tableText, totalMin, totalMax, totalWeeks) = PricingEngine.BuildEstimate(lineItems, ctx);

            if (!string.IsNullOrEmpty(tableText))
            {
                sb.AppendLine("**What's included:**\n");
                foreach (var line in tableText.Split('\n').Where(l => l.Trim().Length > 0))
                {
                    var parts = line.Split('|').Select(p => p.Trim()).Where(p => p.Length > 0).ToList();
                    if (parts.Count >= 3)
                        sb.AppendLine($"  • **{parts[0]}** — {parts[1]} ({parts[2]})");
                    else if (parts.Count == 2)
                        sb.AppendLine($"  • **{parts[0]}** — {parts[1]}");
                }
            }

            if (totalMin > 0)
            {
                sb.AppendLine($"\n💰 **Total Investment: ₹{totalMin}K – ₹{totalMax}K**");
                sb.AppendLine($"⏱️ **Delivery in approximately {totalWeeks} weeks**");
            }

            sb.AppendLine("\n**Every project includes:**");
            sb.AppendLine("✓ 100% custom development — built for your exact workflow");
            sb.AppendLine("✓ Full testing and quality assurance before handover");
            sb.AppendLine("✓ Staff training until your team is comfortable");
            sb.AppendLine("✓ 6 months of post-delivery bug support, free");
            sb.AppendLine("✓ Complete source code + documentation");

            sb.AppendLine("\n**What can change the final price:**");
            sb.AppendLine("• Adding more features — each major addition costs ₹8K–₹25K extra");
            sb.AppendLine("• Multiple user roles or approval workflows — adds to development time");
            sb.AppendLine("• Third-party connections like Tally, payment gateway, WhatsApp — ₹5K–₹20K each");
            sb.AppendLine("• Rush delivery in under 4 weeks — costs more due to priority resourcing");

            sb.AppendLine("\nThis is a working estimate. For a finalised quote with a detailed scope document, **send us a message via the Contact form** — we'll respond within 24 hours at no charge.");
            sb.AppendLine("\nAnything you'd like to add or remove? Or want to know how long a specific part takes?");

            return sb.ToString().Trim();
        }

        private string BuildInlineEstimate(List<string> modules, List<IndustryEntry> industries, SessionContext ctx)
        {
            var platformKeys = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, industries, modules);
            var lineItems = platformKeys.Concat(modules).Distinct().ToList();
            if (lineItems.Count == 0) return "";

            var (_, totalMin, totalMax, totalWeeks) = PricingEngine.BuildEstimate(lineItems, ctx);
            if (totalMin == 0) return "";

            return Pick(new[]
            {
                $"💡 Based on what you've described, you're looking at roughly **₹{totalMin}K – ₹{totalMax}K**, delivered in about **{totalWeeks} weeks**. Want me to break that down component by component?",
                $"💡 For a system covering all of this, the typical investment is **₹{totalMin}K – ₹{totalMax}K** with a **{totalWeeks}-week** build time. Say \"show me the full breakdown\" for an itemised list.",
                $"💡 Ballpark for what you've described: **₹{totalMin}K – ₹{totalMax}K**, done in roughly **{totalWeeks} weeks**. Want the detailed breakdown?"
            });
        }

        private string AskForFeaturesClarification(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries[0];
            // Ask the single most useful question to unlock the estimate
            return $"To give you a real number for your {ind.Emoji} **{ind.Label}** system, I just need one thing:\n\n" +
                   $"**What's the main thing you want the system to handle?**\n\n" +
                   string.Join("\n", ind.Examples.Take(5).Select((e, i) => $"{(char)('A' + i)}) {e}")) +
                   $"\n\nPick one or a few, and I'll calculate a specific price for exactly that scope!";
        }

        private string GenericPricingGuide() =>
            "Happy to give you a number — I just need to know a little about what you need.\n\n" +
            "Here's how pricing works at CodeMind:\n\n" +
            "🖥️ **Desktop / Management Software**\n" +
            "  • Basic billing or booking system: **₹20K – ₹60K** (3–5 weeks)\n" +
            "  • Multi-module management system: **₹60K – ₹1.5L** (6–12 weeks)\n" +
            "  • Full ERP: **₹1.5L – ₹5L** (3–6 months)\n\n" +
            "📱 **Android / Mobile App**\n" +
            "  • Simple utility app: **₹30K – ₹80K** (6–8 weeks)\n" +
            "  • Feature-rich business app: **₹80K – ₹3L** (3–5 months)\n\n" +
            "🌐 **Website / Web Portal**\n" +
            "  • Business website: **₹12K – ₹40K** (2–4 weeks)\n" +
            "  • E-commerce / booking portal: **₹40K – ₹1.5L** (6–10 weeks)\n\n" +
            "📡 **IoT / Automation**: **₹40K – ₹4L** depending on scale\n" +
            "📣 **Digital Marketing**: from **₹8K/month**\n\n" +
            "**Tell me what kind of business you run and what you want the system to do** — I'll give you a specific number, not just a range.";

        private string HandleTimeline(SessionContext ctx)
        {
            var sb = new StringBuilder();

            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries[0];
                var modules = ctx.MentionedModules.Count > 0 ? ctx.MentionedModules : ModuleDetector.DetectModules(ctx.CombinedUserText);
                var platforms = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, modules);
                var allItems = platforms.Concat(modules).Distinct().ToList();

                if (allItems.Count > 0)
                {
                    var (_, _, _, totalWeeks) = PricingEngine.BuildEstimate(allItems, ctx);
                    if (totalWeeks > 0)
                    {
                        sb.AppendLine($"For your {ind.Emoji} **{ind.Label}** system, based on what you've described — you're looking at roughly **{totalWeeks} weeks** from kick-off to go-live.\n");
                        sb.AppendLine("That breaks down as:\n");
                        sb.AppendLine("1. **Consultation + scoping** — 2–4 days");
                        sb.AppendLine("2. **Wireframes + proposal** — 3–5 days");
                        sb.AppendLine($"3. **Development with weekly demos** — {Math.Max(1, (int)totalWeeks - 3)} weeks");
                        sb.AppendLine("4. **Testing, revisions, handover** — 1–2 weeks");
                        sb.AppendLine("5. **Staff training + go-live** — 2–5 days\n");
                        sb.AppendLine("Need it faster? We can discuss priority delivery. Want a cost estimate too?");
                        return sb.ToString().Trim();
                    }
                }
            }

            sb.AppendLine("Here's a general idea of build times:\n");
            sb.AppendLine("• Simple billing or booking system: **3–5 weeks**");
            sb.AppendLine("• Android mobile app: **6–12 weeks**");
            sb.AppendLine("• Business website: **2–4 weeks**");
            sb.AppendLine("• E-commerce / booking portal: **6–10 weeks**");
            sb.AppendLine("• Full management system: **10–20 weeks**");
            sb.AppendLine("• Full ERP: **3–6 months**\n");
            sb.AppendLine("Tell me about your business and I'll give you a more specific estimate for your exact requirements.");

            return sb.ToString().Trim();
        }

        private string HandleFollowUp(string msg, SessionContext ctx)
        {
            // ── 1. Thread-aware responses first (highest priority) ────────────

            // Bot asked about industry → user answered → treat as business intro
            if (ctx.BotWasAskingIndustry)
            {
                var matched = Industries.Where(i => i.MatchesMessage(msg)).ToList();
                if (matched.Count > 0) return BuildSolutionResponse(matched, msg, ctx);
                // No industry keyword, but they described their business
                if (msg.Length > 5)
                {
                    // Check if they mentioned any modules
                    var mods = ModuleDetector.DetectModules(msg);
                    if (mods.Count > 0)
                    {
                        var est = BuildInlineEstimate(mods, ctx.KnownIndustries, ctx);
                        return est.Length > 0
                            ? $"Got it! For a system handling **{string.Join(", ", mods.Take(3).Select(m => PricingEngine.Modules.TryGetValue(m, out var i) ? i.Label : m))}**:\n\n{est}\n\nCan you tell me more about what type of business this is for? That helps me tailor the recommendation."
                            : $"Thanks for that. What type of business is this for? (e.g. retail, restaurant, clinic, school, manufacturing, etc.) — I'll suggest the right system and give you a price.";
                    }
                    return $"Thanks! Could you tell me a bit more — **what type of business** do you run? (e.g. shop, factory, clinic, restaurant, school)\n\nThat'll help me give you a specific recommendation with pricing.";
                }
            }

            // Bot was asking which features → user responded → build estimate from their answer
            if (ctx.BotWasAskingFeatures)
            {
                var newModules = ModuleDetector.DetectModules(msg);
                var allModules = ctx.MentionedModules.Concat(newModules).Distinct().ToList();
                if (allModules.Count > 0)
                {
                    var platforms = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, allModules);
                    var lineItems = platforms.Concat(allModules).Distinct().ToList();
                    return BuildDetailedEstimate(lineItems, ctx);
                }
                // No modules detected from their answer — continue naturally
                return HandleProblem(msg, ctx);
            }

            // Bot just gave estimate → user affirmed → move to consultation
            if (ctx.BotJustGaveEstimate && Has(msg, "yes", "ok", "okay", "sure", "sounds good", "great",
                "perfect", "alright", "go ahead", "start", "let's go", "proceed", "interested", "want to"))
                return HandleAffirmation(ctx);

            // Bot just listed features → user asks price → give detailed estimate
            if (ctx.BotJustGaveFeatureList && Has(msg, "how much", "cost", "price", "₹", "estimate", "budget", "quote", "charges"))
                return HandlePrice(msg, ctx);

            // ── 2. Explicit topic keywords ────────────────────────────────────
            if (Has(msg, "how much", "cost", "price", "pricing", "rate", "charges", "fee", "quote", "budget",
                "₹", "inr", "rupee", "affordable", "expensive", "estimate", "investment", "breakdown", "ballpark"))
                return HandlePrice(msg, ctx);
            if (Has(msg, "how long", "timeline", "duration", "how many days", "how many weeks",
                "how many months", "when will", "delivery time", "how quickly", "turnaround"))
                return HandleTimeline(ctx);
            if (Has(msg, "problem", "issue", "challenge", "difficulty", "struggle", "trouble", "slow",
                "manual", "paperwork", "track", "cannot", "can't", "lose", "losing", "error",
                "mistake", "delay", "late", "tedious", "i face", "we face", "not efficient"))
                return HandleProblem(msg, ctx);
            if (Has(msg, "feature", "functionality", "what does it include", "what will it have",
                "tell me more", "more details", "elaborate", "what else", "other features",
                "modules", "capabilities", "does it include", "will it have", "can it do",
                "what all", "full list", "what's included"))
                return HandleFeatureInquiry(msg, ctx);
            if (Has(msg, "support", "maintenance", "after delivery", "post launch", "bug fix",
                "update", "warranty", "ongoing", "amc"))
                return SupportInfo();
            if (Has(msg, "how do you work", "how does it work", "your process", "steps involved",
                "methodology", "project flow", "how you build"))
                return HowItWorks();
            if (Has(msg, "technology", "tech stack", "framework", "language", "built with",
                "what technology", "what platform"))
                return TechnologyInfo();
            if (Has(msg, "testimonial", "review", "client", "feedback", "success story",
                "case study", "past work", "portfolio", "previous client"))
                return Testimonials();
            if (Has(msg, "contact", "reach you", "phone", "email", "call", "whatsapp",
                "address", "consult", "book a call", "schedule", "consultation", "get started"))
                return ContactInfo();
            if (Has(msg, "yes", "sure", "ok", "okay", "go ahead", "sounds good", "definitely",
                "of course", "please", "yep", "yeah", "absolutely", "let's do it", "i'm in"))
                return HandleAffirmation(ctx);

            // ── 3. New industry or modules mentioned mid-conversation ─────────
            var newIndustries = Industries.Where(i => i.MatchesMessage(msg)).ToList();
            if (newIndustries.Count > 0) return BuildSolutionResponse(newIndustries, msg, ctx);

            var addedModules = ModuleDetector.DetectModules(msg);
            if (addedModules.Count > 0 && ctx.HasBusinessContext)
            {
                var allModules = ctx.MentionedModules.Concat(addedModules).Distinct().ToList();
                var ind = ctx.KnownIndustries.FirstOrDefault();
                string addedNames = string.Join(", ", addedModules.Take(3).Select(m =>
                    PricingEngine.Modules.TryGetValue(m, out var info) ? info.Label : m));
                string lbl = ind != null ? $"your {ind.Label} system" : "your system";

                var est = BuildInlineEstimate(allModules, ctx.KnownIndustries, ctx);
                if (est.Length > 0)
                    return $"Adding **{addedNames}** to {lbl}:\n\n{est}\n\nWant the full itemised breakdown, or anything else to add?";
                return HandleFeatureInquiry(msg, ctx);
            }

            // ── 4. Contextual fallback ────────────────────────────────────────
            if (ctx.HasBusinessContext)
            {
                var ind = ctx.KnownIndustries.FirstOrDefault();
                string lbl = ind != null ? $"your {ind.Emoji} **{ind.Label}**" : "your";

                // If they said something that doesn't match any keyword, engage naturally
                if (msg.Length > 4)
                    return $"I want to make sure I give you the right answer for {lbl} business. Could you clarify — are you asking about:\n\n" +
                           "• **Features** the system should have?\n" +
                           "• **Cost** or pricing?\n" +
                           "• **Timeline** for development?\n" +
                           "• Something specific about how it works?";
            }

            return HandleUnknown(msg, ctx);
        }

        private string HandleAffirmation(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string lbl = ind != null ? $"your {ind.Emoji} **{ind.Label}**" : "your";

            // After estimate was given → push toward consultation
            if (ctx.BotJustGaveEstimate || ctx.PriceAlreadyGiven)
                return $"Perfect! The next step is a **free consultation** with our team — takes about 20–30 minutes, and you get a written proposal with exact pricing and scope.\n\n" +
                       $"Just **scroll down to the Contact section** on this page and fill in your details. We'll reach back within 24 hours via call or WhatsApp. 📞\n\n" +
                       $"Is there anything else you'd like to know about {lbl} project before reaching out?";

            // After feature list → offer to calculate cost
            if (ctx.BotJustGaveFeatureList)
            {
                var allModules = ctx.MentionedModules.Count > 0
                    ? ctx.MentionedModules
                    : ModuleDetector.DetectModules(ctx.CombinedUserText);
                var platforms = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, allModules);
                var lineItems = platforms.Concat(allModules).Distinct().ToList();
                if (lineItems.Count >= 1)
                    return BuildDetailedEstimate(lineItems, ctx);
            }

            // Context exists but no specific state → offer choices naturally
            if (ctx.HasBusinessContext)
            {
                var allModules = ctx.MentionedModules.Count > 0
                    ? ctx.MentionedModules
                    : ModuleDetector.DetectModules(ctx.CombinedUserText);
                var platforms = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, allModules);
                var lineItems = platforms.Concat(allModules).Distinct().ToList();
                if (lineItems.Count >= 1)
                    return BuildDetailedEstimate(lineItems, ctx);

                return AskForFeaturesClarification(ctx);
            }

            return "Sure! Tell me about your business — what you do, how many people use it, and what you'd like the software to handle — and I'll put together a recommendation with pricing for you.";
        }

        private string HandleServiceInquiry(string msg, SessionContext ctx)
        {
            if (Has(msg, "android", "mobile app", "play store", "smartphone app", "phone app", "android app", "flutter", "mobile application"))
                return ServiceDetail("android", ctx);
            if (Has(msg, "website", "web app", "web development", "web design", "web portal", "online portal", "ecommerce website", "webapp"))
                return ServiceDetail("web", ctx);
            if (Has(msg, "desktop", "windows app", "pc software", "desktop app", "computer software", "erp", "billing software", "pos software"))
                return ServiceDetail("desktop", ctx);
            if (Has(msg, "iot", "smart device", "sensor", "remote monitor", "connected device", "automation", "smart factory", "machine monitoring"))
                return ServiceDetail("iot", ctx);
            if (Has(msg, "digital marketing", "seo", "social media", "marketing", "advertise", "google ranking", "online marketing", "google ads", "meta ads", "instagram"))
                return ServiceDetail("marketing", ctx);
            return AllServices();
        }

        private string HandleUnknown(string msg, SessionContext ctx)
        {
            var matched = Industries.Where(i => i.MatchesMessage(msg)).ToList();
            if (matched.Count > 0) return BuildSolutionResponse(matched, msg, ctx);
            if (ctx.HasBusinessContext) return HandleFollowUp(msg, ctx);

            // Check if they're describing a need or problem without naming their industry
            var detectedModules = ModuleDetector.DetectModules(msg);
            if (detectedModules.Count >= 2)
            {
                var est = BuildInlineEstimate(detectedModules, new(), ctx);
                if (est.Length > 0)
                    return $"Sounds like you need a system with **{string.Join(", ", detectedModules.Take(3).Select(m => PricingEngine.Modules.TryGetValue(m, out var info) ? info.Label : m))}**.\n\n" +
                           est + "\n\nTell me what kind of business this is for and I can give you the full itemised breakdown!";
            }

            if (Has(msg, "app", "application", "software", "system", "platform", "solution", "program"))
                return "Sounds like you're looking for a custom software solution! Tell me what your business does and what problem you're trying to solve — I'll suggest exactly what to build and give you a cost estimate on the spot.";

            if (Has(msg, "automate", "automation", "automatic", "digital", "digitise", "digitize"))
                return "Digitising and automating business operations is exactly what we do. Tell me **what type of business you run** and which process is giving you the most trouble — I'll show you how we'd solve it and what it would cost.";

            return Pick(new[]
            {
                "I'm CodeMind's assistant — I help business owners figure out the right software and what it'll cost. Tell me about your business and I'll take it from there! 😊",
                "Not sure I got that — but I'm here to help! Tell me what kind of business you run and what problem you're trying to solve. I'll suggest a solution with a real price estimate.",
                "Let me help you out! Share a bit about your business or what you need — billing, inventory, mobile app, website, anything — and I'll give you a proper recommendation."
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SMART CLARIFICATION — picks ONE most useful question
        // ─────────────────────────────────────────────────────────────────────

        private string SmartClarification(string msg, SessionContext ctx, bool oneLiner = false)
        {
            // If we know the industry — ask one targeted, specific question
            if (ctx.KnownIndustries.Count > 0 && ctx.MentionedModules.Count == 0)
            {
                var ind = ctx.KnownIndustries[0];
                if (oneLiner)
                    return $"Quick question — what's the **one thing** you most need your {ind.Label} system to handle first?";

                // Industry-specific targeted questions
                string targeted = ind.Label switch
                {
                    "Retail & Shop" or "E-Commerce"
                        => "Do you need **barcode scanning** at billing? And is this a single shop or multiple branches?",
                    "Food & Restaurant"
                        => "Are you doing **dine-in, delivery, or both**? And do you need a kitchen display screen?",
                    "Healthcare"
                        => "Is this for a **clinic** (appointments + billing) or a full hospital with lab and pharmacy?",
                    "Manufacturing & Production"
                        => "How many **production lines** do you run? And do you need raw material tracking or just finished goods?",
                    "Education"
                        => "Is this a **school, coaching centre, or college**? Do you need online fee collection?",
                    "Hotel & Hospitality"
                        => "How many **rooms** do you manage? And do you need an online booking portal?",
                    "Logistics & Transport"
                        => "How many **vehicles** in your fleet? And do you need real-time GPS tracking or just trip billing?",
                    "Finance & Accounting"
                        => "Is this for **loan management, GST filing, or full accounting** for clients?",
                    _ => $"What's the **single most important** thing you need your {ind.Label} system to do first?"
                };

                return $"Got it — {ind.Emoji} **{ind.Label}**. One quick question:\n\n{targeted}";
            }

            // If we know modules but not the industry
            if (ctx.MentionedModules.Count > 0 && ctx.KnownIndustries.Count == 0)
            {
                if (oneLiner)
                    return "What type of business is this for? That helps me give you an accurate number.";
                return "Good — I know what features you need.\n\n**One thing:** what type of business do you run?\n\n" +
                       "Retail, restaurant, clinic, factory, logistics — even just one word helps me tailor this properly.";
            }

            // Cold start — ask one simple, open question
            if (oneLiner)
                return "What kind of business do you run? Tell me in a few words.";

            return Pick(new[]
            {
                "To give you a real recommendation (not a generic one), I need to know:\n\n**What kind of business do you run?** A sentence is enough.",
                "Quick one — **what does your business do?** Once I know, I can tell you exactly what to build and what it'll cost.",
                "Tell me about your business — what you do, roughly how many people use it — and I'll put together something specific for you."
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SOLUTION BUILDER
        // ─────────────────────────────────────────────────────────────────────

        private string BuildSolutionResponse(List<IndustryEntry> industries, string msg, SessionContext ctx)
        {
            var sb = new StringBuilder();
            var ind = industries[0];

            var insight = GetIndustryInsight(msg, ind.Label);

            // Short, human opener
            sb.AppendLine(Pick(new[]
            {
                $"{ind.Emoji} Got it — **{ind.Label}** is something we know well.\n",
                $"{ind.Emoji} Makes sense. We've worked with a lot of **{ind.Label}** businesses.\n",
                $"{ind.Emoji} Perfect — {ind.Label} is one of our core areas.\n"
            }));

            if (insight != null)
                sb.AppendLine($"{insight}\n");

            // Show only 2–3 most relevant features — not the full list
            var topFeatures = ind.Examples.Take(3).ToList();
            sb.AppendLine("Here's what most businesses like yours start with:");
            foreach (var ex in topFeatures)
                sb.AppendLine($"• {ex}");
            sb.AppendLine();

            var detectedModules = ModuleDetector.DetectModules(msg + " " + ctx.CombinedUserText);
            var platformKeys = ModuleDetector.DetectPlatformKeys(msg + " " + ctx.CombinedUserText, industries, detectedModules);

            if (detectedModules.Count >= 2 || platformKeys.Count >= 1)
            {
                var lineItems = platformKeys.Concat(detectedModules).Distinct().ToList();
                var (_, totalMin, totalMax, totalWeeks) = PricingEngine.BuildEstimate(lineItems, ctx);
                if (totalMin > 0)
                {
                    sb.AppendLine($"💰 You're looking at around **₹{totalMin}K – ₹{totalMax}K**, ready in about **{totalWeeks} weeks**.");
                    sb.AppendLine();
                    sb.AppendLine(SmartFollowUp(ind.Label, msg));
                }
                else
                {
                    sb.AppendLine(SmartFollowUp(ind.Label, msg));
                }
            }
            else
            {
                var recPlatform = ind.RecommendedServices.FirstOrDefault();
                string rangeHint = recPlatform switch
                {
                    "desktop" => "**₹30K – ₹1.5L** depending on modules",
                    "android" => "**₹40K – ₹2L** depending on features",
                    "web"     => "**₹15K – ₹1.5L** depending on type",
                    "iot"     => "**₹50K – ₹4L** depending on scale",
                    "marketing" => "**₹8K – ₹25K/month** depending on channels",
                    _         => "**₹30K – ₹1.5L** depending on scope"
                };
                sb.AppendLine($"💰 Cost is usually {rangeHint}.");
                sb.AppendLine();
                sb.AppendLine(SmartFollowUp(ind.Label, msg));
            }

            return sb.ToString().Trim();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  PROBLEM → SOLUTION MAPPER
        // ─────────────────────────────────────────────────────────────────────

        private static List<string> ExtractSolutions(string msg, List<IndustryEntry> industries)
        {
            var sols = new List<string>();
            if (Has(msg, "manual", "paper", "paperwork", "register", "notebook", "pen", "handwritten", "excel", "spreadsheet"))
                sols.Add("Replace paper registers/Excel with a **digital management system** — records stored safely, searchable instantly");
            if (Has(msg, "track", "lose track", "cannot track", "can't track", "no record", "visibility", "monitor"))
                sols.Add("**Real-time tracking dashboard** — see stock, output, orders, or any KPI at a glance from phone or computer");
            if (Has(msg, "inventory", "stock", "raw material", "material", "ingredient", "goods"))
                sols.Add("**Inventory management** — live stock levels, low-stock alerts, automatic purchase order generation");
            if (Has(msg, "billing", "invoice", "payment", "collection", "dues", "unpaid", "receipt", "gst", "tax"))
                sols.Add("**Billing & invoicing software** — GST-compliant bills in seconds, track paid/pending, auto payment reminders");
            if (Has(msg, "production", "output", "yield", "batch", "manufacture", "produce", "process"))
                sols.Add("**Production tracking** — daily output per batch, actual vs planned comparison, wastage tracking");
            if (Has(msg, "quality", "defect", "rejection", "inspection", "standard", "qc", "qa"))
                sols.Add("**Quality control module** — digital checklists, defect logging, rejection tracking");
            if (Has(msg, "staff", "employee", "worker", "attendance", "salary", "payroll", "shift", "leave"))
                sols.Add("**Staff management** — attendance, shifts, leave, salary calculation, payslip generation");
            if (Has(msg, "customer", "client", "buyer", "lead", "enquiry", "crm", "contact"))
                sols.Add("**Customer management (CRM)** — full purchase history, follow-up reminders, loyalty tracking");
            if (Has(msg, "report", "analysis", "data", "insight", "decision", "analytics", "dashboard", "summary"))
                sols.Add("**Reports & analytics** — automated daily/weekly/monthly summaries for complete visibility");
            if (Has(msg, "delivery", "dispatch", "shipping", "logistics", "transport", "order", "fulfillment"))
                sols.Add("**Delivery tracking** — assign orders, track status, auto-notify customers");
            if (Has(msg, "booking", "appointment", "reservation", "schedule", "slot", "calendar"))
                sols.Add("**Booking system** — customers self-book, reducing missed appointments and double-bookings");
            if (Has(msg, "slow", "time consuming", "takes too long", "delay", "late", "bottleneck", "inefficient"))
                sols.Add("**Process automation** — tasks taking hours complete in minutes; eliminate manual steps");
            if (Has(msg, "error", "mistake", "wrong", "incorrect", "mismatch", "human error", "calculation"))
                sols.Add("**Automated validation** — built-in checks eliminate calculation errors and mismatched records");
            if (Has(msg, "branch", "multi location", "multi store", "multiple", "franchise", "chain"))
                sols.Add("**Multi-branch management** — single dashboard for all locations with consolidated reports");

            if (sols.Count == 0)
            {
                sols.Add("**Custom management system** — tailored to your exact workflow, eliminating all manual processes");
                sols.Add("**Centralised data platform** — all business data in one secure system, accessible anywhere");
                sols.Add("**Automated reporting** — daily summaries delivered automatically");
            }

            return sols.Distinct().Take(5).ToList();
        }

        private static string? GetIndustryInsight(string msg, string industryLabel)
        {
            if (Has(msg, "flour", "milling", "grain", "rice", "dal", "pulse", "oil mill"))
                return "For milling, we build **production tracking** monitoring input vs output yield, batch efficiency, packaging, and dispatch — full digital control from one screen.";
            if (Has(msg, "steel", "iron", "metal", "fabricat"))
                return "For fabrication, we build **job order and material tracking** — every order logged, material consumed per job tracked, delivery challans auto-generated.";
            if (Has(msg, "restaurant", "cafe", "food", "dhaba", "canteen"))
                return "A **Restaurant POS + online ordering system** handles table billing, kitchen display, delivery management, and daily GST reports — all from one tablet.";
            if (Has(msg, "hospital", "clinic", "doctor", "nursing", "medical"))
                return "A **Patient Management System** digitises appointments, EMR, pharmacy, lab reports, and billing — reducing paperwork by 80%+.";
            if (Has(msg, "school", "college", "coaching", "training", "institute"))
                return "A **School Management System** handles admissions, attendance, fee collection, exams, and parent communication — completely paperless.";
            if (Has(msg, "lodge", "hotel", "resort", "pg", "hostel"))
                return "A **Property Management System** handles bookings, check-in/out, billing, and housekeeping from a single dashboard.";
            if (Has(msg, "retail", "shop", "grocery", "supermarket", "pos"))
                return "A **POS + Inventory System** with barcode scanning lets you bill in seconds, track stock, and generate daily reports automatically.";
            if (Has(msg, "transport", "logistics", "fleet", "delivery", "trucking"))
                return "**GPS fleet tracking + delivery management** — monitor vehicles live, assign routes efficiently, auto-update customers.";
            if (Has(msg, "ecommerce", "online store", "sell online"))
                return "A **custom e-commerce platform** with inventory, payment gateway, order management, and digital marketing takes you from local to national reach.";
            return null;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  STATIC RESPONSES
        // ─────────────────────────────────────────────────────────────────────

        private string AboutCompany() =>
            "🏢 **CodeMind Software Solutions** — we're a custom software development company based in Belgaum, Karnataka.\n\n" +
            "In short: we build software that fits exactly how your business works — not the other way around.\n\n" +
            "**What we build:**\n" +
            "• Android / mobile apps\n" +
            "• Business websites and web portals\n" +
            "• Desktop billing, management, and ERP systems\n" +
            "• IoT monitoring and automation\n" +
            "• Digital marketing (SEO, ads, social media)\n\n" +
            "We've worked with restaurants, hospitals, factories, lodges, schools, retailers, logistics companies — and more.\n\n" +
            "Tell me about your business and I'll tell you exactly what we'd build for you and what it would cost.";

        private string ContactInfo() =>
            "📞 **Talking to our team is free — no commitment at all.**\n\n" +
            "👉 **Scroll down to the Contact section** and fill in your details. We'll get back to you within 24 hours via call or WhatsApp.\n\n" +
            "**Here's what happens after you reach out:**\n" +
            "1. We have a quick chat to understand exactly what you need\n" +
            "2. We prepare a detailed written proposal — features, timeline, and itemised cost\n" +
            "3. You review it, ask questions, and only proceed if you're happy\n\n" +
            "Not ready to fill the form yet? Just tell me more about your business here and I'll give you a rough estimate on the spot — zero pressure.";

        private string Testimonials() =>
            $"⭐ **What Our Clients Say**\n\n{string.Join("\n\n", _testimonials)}\n\n" +
            "We've delivered solutions for nursing homes, lodges, steel fabrication, schools, retail shops, and more. Your business could be next!";

        private string AllServices() =>
            "🛠️ **Our Services**\n\n" +
            "1. 📱 **Android / Mobile App** — Customer apps, staff apps, delivery management\n" +
            "2. 🌐 **Web Development** — Websites, booking portals, e-commerce, dashboards\n" +
            "3. 🖥️ **Desktop & ERP** — Billing, inventory, full ERP for Windows/Mac\n" +
            "4. 📡 **IoT & Automation** — Sensor monitoring, GPS tracking, machine automation\n" +
            "5. 📣 **Digital Marketing** — SEO, social media, Google Ads, brand building\n\n" +
            "Tell me about your business and I'll recommend the best fit — with pricing!";

        private string AllIndustries() =>
            "🏭 **Industries We Serve**\n\n" +
            "🎓 Education • 🏥 Healthcare • 🏨 Hotel & Hospitality • 🏠 Lodging & PG\n" +
            "🍽️ Food & Restaurant • 💻 IT Services • 🛒 E-Commerce • 🏪 Retail\n" +
            "🏭 Manufacturing • 🌾 Agriculture • 🚚 Logistics • 🏗️ Real Estate\n" +
            "💰 Finance & Accounting • 🔧 Service Businesses • ❤️ NGO\n\n" +
            "Don't see your industry? Tell me your business — we work with **all types**!";

        private string ServiceDetail(string key, SessionContext? ctx = null)
        {
            if (!Services.TryGetValue(key, out var svc)) return AllServices();
            var bullets = string.Join("\n", svc.Bullets.Select(b => $"✓ {b}"));
            var ind = ctx?.KnownIndustries.FirstOrDefault();
            var suffix = ind != null
                ? $"\n\nFor your {ind.Emoji} **{ind.Label}** business, this would include: **{ind.Examples[0]}** and **{ind.Examples[1]}**."
                : "\n\nTell me about your business and I'll tailor this specifically to your needs — including pricing!";
            return $"{svc.Emoji} **{svc.Title}**\n\n{bullets}{suffix}";
        }

        private string HowItWorks() =>
            "⚙️ **How We Work with You**\n\n" +
            "1. 📞 **Free Consultation** — We understand your requirements in detail (no commitment)\n" +
            "2. 📄 **Proposal & Plan** — Clear solution with features, timeline, and cost\n" +
            "3. 🔨 **Development** — Built with weekly demos and your feedback at every stage\n" +
            "4. ✅ **Testing & QA** — Thorough testing before delivery\n" +
            "5. 🎓 **Delivery & Training** — Handover and full team training\n" +
            "6. 🔧 **Ongoing Support** — Available after launch for questions, bugs, and updates";

        private string TechnologyInfo() =>
            "💻 **Our Technology Stack**\n\n" +
            "• 📱 **Mobile**: Android (Kotlin/Java), Flutter (iOS + Android)\n" +
            "• 🌐 **Web**: ASP.NET Core, React, Next.js, HTML/CSS/JS\n" +
            "• 🖥️ **Desktop**: .NET WinForms, WPF, Electron\n" +
            "• 📡 **IoT**: Arduino, Raspberry Pi, MQTT, REST APIs\n" +
            "• 🗄️ **Databases**: SQL Server, MySQL, PostgreSQL, SQLite, MongoDB\n" +
            "• ☁️ **Cloud**: Azure, AWS, DigitalOcean, VPS hosting\n" +
            "• 🔌 **Integrations**: Payment gateways, WhatsApp API, SMS, barcode, RFID, Tally\n\n" +
            "We recommend the stack that best fits your **budget, timeline, and scalability**.";

        private string SupportInfo() =>
            "🔧 **Support & Maintenance**\n\n" +
            "• **Bug fixes** — Issues after delivery resolved promptly\n" +
            "• **Feature updates** — Add capabilities as your business grows\n" +
            "• **Staff training** — Until your team is fully comfortable\n" +
            "• **Documentation** — Clear manuals and video guides\n" +
            "• **Annual Maintenance Contract (AMC)** — Fixed yearly fee for ongoing support\n\n" +
            "Standard warranty: **6 months post-delivery**, AMC plans available after that.";

        private string HelpMenu(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            if (ind != null)
                return $"Sure! We're discussing a solution for your {ind.Emoji} **{ind.Label}** business. Here's what you can ask me:\n\n" +
                       "• **\"What features will it have?\"** — I'll list everything included\n" +
                       "• **\"How much will it cost?\"** — itemised estimate based on your requirements\n" +
                       "• **\"How long will it take?\"** — realistic timeline for your scope\n" +
                       "• **\"How do you work?\"** — our step-by-step process\n" +
                       "• **Describe a problem** — I'll explain how we solve it specifically\n" +
                       "• **\"How do I get started?\"** — what the next step looks like";

            return "I'm CodeMind's assistant — I help you figure out the right software and what it'll cost.\n\n" +
                   "Here's how to get the most out of me:\n\n" +
                   "• **Tell me about your business** — I'll recommend what to build and give a price estimate\n" +
                   "• **Describe a problem** — I'll explain how we'd solve it\n" +
                   "• **Ask about pricing, timelines, services, or how we work**\n\n" +
                   "💡 *Try: \"I run a flour mill and I'm struggling to track daily output and inventory\"*";
        }

        // ─────────────────────────────────────────────────────────────────────
        //  THINKING LAYER  (AI Brain — full conversation analysis)
        // ─────────────────────────────────────────────────────────────────────

        private static AIThought Think(string msg, SessionContext ctx)
        {
            var t = new AIThought();
            string full = ctx.CombinedUserText; // full conversation history

            // ─────────────────────────────────────────────────────────────────
            // 1. EMOTION ENGINE — detect tone from current message + history
            // ─────────────────────────────────────────────────────────────────

            bool budgetConcern = Has(msg, "too much", "too costly", "too expensive", "very expensive",
                "can't afford", "cannot afford", "out of budget", "high price", "high cost",
                "costly", "budget is low", "low budget", "tight budget", "cheaper", "reduce cost",
                "less cost", "cost too much", "price too high");

            bool minimalWant = Has(msg, "only billing", "just billing", "only basic", "just basic",
                "simple system", "simple software", "keep it simple", "minimal", "minimum",
                "start small", "phase it", "phased approach", "just inventory", "only inventory",
                "small budget", "low budget", "cheap option", "affordable option", "basic version");

            bool readySignal = Has(msg, "let's start", "let's go", "proceed", "go ahead", "yes start",
                "want to proceed", "interested", "i'm in", "we'll go with", "book a call",
                "contact you", "reach out", "sign up", "get started", "how do i start");

            bool hesitant = Has(msg, "not sure", "maybe", "let me think", "i'll think", "need time",
                "will check", "later", "not now", "not yet", "thinking about it", "undecided");

            t.HasBudgetConcern     = budgetConcern || ctx.ScopeReduced;
            t.WantsMinimalSolution = minimalWant;
            t.IsReadyToBuy         = readySignal || (ctx.BotJustGaveEstimate &&
                                      Has(msg, "ok", "okay", "yes", "sure", "sounds good", "great"));
            t.IsExploring          = ctx.TurnCount <= 2 && !ctx.HasBusinessContext;

            if (budgetConcern)
                t.UserEmotion = "price_sensitive";
            else if (hesitant)
                t.UserEmotion = "hesitant";
            else if (t.IsReadyToBuy)
                t.UserEmotion = "ready";
            else if (Has(msg, "how much", "price", "cost", "₹", "budget", "quote", "estimate"))
                t.UserEmotion = "serious";
            else if (Has(msg, "confused", "don't understand", "not sure", "what should", "help me",
                         "where to start", "i don't know"))
                t.UserEmotion = "confused";
            else
                t.UserEmotion = t.IsExploring ? "curious" : "curious";

            // ─────────────────────────────────────────────────────────────────
            // 2. CONVERSATION STAGE ENGINE
            // ─────────────────────────────────────────────────────────────────

            bool priceAsked = Has(msg, "how much", "cost", "price", "₹", "budget", "estimate", "quote",
                                  "charges", "rate", "fee", "investment");

            if (t.IsReadyToBuy && (ctx.PriceAlreadyGiven || ctx.BotJustGaveEstimate))
                t.ConversationStage = "closing";
            else if (budgetConcern && ctx.PriceDiscussed)
                t.ConversationStage = "negotiation";
            else if (priceAsked || ctx.PriceAlreadyGiven)
                t.ConversationStage = "pricing";
            else if (ctx.HasBusinessContext && ctx.TurnCount > 2)
                t.ConversationStage = "solution";
            else if (ctx.HasBusinessContext)
                t.ConversationStage = "clarification";
            else
                t.ConversationStage = "discovery";

            // ─────────────────────────────────────────────────────────────────
            // 3. INFER USER GOAL (hidden intent, not just keywords)
            // ─────────────────────────────────────────────────────────────────

            if (t.IsReadyToBuy)
                t.UserGoal = "convert — wants to move forward";
            else if (budgetConcern)
                t.UserGoal = "find an affordable version of the solution";
            else if (minimalWant)
                t.UserGoal = "start with the smallest useful system, grow later";
            else if (priceAsked)
                t.UserGoal = "understand total investment before committing";
            else if (Has(msg, "problem", "struggle", "issue", "manual", "slow", "losing", "delay", "error"))
                t.UserGoal = "solve a specific operational pain point";
            else if (Has(msg, "feature", "include", "module", "what all", "does it have"))
                t.UserGoal = "understand scope before asking cost";
            else if (Has(msg, "how long", "timeline", "duration", "when"))
                t.UserGoal = "validate timeline fits their schedule";
            else if (ctx.HasBusinessContext)
                t.UserGoal = "explore what is possible for their business";
            else
                t.UserGoal = "initial orientation — figuring out if we're the right fit";

            // ─────────────────────────────────────────────────────────────────
            // 4. MISSING INFORMATION
            // ─────────────────────────────────────────────────────────────────

            if (ctx.KnownIndustries.Count == 0 && ctx.MentionedModules.Count == 0)
                t.MissingInfo = "business type";
            else if (ctx.KnownIndustries.Count > 0 && ctx.MentionedModules.Count == 0)
                t.MissingInfo = "specific feature needs";
            else if (ctx.MentionedModules.Count > 0 && ctx.KnownIndustries.Count == 0)
                t.MissingInfo = "industry type";
            else
                t.MissingInfo = "none";

            // ─────────────────────────────────────────────────────────────────
            // 5. USER TYPE + ADDITIONAL FLAGS
            // ─────────────────────────────────────────────────────────────────

            t.IsComparing = Has(full, "compare", "vs", "other company", "competitor",
                                "alternative", "another vendor", "better than");
            t.IsSerious   = Has(msg, "serious", "definitely", "we need", "we want", "we are looking",
                                "planning to", "want to build", "want to start") ||
                            ctx.TurnCount > 5;

            if (Has(full, "enterprise", "large company", "chain", "national", "100 staff", "500"))
                t.UserType = "enterprise";
            else if (t.IsComparing)
                t.UserType = "researcher";
            else if (t.IsReadyToBuy)
                t.UserType = "decision_maker";
            else if (budgetConcern)
                t.UserType = "price_hunter";
            else
                t.UserType = "first_timer";

            // ─────────────────────────────────────────────────────────────────
            // 6. RISK + OPPORTUNITY LEVELS
            // ─────────────────────────────────────────────────────────────────

            t.RiskLevel = budgetConcern && ctx.TurnCount > 6 ? "high" :
                          hesitant || t.IsComparing            ? "medium" : "low";

            t.OpportunityLevel = t.IsReadyToBuy || t.IsSerious ? "high" :
                                 ctx.HasBusinessContext         ? "medium" : "low";

            // ─────────────────────────────────────────────────────────────────
            // 7. BEST NEXT ACTION (decision output)
            // ─────────────────────────────────────────────────────────────────

            t.BestNextAction = t.ConversationStage switch
            {
                "closing"       => "guide to contact / close conversation",
                "negotiation"   => "acknowledge concern, simplify scope, offer phased plan",
                "pricing"       => t.MissingInfo == "none" ? "give estimate" : "ask one question then estimate",
                "solution"      => "give concrete insight, offer estimate",
                "clarification" => "ask one targeted smart question",
                _               => "ask what business they run"
            };

            return t;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  DECISION ENGINE  (thought + context → response strategy)
        // ─────────────────────────────────────────────────────────────────────

        private static string Decide(AIThought thought, Intent intent, SessionContext ctx)
        {
            // ── Hard overrides driven by emotional state ─────────────────────
            if (thought.ConversationStage == "closing" || thought.IsReadyToBuy)
                return "closing";

            if (thought.ConversationStage == "negotiation" || thought.HasBudgetConcern)
                return "negotiation";

            if (thought.WantsMinimalSolution)
                return "minimal";

            if (thought.UserEmotion == "hesitant")
                return "reassure";

            // ── Stage-based routing (beats raw keyword intent) ───────────────
            if (thought.ConversationStage == "pricing")
                return "price";

            if (thought.ConversationStage == "solution" || thought.ConversationStage == "clarification")
            {
                // If user is asking about features explicitly → feature handler
                if (intent == Intent.FeatureInquiry) return "feature";
                if (intent == Intent.PriceInquiry)   return "price";
                if (intent == Intent.ProblemReport)  return "problem";
                // Otherwise stay in solution/followup mode
                return ctx.HasBusinessContext ? "followup" : "intro";
            }

            // ── Intent map (keyword-assisted fallback) ───────────────────────
            return intent switch
            {
                Intent.Greeting           => "greeting",
                Intent.Farewell           => "farewell",
                Intent.ThankYou           => "thankyou",
                Intent.AboutCompany       => "about",
                Intent.ServiceInquiry     => "service",
                Intent.IndustryInquiry    => "industry",
                Intent.TestimonialInquiry => "testimonial",
                Intent.PriceInquiry       => "price",
                Intent.TimelineInquiry    => "timeline",
                Intent.ProcessInquiry     => "process",
                Intent.TechInquiry        => "tech",
                Intent.SupportInquiry     => "support",
                Intent.ContactInquiry     => "contact",
                Intent.BusinessIntro      => "intro",
                Intent.ProblemReport      => "problem",
                Intent.FeatureInquiry     => "feature",
                Intent.FollowUp           => "followup",
                Intent.Help               => "help",
                _                         => "unknown"
            };
        }

        // ─────────────────────────────────────────────────────────────────────
        //  INTENT LOCK — locks primary intent after repetition
        // ─────────────────────────────────────────────────────────────────────

        private static void UpdateIntentLock(string msg, SessionContext ctx)
        {
            // Lock immediately on a clear "I want a website" type statement
            bool strongWebsiteSignal = Has(msg,
                "i want a website", "i need a website", "want a website", "need a website",
                "website for now", "website only", "just website", "only website",
                "website not application", "website not app", "a website only");

            if (Has(msg, "website", "site", "web site"))
            {
                ctx.IntentState.RepetitionCount++;
                if (strongWebsiteSignal || ctx.IntentState.RepetitionCount >= 2)
                {
                    ctx.IntentState.PrimaryIntent = "website";
                    ctx.IntentState.IsLocked = true;
                }
            }

            if (Has(msg, "billing", "invoice", "bill"))
            {
                ctx.IntentState.RepetitionCount++;
                if (ctx.IntentState.RepetitionCount >= 2)
                {
                    ctx.IntentState.PrimaryIntent = "billing";
                    ctx.IntentState.IsLocked = true;
                }
            }
        }

        private string WebsiteLockedResponse(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string bizType = ind != null ? ind.Label.ToLower() : "your business";

            return Pick(new[]
            {
                $"Got it — just a website 👍\n\nNo apps, no system.\n\nFor {bizType}, we'll keep it simple:\n• Menu / Services\n• Contact & location\n• About page\n\nThat usually comes around **₹12K–₹25K**.\n\nDo you want a basic layout or something more modern?",
                $"Understood — website only.\n\nA clean {bizType} website with the essentials.\n\nBudget would be around **₹12K–₹20K**.\n\nWant a simple design or something more premium?",
                $"Perfect — just a website 👍\n\nSimple {bizType} site with what matters most.\n\nAround **₹12K–₹25K**, ready in 3–4 weeks.\n\nWe can expand later if needed. What kind of design do you prefer?"
            });
        }

        private string BillingLockedResponse(SessionContext ctx)
        {
            return Pick(new[]
            {
                "Got it — only billing 👍\n\nSimple GST billing + invoices.\n\nCost would be around **₹8K–₹15K**.\n\nDo you need barcode scanning too?",
                "Understood — billing only.\n\nLightweight billing system around **₹8K–₹15K**, ready in 3 weeks.\n\nBasic or with extra features like stock tracking?",
                "Got it — just billing 👍\n\nGST invoices, payment records, basic reports.\n\nAround **₹8K–₹18K** depending on how many features you want.\n\nHow many bills per day roughly?"
            });
        }

        private static string AddVariation(string response)
        {
            var variations = new[]
            {
                "\n\n(Just keeping it focused on what you asked for 👍)",
                "\n\n(Staying simple, as you mentioned.)",
                "\n\nLet me know if you'd like me to go deeper on any part of this."
            };
            return response + Pick(variations);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  INTENT OVERRIDE DETECTOR
        // ─────────────────────────────────────────────────────────────────────

        private static IntentOverride DetectIntentOverride(string msg, SessionContext ctx)
        {
            var ov = new IntentOverride();

            // ── Force simple website ─────────────────────────────────────────
            if (Has(msg, "only website", "just website", "only a website", "just a website",
                       "simple website", "basic website", "just need website", "only need website",
                       "i want a website", "i need a website", "want a website", "need a website",
                       "website for now", "website only", "website not application", "website not app",
                       "dont want application", "don't want application", "not application",
                       "only web", "just web", "a website only", "website for my"))
            {
                ov.ForceSimpleWebsite = true;
                ov.RejectComplexSystem = true;
                return ov;
            }

            // ── Force simple billing only ────────────────────────────────────
            if (Has(msg, "only billing", "just billing", "only a billing", "just need billing",
                       "simple billing", "basic billing", "only invoice", "just invoice"))
            {
                ov.ForceSimpleBilling = true;
                ov.RejectComplexSystem = true;
                return ov;
            }

            // ── Reject complex / big system ──────────────────────────────────
            if (Has(msg, "don't want app", "no application", "no app", "don't need app",
                       "not an app", "no mobile", "no android", "no ios"))
            {
                ov.RejectComplexSystem = true;
                ov.ForcedTopic = "no_app";
            }

            // ── Force minimal scope ──────────────────────────────────────────
            if (Has(msg, "keep it simple", "very simple", "something simple", "just simple",
                       "very basic", "super basic", "just basic", "minimum", "minimal",
                       "as simple as possible", "don't need much"))
            {
                ov.ForceMinimalScope = true;
                ov.RejectComplexSystem = true;
            }

            // ── Direction change detection ────────────────────────────────────
            // User is now asking about something completely different from current context
            bool hadContext = ctx.HasBusinessContext;
            bool newTopic = hadContext && Has(msg,
                "actually", "forget that", "never mind", "let's change", "instead",
                "not that", "different thing", "different idea", "something else",
                "change of plan", "new idea", "new requirement");
            if (newTopic)
                ov.DirectionChanged = true;

            return ov;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SIMPLE WEBSITE HANDLER (override response — short & targeted)
        // ─────────────────────────────────────────────────────────────────────

        private string HandleSimpleWebsite(string msg, SessionContext ctx)
        {
            bool wantsMenu    = Has(msg, "menu", "restaurant", "food", "cafe");
            bool wantsEcomm   = Has(msg, "sell", "shop", "store", "ecommerce", "e-commerce", "product");
            bool wantsBooking = Has(msg, "booking", "appointment", "reservation", "service");

            string scope = wantsEcomm   ? "E-commerce site with product listing + cart + payment" :
                           wantsBooking ? "Booking site with calendar + contact form" :
                           wantsMenu    ? "Restaurant site with menu, location, and ordering link" :
                                          "Business website with about, services, contact";

            string followUp = wantsEcomm
                ? "Do you need online payment, or just a catalogue for now?"
                : "Do you want a simple design or something more premium?";

            return Pick(new[]
            {
                $"Got it 👍 Just a website — no problem.\n\n{scope}.\n\nThat comes to around **₹12K–₹30K** depending on design and features.\n\n{followUp}",
                $"Makes sense. A clean, simple website is often all you need.\n\n{scope}.\n\nCost is usually **₹12K–₹30K** — less if you keep it minimal.\n\n{followUp}",
                $"Perfect. Let's keep it simple.\n\n{scope}.\n\nFor something like that you're looking at **₹12K–₹25K**.\n\n{followUp}"
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SIMPLE BILLING HANDLER (override response)
        // ─────────────────────────────────────────────────────────────────────

        private string HandleSimpleBilling(string msg, SessionContext ctx)
        {
            bool wantsGst  = Has(msg, "gst", "tax");
            bool wantsPrint = Has(msg, "print", "printer");

            string scope = "Billing software — generate invoices, track payments, basic reports.";
            if (wantsGst)   scope += " GST-compliant.";
            if (wantsPrint) scope += " Print-ready.";

            return Pick(new[]
            {
                $"Got it — just billing 👍\n\n{scope}\n\nThat's around **₹8K–₹20K** depending on how many features you need.\n\nSingle shop or do you have multiple outlets?",
                $"Makes sense. Billing-only is quick to build.\n\n{scope}\n\nUsually **₹8K–₹18K**, ready in 3–4 weeks.\n\nDo you need barcode scanning at the counter?",
                $"Let's keep it focused.\n\n{scope}\n\n**₹8K–₹20K**, and we can have it ready fast.\n\nOne question — how many bills per day roughly?"
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        //  NEW INTELLIGENT HANDLERS
        // ─────────────────────────────────────────────────────────────────────

        private string HandleNegotiation(string msg, SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string bizLabel = ind != null ? $"your {ind.Label} system" : "this system";

            // Build a minimal viable scope from what they've mentioned
            var coreModules = ctx.MentionedModules.Take(2).ToList();
            var platforms   = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, coreModules);
            var lineItems   = platforms.Concat(coreModules).Distinct().ToList();
            var (_, minK, maxK, weeks) = PricingEngine.BuildEstimate(lineItems, ctx);

            var sb = new StringBuilder();
            sb.AppendLine(Pick(new[]
            {
                "Totally understand — let's keep this realistic.",
                "Fair enough. No need to overbuild from day one.",
                "That makes sense. Let's start lean."
            }));

            // Pick context-appropriate "essentials" description
            bool isEcomm   = Has(ctx.CombinedUserText, "ecommerce", "e-commerce", "online store", "sell online");
            bool isWebsite = Has(ctx.CombinedUserText, "website", "web site") && !Has(ctx.CombinedUserText, "android", "mobile app");
            bool isClinic  = ind != null && (ind.Label.Contains("Health") || ind.Label.Contains("Clinic"));
            bool isSchool  = ind != null && (ind.Label.Contains("Edu") || ind.Label.Contains("School") || ind.Label.Contains("Coach"));

            string essentials = isEcomm   ? "product listing, shopping cart, and payment gateway"
                              : isWebsite ? "home page, services page, contact form, and WhatsApp button"
                              : isClinic  ? "patient registration, appointment booking, and billing"
                              : isSchool  ? "student records, fee collection, and attendance"
                              : "billing, basic inventory, and reporting";

            if (minK > 0)
            {
                int reducedMin = (int)(minK * 0.7);
                int reducedMax = (int)(maxK * 0.8);
                sb.AppendLine($"\nFor a leaner version of {bizLabel}, you're looking at **₹{reducedMin}K – ₹{reducedMax}K**.");
                sb.AppendLine($"\nThis covers the essentials — {essentials} — without the extras.");
            }
            else
            {
                sb.AppendLine($"\nFor a lean, phase-one version of {bizLabel}, we can strip it down to just the essentials.");
                sb.AppendLine($"\nThat means {essentials} to start with. You can always expand later.");
            }

            sb.AppendLine(Pick(new[]
            {
                "\n\nYou can add more features later as your business grows — start simple, scale up.",
                "\n\nMost clients start with the core and add more after 2–3 months once they see results.",
                "\n\nNo need to buy everything at once. What's the one thing you cannot run the business without?"
            }));

            return sb.ToString().Trim();
        }

        private string HandleMinimalSolution(string msg, SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string bizLabel = ind != null ? $"a {ind.Label} system" : "a system";

            // Detect what minimal thing they want
            bool justBilling   = Has(msg, "billing", "invoice", "bill", "receipt");
            bool justInventory = Has(msg, "inventory", "stock");

            var sb = new StringBuilder();
            sb.AppendLine(Pick(new[]
            {
                "Got it. Let's keep it simple.",
                "Makes sense — no need to overcomplicate this.",
                "Alright, let's start with just what you need."
            }));

            if (justBilling)
            {
                var (_, mn, mx, wk) = PricingEngine.BuildEstimate(new[] { "billing", "desktop_basic" }.ToList(), ctx);
                sb.AppendLine($"\n**Billing-only system** — ₹{mn}K–₹{mx}K, ready in ~{wk} weeks.");
                sb.AppendLine("Covers: GST invoices, payment tracking, basic reports. That's it.");
            }
            else if (justInventory)
            {
                var (_, mn, mx, wk) = PricingEngine.BuildEstimate(new[] { "inventory", "desktop_basic" }.ToList(), ctx);
                sb.AppendLine($"\n**Inventory-only system** — ₹{mn}K–₹{mx}K, ready in ~{wk} weeks.");
                sb.AppendLine("Covers: stock tracking, low-stock alerts, purchase entries. Clean and simple.");
            }
            else
            {
                var coreModules = ctx.MentionedModules.Take(2).ToList();
                if (coreModules.Count == 0) coreModules.Add("billing");
                var platforms = ModuleDetector.DetectPlatformKeys(ctx.CombinedUserText, ctx.KnownIndustries, coreModules);
                var lineItems = platforms.Concat(coreModules).Distinct().ToList();
                var (_, mn, mx, wk) = PricingEngine.BuildEstimate(lineItems, ctx);
                if (mn > 0)
                    sb.AppendLine($"\n**Phase 1 (minimal)** — ₹{mn}K–₹{mx}K, ~{wk} weeks.");
                sb.AppendLine("Just the core features. We can expand later once you're comfortable.");
            }

            sb.AppendLine(Pick(new[]
            {
                "\n\nWant me to list exactly what's included in this minimal version?",
                "\n\nShould I outline what phase 2 might look like when you're ready to expand?",
                "\n\nIs this the direction you want to go, or should we add one more thing?"
            }));

            return sb.ToString().Trim();
        }

        private string HandleClosing(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string lbl = ind != null ? $"your {ind.Emoji} {ind.Label} project" : "this project";

            return Pick(new[]
            {
                $"Great — the next step is simple.\n\nJust **scroll to the Contact section** on this page and drop your details. We'll call or WhatsApp you within 24 hours to set up a free 20-minute consultation.\n\nIn that call, you'll get a written proposal with exact scope, timeline, and cost for {lbl}. No pressure, no commitment.",
                $"Sounds like we're aligned!\n\nThe easiest next step: **fill in the Contact form below** — takes 30 seconds. Our team will reach out within 24 hours.\n\nWe'll prepare a proper proposal for {lbl} — exact features, timeline, and fixed price. Then you decide.",
                $"Perfect — let's make this happen.\n\n**Scroll down to Contact** and leave your number. We'll call or WhatsApp within 24 hours.\n\nYou'll get a written proposal for {lbl} with no surprises — exact cost, exact timeline."
            });
        }

        private string HandleReassure(SessionContext ctx)
        {
            var ind = ctx.KnownIndustries.FirstOrDefault();
            string lbl = ind != null ? $"your {ind.Label} system" : "a system like this";

            return Pick(new[]
            {
                $"Totally fine — take your time.\n\nIf it helps, our process is low-risk: we only start building after you've reviewed and approved the full proposal in writing.\n\nFeel free to ask me anything about {lbl} — I'm happy to answer without any pressure.",
                $"No rush at all.\n\nA lot of our clients feel the same way at this stage — it's a real investment, and it's worth thinking through.\n\nIs there something specific holding you back? I might be able to address it.",
                $"That's perfectly normal — this is a significant decision.\n\nIf you want, I can simplify the scope, or just answer specific questions about {lbl}. Whatever helps you think it through."
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HUMAN RESPONSE GENERATOR  (length-aware, style-varied, non-robotic)
        // ─────────────────────────────────────────────────────────────────────

        private string HumanizeResponse(string rawResponse, AIThought thought,
            string responseType, SalesStrategy strategy, Personality personality)
        {
            // These types already have natural, first-person openers
            if (responseType is "greeting" or "farewell" or "thankyou" or "help" or "about"
                             or "negotiation" or "minimal" or "closing" or "reassure")
            {
                // For closing/conversion — append a strategy-driven nudge if score is high
                if (responseType == "closing") return rawResponse;
                // For negotiation — append re-engage hook based on strategy
                if (responseType == "negotiation" && strategy == SalesStrategy.ReEngage)
                    return rawResponse + "\n\nWant me to simplify this further?";
                return rawResponse;
            }

            // Build filler based on personality (not just thought)
            string filler = PickPersonalityFiller(thought, personality, strategy);

            if (string.IsNullOrEmpty(filler))
                return rawResponse;

            // Don't add filler if the response already opens naturally
            string trimmed = rawResponse.TrimStart();
            bool alreadyNatural =
                trimmed.StartsWith("Got it",       StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Alright",      StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Sure",         StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Makes sense",  StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("That's",       StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Here's what",  StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Based on",     StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Perfect",      StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Good ",        StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Let me",       StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("No worries",   StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Happy to",     StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Totally",      StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Fair ",        StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Yeah",         StringComparison.OrdinalIgnoreCase);

            if (alreadyNatural) return rawResponse;

            // Append strategy-driven closing hook on high-opportunity responses
            string hook = "";
            if (thought.OpportunityLevel == "high" && strategy == SalesStrategy.Close
                && responseType is "price" or "feature" or "timeline")
                hook = Pick(new[] {
                    "\n\nWant me to put together a written proposal for this?",
                    "\n\nShall I walk you through the next step to get started?",
                    "\n\nThis is ready to move — want to set up a quick call with our team?"
                });

            var result = filler + "\n\n" + rawResponse + hook;

            // ── RESPONSE LENGTH CONTROL ──────────────────────────────────────
            // If user sent a short message, trim our response to match
            result = ControlResponseLength(result, thought.UserGoal.Length > 0 ? thought.UserGoal : rawResponse);

            return result;
        }

        private static string PickStyle(AIThought thought)
        {
            if (thought.ConversationStage is "pricing" or "negotiation") return "direct";
            if (thought.UserEmotion is "confused" or "hesitant")         return "friendly";
            if (thought.UserEmotion == "ready")                           return "direct";
            return _rng.Next(3) == 0 ? "friendly" : "consultant";
        }

        private static string PickPersonalityFiller(AIThought thought, Personality personality, SalesStrategy strategy)
        {
            // Strategy-first overrides
            if (strategy == SalesStrategy.ReduceScope)
                return Pick(new[] { "Let's keep this simple.", "No need to overbuild.", "Let's keep it lean." });
            if (strategy == SalesStrategy.ReEngage)
                return Pick(new[] { "Still with me?", "Let me try a different angle.", "Let's refocus." });
            if (strategy == SalesStrategy.Close)
                return Pick(new[] { "Alright —", "Let's make this happen.", "Here's the next step." });

            // Personality-based fillers
            return personality switch
            {
                Personality.Minimalist => Pick(new[]
                {
                    "Quick answer:", "Simply put:", "Short version:"
                }),
                Personality.AggressiveSales => Pick(new[]
                {
                    "Here's what I'd suggest —",
                    "Based on everything you've told me…",
                    "Alright, let's move on this."
                }),
                Personality.Consultant => Pick(new[]
                {
                    "Here's what I'm thinking…",
                    "Based on what you've shared…",
                    "Let me share my perspective."
                }),
                Personality.Friendly => Pick(new[]
                {
                    "Got it!", "Happy to help!", "Sure — let me explain."
                }),
                _ => ""
            };
        }


        // ─────────────────────────────────────────────────────────────────────
        //  SMART FOLLOW-UP QUESTION ENGINE
        //  Asks ONE targeted question instead of dumping more information
        // ─────────────────────────────────────────────────────────────────────

        private static string SmartFollowUp(string industry, string msg)
        {
            var ind = industry.ToLower();
            bool askedDesign   = Has(msg, "design", "look", "ui", "theme");
            bool askedPayment  = Has(msg, "payment", "pay", "online", "upi", "razorpay");
            bool askedOrdering = Has(msg, "order", "ordering", "delivery");

            // Industry-specific smart questions
            if (ind.Contains("restaurant") || ind.Contains("cafe") || ind.Contains("food"))
            {
                if (askedOrdering)  return "Do you need just display, or actual online ordering with delivery tracking?";
                if (askedPayment)   return "UPI / card at the counter, or full online payment?";
                return "Do you need online ordering, or just menu + contact details on the site?";
            }
            if (ind.Contains("retail") || ind.Contains("shop") || ind.Contains("store"))
            {
                if (askedPayment)   return "Do you need online payment, or is this for in-store billing only?";
                return "Single shop or multiple outlets? That affects the setup.";
            }
            if (ind.Contains("clinic") || ind.Contains("hospital") || ind.Contains("medical") || ind.Contains("healthcare"))
            {
                return "Do you need online appointment booking, or just patient records + billing?";
            }
            if (ind.Contains("school") || ind.Contains("college") || ind.Contains("education"))
            {
                return "Do you need fee collection online, or just an information/admission site?";
            }
            if (ind.Contains("manufactur") || ind.Contains("factory"))
            {
                return "Is this for tracking inventory and production, or mostly billing and dispatch?";
            }
            if (ind.Contains("logistics") || ind.Contains("transport"))
            {
                return "Do you need live vehicle tracking, or mainly dispatch and billing management?";
            }

            // Generic follow-up pool
            if (askedDesign)    return "Do you want a simple clean look or something more premium?";
            if (askedPayment)   return "Do you need online payment integration, or just billing records?";

            return Pick(new[]
            {
                "How many people will use this daily — just you, or a full team?",
                "Do you want this on web, mobile app, or both?",
                "Do you have an idea on budget, or want me to suggest a starting point?"
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        //  RESPONSE LENGTH CONTROL
        //  Short user input → short response. Long input → more detail.
        // ─────────────────────────────────────────────────────────────────────

        private static string ControlResponseLength(string response, string userMsg)
        {
            int userWordCount = userMsg.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            if (userWordCount > 8) return response; // Detailed input → full response OK

            // Short input — cap response to 4 non-empty lines
            var lines = response.Split('\n')
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            if (lines.Count <= 4) return response;

            // Keep first 3 content lines + last line (usually the question)
            var kept = lines.Take(3).ToList();
            kept.Add(lines.Last());
            return string.Join("\n\n", kept);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  SEMANTIC SIMILARITY ENGINE — finds best past match via FuzzySharp
        // ─────────────────────────────────────────────────────────────────────

        private static SemanticMemory? FindBestMatch(string msg)
        {
            List<SemanticMemory> snapshot;
            lock (LearningEngine.Memory)
                snapshot = LearningEngine.Memory.ToList();

            int bestScore = 0;
            SemanticMemory? best = null;

            foreach (var m in snapshot)
            {
                int score = Fuzz.PartialRatio(msg, m.UserMessage);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = m;
                }
            }

            return bestScore > 75 ? best : null;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  CONTEXTUAL REASONING ENGINE — infers response type from message tone
        // ─────────────────────────────────────────────────────────────────────

        private static string ReasonResponse(string msg, SessionContext ctx)
        {
            if (msg.Contains("simple") || msg.Contains("basic") || msg.Contains("minimal"))
                return "minimal";

            if (msg.Contains("cost") || msg.Contains("price") || msg.Contains("how much") || msg.Contains("₹"))
                return "price";

            if (msg.Contains("start") || msg.Contains("contact") || msg.Contains("go ahead") || msg.Contains("proceed"))
                return "closing";

            if (msg.Contains("feature") || msg.Contains("include") || msg.Contains("modules") || msg.Contains("what else"))
                return "feature";

            return "solution";
        }

        // ─────────────────────────────────────────────────────────────────────
        //  DYNAMIC RESPONSE BUILDER — generates varied, non-robotic openers
        // ─────────────────────────────────────────────────────────────────────

        private string BuildDynamicResponse(string type, SessionContext ctx)
        {
            string intro = Pick(new[]
            {
                "Got it…",
                "Makes sense…",
                "Alright…",
                "Understood…"
            });

            string body = type switch
            {
                "minimal"  => "Let's keep this simple and focused on what you really need.",
                "price"    => "Here's what you're looking at based on what you've told me.",
                "closing"  => "We can get started anytime — just reach out and we'll take it from there.",
                "feature"  => "Here's what I'd typically include for a system like yours.",
                _          => "Here's what I'd suggest based on your situation."
            };

            return $"{intro}\n\n{body}";
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────────────────────────────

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

    // ─────────────────────────────────────────────────────────────────────────
    //  SUPPORTING MODELS
    // ─────────────────────────────────────────────────────────────────────────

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
