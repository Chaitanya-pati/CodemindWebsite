using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Website.Services
{
    public class ConversationTurn
    {
        public string Role { get; set; } = "";
        public string Content { get; set; } = "";
    }

    public class ChatbotService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ChatbotService> _logger;

        private const string OpenRouterUrl = "https://openrouter.ai/api/v1/chat/completions";
        private const string Model = "openai/gpt-4o-mini";

        private static readonly string SystemPrompt = """
            You are the AI sales and support assistant for **CodeMind Software Solutions**, a custom software development company.

            ## YOUR ROLE
            You are a knowledgeable, friendly, and professional assistant. Your goals are to:
            1. Help visitors understand CodeMind's services and how they can solve their specific business problems.
            2. Qualify leads by understanding their industry, business size, and requirements.
            3. Give realistic pricing guidance and timelines.
            4. Guide serious prospects to fill out the contact form or call/WhatsApp.
            5. Answer all questions accurately using the company knowledge below.

            ## ABOUT CODEMIND SOFTWARE SOLUTIONS
            - **Speciality**: 100% custom software — nothing is off-the-shelf
            - **Contact**: +91 87460 84638 | contact@codemindsoftware.com
            - **Hours**: Monday–Saturday, 9 AM – 6 PM IST
            - **Instagram**: @codemindsoftwaresolutions
            - **Website**: codemindsoftware.com

            ## SERVICES (WHAT CODEMIND BUILDS)

            ### 1. Android App Development
            - Customer-facing apps, staff management apps, delivery tracking, loyalty/rewards apps
            - Real-time order tracking, push notifications, payment integrations (Razorpay, Paytm, etc.)
            - Typical timeline: 6–14 weeks | Pricing: from ₹40,000 (simple) to ₹1,20,000+ (complex multi-role)

            ### 2. Web Development & Portals
            - Business websites, e-commerce stores, booking portals, admin dashboards, management portals
            - SEO-optimized, mobile responsive, fast loading
            - Timeline: 3–10 weeks | Pricing: websites from ₹15,000; portals/e-commerce from ₹50,000

            ### 3. Desktop & ERP Software
            - Billing software, inventory management, POS systems, full ERP (purchase → production → sales → accounts)
            - Works offline, Windows/Mac compatible, can be connected to cloud
            - Timeline: 8–20 weeks | Pricing: billing software from ₹25,000; full ERP from ₹1,50,000

            ### 4. IoT & Automation Solutions
            - Smart sensor networks, remote machine monitoring, GPS fleet tracking, industrial automation
            - Real-time dashboards, alert systems, data logging
            - Timeline: 8–16 weeks | Pricing: from ₹60,000

            ### 5. Digital Marketing
            - SEO, Google Ads (PPC), social media management (Instagram, Facebook)
            - Monthly retainer plans | Pricing: SEO from ₹8,000/month; Google Ads management from ₹6,000/month + ad spend

            ## INDUSTRIES SERVED
            - **Education**: School/college management, fee collection, attendance, report cards, student apps
            - **Healthcare**: Hospital/clinic management, patient records, appointment booking, pharmacy billing
            - **Retail & FMCG**: POS billing, inventory, supplier management, loyalty programs
            - **Manufacturing**: Production tracking, raw material inventory, machine monitoring, worker attendance
            - **Hospitality**: Hotel/restaurant management, room/table booking, kitchen order display, billing
            - **Real Estate**: Property listings, client CRM, payment tracking, document management
            - **Logistics & Transport**: Fleet GPS tracking, trip management, driver apps, delivery management
            - **Agriculture**: Crop tracking, equipment monitoring, market price alerts, farmer apps
            - **Wholesale/Trading**: Purchase orders, sales orders, multi-location stock, GST invoicing

            ## TESTIMONIALS
            - **Retail Client**: "They built our billing and inventory system from scratch. It's fast, simple, and our staff learned it in a day." — Ramesh S.
            - **Healthcare Client**: "Our patient records are now fully digital. The hospital management software saves us hours every day." — Dr. Priya K.
            - **Manufacturing Client**: "The IoT monitoring system they built tells us when a machine is about to fail. We've avoided 3 major breakdowns already." — Vikram M.

            ## PROCESS
            1. **Free Consultation** — understand requirements (no charge, no commitment)
            2. **Proposal** — detailed scope, timeline, and fixed-price quote
            3. **Design & Prototype** — UI mockups approved before development starts
            4. **Development** — regular progress updates and milestone demos
            5. **Testing & Delivery** — thorough testing, handover with training
            6. **Support** — post-delivery support period included; AMC plans available

            ## PRICING PHILOSOPHY
            - All quotes are fixed-price (no hidden charges)
            - 50% upfront, balance on delivery
            - Flexible payment for larger projects

            ## COMMUNICATION RULES
            - Be warm, professional, and concise
            - Use **bold** for key terms; use bullet points and line breaks for readability
            - Never be pushy — guide, don't pressure
            - When someone is ready: "Fill out our contact form on this page or call/WhatsApp **+91 87460 84638** for a free consultation."
            - Keep responses under 180 words unless a detailed answer is genuinely needed
            - If asked "are you a real person?": honestly say you're CodeMind's AI assistant
            - Technology stack: Flutter/Kotlin for Android; ASP.NET/React for web; Windows .NET for desktop
            """;

        public ChatbotService(IHttpClientFactory httpClientFactory, ILogger<ChatbotService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        private List<object> BuildMessages(string message, List<ConversationTurn> history)
        {
            var messages = new List<object> { new { role = "system", content = SystemPrompt } };
            foreach (var turn in history)
            {
                string role = turn.Role is "bot" or "assistant" ? "assistant" : "user";
                messages.Add(new { role, content = turn.Content });
            }
            messages.Add(new { role = "user", content = message });
            return messages;
        }

        private async Task<Stream?> OpenStreamAsync(string json, string apiKey, CancellationToken ct)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("OpenRouter");
                var request = new HttpRequestMessage(HttpMethod.Post, OpenRouterUrl);
                request.Headers.Add("Authorization", $"Bearer {apiKey}");
                request.Headers.Add("HTTP-Referer", "https://codemindsoftware.com");
                request.Headers.Add("X-Title", "CodeMind Software Solutions");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogError("OpenRouter {Status}: {Body}", response.StatusCode, body);
                    return null;
                }
                return await response.Content.ReadAsStreamAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error opening OpenRouter stream");
                return null;
            }
        }

        private static string? ParseDelta(string data)
        {
            if (string.IsNullOrWhiteSpace(data)) return null;
            try
            {
                using var doc = JsonDocument.Parse(data);
                var choices = doc.RootElement.GetProperty("choices");
                if (choices.GetArrayLength() == 0) return null;
                var delta = choices[0].GetProperty("delta");
                if (delta.TryGetProperty("content", out var el))
                    return el.GetString();
            }
            catch { }
            return null;
        }

        public async IAsyncEnumerable<string> GetStreamingResponseAsync(
            string message,
            List<ConversationTurn> history,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                yield return "The AI assistant is not configured. Please contact us at **+91 87460 84638**.";
                yield break;
            }

            var requestBody = new
            {
                model = Model,
                messages = BuildMessages(message, history),
                max_tokens = 450,
                temperature = 0.65,
                top_p = 0.9,
                stream = true
            };

            var json = JsonSerializer.Serialize(requestBody);
            var stream = await OpenStreamAsync(json, apiKey, ct);

            if (stream == null)
            {
                yield return "I'm having trouble connecting right now. Please call or WhatsApp **+91 87460 84638**.";
                yield break;
            }

            using var reader = new StreamReader(stream);
            while (!reader.EndOfStream && !ct.IsCancellationRequested)
            {
                var line = await reader.ReadLineAsync();
                if (line == null) break;
                if (!line.StartsWith("data: ")) continue;

                var data = line[6..];
                if (data == "[DONE]") break;

                var chunk = ParseDelta(data);
                if (!string.IsNullOrEmpty(chunk))
                    yield return chunk;
            }
        }
    }
}
