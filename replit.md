# CodeMind Software Solutions — Website

## Overview
ASP.NET Core 7.0 MVC corporate website for **CodeMind Software Solutions**, a custom software development company based in Belgaum, Karnataka, India.

## Architecture
- **Framework**: ASP.NET Core 7.0 (MVC)
- **Language**: C# 11
- **Frontend**: Razor Views, Bootstrap 5.3.2, Font Awesome, custom CSS
- **Data**: File-based storage (`wwwroot/contacts.json`) for contact form submissions
- **AI**: OpenRouter API (OpenAI-compatible) via `OPENAI_API_KEY` secret
- **Port**: 5000 (`http://0.0.0.0:5000`)

## Chatbot Architecture (AI-Powered)
- **Provider**: OpenRouter API → `openai/gpt-4o-mini` model
- **System Prompt**: Comprehensive knowledge base embedded server-side — includes all services, industries, pricing, process, testimonials, and contact info
- **Conversation History**: Full turn-by-turn history sent with every request for context-aware responses
- **Role Mapping**: Frontend `bot` role mapped to `assistant` for OpenAI-compatible API
- **Error Handling**: Graceful fallback messages with contact details if API is unavailable
- **HTTP Client**: Registered as named `HttpClient("OpenRouter")` via `IHttpClientFactory`

## Project Layout
```
Controllers/
  HomeController.cs      — Main routes + Contact API + Chat API (async)
Models/
  ContactFormModel.cs    — Contact form data model
  ErrorViewModel.cs      — Error view model
Services/
  ChatbotService.cs      — AI chatbot service using OpenRouter API
Views/
  Home/Index.cshtml      — Main single-page website + chatbot widget
  Shared/_Layout.cshtml  — Base layout
wwwroot/
  css/site.css           — Custom styles
  js/site.js             — Custom scripts
  Image/                 — Company logo and assets
  contacts.json          — Persisted contact submissions
  robots.txt             — Search engine crawl rules
  sitemap.xml            — XML sitemap for all page sections
```

## Features
1. **Hero Section** — Company intro with CTA buttons
2. **Services** — Android Dev, Web Dev, Desktop Apps, IoT, Digital Marketing
3. **Industries** — Education, Healthcare, Hotel, Lodging, IT, E-Commerce, Retail, Manufacturing
4. **Testimonials** — Carousel with real client quotes
5. **Contact Form** — Saves to contacts.json via JSON API
6. **AI Chatbot** — OpenRouter-powered floating chat widget with:
   - Full knowledge of all company content via system prompt
   - Natural language understanding — handles any phrasing
   - Quick-reply buttons for common questions
   - Typing indicator and smooth animations
   - Lead qualification and contact guidance

## Environment Secrets
- `OPENAI_API_KEY` — OpenRouter API key (required for chatbot)

## Key Files
- `Program.cs` — Forces `http://0.0.0.0:5000`, registers IHttpClientFactory + ChatbotService
- `Controllers/HomeController.cs` — Injects ChatbotService, async `/Home/Chat` POST endpoint
- `Services/ChatbotService.cs` — AI chatbot service with comprehensive system prompt

## Home-page contact form
- The home-page contact form sends a team notification and a customer acknowledgment through GoDaddy Titan SMTP, configured with `TitanMail:Username` and `TitanMail:Password` in `appsettings.json`.
- The team email uses the customer's address as Reply-To. Successful team notifications continue to be saved in `wwwroot/contacts.json`.
- The form uses a server-checked honeypot field and a per-IP limit of five submissions per ten minutes. A filled honeypot receives a generic success response and does not send email.
- The form queues email notifications in a bounded in-memory background queue and returns success immediately after queueing; the server sends the team notification and customer acknowledgment afterward. Queued messages can be lost if the application stops before delivery, and submissions are rejected if the queue is full.
- Run locally with `dotnet run --urls http://0.0.0.0:5000`.
