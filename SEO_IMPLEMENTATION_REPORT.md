# SEO Implementation Report — CodeMind Software Solutions

Site: https://codemindsoftware.com
Stack: ASP.NET Core MVC (net7.0), server-rendered Razor views
Date: 11 December 2026

This report records what the brief asked for, what was implemented, how it was checked, and what still needs a decision or an asset from the business.

---

## 1. Business information: one source of truth

`Seo/SiteBusiness.cs` holds the business name, address, phone, email, WhatsApp number, opening hours, service areas and logo paths. Every page, footer, schema block and sitemap entry reads from it, so NAP (name, address, phone) data cannot drift between the page, the footer and structured data.

- Location: Belagavi (Belgaum), Karnataka, India — used consistently across pages, metadata, schema and alt text.
- References to Bidar were removed from the site in an earlier change; a repository-wide search finds none in any public page, view, stylesheet, script or config.
- Nearby areas (Gokak, Bailhongal, Athani, Nipani, Hubballi, Dharwad) appear as service areas, clearly separated from the office location.
- Industrial areas Udyambag and Machhe are mentioned where genuinely relevant: the manufacturing ERP page summary and the "Why choose CodeMind" section.

## 2. Keyword-to-page map (as implemented)

| Target keyword group | Page |
| --- | --- |
| Software company in Belgaum / Belagavi | `/` (title, H1, hero paragraph) |
| Software development company in Belgaum | `/`, `/services/custom-software-development` |
| Custom software development company | `/services/custom-software-development` |
| ERP software development | `/services/erp-software-development` |
| Manufacturing ERP | `/manufacturing-erp-software` |
| Hospital management software | `/hospital-management-software` |
| School / college management software | `/school-management-software` |
| Hotel management software | `/hotel-management-software` |
| Lodge management software | `/hotel-management-software` (covered in page content, no separate thin page) |
| Billing and inventory management software | `/billing-inventory-software` |
| E-commerce website development | `/services/website-development` |
| Desktop application development | `/services/custom-software-development` |
| .NET software development | `/services/custom-software-development` |
| Mobile app development | `/services/mobile-app-development` |
| IoT development | `/services/iot-development` |
| AI automation | `/services/ai-automation` |
| CRM development | `/services/crm-development` |

Pages that overlap heavily (lodge with hotel, desktop and .NET with custom software) are covered inside the parent page rather than split into near-duplicate URLs, per the brief's warning against thin pages.

## 3. Home page metadata

Implemented exactly as recommended:

- Title: `Software Company in Belgaum | CodeMind Software Solutions`
- Meta description: `CodeMind is a software development company in Belgaum (Belagavi), offering custom ERP, websites, mobile apps, AI solutions and business automation.`
- Canonical: `https://codemindsoftware.com/`
- H1: `Custom Software Development Company in Belgaum (Belagavi)` (inside the brand lockup, single H1 on the page)
- Supporting paragraph in the hero: the recommended text, naming Belagavi, Gokak, Bailhongal, Athani and Nipani.

## 4. Per-page metadata system

`Seo/PageSeo.cs` + `Views/Shared/_SeoHead.cshtml` render, for every indexable page: unique title, unique meta description, canonical URL, robots directive, Open Graph tags, Twitter card, geo hints and one JSON-LD graph.

Checked across all 24 sitemap URLs:

- every URL returns 200;
- 24 unique titles, all within 65 characters;
- 24 unique descriptions, all 120–165 characters;
- exactly one `<h1>` per page;
- canonical on every page equals its own absolute URL;
- Open Graph and Twitter tags on every page.

## 5. Structured data

One `@graph` per page, generated from `Seo/StructuredData.cs`:

- Organization (name, URL, logo, contact, address, sameAs, areas served)
- LocalBusiness (address, phone, opening hours, price range)
- WebSite and WebPage
- BreadcrumbList on nested pages
- Service on service and industry pages
- BlogPosting on insight articles
- FAQPage where a page shows FAQs

