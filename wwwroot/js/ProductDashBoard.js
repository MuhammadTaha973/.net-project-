const allProducts = @Html.Raw(
    System.Text.Json.JsonSerializer.Serialize(
        Model.Select(p => new {
            p.ProductId,
            p.Title,
            p.Rating,
            p.Price,
            p.Genre,
            p.Genreid,
            p.Stock,
            avilability = p.Stock > 0   // computed property
        })
    )
);

/* ── State ── */
let selectedProduct = null;  // currently highlighted product
let kbIndex = -1;    // keyboard nav index
const order = [];    // [{ product, qty }]

/* ── DOM refs ── */
const searchEl = document.getElementById('productSearch');
const suggestEl = document.getElementById('suggestions');
const btnAdd = document.getElementById('btnAdd');
const stockHintEl = document.getElementById('stockHint');
const hintDot = document.getElementById('hintDot');
const hintText = document.getElementById('hintText');

/* ═══════════════════════════════════════
   SEARCH & DROPDOWN
═══════════════════════════════════════ */
function onSearchInput() {
    const q = searchEl.value.trim().toLowerCase();
    selectedProduct = null;
    kbIndex = -1;
    btnAdd.disabled = true;
    hideHint();

    if (!q) { closeDropdown(); return; }

    const hits = allProducts.filter(p => p.Title.toLowerCase().includes(q));

    if (!hits.length) {
        suggestEl.innerHTML = `<div class="no-results">No products match "${searchEl.value}"</div>`;
    } else {
        suggestEl.innerHTML = hits.map(p => {
            const sc = p.Stock === 0 ? 'stock-out' : p.Stock <= 5 ? 'stock-low' : 'stock-ok';
            const sl = p.Stock === 0 ? 'Out of stock' : `${p.Stock} in stock`;
            const out = !p.avilability ? 'out' : '';
            return `
          <div class="sug-item ${out}" data-id="${p.ProductId}"
               onclick="${p.avilability ? `pickProduct(${p.ProductId})` : ''}">
            <div class="sug-left">
              <span class="sug-title">${boldMatch(p.Title, q)}</span>
              <span class="sug-meta">
                ${p.Genre} &nbsp;·&nbsp;
                <span class="${sc}">${sl}</span>
                ${p.Rating ? '&nbsp;·&nbsp;<span style="color:var(--danger)">18+</span>' : ''}
              </span>
            </div>
            <span class="sug-price">$${Number(p.Price).toFixed(2)}</span>
          </div>`;
        }).join('');
    }

    suggestEl.classList.add('open');
}

function boldMatch(title, q) {
    const i = title.toLowerCase().indexOf(q);
    if (i < 0) return title;
    return title.slice(0, i)
        + `<strong style="color:var(--accent)">${title.slice(i, i + q.length)}</strong>`
        + title.slice(i + q.length);
}

function pickProduct(id) {
    selectedProduct = allProducts.find(p => p.ProductId === id);
    if (!selectedProduct) return;
    searchEl.value = selectedProduct.Title;
    btnAdd.disabled = false;
    closeDropdown();
    showHint(selectedProduct);
}

/* ── Stock hint ── */
function showHint(p) {
    const isOut = p.Stock === 0;
    const isLow = p.Stock > 0 && p.Stock <= 5;
    const color = isOut ? 'var(--danger)' : isLow ? 'var(--yellow)' : 'var(--accent2)';
    hintDot.style.background = color;
    hintDot.style.boxShadow = isOut ? 'none' : `0 0 5px ${color}`;
    hintText.style.color = color;
    hintText.textContent = isOut
        ? 'Out of stock — cannot be added'
        : `${p.Stock} unit${p.Stock !== 1 ? 's' : ''} currently available`;
    stockHintEl.classList.add('show');

    /* Auto-append hidden input for this product immediately on selection */
    syncHiddenInputs();
}

