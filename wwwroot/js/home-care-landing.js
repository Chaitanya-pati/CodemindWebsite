(() => {
    "use strict";

    const page = document.querySelector(".hc-page");
    const navbar = document.querySelector(".navbar");
    const menuToggle = navbar?.querySelector(".menu-toggle");
    const form = document.getElementById("home-care-lead-form");

    const closeMenu = () => {
        if (!navbar || !menuToggle) return;
        navbar.classList.remove("active");
        menuToggle.setAttribute("aria-expanded", "false");
        menuToggle.setAttribute("aria-label", "Open site navigation");
        document.body.style.overflow = "";
    };

    if (navbar && menuToggle) {
        menuToggle.setAttribute("aria-label", "Open site navigation");
        menuToggle.addEventListener("click", () => {
            const isOpen = navbar.classList.toggle("active");
            menuToggle.setAttribute("aria-expanded", String(isOpen));
            menuToggle.setAttribute("aria-label", isOpen ? "Close site navigation" : "Open site navigation");
            document.body.style.overflow = isOpen ? "hidden" : "";
        });

        navbar.querySelectorAll(".nav-links a").forEach((link) => link.addEventListener("click", closeMenu));
        document.addEventListener("keydown", (event) => {
            if (event.key === "Escape" && navbar.classList.contains("active")) {
                closeMenu();
                menuToggle.focus();
            }
        });
    }

    const sendAnalyticsEvent = (eventName) => {
        if (typeof window.gtag === "function") window.gtag("event", eventName);
        if (typeof window.fbq === "function") window.fbq("trackCustom", eventName);
        window.dispatchEvent(new CustomEvent("codemind:conversion", { detail: { name: eventName } }));
    };

    document.querySelectorAll("[data-conversion-event]").forEach((element) => {
        element.addEventListener("click", () => sendAnalyticsEvent(element.dataset.conversionEvent));
    });

    document.querySelectorAll(".hc-faq-list details").forEach((item) => {
        item.addEventListener("toggle", () => {
            if (item.open) sendAnalyticsEvent("faq_interaction");
        });
    });

    document.querySelectorAll('a[href^="mailto:"]').forEach((link) => {
        link.addEventListener("click", () => sendAnalyticsEvent("email_click"));
    });

    const trackedScrollDepths = new Set();
    window.addEventListener("scroll", () => {
        const scrollableHeight = document.documentElement.scrollHeight - window.innerHeight;
        if (scrollableHeight <= 0) return;
        const scrollDepth = Math.round((window.scrollY / scrollableHeight) * 100);
        [25, 50, 75, 90].forEach((threshold) => {
            if (scrollDepth >= threshold && !trackedScrollDepths.has(threshold)) {
                trackedScrollDepths.add(threshold);
                sendAnalyticsEvent(`scroll_${threshold}`);
            }
        });
    }, { passive: true });

    const ga4Id = page?.dataset.ga4Id?.trim();
    if (ga4Id) {
        const gaScript = document.createElement("script");
        gaScript.async = true;
        gaScript.src = `https://www.googletagmanager.com/gtag/js?id=${encodeURIComponent(ga4Id)}`;
        document.head.appendChild(gaScript);
        window.dataLayer = window.dataLayer || [];
        window.gtag = function () { window.dataLayer.push(arguments); };
        window.gtag("js", new Date());
        window.gtag("config", ga4Id);
    }

    const pixelId = page?.dataset.metaPixelId?.trim();
    if (pixelId) {
        (function (f, b, e, v, n, t, s) {
            if (f.fbq) return;
            n = f.fbq = function () { n.callMethod ? n.callMethod.apply(n, arguments) : n.queue.push(arguments); };
            if (!f._fbq) f._fbq = n;
            n.push = n;
            n.loaded = true;
            n.version = "2.0";
            n.queue = [];
            t = b.createElement(e);
            t.async = true;
            t.src = v;
            s = b.getElementsByTagName(e)[0];
            s.parentNode.insertBefore(t, s);
        })(window, document, "script", "https://connect.facebook.net/en_US/fbevents.js");
        window.fbq("init", pixelId);
        window.fbq("track", "PageView");
    }

    if ("IntersectionObserver" in window) {
        const mobileBar = document.querySelector(".hc-mobile-bar");
        const hideTargets = [document.querySelector(".hc-faq"), document.getElementById("contact")].filter(Boolean);
        if (mobileBar && hideTargets.length) {
            const visibleTargets = new Set();
            const barObserver = new IntersectionObserver((entries) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) visibleTargets.add(entry.target);
                    else visibleTargets.delete(entry.target);
                });
                page?.classList.toggle("hc-mobile-bar-suppressed", visibleTargets.size > 0);
            }, { rootMargin: "-70px 0px -70px 0px", threshold: 0 });
            hideTargets.forEach((target) => barObserver.observe(target));
        }
    }

    if (!form) return;

    const status = document.getElementById("hc-form-status");
    const submitButton = form.querySelector('button[type="submit"]');
    const originalButtonMarkup = submitButton?.innerHTML ?? "";
    let formOpenTracked = false;
    form.addEventListener("focusin", () => {
        if (formOpenTracked) return;
        formOpenTracked = true;
        sendAnalyticsEvent("demo_form_opened");
    });

    const setAttribution = () => {
        const params = new URLSearchParams(window.location.search);
        ["source", "medium", "campaign"].forEach((key) => {
            const name = `Utm${key[0].toUpperCase()}${key.slice(1)}`;
            const field = form.elements.namedItem(name);
            if (field) field.value = (params.get(`utm_${key}`) || "").slice(0, 300);
        });
        const pageUrl = form.elements.namedItem("PageUrl");
        if (pageUrl) pageUrl.value = window.location.href.slice(0, 2048);
    };
    setAttribution();

    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (!form.reportValidity()) return;
        if (!submitButton) return;

        const formData = new FormData(form);
        const requestData = Object.fromEntries(formData.entries());
        submitButton.disabled = true;
        submitButton.textContent = "Sending your request…";
        if (status) {
            status.textContent = "";
            status.classList.remove("is-error", "is-warning");
        }

        try {
            const response = await fetch("/home-care-software/contact", {
                method: "POST",
                headers: { "Content-Type": "application/json", "Accept": "application/json" },
                body: JSON.stringify(requestData)
            });
            const result = await response.json().catch(() => ({}));

            if (!response.ok || result.success !== true) {
                if (status) {
                    status.textContent = result.message || (response.status === 429
                        ? "Please wait a few minutes before sending another request."
                        : "We couldn't send your request. Please check the form or email our team.");
                    status.classList.add(response.status === 429 ? "is-warning" : "is-error");
                }
                return;
            }

            if (status) status.textContent = "Thank you. Your request has been received, and our team will contact you shortly.";
            sendAnalyticsEvent("demo_form_submitted");
            form.reset();
            formOpenTracked = false;
            setAttribution();
        } catch {
            if (status) {
                status.textContent = "We couldn't reach the server. Please try again or email our team.";
                status.classList.add("is-error");
            }
        } finally {
            submitButton.disabled = false;
            submitButton.innerHTML = originalButtonMarkup;
        }
    });
})();
