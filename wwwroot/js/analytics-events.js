/* Conversion events. Loaded by the home page and by inner pages.
   Nothing is sent anywhere unless a GA4 measurement ID is configured in appsettings.json. */
(function () {
    'use strict';

    window.codemindTrack = function (name, params) {
        window.dataLayer = window.dataLayer || [];
        var payload = { event: name };
        if (params) {
            Object.keys(params).forEach(function (key) { payload[key] = params[key]; });
        }
        window.dataLayer.push(payload);
    };

    function pageType(path) {
        if (path === '/' || path === '') { return 'home'; }
        if (path.indexOf('/insights') === 0) { return 'insight'; }
        if (path.indexOf('/services/') === 0) { return 'service'; }
        if (path === '/Home/Privacy') { return 'privacy'; }
        return 'industry';
    }

    document.addEventListener('DOMContentLoaded', function () {
        window.codemindTrack('page_context', {
            page_type: pageType(window.location.pathname),
            page_path: window.location.pathname
        });
    });

    document.addEventListener('click', function (event) {
        var link = event.target.closest ? event.target.closest('a[href]') : null;
        if (!link) { return; }

        var href = link.getAttribute('href') || '';
        var path = window.location.pathname;

        if (href.indexOf('tel:') === 0) {
            window.codemindTrack('phone_click', { link_url: href, page_path: path });
        } else if (href.indexOf('mailto:') === 0) {
            window.codemindTrack('email_click', { link_url: href, page_path: path });
        } else if (href.indexOf('wa.me') !== -1) {
            window.codemindTrack('whatsapp_click', { link_url: href, page_path: path });
        } else if (link.hasAttribute('data-email-capture')) {
            window.codemindTrack('consultation_request', { page_path: path });
        } else if (link.classList.contains('btn-primary-gold') || link.classList.contains('btn-outline')) {
            window.codemindTrack('cta_click', { link_url: href, page_path: path });
        } else if (href.indexOf('/services/') === 0) {
            window.codemindTrack('service_interest', { service_slug: href.replace('/services/', ''), page_path: path });
        } else if (href.indexOf('http') === 0 && href.indexOf(window.location.origin) !== 0) {
            window.codemindTrack('outbound_click', { link_url: href, page_path: path });
        }
    });
})();