function hideHint() { stockHintEl.classList.remove('show'); }

/* ── Keyboard navigation ── */
function onSearchKey(e) {
    const rows = [...suggestEl.querySelectorAll('.sug-item:not(.out)')];
    if (e.key === 'ArrowDown') {
        e.preventDefault();
        kbIndex = Math.min(kbIndex + 1, rows.length - 1);
        applyKbHighlight(rows);
    } else if (e.key === 'ArrowUp') {
        e.preventDefault();
        kbIndex = Math.max(kbIndex - 1, 0);
        applyKbHighlight(rows);
    } else if (e.key === 'Enter') {
        e.preventDefault();
        if (kbIndex >= 0 && rows[kbIndex]) rows[kbIndex].click();
        else if (selectedProduct) addItem();
    } else if (e.key === 'Escape') {
        closeDropdown();
    }
}

function applyKbHighlight(rows) {
    rows.forEach((r, i) => r.classList.toggle('kb-active', i === kbIndex));
    if (rows[kbIndex]) {
        const id = parseInt(rows[kbIndex].dataset.id);
        selectedProduct = allProducts.find(p => p.ProductId === id) || null;
        if (selectedProduct) showHint(selectedProduct);
        btnAdd.disabled = !selectedProduct;
    }
}

function closeDropdown() {
    suggestEl.classList.remove('open');
    kbIndex = -1;
}

document.addEventListener('click', e => {
    if (!e.target.closest('.field')) closeDropdown();
});

/* ═══════════════════════════════════════
   ADD ITEM
═══════════════════════════════════════ */
function addItem() {
    if (!selectedProduct || !selectedProduct.avilability) return;

    const existing = order.find(o => o.product.ProductId === selectedProduct.ProductId);
    if (existing) {
        if (existing.qty < existing.product.Stock) existing.qty++;
    } else {
        order.push({ product: selectedProduct, qty: 1 });
    }

    renderOrder();
    searchEl.value = '';
    selectedProduct = null;
    btnAdd.disabled = true;
    hideHint();
    searchEl.focus();
}

/* ═══════════════════════════════════════
   STEPPER — +/- buttons
═══════════════════════════════════════ */
function stepQty(productId, delta) {
    const item = order.find(o => o.product.ProductId === productId);
    if (!item) return;
    const next = item.qty + delta;
    if (next <= 0) { removeItem(productId); return; }
    if (next > item.product.Stock) return;
    item.qty = next;
    /* Update just this input + subtotal without full re-render */
    const row = document.querySelector(`tr[data-pid="${productId}"]`);
    if (row) {
        row.querySelector('.s-qty').value = next;
        row.querySelector('.td-subtotal .sub-val').textContent = (item.product.Price * next).toFixed(2);
    }
    syncHiddenInputs();
    recalcTotal();
}

/* ── Manual qty input ── */
function onQtyChange(productId, inputEl) {
    const item = order.find(o => o.product.ProductId === productId);
    if (!item) return;
    let v = parseInt(inputEl.value);
    if (isNaN(v) || v < 1) v = 1;
    if (v > item.product.Stock) v = item.product.Stock;
    item.qty = v;
    inputEl.value = v;
    const row = document.querySelector(`tr[data-pid="${productId}"]`);
    if (row) row.querySelector('.td-subtotal .sub-val').textContent = (item.product.Price * v).toFixed(2);
    syncHiddenInputs();
    recalcTotal();
}

function removeItem(productId) {
    const idx = order.findIndex(o => o.product.ProductId === productId);
    if (idx > -1) order.splice(idx, 1);
    renderOrder();
}

