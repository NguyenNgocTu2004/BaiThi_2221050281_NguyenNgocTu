let page = 1;
let timer;

const token = () => document.querySelector('input[name="__RequestVerificationToken"]').value;

async function loadStudents() {
    const params = new URLSearchParams({
        q: document.querySelector('#searchInput').value,
        khoaId: document.querySelector('#khoaFilter').value,
        nganhId: document.querySelector('#nganhFilter').value,
        lopId: document.querySelector('#lopFilter').value,
        page,
        pageSize: document.querySelector('#pageSize').value
    });
    const res = await fetch('/Students/Search?' + params);
    if (!res.ok) return;
    const data = await res.json();
    document.querySelector('#studentRows').innerHTML = data.items.map(x => `
        <tr><td>${x.maSinhVien}</td><td>${x.hoTen}</td><td>${x.lop}</td><td>${x.khoa}</td>
        <td><span class="badge bg-info">${x.trangThaiHocTap}</span></td>
        <td class="text-end"><button class="btn btn-sm btn-outline-primary" onclick="editStudent(${x.id})">Sua</button>
        <button class="btn btn-sm btn-outline-danger" onclick="deleteStudent(${x.id})">Xoa</button></td></tr>`).join('');
    let html = '';
    for (let i = 1; i <= data.pages; i++) html += `<button class="btn btn-sm ${i === data.page ? 'btn-primary' : 'btn-outline-primary'} me-1" onclick="goPage(${i})">${i}</button>`;
    document.querySelector('#pagination').innerHTML = html;
}

function goPage(p) { page = p; loadStudents(); }

document.querySelector('#searchInput').addEventListener('input', () => { clearTimeout(timer); timer = setTimeout(() => { page = 1; loadStudents(); }, 300); });
['khoaFilter','nganhFilter','lopFilter','pageSize'].forEach(id => document.getElementById(id).addEventListener('change', () => { page = 1; loadStudents(); }));

document.querySelector('#khoaFilter').addEventListener('change', async function () {
    document.querySelector('#nganhFilter').innerHTML = '<option value="">-- Tat ca nganh --</option>';
    document.querySelector('#lopFilter').innerHTML = '<option value="">-- Tat ca lop --</option>';
    if (!this.value) return;
    const res = await fetch('/Students/NgànhByKhoa?khoaId=' + this.value);
    const items = await res.json();
    document.querySelector('#nganhFilter').insertAdjacentHTML('beforeend', items.map(x => `<option value="${x.id}">${x.tenNganh}</option>`).join(''));
});

document.querySelector('#nganhFilter').addEventListener('change', async function () {
    document.querySelector('#lopFilter').innerHTML = '<option value="">-- Tat ca lop --</option>';
    if (!this.value) return;
    const res = await fetch('/Students/LopByNganh?nganhId=' + this.value);
    const items = await res.json();
    document.querySelector('#lopFilter').insertAdjacentHTML('beforeend', items.map(x => `<option value="${x.id}">${x.tenLop}</option>`).join(''));
});

function openStudent() {
    document.querySelector('#studentForm').reset();
    document.querySelector('#Id').value = '';
    document.querySelector('#formError').textContent = '';
}

async function editStudent(id) {
    const res = await fetch('/Students/GetById?id=' + id);
    if (!res.ok) return;
    const x = await res.json();
    document.querySelector('#Id').value = x.id;
    document.querySelector('#MaSinhVien').value = x.maSinhVien;
    document.querySelector('#HoTen').value = x.hoTen;
    document.querySelector('#Email').value = x.email || '';
    document.querySelector('#DienThoai').value = x.dienThoai || '';
    document.querySelector('#KhoaHoc').value = x.khoaHoc || '';
    document.querySelector('#GioiTinh').value = x.gioiTinh || 'Nam';
    document.querySelector('#TrangThaiHocTap').value = x.trangThaiHocTap;
    document.querySelector('#LopHocId').value = x.lopHocId;
    if (x.ngaySinh) document.querySelector('#NgaySinh').value = x.ngaySinh.substring(0,10);
    bootstrap.Modal.getOrCreateInstance(document.querySelector('#studentModal')).show();
}

async function deleteStudent(id) {
    if (!confirm('Xoa sinh vien nay?')) return;
    const res = await fetch('/Students/Delete', { method:'POST', headers:{'Content-Type':'application/json','RequestVerificationToken':token()}, body: JSON.stringify(id) });
    const data = await res.json();
    alert(data.message);
    if (res.ok) loadStudents();
}

document.querySelector('#studentForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    const model = {
        id: Number(document.querySelector('#Id').value || 0),
        maSinhVien: document.querySelector('#MaSinhVien').value,
        hoTen: document.querySelector('#HoTen').value,
        email: document.querySelector('#Email').value,
        dienThoai: document.querySelector('#DienThoai').value,
        khoaHoc: document.querySelector('#KhoaHoc').value,
        ngaySinh: document.querySelector('#NgaySinh').value || null,
        gioiTinh: document.querySelector('#GioiTinh').value,
        trangThaiHocTap: document.querySelector('#TrangThaiHocTap').value,
        lopHocId: Number(document.querySelector('#LopHocId').value)
    };
    const res = await fetch('/Students/Save', {
        method:'POST',
        headers:{'Content-Type':'application/json','RequestVerificationToken':token()},
        body:JSON.stringify(model)
    });
    const data = await res.json();
    if (!res.ok) { document.querySelector('#formError').textContent = data.message || 'Khong the luu du lieu.'; return; }
    bootstrap.Modal.getOrCreateInstance(document.querySelector('#studentModal')).hide();
    loadStudents();
});

loadStudents();
