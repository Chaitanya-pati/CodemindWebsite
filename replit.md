# CodeMind Software Solutions — Website

## Overview
ASP.NET Core 7.0 MVC corporate website for **CodeMind Software Solutions**, a custom software development company.

## Architecture
- **Framework**: ASP.NET Core 7.0 (MVC)
- **Language**: C# 11
- **Frontend**: Razor Views, Bootstrap 5.3.2, Font Awesome, custom CSS
- **Data**: File-based storage (`wwwroot/contacts.json`) for contact form submissions
- **Port**: 5000 (`http://0.0.0.0:5000`)

## Chatbot Intelligence Architecture
- **Intent classification**: Scoring-based system across 18 intent types — no rigid if-else; every message scored against all intents, highest wins
- **Context builder**: Reads full conversation history on every request to extract industries, mentioned problems, and suggested features
- **Industry catalogue**: 15 industries (Manufacturing, Healthcare, Education, Hospitality, Retail, etc.) with keyword lists, feature examples, and recommended services
- **Service catalogue**: 5 services (Android, Web, Desktop, IoT, Marketing) with bullet details
- **Problem → solution mapper**: 17 rule patterns mapping any problem keyword to concrete solutions
- **Universal context carry**: ANY follow-up message after business context is established gets context-aware routing
- **Industry insight engine**: Specific one-liner insights per industry subtype (flour mill, steel fabrication, restaurant, hospital, school, etc.)
- **Conversation memory**: Frontend `history[]` array sent with every request; server reads ALL user turns to build context

## Project Layout
```
Controllers/
  HomeController.cs      — Main routes + Contact API + Chat API
Models/
  ContactFormModel.cs    — Contact form data model
  ErrorViewModel.cs      — Error view model
Services/
  ChatbotService.cs      — Custom AI chatbot engine (no paid API)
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
6. **AI Chatbot** — Custom-built (no paid API) floating chat widget with:
   - Full knowledge of all website content
   - Business-scenario intelligence (describe your business → get tailored solutions)
   - Quick-reply buttons for common questions
   - Typing indicator and smooth animations

## Key Files Modified for Replit
- `Program.cs` — Forces `http://0.0.0.0:5000`, removes HTTPS redirect
- `Controllers/HomeController.cs` — Injects ChatbotService, adds `/Home/Chat` POST endpoint
- `Services/ChatbotService.cs` — Rule-based AI engine with full business knowledge