All JSON-LD blocks parse as valid JSON on every route (checked by crawl). The home page's FAQ uses schema.org microdata directly on the visible accordion, which removes the earlier risk of a separate FAQ list drifting from what users see: the page now shows 20 questions in four groups, all visible, none hidden behind `display:none`.

## 6. Robots and sitemap

- `wwwroot/robots.txt`: allows the site, points to the sitemap, disallows `/Home/Chat`, `/Home/Contact`, `/lib/` and `/api/`. It is not used as an access control.
- `wwwroot/sitemap.xml`: 24 canonical, indexable URLs with lastmod, changefreq and priority — home, 7 service pages, 5 industry pages, insights hub, 9 articles, privacy policy. No fragment URLs, no duplicates, no admin or API routes.
- Verified: every sitemap URL returns 200 and its canonical matches.

## 7. Canonicals, redirects, 404

- `www` → apex, permanently (301), preserving path and query.
- `/Home/Index` and `/home` → `/`, permanently.
- Unknown URLs return a real 404 status with a branded page: "This page does not exist", links to home, services and insights, a consultation link and a `noindex, nofollow` directive. The default developer error page is gone.

## 8. Core Web Vitals and performance work

Implemented:

- Hero image converted to WebP with a PNG fallback (`FloatLaptop.webp`, 555 KB → 75 KB) and the logo to WebP (68 KB → 24 KB), with `<picture>` elements so older browsers still get the PNG.
- Hero image dimensions corrected to the intrinsic 1120×1120 (previously declared 600×450, which mis-set the aspect ratio) and marked `fetchpriority="high"`, `decoding="async"`.
- Bootstrap CSS and JS self-hosted under `wwwroot/lib/bootstrap/dist/` instead of loading from a CDN. This also fixed a 404: `_Layout` referenced a local `bootstrap.min.css` that did not exist.
- Font Awesome removed entirely; its four icons are now inline SVG, which drops a third-party stylesheet and its webfonts.
- Duplicate Google Fonts stylesheet removed (it was both preloaded and loaded normally, causing a double request); `display=swap` kept, with a `<noscript>` fallback.
- Bootstrap JS, site JS and analytics deferred; analytics only sends events when a GA4 ID is configured.
- Home page CSS lives in `wwwroot/css/site-home.css` rather than inline, so it can be cached across pages.

Not measured: Lighthouse scores and field Core Web Vitals. No Lighthouse run was possible in this environment (no Chrome/Lighthouse toolchain, and the sandbox blocks the CDNs the page uses), so no score is claimed. To measure, run PageSpeed Insights on the deployed URL.

## 9. Semantic HTML and accessibility

- `header`/`nav`, `main`, `section` with `aria-labelledby`, `footer`, `article` for insights.
- Every section has a heading; heading order is H1 → H2 → H3.
- New sections (Why choose, Process) use `h2`/`h3` and an ordered list for the process.
- Testimonial carousel previous/next buttons now have accessible names ("Previous testimonial", "Next testimonial").
- Images have descriptive alt text; decorative SVGs are `aria-hidden`.

## 10. Local content and FAQs

- Home FAQs: 20 visible questions in four groups (about CodeMind, services and pricing, industry solutions, states and cities served), including the brief's questions on services offered, cost, manufacturing ERP, mobile apps, timelines, maintenance and support, Excel-to-software conversion, billing and inventory, and how to request a demo or quotation.
- Industry pages carry local context (for example the manufacturing page names Udyambag and Machhe).
- One answer previously said "8 states" while listing nine; it now says nine and lists nine.

## 11. Insights (blog)

Hub at `/insights` plus nine articles. Four were added to cover the brief's remaining topics:

1. Why manufacturing companies in Belagavi need custom ERP software
2. What custom software development costs in Belgaum
3. Website or web application? What your business actually needs
4. How to move an Excel-based process into real software

Existing five: choosing a software company, custom vs ready-made ERP, digitising billing and inventory, school software features, IoT for small manufacturers.

