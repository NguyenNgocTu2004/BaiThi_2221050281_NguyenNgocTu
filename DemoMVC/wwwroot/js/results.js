let resultPage=1,resultTimer;
const re=window.escapeHtml;
const resultModal=()=>bootstrap.Modal.getOrCreateInstance(document.querySelector('#resultModal'));

async function loadResults(){
 const rows=document.querySelector('#resultRows');rows.innerHTML='<tr><td colspan="13" class="text-center">Đang tải...</td></tr>';
 try{
  const p=new URLSearchParams({q:document.querySelector('#resultSearch').value,kyThiId:document.querySelector('#examFilter').value,chungChiId:document.querySelector('#certFilter').value,ketLuan:document.querySelector('#statusFilter').value,page:resultPage,pageSize:document.querySelector('#resultPageSize').value});
  const data=await requestJson('/Results/Search?'+p);
  rows.innerHTML=data.items.map(x=>`<tr><td>${re(x.maKetQua)}</td><td>${re(x.studentCode)} · ${re(displayUiText(x.student))}</td><td>${re(displayUiText(x.exam))}<br><small>${new Date(x.examDate).toLocaleDateString('vi-VN')}</small></td><td>${re(x.certificate)}</td><td>${re(x.diemThanhPhan)}</td><td>${re(x.tongDiem)}</td><td>${re(x.xepLoai)}</td><td>${re(x.soHieuChungChi)}</td><td>${x.ngayCap?new Date(x.ngayCap).toLocaleDateString('vi-VN'):'—'}</td><td>${x.ngayHetHan?new Date(x.ngayHetHan).toLocaleDateString('vi-VN'):'—'}</td><td><span class="badge ${x.trangThaiXacMinh==='Da xac minh'?'bg-success':'bg-warning text-dark'}">${re(displayUiText(x.trangThaiXacMinh))}</span></td><td><span class="badge ${x.ketLuan==='Dat'?'bg-success':x.ketLuan==='Chua dat'?'bg-danger':'bg-warning text-dark'}">${re(displayUiText(x.ketLuan))}</span></td><td><button class="btn btn-sm btn-outline-primary" onclick="resultEdit(${x.id})">Chỉnh sửa</button> <button class="btn btn-sm btn-outline-danger" onclick="resultDelete(${x.id})">Xóa</button></td></tr>`).join('')||'<tr><td colspan="13" class="text-center">Không tìm thấy dữ liệu phù hợp.</td></tr>';
  paginationButtons(document.querySelector('#resultPages'),data.page,data.pages,p=>{resultPage=p;loadResults();});
 }catch(error){rows.innerHTML=`<tr><td colspan="13" class="text-danger">${re(error.message)}</td></tr>`;}
}
function openResult(){
 document.querySelector('#resultForm').reset();document.querySelector('#resultId').value='';document.querySelector('#resultError').textContent='';document.querySelector('#resultTitle').textContent='Nhập kết quả thi';
}
async function resultEdit(id){
 try{
  const x=await requestJson('/Results/Get?id='+id);
  const values={resultId:x.id,resultStudent:x.sinhVienId,resultExam:x.kyThiId,resultCert:x.chungChiId,componentScore:x.diemThanhPhan,totalScore:x.tongDiem,rank:x.xepLoai||'',certificateNumber:x.soHieuChungChi||'',issueDate:x.ngayCap?.substring(0,10)||'',expiryDate:x.ngayHetHan?.substring(0,10)||'',verifyStatus:x.trangThaiXacMinh};
  for(const [id,value] of Object.entries(values))document.querySelector('#'+id).value=value;
  document.querySelector('#resultTitle').textContent='Cập nhật kết quả';document.querySelector('#resultError').textContent='';resultModal().show();
 }catch(error){showToast(error.message,true);}
}
async function resultDelete(id){
 if(!confirm('Xóa kết quả này?'))return;
 try{const x=await requestJson('/Results/Delete?id='+id,{method:'POST',headers:{'RequestVerificationToken':antiForgeryToken()}});showToast(x.message);loadResults();}
 catch(error){showToast(error.message,true);}
}
document.querySelector('#resultForm').addEventListener('submit',async event=>{
 event.preventDefault();
 const model={id:Number(document.querySelector('#resultId').value||0),sinhVienId:Number(document.querySelector('#resultStudent').value),kyThiId:Number(document.querySelector('#resultExam').value),chungChiId:Number(document.querySelector('#resultCert').value),diemThanhPhan:Number(document.querySelector('#componentScore').value||0),tongDiem:Number(document.querySelector('#totalScore').value),xepLoai:document.querySelector('#rank').value,soHieuChungChi:document.querySelector('#certificateNumber').value,ngayCap:document.querySelector('#issueDate').value||null,ngayHetHan:document.querySelector('#expiryDate').value||null,trangThaiXacMinh:document.querySelector('#verifyStatus').value};
 try{const x=await requestJson('/Results/Save',{method:'POST',headers:{'Content-Type':'application/json','RequestVerificationToken':antiForgeryToken()},body:JSON.stringify(model)});resultModal().hide();showToast(`${x.message} ${displayUiText(x.ketLuan)}`);loadResults();}
 catch(error){document.querySelector('#resultError').textContent=error.message;}
});
document.querySelector('#resultSearch').addEventListener('input',()=>{clearTimeout(resultTimer);resultTimer=setTimeout(()=>{resultPage=1;loadResults();},300);});
['examFilter','certFilter','statusFilter','resultPageSize'].forEach(id=>document.querySelector('#'+id).addEventListener('change',()=>{resultPage=1;loadResults();}));
loadResults();
