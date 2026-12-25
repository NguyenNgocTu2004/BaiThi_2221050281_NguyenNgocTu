// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
window.escapeHtml = function(value) {
    return String(value ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
};
window.displayUiText = function(value) {
    const labels = {
        'Tieng Anh':'Tiếng Anh',
        'Nu':'Nữ',
        'Khac':'Khác',
        'Dang hoc':'Đang học',
        'Bao luu':'Bảo lưu',
        'Tot nghiep':'Tốt nghiệp',
        'Sap dien ra':'Sắp diễn ra',
        'Dang dang ky':'Đang đăng ký',
        'Da ket thuc':'Đã kết thúc',
        'Da huy':'Đã hủy',
        'Da xac minh':'Đã xác minh',
        'Cho xac minh':'Chờ xác minh',
        'Dat':'Đạt',
        'Chua dat':'Chưa đạt',
        'Toan truong':'Toàn trường',
        'Cong nghe thong tin':'Công nghệ thông tin',
        'Ky thuat phan mem':'Kỹ thuật phần mềm',
        'Chuan dau ra KTPM':'Chuẩn đầu ra KTPM',
        'Bo GD&DT':'Bộ GD&ĐT',
        'Nguyen Minh Anh':'Nguyễn Minh Anh',
        'Thi VSTEP dot 1':'Thi VSTEP đợt 1',
        'Thi VSTEP dot 2':'Thi VSTEP đợt 2',
        'Thi TOEIC dot 1':'Thi TOEIC đợt 1',
        'Thi IELTS dot 1':'Thi IELTS đợt 1',
        'Thi tieng Anh chuan dau ra dot 1':'Thi tiếng Anh chuẩn đầu ra đợt 1'
    };
    const text = String(value ?? '');
    return labels[text] || text;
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

const quickSearch = document.querySelector('#quickSearch');
const quickSearchTarget = document.querySelector('#searchInput, #certQ, #examQ, #resultSearch, #lookupCode, #standardQ');
if (quickSearch && quickSearchTarget) {
    quickSearch.addEventListener('input', () => {
        quickSearchTarget.value = quickSearch.value;
        quickSearchTarget.dispatchEvent(new Event('input', { bubbles: true }));
    });
} else if (quickSearch) {
    quickSearch.closest('.quick-search')?.classList.add('d-none');
}

document.addEventListener('invalid', event => {
    const input = event.target;
    if (!(input instanceof HTMLInputElement || input instanceof HTMLSelectElement || input instanceof HTMLTextAreaElement)) return;
    if (input.validity.valueMissing) input.setCustomValidity('Vui lòng nhập đầy đủ thông tin.');
    else if (input.validity.typeMismatch) input.setCustomValidity('Vui lòng nhập đúng định dạng.');
    else if (input.validity.rangeUnderflow || input.validity.rangeOverflow) input.setCustomValidity('Giá trị nằm ngoài phạm vi cho phép.');
    else if (input.validity.badInput) input.setCustomValidity('Dữ liệu không hợp lệ.');
}, true);
document.addEventListener('input', event => {
    if (event.target instanceof HTMLInputElement || event.target instanceof HTMLSelectElement || event.target instanceof HTMLTextAreaElement) {
        event.target.setCustomValidity('');
    }
});