## 12. Analytics and Search Console

- `Views/Shared/_SeoHead.cshtml` emits GA4 and Search Console/Bing verification tags only when an ID is configured in `appsettings.json`.
- `wwwroot/js/analytics-events.js` sends: `page_context` (page type), `phone_click`, `email_click`, `whatsapp_click`, `consultation_request`, `cta_click`, `service_interest`, `outbound_click`; `contact-form.js` sends `generate_lead` only after a successful submission. No personal data is included.
- **Action required:** `GoogleAnalytics:MeasurementId`, `SearchConsole:VerificationToken` and `Bing:VerificationToken` are empty. Analytics is inert until the IDs are added.

## 13. Competitor research (Belagavi software market)

| Company | What their presence shows | Implication for CodeMind |
| --- | --- | --- |
| NakNih Softlabs (Belagavi, since 2018) | Broad service list, industry pages (manufacturing, healthcare, education, retail, logistics), explicit SEO/GEO/AEO positioning | Strongest local SEO competitor; CodeMind wins on specific, evidence-backed local content and named industrial areas |
| Softmusk Info | Location landing page for Belgaum plus service pages | Location pages rank; CodeMind's home page now carries the location keyword in title, H1 and hero copy |
| Manjali Technologies (Belagavi) | ERP, mobile apps, API/software services, contact-first pages | Comparable service scope; CodeMind differentiates with fixed-price process and support terms stated on-page |
| Rainbow Infotech | Two unrelated companies share the name (a Belagavi retail/ERP firm since 2006 and a Pune software house) | Brand confusion in search; CodeMind should keep its name plus "Belagavi" in titles to avoid ambiguity |
| Proways IT Solutions, Shrigeet Solutions | Smaller local web/software outfits, limited content depth | Low content competition on long-tail industry keywords |

Sources: search results for the named companies (NakNih Softlabs site, Softmusk Belgaum page, Manjali Technologies, Rainbow Infotech listings) retrieved 11 December 2026.

Gap CodeMind can exploit: competitors rarely publish transparent pricing logic, process detail or local industrial context. The new home sections and the cost article address that directly.

## 14. Verification performed

- `dotnet build`: 0 errors, 4 warnings (see below).
- Crawl of all 24 sitemap URLs: 200 status, unique title and description, single H1, self-referencing canonical, valid JSON-LD, Open Graph and Twitter tags present.
- Internal link check across every page: 0 broken links (two article links missing the `/services/` prefix were found and fixed).
- Redirect checks: `/Home/Index` → 301, `/home` → 301, `www` host → 301 to apex.
- Unknown URL → 404 with a branded page.
- Browser checks at 390 px, 768 px and 1280/1440 px: no horizontal overflow, no clipped text, no page errors; FAQ accordion, mobile menu and anchor links work.
- Console errors in the check browser are limited to Google Fonts, which this sandbox blocks; they load normally for users.

## 15. Open items (need a decision or an asset)

1. **GA4, Search Console and Bing IDs** are empty in `appsettings.json`; analytics and verification do nothing until they are set.
2. **Office address and opening hours**: street (`Gandhi Nagar`), postal code (590016) and hours (Mon–Sat, 09:00–18:00) came from public listings and should be confirmed. They are used in LocalBusiness schema and the footer.
3. **Open Graph image**: the 500×500 logo is used with accurate dimensions; a designed 1200×630 card would look better when shared.
4. **Secrets in the repository**: `appsettings.json` contains a TitanMail password and a Groq API key. Rotate both and move them to environment variables or a secret store.
5. **Framework and package warnings**: the project targets net7.0 (out of support) and MailKit 4.12.1 has a known moderate vulnerability (GHSA-9j88-vvj5-vhgr). Both should be upgraded in a separate, tested change.
6. **Lighthouse / field CWV** have not been measured; run PageSpeed Insights on the deployed site.
7. **Testimonials** remain visible, but review/rating schema was deliberately not added: self-serving reviews are not eligible for rich results and ratings must not be invented.
