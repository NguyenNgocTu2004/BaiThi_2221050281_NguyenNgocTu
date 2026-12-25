let examPage = 1, activeExamId = 0, studentTimer;
const ex = window.escapeHtml;
const examModal = () => bootstrap.Modal.getOrCreateInstance(document.querySelector('#examModal'));

async function loadExams() {
    const rows = document.querySelector('#examRows'); rows.innerHTML = '<tr><td colspan="8" class="text-center">Đang tải...</td></tr>';
    try {
        const p = new URLSearchParams({ q:document.querySelector('#examQ').value, certificateId:document.querySelector('#examCertFilter').value, status:document.querySelector('#examStatusFilter').value, page:examPage, pageSize:document.querySelector('#examPageSize').value });
        const data = await requestJson('/Exams/Search?' + p);
        rows.innerHTML = data.items.map(x => `<tr><td>${ex(x.maKyThi)}</td><td>${ex(displayUiText(x.tenKyThi))}</td><td>${ex(x.certificate)}</td><td>${new Date(x.ngayThi).toLocaleDateString('vi-VN')}</td><td>${ex(x.diaDiem)}</td><td>${x.participants}</td><td>${ex(displayUiText(x.trangThai))}</td><td><button class="btn btn-sm btn-outline-secondary" onclick="examDetails(${x.id})">Xem chi tiết</button> <button class="btn btn-sm btn-outline-primary" onclick="examEdit(${x.id})">Chỉnh sửa</button> <button class="btn btn-sm btn-outline-info" onclick="participantsOpen(${x.id})">Thí sinh</button> <button class="btn btn-sm btn-outline-danger" onclick="examDelete(${x.id})">Xóa</button></td></tr>`).join('') || '<tr><td colspan="8" class="text-center">Không có dữ liệu phù hợp.</td></tr>';
        paginationButtons(document.querySelector('#examPages'), data.page, data.pages, p => { examPage=p; loadExams(); });
    } catch (error) { rows.innerHTML = `<tr><td colspan="8" class="text-danger">${ex(error.message)}</td></tr>`; }
}
function examNew() { document.querySelector('#examForm').reset(); document.querySelector('#examId').value=''; document.querySelector('#examError').textContent=''; syncExamLanguage(); examModal().show(); }
function syncExamLanguage() { const selected=document.querySelector('#examCertificate').selectedOptions[0]; if(selected?.dataset.language) document.querySelector('#examLanguage').value=selected.dataset.language; }
document.querySelector('#examCertificate').addEventListener('change', syncExamLanguage);
async function examDetails(id) {
    try {
        const x=await requestJson('/Exams/Get?id='+id);
        showToast(`${x.maKyThi} · ${displayUiText(x.tenKyThi)} · ${x.ngayThi?.substring(0,10)} · ${x.diaDiem||'Chưa có địa điểm'} · ${x.donViToChuc||'Chưa có đơn vị tổ chức'} · ${x.participants} thí sinh · ${displayUiText(x.trangThai)}.`);
    } catch(error) { showToast(error.message,true); }
}
async function examEdit(id) {
    try {
        const x=await requestJson('/Exams/Get?id='+id);
        for(const [id,value] of Object.entries({examId:x.id,examCode:x.maKyThi,examName:x.tenKyThi,examCertificate:x.chungChiId,examLanguage:x.ngoaiNguId,examDate:x.ngayThi?.substring(0,10),examDeadline:x.hanDangKy?.substring(0,10),examStatus:x.trangThai,examPlace:x.diaDiem,examOrganizer:x.donViToChuc,examNotes:x.ghiChu})) document.querySelector('#'+id).value=value ?? '';
        document.querySelector('#examError').textContent=''; examModal().show();
    } catch(error) { showToast(error.message,true); }
}
async function examDelete(id) {
    if(!confirm('Bạn có chắc chắn muốn xóa kỳ thi này?')) return;
    try { const x=await requestJson('/Exams/Delete?id='+id,{method:'POST',headers:{'RequestVerificationToken':antiForgeryToken()}}); showToast(x.message); loadExams(); }
    catch(error) { showToast(error.message,true); }
}
document.querySelector('#examForm').addEventListener('submit',async event=>{
    event.preventDefault();
    const model={id:Number(document.querySelector('#examId').value||0),maKyThi:document.querySelector('#examCode').value.trim(),tenKyThi:document.querySelector('#examName').value.trim(),chungChiId:Number(document.querySelector('#examCertificate').value),ngoaiNguId:Number(document.querySelector('#examLanguage').value),ngayThi:document.querySelector('#examDate').value,hanDangKy:document.querySelector('#examDeadline').value||null,diaDiem:document.querySelector('#examPlace').value,donViToChuc:document.querySelector('#examOrganizer').value,trangThai:document.querySelector('#examStatus').value,ghiChu:document.querySelector('#examNotes').value};
    try { const x=await requestJson('/Exams/Save',{method:'POST',headers:{'Content-Type':'application/json','RequestVerificationToken':antiForgeryToken()},body:JSON.stringify(model)}); examModal().hide(); showToast(x.message); loadExams(); }
    catch(error) { document.querySelector('#examError').textContent=error.message; }
});
async function participantsOpen(id) {
    activeExamId=id; document.querySelector('#participantTitle').textContent='Danh sách thí sinh'; document.querySelector('#studentSearch').value=''; document.querySelector('#participantError').textContent='';
    try { const exam=await requestJson('/Exams/Get?id='+id); document.querySelector('#participantTitle').textContent='Thí sinh · '+exam.tenKyThi; }
    catch(error) { showToast(error.message,true); return; }
    await loadStudentOptions(); await loadParticipants(); bootstrap.Modal.getOrCreateInstance(document.querySelector('#participantsModal')).show();
}
async function loadStudentOptions() {
    const select=document.querySelector('#studentOptions'); select.innerHTML='<option value="">Đang tải...</option>';
    try {
        const q=new URLSearchParams({q:document.querySelector('#studentSearch').value});
        const items=await requestJson('/Exams/StudentOptions?'+q);
        select.innerHTML=items.map(x=>`<option value="${x.id}">${ex(x.maSinhVien)} · ${ex(x.hoTen)} · ${ex(x.class)}</option>`).join('')||'<option value="">Không tìm thấy sinh viên</option>';
    } catch(error) { select.innerHTML='<option value="">Lỗi tải sinh viên</option>'; document.querySelector('#participantError').textContent=error.message; }
}
async function loadParticipants() {
    const body=document.querySelector('#participantRows'); body.innerHTML='<tr><td colspan="4">Đang tải...</td></tr>';
    try {
        const q=new URLSearchParams({examId:activeExamId});
        const items=await requestJson('/Exams/Students?'+q);
        body.innerHTML=items.map(x=>`<tr><td>${ex(x.maSinhVien)}</td><td>${ex(x.hoTen)}</td><td>${ex(x.class)}</td><td><button class="btn btn-sm btn-outline-danger" onclick="participantRemove(${x.sinhVienId})">Hủy</button></td></tr>`).join('')||'<tr><td colspan="4">Chưa có thí sinh.</td></tr>';
    } catch(error) { body.innerHTML=`<tr><td colspan="4" class="text-danger">${ex(error.message)}</td></tr>`; }
}
document.querySelector('#studentSearch').addEventListener('input',()=>{clearTimeout(studentTimer);studentTimer=setTimeout(()=>{loadStudentOptions();loadParticipants();},250);});
document.querySelector('#addStudent').addEventListener('click',async()=>{
    const studentId=Number(document.querySelector('#studentOptions').value);
    if(!studentId) return;
    try { const x=await requestJson('/Exams/AddStudent',{method:'POST',headers:{'Content-Type':'application/json','RequestVerificationToken':antiForgeryToken()},body:JSON.stringify({examId:activeExamId,studentId})}); showToast(x.message); loadParticipants(); loadExams(); }
    catch(error) { document.querySelector('#participantError').textContent=error.message; }
});
async function participantRemove(studentId) {
    try { const x=await requestJson('/Exams/RemoveStudent',{method:'POST',headers:{'Content-Type':'application/json','RequestVerificationToken':antiForgeryToken()},body:JSON.stringify({examId:activeExamId,studentId})}); showToast(x.message); loadParticipants(); loadExams(); }
    catch(error) { document.querySelector('#participantError').textContent=error.message; }
}
let examSearchTimer;
document.querySelector('#examQ').addEventListener('input',()=>{clearTimeout(examSearchTimer);examSearchTimer=setTimeout(()=>{examPage=1;loadExams();},300);});
['examCertFilter','examStatusFilter','examPageSize'].forEach(id=>document.querySelector('#'+id).addEventListener('change',()=>{examPage=1;loadExams();}));
loadExams();
