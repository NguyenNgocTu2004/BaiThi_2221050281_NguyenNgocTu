// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
window.escapeHtml = function(value) {
    return String(value ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
};
window.showToast = function(message, isError = false) {
    const toast = document.querySelector('#appToast');
    if (!toast) { window.alert(message); return; }
    document.querySelector('#appToastBody').textContent = message;
    toast.classList.toggle('text-bg-danger', isError);
    toast.classList.toggle('text-bg-success', !isError);
    bootstrap.Toast.getOrCreateInstance(toast).show();
};
window.antiForgeryToken = function() {
    return document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? '';
};
window.requestJson = async function(url, options = {}) {
    const response = await fetch(url, {
        ...options,
        headers: { Accept: 'application/json', ...(options.headers || {}) }
    });
    const type = response.headers.get('content-type') || '';
    const body = type.includes('application/json') ? await response.json() : null;
    if (response.status === 401) throw new Error('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.');
    if (response.status === 403) throw new Error('Bạn không có quyền thực hiện thao tác này.');
    if (!response.ok) throw new Error(body?.message || `Yêu cầu thất bại (HTTP ${response.status}).`);
    if (body === null) throw new Error('Máy chủ trả về dữ liệu không hợp lệ.');
    return body;
};
window.paginationButtons = function(container, current, total, onPage) {
    container.innerHTML = '';
    for (let p = 1; p <= total; p++) {
        const button = document.createElement('button');
        button.className = `btn btn-sm ${p === current ? 'btn-primary' : 'btn-outline-primary'} me-1`;
        button.textContent = p;
        button.addEventListener('click', () => onPage(p));
        container.appendChild(button);
    }
};
