let page = 1;
let timer;
const escape = window.escapeHtml;
const showStatus = window.displayUiText;

async function loadStudents() {
    const rows = document.querySelector('#studentRows');
    rows.innerHTML = '<tr><td colspan="7" class="text-center">Đang tải...</td></tr>';
    const params = new URLSearchParams({
        q: document.querySelector('#searchInput').value,
        khoaId: document.querySelector('#khoaFilter').value,
        nganhId: document.querySelector('#nganhFilter').value,
        lopId: document.querySelector('#lopFilter').value,
        page,
        pageSize: document.querySelector('#pageSize').value
    });
    try {
        const data = await requestJson('/Students/Search?' + params);
        rows.innerHTML = data.items.map(x => `
            <tr><td>${escape(x.maSinhVien)}</td><td>${escape(showStatus(x.hoTen))}</td><td>${escape(x.lop)}</td>
            <td>${escape(showStatus(x.nganh))}</td><td>${escape(showStatus(x.khoa))}</td>
            <td><span class="badge bg-info">${escape(showStatus(x.trangThaiHocTap))}</span></td>
            <td class="text-end"><button class="btn btn-sm btn-outline-primary" onclick="editStudent(${x.id})">Chỉnh sửa</button>
            <button class="btn btn-sm btn-outline-danger" onclick="deleteStudent(${x.id})">Xóa</button></td></tr>`).join('') ||
            '<tr><td colspan="7" class="text-center">Không tìm thấy dữ liệu phù hợp.</td></tr>';
        paginationButtons(document.querySelector('#pagination'), data.page, data.pages, goPage);
    } catch (error) {
        rows.innerHTML = `<tr><td colspan="7" class="text-center text-danger">${escape(error.message)}</td></tr>`;
    }
}

function goPage(value) {
    page = value;
    loadStudents();
}

document.querySelector('#searchInput').addEventListener('input', () => {
    clearTimeout(timer);
    timer = setTimeout(() => { page = 1; loadStudents(); }, 300);
});
['khoaFilter', 'nganhFilter', 'lopFilter', 'pageSize'].forEach(id =>
    document.getElementById(id).addEventListener('change', () => { page = 1; loadStudents(); }));

document.querySelector('#khoaFilter').addEventListener('change', async function () {
    const majors = document.querySelector('#nganhFilter');
    const classes = document.querySelector('#lopFilter');
    majors.innerHTML = '<option value="">-- Tất cả ngành --</option>';
    classes.innerHTML = '<option value="">-- Tất cả lớp --</option>';
    if (!this.value) return;
    try {
        const items = await requestJson('/Students/NgànhByKhoa?khoaId=' + encodeURIComponent(this.value));
        majors.insertAdjacentHTML('beforeend', items.map(x => `<option value="${x.id}">${escape(showStatus(x.tenNganh))}</option>`).join(''));
    } catch (error) {
        showToast(error.message, true);
    }
});

document.querySelector('#nganhFilter').addEventListener('change', async function () {
    const classes = document.querySelector('#lopFilter');
    classes.innerHTML = '<option value="">-- Tất cả lớp --</option>';
    if (!this.value) return;
    try {
        const items = await requestJson('/Students/LopByNganh?nganhId=' + encodeURIComponent(this.value));
        classes.insertAdjacentHTML('beforeend', items.map(x => `<option value="${x.id}">${escape(x.tenLop)}</option>`).join(''));
    } catch (error) {
        showToast(error.message, true);
    }
});

function openStudent() {
    document.querySelector('#studentForm').reset();
    document.querySelector('#Id').value = '';
    document.querySelector('#formError').textContent = '';
}

async function editStudent(id) {
    try {
        const x = await requestJson('/Students/GetById?id=' + encodeURIComponent(id));
        if (!x) throw new Error('Không tìm thấy sinh viên.');
        document.querySelector('#Id').value = x.id;
        document.querySelector('#MaSinhVien').value = x.maSinhVien;
        document.querySelector('#HoTen').value = x.hoTen;
        document.querySelector('#Email').value = x.email || '';
        document.querySelector('#DienThoai').value = x.dienThoai || '';
        document.querySelector('#KhoaHoc').value = x.khoaHoc || '';
        const genderValue = { 'Nữ': 'Nu', 'Khác': 'Khac' }[x.gioiTinh] || x.gioiTinh || 'Nam';
        const studyStatusValue = { 'Đang học': 'Dang hoc', 'Bảo lưu': 'Bao luu', 'Tốt nghiệp': 'Tot nghiep' }[x.trangThaiHocTap] || x.trangThaiHocTap;
        document.querySelector('#GioiTinh').value = genderValue;
        document.querySelector('#TrangThaiHocTap').value = studyStatusValue;
        document.querySelector('#LopHocId').value = x.lopHocId;
        if (x.ngaySinh) document.querySelector('#NgaySinh').value = x.ngaySinh.substring(0, 10);
        bootstrap.Modal.getOrCreateInstance(document.querySelector('#studentModal')).show();
    } catch (error) {
        showToast(error.message, true);
    }
}

async function deleteStudent(id) {
    if (!confirm('Bạn có chắc chắn muốn xóa sinh viên này?')) return;
    try {
        const data = await requestJson('/Students/Delete', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': antiForgeryToken() },
            body: JSON.stringify(Number(id))
        });
        showToast(data.message);
        loadStudents();
    } catch (error) {
        showToast(error.message, true);
    }
}

document.querySelector('#studentForm').addEventListener('submit', async function (event) {
    event.preventDefault();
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
    try {
        const data = await requestJson('/Students/Save', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': antiForgeryToken() },
            body: JSON.stringify(model)
        });
        bootstrap.Modal.getOrCreateInstance(document.querySelector('#studentModal')).hide();
        showToast(data.message);
        loadStudents();
    } catch (error) {
        document.querySelector('#formError').textContent = error.message;
    }
});

loadStudents();
