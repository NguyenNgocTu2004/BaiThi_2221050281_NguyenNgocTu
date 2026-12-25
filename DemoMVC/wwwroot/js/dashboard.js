async function loadDashboard() {
    const res = await fetch('/Home/DashboardData');
    if (!res.ok) return;
    const data = await res.json();
    new Chart(document.getElementById('passChart'), {
        type: 'doughnut',
        data: { labels:['Dat','Chua dat'], datasets:[{ data:[data.passed,data.failed], backgroundColor:['#22c55e','#ef4444'] }] },
        options:{ plugins:{ legend:{ position:'bottom' } } }
    });
    new Chart(document.getElementById('examChart'), {
        type: 'bar',
        data: { labels:data.byExam.map(x => x.name), datasets:[{ label:'Luot thi', data:data.byExam.map(x => x.count), backgroundColor:'#3b82f6' }] },
        options:{ scales:{ y:{ beginAtZero:true } }, plugins:{ legend:{ display:false } } }
    });
}
loadDashboard();
