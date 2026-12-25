let standardsPage=1, standardsTimer;
const se=window.escapeHtml;
const standardModal=()=>bootstrap.Modal.getOrCreateInstance(document.querySelector('#standardModal'));
async function loadStandards(){
 const rows=document.querySelector('#standardRows');rows.innerHTML='<tr><td colspan="8" class="text-center">Đang tải...</td></tr>';
 try{
  const p=new URLSearchParams({q:document.querySelector('#standardQ').value,nganhId:document.querySelector('#standardMajorFilter').value,khoaHoc:document.querySelector('#standardCohortFilter').value,page:standardsPage,pageSize:document.querySelector('#standardPageSize').value});
  const data=await requestJson('/Standards/Search?'+p);
  rows.innerHTML=data.items.map(x=>`<tr><td>${se(x.maChuan)}</td><td>${se(displayUiText(x.tenChuan))} ${x.isActive?'':'<span class="badge bg-secondary">Ngừng áp dụng</span>'}</td><td>${se(displayUiText(x.language))} / ${se(x.certificate)}</td><td>${se(displayUiText(x.major))}</td><td>${se(x.khoaHocApDung)}</td><td>${se(x.mucDiemYeuCau)}</td><td>${new Date(x.ngayBatDau).toLocaleDateString('vi-VN')} – ${x.ngayKetThuc?new Date(x.ngayKetThuc).toLocaleDateString('vi-VN'):'Không thời hạn'}</td><td><button class="btn btn-sm btn-outline-secondary" onclick="standardDetails(${x.id})">Xem chi tiết</button> <button class="btn btn-sm btn-outline-primary" onclick="standardEdit(${x.id})">Chỉnh sửa</button> <button class="btn btn-sm btn-outline-danger" onclick="standardDelete(${x.id})">Xóa</button></td></tr>`).join('')||'<tr><td colspan="8" class="text-center">Không có dữ liệu phù hợp.</td></tr>';
  paginationButtons(document.querySelector('#standardPages'),data.page,data.pages,p=>{standardsPage=p;loadStandards();});
 }catch(error){rows.innerHTML=`<tr><td colspan="8" class="text-danger">${se(error.message)}</td></tr>`;}
}
function standardNew(){
 document.querySelector('#standardForm').reset();document.querySelector('#standardId').value='';document.querySelector('#standardActive').checked=true;
 document.querySelector('#standardFrom').value=new Date().toISOString().substring(0,10);document.querySelector('#standardError').textContent='';syncStandardCertificate();standardModal().show();
}
async function standardDetails(id){
 try{const x=await requestJson('/Standards/Get?id='+id);showToast(`${x.maChuan} · ${displayUiText(x.tenChuan)} · Điểm yêu cầu ${x.mucDiemYeuCau} · Khóa ${x.khoaHocApDung||'mọi khóa'} · Áp dụng từ ${x.ngayBatDau?.substring(0,10)} đến ${x.ngayKetThuc?.substring(0,10)||'không thời hạn'}.`);}
 catch(error){showToast(error.message,true);}
}
function syncStandardCertificate(){
 const languageId=document.querySelector('#standardLanguage').value, select=document.querySelector('#standardCertificate');
 const available=[...select.options].filter(o=>o.dataset.language===languageId);
 for(const option of select.options) option.hidden=option.value!==''&&option.dataset.language!==languageId;
 if(available.length)select.value=available[0].value;
}
document.querySelector('#standardLanguage').addEventListener('change',syncStandardCertificate);
async function standardEdit(id){
 try{
  const x=await requestJson('/Standards/Get?id='+id);
  const values={standardId:x.id,standardCode:x.maChuan,standardName:x.tenChuan,standardLanguage:x.ngoaiNguId,standardMajor:x.nganhHocId||'',standardCohort:x.khoaHocApDung||'',standardScore:x.mucDiemYeuCau,standardFrom:x.ngayBatDau?.substring(0,10),standardTo:x.ngayKetThuc?.substring(0,10)||'',standardDescription:x.moTa||''};
  for(const [id,value] of Object.entries(values))document.querySelector('#'+id).value=value;
  syncStandardCertificate();document.querySelector('#standardCertificate').value=x.chungChiId;
  document.querySelector('#standardActive').checked=x.isActive;document.querySelector('#standardError').textContent='';standardModal().show();
 }catch(error){showToast(error.message,true);}
}
async function standardDelete(id){
 if(!confirm('Bạn có chắc chắn muốn xóa cấu hình chuẩn đầu ra này?'))return;
 try{const x=await requestJson('/Standards/Delete?id='+id,{method:'POST',headers:{'RequestVerificationToken':antiForgeryToken()}});showToast(x.message);loadStandards();}
 catch(error){showToast(error.message,true);}
}
document.querySelector('#standardForm').addEventListener('submit',async event=>{
 event.preventDefault();
 const model={id:Number(document.querySelector('#standardId').value||0),maChuan:document.querySelector('#standardCode').value.trim(),tenChuan:document.querySelector('#standardName').value.trim(),ngoaiNguId:Number(document.querySelector('#standardLanguage').value),chungChiId:Number(document.querySelector('#standardCertificate').value),nganhHocId:document.querySelector('#standardMajor').value?Number(document.querySelector('#standardMajor').value):null,khoaHocApDung:document.querySelector('#standardCohort').value||null,mucDiemYeuCau:Number(document.querySelector('#standardScore').value),ngayBatDau:document.querySelector('#standardFrom').value,ngayKetThuc:document.querySelector('#standardTo').value||null,moTa:document.querySelector('#standardDescription').value,isActive:document.querySelector('#standardActive').checked};
 try{const x=await requestJson('/Standards/Save',{method:'POST',headers:{'Content-Type':'application/json','RequestVerificationToken':antiForgeryToken()},body:JSON.stringify(model)});standardModal().hide();showToast(x.message);loadStandards();}
 catch(error){document.querySelector('#standardError').textContent=error.message;}
});
document.querySelector('#standardQ').addEventListener('input',()=>{clearTimeout(standardsTimer);standardsTimer=setTimeout(()=>{standardsPage=1;loadStandards();},300);});
['standardMajorFilter','standardCohortFilter','standardPageSize'].forEach(id=>document.querySelector('#'+id).addEventListener('input',()=>{standardsPage=1;loadStandards();}));
loadStandards();
