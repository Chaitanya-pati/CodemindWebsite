/* Mobile navigation toggle for inner pages. The home page keeps its own inline handler. */
(function () {
    'use strict';

    var navbar = document.querySelector('.navbar');
    var toggle = document.querySelector('.menu-toggle');
    if (!navbar || !toggle) { return; }

    var setOpen = function (open) {
        navbar.classList.toggle('active', open);
        toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    };

    toggle.addEventListener('click', function () {
        setOpen(!navbar.classList.contains('active'));
    });

    Array.prototype.forEach.call(navbar.querySelectorAll('.nav-links a'), function (link) {
        link.addEventListener('click', function () { setOpen(false); });
    });

    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape') { setOpen(false); }
    });
})();
