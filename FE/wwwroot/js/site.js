(() => {
  // ---------- Toast (custom popup, never window.alert) ----------
  const toastStack = document.getElementById('toast-stack');
  function showToast(message, type = 'success') {
    const t = document.createElement('div');
    t.className = `toast toast-${type}`;
    t.setAttribute('role', type === 'error' ? 'alert' : 'status');
    t.textContent = message;
    t.addEventListener('click', () => t.remove());
    toastStack.appendChild(t);
    setTimeout(() => t.remove(), 4500);
  }
  window.showToast = showToast;
  if (toastStack.dataset.toast) showToast(toastStack.dataset.toast, toastStack.dataset.toastType || 'success');

  // ---------- Relative time: "2 mins ago", "1 hour ago", "3 days ago" ----------
  function relTime(iso) {
    const s = Math.max(0, Math.floor((Date.now() - new Date(iso).getTime()) / 1000));
    const unit = (n, w) => `${n} ${w}${n === 1 ? '' : 's'} ago`;
    if (s < 60) return 'just now';
    if (s < 3600) return unit(Math.floor(s / 60), 'min');
    if (s < 86400) return unit(Math.floor(s / 3600), 'hour');
    return unit(Math.floor(s / 86400), 'day');
  }
  document.querySelectorAll('[data-reltime]').forEach((el) => { el.textContent = relTime(el.dataset.reltime); });

  // ---------- Broken image -> grey placeholder (error events don't bubble, so capture) ----------
  document.addEventListener('error', (e) => {
    const img = e.target;
    if (img.tagName === 'IMG' && img.hasAttribute('data-fallback') && !img.src.endsWith('/img/placeholder.svg')) {
      img.src = '/img/placeholder.svg';
    }
  }, true);

  // ---------- Header dropdowns (notifications, account) ----------
  const toggles = document.querySelectorAll('[data-menu-toggle]');
  const closeAll = (except) => toggles.forEach((btn) => {
    if (btn === except) return;
    document.getElementById(btn.dataset.menuToggle).hidden = true;
    btn.setAttribute('aria-expanded', 'false');
  });
  toggles.forEach((btn) => {
    const menu = document.getElementById(btn.dataset.menuToggle);
    btn.addEventListener('click', (e) => {
      e.stopPropagation();
      closeAll(btn);
      menu.hidden = !menu.hidden;
      btn.setAttribute('aria-expanded', String(!menu.hidden));
      if (!menu.hidden && menu.id === 'notif-dropdown') loadNotifications();
    });
    menu.addEventListener('click', (e) => e.stopPropagation());
  });
  document.addEventListener('click', () => closeAll());

  async function loadNotifications() {
    const list = document.getElementById('notif-list');
    try {
      const res = await fetch('/notifications');
      if (res.redirected) { location.href = res.url; return; }
      if (!res.ok) throw new Error();
      const items = await res.json();
      list.replaceChildren();
      if (items.length === 0) list.innerHTML = '<p class="muted">Belum ada notifikasi.</p>';
      items.forEach((n) => {
        const a = document.createElement('a');
        a.className = 'notif-item';
        a.href = `/Products/Details/${n.productId}#comments`;
        a.innerHTML = '<div class="notif-head"><strong></strong><span class="muted"></span></div><p class="notif-msg"></p>';
        a.querySelector('strong').textContent = n.senderName;
        a.querySelector('span').textContent = relTime(n.createdAt);
        a.querySelector('p').textContent = n.message;
        list.appendChild(a);
      });
    } catch {
      list.innerHTML = '<p class="field-error">Gagal memuat notifikasi.</p>';
    }
  }

  // ---------- Inline form validation ----------
  // Reads the data-val-* attributes ASP.NET generates from the DataAnnotations of the page model,
  // so client rules and messages match the server-side ones.
  function fileError(el) {
    const d = el.dataset;
    const files = [...el.files];
    const total = files.length + (d.filesExisting ? document.querySelectorAll(d.filesExisting).length : 0);
    if ((d.filesMin && total < +d.filesMin) || (d.filesMax && total > +d.filesMax)) {
      return d.filesMin ? `Jumlah foto minimal ${d.filesMin} dan maksimal ${d.filesMax}` : `Maksimal ${d.filesMax} foto`;
    }
    if (files.some((f) => !/\.(jpe?g|png)$/i.test(f.name))) return 'Format foto hanya boleh JPG, JPEG, atau PNG';
    if (d.filesMaxBytes && files.some((f) => f.size > +d.filesMaxBytes)) return `Ukuran foto maksimal ${+d.filesMaxBytes / 1048576}MB`;
    return '';
  }

  function fieldError(el) {
    if (el.type === 'file') return fileError(el);
    if (el.hasAttribute('data-trim')) el.value = el.value.trim();
    const d = el.dataset;
    const v = el.value;
    if (d.valRequired !== undefined && v.trim() === '') return d.valRequired;
    if (v === '') return '';
    if (d.valRegexPattern && !new RegExp(`^(?:${d.valRegexPattern})$`).test(v)) return d.valRegex;
    if (d.valRangeMin && !(Number(v) >= Number(d.valRangeMin))) return d.valRange;
    if ((d.valLengthMax && v.length > +d.valLengthMax) || (d.valLengthMin && v.length < +d.valLengthMin)) return d.valLength;
    if (d.valEqualtoOther) {
      const other = el.form.elements[el.name.replace(/[^.]*$/, '') + d.valEqualtoOther.replace('*.', '')];
      if (other && other.value !== v) return d.valEqualto;
    }
    if (d.minAge) {
      const birth = new Date(`${v}T00:00:00`);
      const limit = new Date();
      limit.setFullYear(limit.getFullYear() - +d.minAge);
      if (birth > new Date()) return 'Tanggal lahir tidak boleh di masa depan';
      if (birth > limit) return `Umur minimal ${d.minAge} tahun`;
    }
    return '';
  }

  function showFieldError(el, msg) {
    const span = el.form.querySelector(`[data-valmsg-for="${el.name}"]`);
    if (span) span.textContent = msg;
    el.classList.toggle('invalid', !!msg);
  }

  document.querySelectorAll('form[data-validate]').forEach((form) => {
    const fields = () => [...form.elements].filter((el) => el.name && !el.disabled && el.type !== 'hidden' && el.tagName !== 'BUTTON');
    form.addEventListener('submit', (e) => {
      let first = null;
      fields().forEach((el) => {
        const msg = fieldError(el);
        showFieldError(el, msg);
        if (msg && !first) first = el;
      });
      if (first) {
        e.preventDefault();
        first.focus();
        return;
      }
      const btn = form.querySelector('[data-busy-text]');
      if (btn) { btn.disabled = true; btn.textContent = btn.dataset.busyText; }
    });
    fields().forEach((el) => el.addEventListener(el.type === 'file' ? 'change' : 'input', () => {
      showFieldError(el, el.type === 'file' ? fileError(el) : '');
    }));
  });

  document.querySelectorAll('[data-digits-only]').forEach((el) => {
    el.addEventListener('input', () => { el.value = el.value.replace(/\D/g, ''); });
  });

  document.querySelectorAll('form[data-confirm]').forEach((form) => {
    form.addEventListener('submit', (e) => { if (!confirm(form.dataset.confirm)) e.preventDefault(); });
  });

  // ---------- Dashboard: search & pagination reload only that section's grid ----------
  document.querySelectorAll('[data-listing-section]').forEach((section) => {
    const container = section.querySelector('[data-grid-container]');
    const form = section.querySelector('[data-search-form]');
    async function load(page) {
      const q = new URLSearchParams({ handler: 'Items', section: section.dataset.listingSection, p: page, search: form.search.value });
      container.classList.add('loading');
      try {
        const res = await fetch(`/Dashboard?${q}`);
        if (res.redirected) { location.href = res.url; return; }
        if (!res.ok) throw new Error();
        container.innerHTML = await res.text();
      } catch {
        showToast('Gagal memuat data, silakan coba lagi', 'error');
      } finally {
        container.classList.remove('loading');
      }
    }
    form.addEventListener('submit', (e) => { e.preventDefault(); load(1); });
    form.search.addEventListener('search', () => { if (form.search.value === '') load(1); }); // clear (x) button
    container.addEventListener('click', (e) => {
      const btn = e.target.closest('button[data-page]');
      if (btn && !btn.disabled) load(+btn.dataset.page);
    });
  });

  // ---------- Product detail gallery ----------
  document.querySelectorAll('[data-gallery]').forEach((gallery) => {
    const main = gallery.querySelector('[data-gallery-main]');
    gallery.querySelectorAll('[data-gallery-thumb]').forEach((thumb) => {
      thumb.addEventListener('click', () => {
        main.src = thumb.querySelector('img').src;
        gallery.querySelectorAll('[data-gallery-thumb]').forEach((t) => t.classList.toggle('active', t === thumb));
      });
    });
  });

  // ---------- Edit product: remove existing photos, preview newly chosen ones ----------
  document.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-photo-remove]');
    if (btn) btn.closest('[data-photo-item]').remove();
  });
  document.querySelectorAll('input[type=file][data-preview]').forEach((input) => {
    const box = document.querySelector(input.dataset.preview);
    input.addEventListener('change', () => {
      box.querySelectorAll('.photo-new').forEach((el) => el.remove());
      [...input.files].forEach((f) => {
        const div = document.createElement('div');
        div.className = 'photo-item photo-new';
        div.innerHTML = '<img alt="New photo" /><span class="photo-tag">New</span>';
        div.querySelector('img').src = URL.createObjectURL(f);
        box.insertBefore(div, box.querySelector('.photo-add'));
      });
    });
  });

  // ---------- Profile photo preview ----------
  document.querySelectorAll('input[type=file][data-preview-img]').forEach((input) => {
    input.addEventListener('change', () => {
      if (input.files[0] && !fileError(input)) document.querySelector(input.dataset.previewImg).src = URL.createObjectURL(input.files[0]);
    });
  });
})();
