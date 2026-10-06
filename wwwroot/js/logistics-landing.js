(() => {
    "use strict";

    const page = document.querySelector(".lp-page");
    const form = document.getElementById("logistics-lead-form");
    const navbar = document.querySelector(".navbar");
    const menuToggle = navbar?.querySelector(".menu-toggle");

    if (navbar && menuToggle) {
        const closeMenu = () => {
            navbar.classList.remove("active");
            menuToggle.setAttribute("aria-expanded", "false");
            document.body.style.overflow = "";
        };

        menuToggle.addEventListener("click", () => {
            const isOpen = navbar.classList.toggle("active");
            menuToggle.setAttribute("aria-expanded", String(isOpen));
            menuToggle.setAttribute("aria-label", isOpen ? "Close site navigation" : "Open site navigation");
            document.body.style.overflow = isOpen ? "hidden" : "";
        });

        document.addEventListener("keydown", (event) => {
            if (event.key === "Escape" && navbar.classList.contains("active")) {
                closeMenu();
                menuToggle.focus();
            }
        });

        navbar.querySelectorAll(".nav-links a").forEach((link) => {
            link.addEventListener("click", closeMenu);
        });
    }

    document.querySelectorAll('a[href^="#"]').forEach((anchor) => {
        anchor.addEventListener("click", (event) => {
            const target = document.querySelector(anchor.getAttribute("href"));
            if (!target) return;
            event.preventDefault();
            const targetPosition = target.getBoundingClientRect().top + window.scrollY - 80;
            window.scrollTo({ top: targetPosition, behavior: "smooth" });
        });
    });

    if (!page || !form) return;

    const mobileBar = document.querySelector(".lp-mobile-bar");
    const scrollReadingTargets = [document.querySelector(".lp-faq"), document.getElementById("contact")].filter(Boolean);
    if (mobileBar && scrollReadingTargets.length && "IntersectionObserver" in window) {
        const activeReadingTargets = new Set();
        const mobileBarObserver = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) activeReadingTargets.add(entry.target);
                else activeReadingTargets.delete(entry.target);
            });
            page.classList.toggle("lp-mobile-bar-suppressed", activeReadingTargets.size > 0);
        }, { rootMargin: "-72px 0px -72px 0px", threshold: 0 });
        scrollReadingTargets.forEach((target) => mobileBarObserver.observe(target));
    }

    const status = document.getElementById("lp-form-status");
    const submissionToast = document.getElementById("lp-submit-toast");
    const submitButton = form.querySelector('button[type="submit"]');
    const fields = [...form.querySelectorAll("input[name], select[name], textarea[name]")]
        .filter((field) => !["UtmSource", "UtmMedium", "UtmCampaign", "PageUrl", "Website"].includes(field.name));
    let submissionToastTimer;

    const showSubmissionToast = (message) => {
        if (!submissionToast) return;
        submissionToast.textContent = message;
        submissionToast.classList.add("is-visible");
        window.clearTimeout(submissionToastTimer);
        submissionToastTimer = window.setTimeout(() => {
            submissionToast.classList.remove("is-visible");
        }, 6000);
    };
    const utmFields = ["source", "medium", "campaign"];

    const setAttribution = () => {
        const params = new URLSearchParams(window.location.search);
        for (const key of utmFields) {
            const field = form.elements.namedItem(`Utm${key[0].toUpperCase()}${key.slice(1)}`);
            if (field) field.value = (params.get(`utm_${key}`) || "").slice(0, 300);
        }
        form.elements.namedItem("PageUrl").value = window.location.href.slice(0, 2048);
    };
    setAttribution();

    const showError = (field, message = "") => {
        const container = field.closest(".lp-field");
        const error = form.querySelector(`[data-error-for="${field.name}"]`);
        if (container) container.classList.toggle("has-error", Boolean(message));
        if (error) error.textContent = message;
        field.setAttribute("aria-invalid", message ? "true" : "false");
    };

    const validateField = (field) => {
        const value = field.value.trim();
        let message = "";
        if (field.required && !value) {
            message = field.name === "FullName" ? "Please enter your full name."
                : field.name === "Email" ? "Please enter your work email."
                    : field.name === "CompanyName" ? "Please enter your company name."
                        : field.name === "JobTitle" ? "Please enter your job title."
                            : field.name === "Country" ? "Please enter your country."
                                : field.name === "CompanyType" ? "Please choose your company type."
                                    : field.name === "Challenge" ? "Please choose your main challenge."
                                        : "Please complete this field.";
        } else if (field.name === "Email" && value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
            message = "Please enter a valid email address.";
        } else if (value.length > (field.maxLength > 0 ? field.maxLength : 2048)) {
            message = "Please shorten this field and try again.";
        }
        showError(field, message);
        return !message;
    };

    fields.forEach((field) => {
        field.addEventListener("blur", () => validateField(field));
        field.addEventListener("input", () => {
            if (field.closest(".lp-field")?.classList.contains("has-error")) validateField(field);
        });
        field.addEventListener("change", () => validateField(field));
    });

    const sendAnalyticsEvent = (eventName) => {
        if (typeof window.gtag === "function") window.gtag("event", eventName);
        if (typeof window.fbq === "function") window.fbq("trackCustom", eventName);
        window.dispatchEvent(new CustomEvent("codemind:conversion", { detail: { name: eventName } }));
    };

    let formOpenTracked = false;
    form.addEventListener("focusin", () => {
        if (formOpenTracked) return;
        formOpenTracked = true;
        sendAnalyticsEvent("demo_form_opened");
    });

    document.querySelectorAll("[data-conversion-event]").forEach((element) => {
        element.addEventListener("click", () => sendAnalyticsEvent(element.dataset.conversionEvent));
    });

    document.querySelectorAll('a[href^="mailto:"]').forEach((link) => {
        link.addEventListener("click", () => sendAnalyticsEvent("email_click"));
    });
    document.querySelectorAll('a[href^="tel:"]').forEach((link) => {
        link.addEventListener("click", () => sendAnalyticsEvent("phone_click"));
    });
    document.querySelectorAll(".lp-faq details").forEach((item) => {
        item.addEventListener("toggle", () => {
            if (item.open) sendAnalyticsEvent("faq_interaction");
        });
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

    if ("IntersectionObserver" in window && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        page.classList.add("lp-motion-ready");
        const revealObserver = new IntersectionObserver((entries, activeObserver) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                entry.target.classList.add("is-visible");
                activeObserver.unobserve(entry.target);
            });
        }, { threshold: 0.12, rootMargin: "0px 0px -35px 0px" });
        document.querySelectorAll(".lp-reveal").forEach((element) => revealObserver.observe(element));
    }

    document.querySelectorAll("[data-whatsapp]").forEach((link) => {
        link.addEventListener("click", () => sendAnalyticsEvent("whatsapp_click"));
    });

    const ga4Id = page.dataset.ga4Id?.trim();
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

    const pixelId = page.dataset.metaPixelId?.trim();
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

    const animateCount = (element) => {
        const target = Number.parseInt(element.dataset.count, 10);
        if (!Number.isFinite(target)) return;
        const duration = window.matchMedia("(prefers-reduced-motion: reduce)").matches ? 0 : 850;
        const start = performance.now();
        const tick = (now) => {
            const progress = duration === 0 ? 1 : Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            element.textContent = String(Math.round(target * eased));
            if (progress < 1) requestAnimationFrame(tick);
        };
        requestAnimationFrame(tick);
    };

    const counters = document.querySelectorAll("[data-count]");
    if ("IntersectionObserver" in window) {
        const observer = new IntersectionObserver((entries, activeObserver) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                animateCount(entry.target);
                activeObserver.unobserve(entry.target);
            });
        }, { threshold: 0.65 });
        counters.forEach((counter) => observer.observe(counter));
    } else {
        counters.forEach(animateCount);
    }

    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        status.textContent = "";
        status.className = "lp-form-status";

        const invalidFields = fields.filter((field) => !validateField(field));
        if (invalidFields.length) {
            invalidFields[0].focus();
            status.textContent = "Please check the highlighted fields.";
            status.classList.add("is-error");
            return;
        }

        setAttribution();
        const payload = Object.fromEntries(new FormData(form).entries());
        submitButton.disabled = true;
        submitButton.setAttribute("aria-busy", "true");
         submitButton.innerHTML = 'Sending request <span aria-hidden="true">…</span>';

        try {
            const response = await fetch("/logistics/contact", {
                method: "POST",
                headers: { "Content-Type": "application/json", "Accept": "application/json" },
                body: JSON.stringify(payload)
            });
            const result = await response.json().catch(() => ({}));

            if (response.ok && result.success) {
                form.reset();
                setAttribution();
                fields.forEach((field) => showError(field));
                status.textContent = "";
                status.className = "lp-form-status";
                showSubmissionToast(result.message || "Your request has been received. Our team will contact you shortly.");
                sendAnalyticsEvent("demo_request");
                return;
            }

            const errors = result.errors || {};
            let firstInvalid = null;
            for (const [name, messages] of Object.entries(errors)) {
                const field = form.elements.namedItem(name);
                if (field && "value" in field) {
                    showError(field, Array.isArray(messages) ? messages[0] : String(messages));
                    firstInvalid ||= field;
                }
            }
            if (firstInvalid) {
                firstInvalid.focus();
                status.textContent = "Please check the highlighted fields.";
            } else {
                status.textContent = result.message || "We couldn't send your request. Please try again or contact us directly.";
            }
            status.classList.add("is-error");
        } catch {
            status.textContent = "We couldn't reach the server. Please try again or contact us directly.";
            status.classList.add("is-error");
        } finally {
            submitButton.disabled = false;
            submitButton.removeAttribute("aria-busy");
            submitButton.innerHTML = 'Book my personalized demo <span aria-hidden="true">→</span>';
        }
    });
})();