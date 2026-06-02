document.addEventListener('DOMContentLoaded', function () {
    // ─── Hamburger menu toggle ───
    var hamburger = document.getElementById('hamburgerBtn');
    var mobileMenu = document.getElementById('mobileMenu');
    var mobileClose = document.getElementById('mobileCloseBtn');

    if (hamburger && mobileMenu) {
        hamburger.addEventListener('click', function () {
            mobileMenu.classList.add('open');
        });
    }
    if (mobileClose && mobileMenu) {
        mobileClose.addEventListener('click', function () {
            mobileMenu.classList.remove('open');
        });
        mobileMenu.addEventListener('click', function (e) {
            if (e.target === mobileMenu) mobileMenu.classList.remove('open');
        });
    }

    // ─── Search modal toggle ───
    var searchBtn = document.getElementById('searchToggleBtn');
    var searchModal = document.getElementById('searchModal');
    var searchClose = document.getElementById('searchCloseBtn');

    if (searchBtn && searchModal) {
        searchBtn.addEventListener('click', function () {
            searchModal.classList.add('open');
            var input = searchModal.querySelector('input[name="arama"]');
            if (input) input.focus();
        });
    }
    if (searchClose && searchModal) {
        searchClose.addEventListener('click', function () {
            searchModal.classList.remove('open');
        });
        searchModal.addEventListener('click', function (e) {
            if (e.target === searchModal) searchModal.classList.remove('open');
        });
    }
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && searchModal) searchModal.classList.remove('open');
        if (e.key === 'Escape' && mobileMenu) mobileMenu.classList.remove('open');
    });

    // ─── Toast auto-hide ───
    var toasts = document.querySelectorAll('.rc-toast');
    toasts.forEach(function (toast) {
        setTimeout(function () { toast.style.opacity = '0'; }, 4000);
        setTimeout(function () { toast.remove(); }, 4500);
    });

    // ─── "Farkli noktaya teslim" checkbox ───
    var diffCheckbox = document.getElementById('diffLocationCheckbox');
    var diffInput = document.getElementById('diffLocationInput');
    if (diffCheckbox && diffInput) {
        diffCheckbox.addEventListener('change', function () {
            diffInput.style.display = this.checked ? 'block' : 'none';
        });
    }

    // ─── Location autocomplete ───
    var locationInput = document.getElementById('locationInput');
    var locationDropdown = document.getElementById('locationDropdown');
    var offices = [
        'Ataturk Havalimani', 'Bakirköy Merkez', 'Avcilar', 'Sisli Merkez',
        'Kadikoy', 'Besiktas', 'Umraniye', 'Pendik',
        'Sabiha Gokcen Havalimani', 'Tuzla'
    ];

    if (locationInput && locationDropdown) {
        locationInput.addEventListener('focus', function () {
            showLocationOptions('');
        });
        locationInput.addEventListener('input', function () {
            showLocationOptions(this.value);
        });
        document.addEventListener('click', function (e) {
            if (!locationInput.contains(e.target) && !locationDropdown.contains(e.target)) {
                locationDropdown.style.display = 'none';
            }
        });
    }

    function showLocationOptions(filter) {
        if (!locationDropdown) return;
        var lower = filter.toLowerCase();
        var filtered = offices.filter(function (o) { return o.toLowerCase().indexOf(lower) >= 0; });
        if (filtered.length === 0) { locationDropdown.style.display = 'none'; return; }
        locationDropdown.innerHTML = '';
        filtered.forEach(function (o) {
            var div = document.createElement('div');
            div.className = 'rc-autocomplete-item';
            div.textContent = o;
            div.addEventListener('click', function () {
                locationInput.value = o;
                locationDropdown.style.display = 'none';
            });
            locationDropdown.appendChild(div);
        });
        locationDropdown.style.display = 'block';
    }

    // ─── Coupon/discount modal ───
    var discountLink = document.getElementById('discountLink');
    var discountModal = document.getElementById('discountModal');
    var discountClose = document.getElementById('discountCloseBtn');

    if (discountLink && discountModal) {
        discountLink.addEventListener('click', function (e) {
            e.preventDefault();
            discountModal.classList.add('open');
        });
    }
    if (discountClose && discountModal) {
        discountClose.addEventListener('click', function () {
            discountModal.classList.remove('open');
        });
        discountModal.addEventListener('click', function (e) {
            if (e.target === discountModal) discountModal.classList.remove('open');
        });
    }

    // ─── Gallery thumbnail click (AracDetay) ───
    var thumbs = document.querySelectorAll('.rc-gallery-thumbs img');
    var mainImg = document.getElementById('mainImage');
    if (mainImg && thumbs.length > 0) {
        thumbs.forEach(function (thumb) {
            thumb.addEventListener('click', function () {
                mainImg.src = this.src;
                thumbs.forEach(function (t) { t.classList.remove('active'); });
                this.classList.add('active');
            });
        });
    }

    // ─── Loading spinner on form submit ───
    document.querySelectorAll('form').forEach(function (form) {
        form.addEventListener('submit', function () {
            var btn = form.querySelector('button[type="submit"]');
            if (btn && !btn.disabled) {
                btn.disabled = true;
                var origHtml = btn.innerHTML;
                btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Yukleniyor...';
                setTimeout(function () { btn.disabled = false; btn.innerHTML = origHtml; }, 5000);
            }
        });
    });
});
