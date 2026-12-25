let certPage = 1;
let certTimer;
const e = window.escapeHtml;
const certModal = () => bootstrap.Modal.getOrCreateInstance(document.querySelector('#certModal'));

async function loadCertificates() {
    const rows = document.querySelector('#certRows');
    rows.innerHTML = '<tr><td colspan="9" class="text-center">Đang tải...</td></tr>';
    try {
        const p = new URLSearchParams({ q: document.querySelector('#certQ').value, ngoaiNguId: document.querySelector('#certLanguage').value, page: certPage, pageSize: document.querySelector('#certPageSize').value });
        const data = await requestJson('/Certificates/Search?' + p);
        rows.innerHTML = data.items.map(x => `<tr><td>${e(x.maChungChi)}</td><td>${e(x.tenChungChi)}</td><td>${e(displayUiText(x.ngoaiNgu))}</td><td>${e(displayUiText(x.donViCap))}</td><td>${e(x.thangDiemToiDa)}</td><td>${e(x.diemToiThieu)}</td><td>${x.thoiHanHieuLucNam ? `${x.thoiHanHieuLucNam} năm` : 'Không xác định'}</td><td><span class="badge ${x.isActive ? 'bg-success' : 'bg-secondary'}">${x.isActive ? 'Hoạt động' : 'Ngừng hoạt động'}</span></td><td><button class="btn btn-sm btn-outline-secondary" onclick="certificateDetails(${x.id})">Xem chi tiết</button> <button class="btn btn-sm btn-outline-primary" onclick="certificateEdit(${x.id})">Chỉnh sửa</button> <button class="btn btn-sm btn-outline-danger" onclick="certificateDelete(${x.id})">Xóa</button></td></tr>`).join('') || '<tr><td colspan="9" class="text-center">Không có dữ liệu phù hợp.</td></tr>';
        paginationButtons(document.querySelector('#certPages'), data.page, data.pages, p => { certPage = p; loadCertificates(); });
    } catch (error) { rows.innerHTML = `<tr><td colspan="9" class="text-danger">${e(error.message)}</td></tr>`; }
}
function certificateNew() {
    document.querySelector('#certForm').reset(); document.querySelector('#certId').value = '';
    document.querySelector('#certActive').checked = true; document.querySelector('#certError').textContent = '';
    document.querySelector('#certTitle').textContent = 'Thêm chứng chỉ'; certModal().show();
}
async function certificateEdit(id) {
    try {
        const x = await requestJson('/Certificates/Get?id=' + id);
        document.querySelector('#certId').value = x.id; document.querySelector('#certCode').value = x.maChungChi;
        document.querySelector('#certName').value = x.tenChungChi; document.querySelector('#certLanguageId').value = x.ngoaiNguId;
        document.querySelector('#certIssuer').value = x.donViCap || ''; document.querySelector('#certMax').value = x.thangDiemToiDa;
        document.querySelector('#certMin').value = x.diemToiThieu; document.querySelector('#certValidity').value = x.thoiHanHieuLucNam || '';
        document.querySelector('#certDescription').value = x.moTa || ''; document.querySelector('#certActive').checked = x.isActive;
        document.querySelector('#certError').textContent = ''; document.querySelector('#certTitle').textContent = 'Cập nhật chứng chỉ'; certModal().show();
    } catch (error) { showToast(error.message, true); }
}
async function certificateDetails(id) {
    try {
        const x = await requestJson('/Certificates/Get?id=' + id);
        showToast(`${x.maChungChi} · ${x.tenChungChi} · ${displayUiText(x.donViCap) || 'Chưa khai báo đơn vị cấp'} · Điểm ${x.diemToiThieu}–${x.thangDiemToiDa}.`);
    } catch (error) { showToast(error.message, true); }
}
async function certificateDelete(id) {
    if (!confirm('Bạn có chắc chắn muốn xóa chứng chỉ này?')) return;
    try {
        const x = await requestJson('/Certificates/Delete?id=' + id, { method:'POST', headers:{ 'RequestVerificationToken':antiForgeryToken() } });
        showToast(x.message); loadCertificates();
    } catch (error) { showToast(error.message, true); }
}
document.querySelector('#certForm').addEventListener('submit', async event => {
    event.preventDefault();
    const model = { id:Number(document.querySelector('#certId').value || 0), maChungChi:document.querySelector('#certCode').value.trim(), tenChungChi:document.querySelector('#certName').value.trim(), ngoaiNguId:Number(document.querySelector('#certLanguageId').value), donViCap:document.querySelector('#certIssuer').value, thangDiemToiDa:Number(document.querySelector('#certMax').value), diemToiThieu:Number(document.querySelector('#certMin').value), thoiHanHieuLucNam:document.querySelector('#certValidity').value ? Number(document.querySelector('#certValidity').value) : null, moTa:document.querySelector('#certDescription').value, isActive:document.querySelector('#certActive').checked };
    try {
        const x = await requestJson('/Certificates/Save', { method:'POST', headers:{'Content-Type':'application/json','RequestVerificationToken':antiForgeryToken()}, body:JSON.stringify(model) });
        certModal().hide(); showToast(x.message); loadCertificates();
    } catch (error) { document.querySelector('#certError').textContent = error.message; }
});
document.querySelector('#certQ').addEventListener('input', () => { clearTimeout(certTimer); certTimer = setTimeout(() => { certPage = 1; loadCertificates(); }, 300); });
['certLanguage','certPageSize'].forEach(id => document.querySelector('#' + id).addEventListener('change', () => { certPage = 1; loadCertificates(); }));
loadCertificates();
