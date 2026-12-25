const le=window.escapeHtml;
async function lookupResults(){
 const rows=document.querySelector('#lookupRows'), message=document.querySelector('#lookupMessage');
 rows.innerHTML='<tr><td colspan="9" class="text-center">Đang tra cứu...</td></tr>';message.textContent='';
 try{
  const p=new URLSearchParams({maSinhVien:document.querySelector('#lookupCode')?.value||'',hoTen:document.querySelector('#lookupName')?.value||'',chungChiId:document.querySelector('#lookupCertificate').value,kyThiId:document.querySelector('#lookupExam').value});
  const items=await requestJson('/Lookup/Search?'+p);
  rows.innerHTML=items.map(x=>`<tr><td>${le(x.maSinhVien)}</td><td>${le(x.hoTen)}</td><td>${le(x.class)}<br><small>${le(x.major)}</small></td><td>${le(x.exam)}<br><small>${new Date(x.ngayThi).toLocaleDateString()}</small></td><td>${le(x.certificate)}</td><td>${le(x.tongDiem)}</td><td>${x.ngayHetHan?new Date(x.ngayHetHan).toLocaleDateString():'—'}</td><td><span class="badge ${x.trangThaiXacMinh==='Da xac minh'?'bg-success':'bg-warning text-dark'}">${le(x.trangThaiXacMinh)}</span></td><td><span class="badge ${x.ketLuan==='Dat'?'bg-success':x.ketLuan==='Chua dat'?'bg-danger':'bg-warning text-dark'}">${le(x.ketLuan)}</span></td></tr>`).join('')||'<tr><td colspan="9" class="text-center">Không có kết quả phù hợp.</td></tr>';
  message.textContent=`Tìm thấy ${items.length} lần thi.`;
 }catch(error){rows.innerHTML=`<tr><td colspan="9" class="text-danger">${le(error.message)}</td></tr>`;}
}
document.querySelector('#lookupButton').addEventListener('click',lookupResults);
document.querySelector('#lookupCode')?.addEventListener('keydown',e=>{if(e.key==='Enter'){e.preventDefault();lookupResults();}});
document.querySelector('#lookupName')?.addEventListener('keydown',e=>{if(e.key==='Enter'){e.preventDefault();lookupResults();}});
lookupResults();
