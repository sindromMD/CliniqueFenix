/* Centre d'aide (FAQ). Le contenu est rendu côté serveur ; ce script ne fait que
   filtrer, afficher/masquer et gérer le focus. Aucun innerHTML. */
(function () {
    'use strict';

    var root = document.getElementById('faq-root');
    if (!root) return;

    var launcher = document.getElementById('faq-launcher');
    var panel = document.getElementById('faq-panel');
    var closeBtn = document.getElementById('faq-close');
    var search = document.getElementById('faq-search');
    var countEl = document.getElementById('faq-count');
    var noResult = document.getElementById('faq-noresult');
    var home = root.querySelector('[data-faq-home]');
    var answers = [].slice.call(root.querySelectorAll('[data-faq-answer]'));
    var homeRows = [].slice.call(home.querySelectorAll('[data-faq-open]'));
    var catBtns = [].slice.call(root.querySelectorAll('[data-faq-cat]'));

    var state = { cat: 'tous', query: '' };

    function norm(s) {
        return (s || '').toLowerCase().replace(/’/g, "'")
            .normalize('NFD').replace(/[̀-ͯ]/g, '').trim();
    }

    function isOpen() { return !panel.hidden; }

    function openPanel() {
        panel.hidden = false;
        launcher.setAttribute('aria-expanded', 'true');
        showHome();
        search.focus();
    }

    function closePanel() {
        panel.hidden = true;
        launcher.setAttribute('aria-expanded', 'false');
        launcher.focus();
    }

    function hideAnswers() {
        answers.forEach(function (a) { a.hidden = true; });
    }

    function showHome() {
        hideAnswers();
        home.hidden = false;
    }

    function showAnswer(id) {
        var target = null;
        answers.forEach(function (a) {
            var match = a.getAttribute('data-faq-answer') === id;
            a.hidden = !match;
            if (match) target = a;
        });
        if (!target) return;
        home.hidden = true;
        target.scrollTop = 0;
        var title = target.querySelector('.faq-q');
        if (title) title.focus();
    }

    function applyFilter() {
        var q = norm(state.query);
        var visible = 0;
        homeRows.forEach(function (row) {
            var okCat = state.cat === 'tous' || row.getAttribute('data-faq-cat-of') === state.cat;
            var okText = q === '' || (row.getAttribute('data-faq-search') || '').indexOf(q) !== -1;
            var show = okCat && okText;
            row.hidden = !show;
            if (show) visible++;
        });
        noResult.hidden = visible !== 0;
        countEl.textContent = (q === '' && state.cat === 'tous')
            ? 'Questions fréquentes'
            : visible + ' résultat' + (visible > 1 ? 's' : '');
    }

    // ---- Événements ----
    launcher.addEventListener('click', function () { isOpen() ? closePanel() : openPanel(); });
    closeBtn.addEventListener('click', closePanel);

    search.addEventListener('input', function () {
        state.query = search.value;
        applyFilter();
    });

    catBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            state.cat = btn.getAttribute('data-faq-cat');
            catBtns.forEach(function (b) {
                var on = b === btn;
                b.classList.toggle('is-on', on);
                b.setAttribute('aria-pressed', on ? 'true' : 'false');
            });
            applyFilter();
        });
    });

    root.addEventListener('click', function (e) {
        var open = e.target.closest('[data-faq-open]');
        if (open) { showAnswer(open.getAttribute('data-faq-open')); return; }

        if (e.target.closest('[data-faq-back]')) {
            showHome();
            search.focus();
            return;
        }

        var vote = e.target.closest('[data-faq-vote]');
        if (vote) sendVote(vote);
    });

    function sendVote(btn) {
        var box = btn.closest('[data-faq-vote-box]');
        var utile = btn.getAttribute('data-faq-vote') === 'oui';
        var token = root.querySelector('input[name="__RequestVerificationToken"]');

        var fd = new FormData();
        fd.append('id', box.getAttribute('data-faq-id'));
        fd.append('utile', utile ? 'true' : 'false');
        if (token) fd.append('__RequestVerificationToken', token.value);

        // Envoi « au mieux » : l'utilisateur voit toujours le remerciement.
        fetch(root.getAttribute('data-feedback-url'), { method: 'POST', body: fd, credentials: 'same-origin' })
            .catch(function () { });

        box.querySelector('.faq-vote-q').hidden = true;
        box.querySelector('.faq-vote-btns').hidden = true;
        box.querySelector(utile ? '[data-faq-vote-oui]' : '[data-faq-vote-non]').hidden = false;
    }

    // Échap ferme ; Tab reste dans le panneau.
    document.addEventListener('keydown', function (e) {
        if (!isOpen()) return;
        if (e.key === 'Escape') { closePanel(); return; }
        if (e.key !== 'Tab') return;

        var focusables = [].slice.call(panel.querySelectorAll('a[href], button, input'))
            .filter(function (el) { return el.offsetParent !== null && !el.disabled; });
        if (focusables.length === 0) return;
        var first = focusables[0], last = focusables[focusables.length - 1];
        if (e.shiftKey && document.activeElement === first) { e.preventDefault(); last.focus(); }
        else if (!e.shiftKey && document.activeElement === last) { e.preventDefault(); first.focus(); }
    });

    applyFilter();
})();