/* ═══════════════════════════════════════
   RENDER ORDER TABLE
═══════════════════════════════════════ */
function renderOrder() {
    const tbody = document.getElementById('orderBody');
    const badge = document.getElementById('countBadge');
    const btnPurchase = document.getElementById('btnPurchase');

    tbody.innerHTML = '';

    if (!order.length) {
        tbody.innerHTML = `
        <tr><td colspan="6">
          <div class="empty-state">
            <svg width="38" height="38" viewBox="0 0 38 38" fill="none">
              <rect x="2" y="2" width="34" height="34" rx="7" stroke="#6b6b80" stroke-width="1.5"/>
              <path d="M19 11v16M11 19h16" stroke="#6b6b80" stroke-width="1.5" stroke-linecap="round"/>
            </svg>
            <div>No items yet — search and add products above.</div>
          </div>
        </td></tr>`;
        badge.textContent = '0 items';
        btnPurchase.disabled = true;
        document.getElementById('totalAmt').textContent = '0.00';
        document.getElementById('hiddenInputs').innerHTML = '';
        return;
    }

    let totalQty = 0;
    order.forEach(o => {
        const p = o.product;
        const sub = (p.Price * o.qty).toFixed(2);
        totalQty += o.qty;

        const tr = document.createElement('tr');
        tr.dataset.pid = p.ProductId;
        tr.innerHTML = `
        <td class="td-title">${p.Title}</td>
        <td class="hide-sm">
          ${p.Rating
                ? `<span class="badge badge-18">18+</span>`
                : `<span class="badge badge-all">All Ages</span>`}
        </td>
        <td class="hide-sm"><span class="genre-chip">${p.Genre}</span></td>
        <td>$${Number(p.Price).toFixed(2)}</td>
        <td>
          <div class="stepper">
            <button type="button" class="s-btn" onclick="stepQty(${p.ProductId},-1)">−</button>
            <input  type="number" class="s-qty"
                    value="${o.qty}" min="1" max="${p.Stock}"
                    oninput="onQtyChange(${p.ProductId},this)"
                    onchange="onQtyChange(${p.ProductId},this)" />
            <button type="button" class="s-btn" onclick="stepQty(${p.ProductId},+1)">+</button>
          </div>
        </td>
        <td class="td-subtotal">
          $<span class="sub-val">${sub}</span>
          <button type="button" class="btn-remove" title="Remove"
                  onclick="removeItem(${p.ProductId})">
            <svg width="11" height="11" viewBox="0 0 11 11" fill="none">
              <path d="M1 1l9 9M10 1L1 10" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/>
            </svg>
          </button>
        </td>`;
        tbody.appendChild(tr);
    });

    badge.textContent = `${totalQty} item${totalQty !== 1 ? 's' : ''}`;
    btnPurchase.disabled = false;
    syncHiddenInputs();
    recalcTotal();
}

/* ═══════════════════════════════════════
   HIDDEN INPUTS
   Names match ProductDashboard fields.
   Appended/replaced every time order changes.
═══════════════════════════════════════ */
function syncHiddenInputs() {
    document.getElementById('hiddenInputs').innerHTML =
        order.map((o, i) => `
        <input type="hidden" name="items[${i}].ProductId" value="${o.product.ProductId}" />
        <input type="hidden" name="items[${i}].Title"     value="${o.product.Title}" />
        <input type="hidden" name="items[${i}].Rating"    value="${o.product.Rating}" />
        <input type="hidden" name="items[${i}].Price"     value="${o.product.Price}" />
        <input type="hidden" name="items[${i}].Genre"     value="${o.product.Genre}" />
        <input type="hidden" name="items[${i}].Genreid"   value="${o.product.Genreid}" />
        <input type="hidden" name="items[${i}].Stock"     value="${o.product.Stock}" />
        <input type="hidden" name="items[${i}].Quantity"  value="${o.qty}" />`
        ).join('');
}

/* ═══════════════════════════════════════
   TOTAL
═══════════════════════════════════════ */
function recalcTotal() {
    const t = order.reduce((s, o) => s + o.product.Price * o.qty, 0);
    document.getElementById('totalAmt').textContent = t.toFixed(2);
}