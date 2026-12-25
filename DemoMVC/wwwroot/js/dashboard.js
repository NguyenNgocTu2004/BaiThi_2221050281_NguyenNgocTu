async function loadDashboard() {
    try {
        const data = await requestJson('/Home/DashboardData');
        new Chart(document.getElementById('passChart'), {
            type: 'doughnut',
            data: { labels:['Đạt','Chưa đạt'], datasets:[{ data:[data.passed,data.failed], backgroundColor:['#22c55e','#ef4444'] }] },
            options:{ plugins:{ legend:{ position:'bottom' } } }
        });
        new Chart(document.getElementById('examChart'), {
            type: 'bar',
            data: { labels:data.byExam.map(x => displayUiText(x.name)), datasets:[{ label:'Lượt thi', data:data.byExam.map(x => x.count), backgroundColor:'#3b82f6' }] },
            options:{ scales:{ y:{ beginAtZero:true } }, plugins:{ legend:{ display:false } } }
        });
    } catch (error) {
        showToast(error.message, true);
    }
}
loadDashboard();
