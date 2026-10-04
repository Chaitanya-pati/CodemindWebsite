---
name: Titan Mail notifications
description: User's configuration scope and sender/reply behavior for logistics demo emails.
---

For logistics demo notifications, expose only the Titan mailbox username and password as configurable settings. Use that mailbox as the authenticated sender and notification recipient. Use the customer's email address as Reply-To rather than setting it as From. Customer acknowledgments should use the Corvend Services wording requested by the user. Do not persist demo form submissions in an application database or other app-managed store; deliver them through email only.

**Why:** the user asked to keep settings to username and password, specified the Corvend Services name for customer acknowledgments, and explicitly said demo details should be email-only. Sending as the authenticated mailbox avoids impersonating a customer and keeps replies directed to the lead.

**How to apply:** follow this for future changes to logistics demo submissions and their email notifications; do not introduce database persistence for these details.