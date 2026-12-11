/* Contact form. Shared by the home page and inner pages; analytics-events.js supplies codemindTrack. */
(function () {
    'use strict';

    var button = document.getElementById('sendContactBtn');
    if (!button) { return; }

    var fields = {
        name: document.getElementById('contactName'),
        email: document.getElementById('contactEmail'),
        phone: document.getElementById('contactPhone'),
        message: document.getElementById('contactMessage'),
        website: document.getElementById('contactWebsite')
    };
    var errorSlots = {
        Name: document.getElementById('valName'),
        Email: document.getElementById('valEmail'),
        Phone: document.getElementById('valPhone'),
        Message: document.getElementById('valMessage')
    };
    var status = document.getElementById('contactFormStatus');

    var clearErrors = function () {
        Object.keys(errorSlots).forEach(function (key) {
            if (errorSlots[key]) { errorSlots[key].textContent = ''; }
        });
        if (status) { status.textContent = ''; status.className = ''; }
    };

    var showErrors = function (errors) {
        var first = null;
        Object.keys(errors || {}).forEach(function (key) {
            var slot = errorSlots[key];
            if (slot) {
                slot.textContent = errors[key];
                if (!first) { first = slot; }
            }
        });
        if (first && first.previousElementSibling) {
            first.previousElementSibling.focus();
        }
    };

    button.addEventListener('click', async function () {
        clearErrors();
        var payload = {
            Name: fields.name ? fields.name.value.trim() : '',
            Email: fields.email ? fields.email.value.trim() : '',
            Phone: fields.phone ? fields.phone.value.trim() : '',
            Message: fields.message ? fields.message.value.trim() : '',
            Website: fields.website ? fields.website.value : ''
        };

        var localErrors = {};
        if (!payload.Name) { localErrors.Name = 'Please tell us your name.'; }
        if (!payload.Email) {
            localErrors.Email = 'Please add an email address so we can reply.';
        } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(payload.Email)) {
            localErrors.Email = 'That email address does not look right.';
        }
        if (!payload.Message) { localErrors.Message = 'Please describe what you need.'; }
        if (Object.keys(localErrors).length) {
            showErrors(localErrors);
            return;
        }

        var label = button.textContent;
        button.disabled = true;
        button.textContent = 'Sending...';
        if (status) { status.textContent = 'Sending your message...'; status.className = ''; }

        try {
            var response = await fetch('/Home/Contact', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'Accept': 'application/json' },
                body: JSON.stringify(payload)
            });
            var result = await response.json().catch(function () { return {}; });

            if (!response.ok || !result.success) {
                showErrors(result.errors);
                if (status) {
                    status.textContent = result.message || 'We could not send that. Please call us on +91 87460 84638.';
                    status.className = 'form-status error';
                }
                return;
            }

            if (status) {
                status.textContent = 'Thank you. Your message is with our team and we will reply within one working day.';
                status.className = 'form-status success';
            }
            if (fields.name) { fields.name.value = ''; }
            if (fields.email) { fields.email.value = ''; }
            if (fields.phone) { fields.phone.value = ''; }
            if (fields.message) { fields.message.value = ''; }
            if (window.codemindTrack) {
                window.codemindTrack('generate_lead', { form_id: 'contact_form', page_path: window.location.pathname });
            }
        } catch (error) {
            if (status) {
                status.textContent = 'Network problem. Please try again or call us on +91 87460 84638.';
                status.className = 'form-status error';
            }
        } finally {
            button.disabled = false;
            button.textContent = label;
        }
    });
})();
