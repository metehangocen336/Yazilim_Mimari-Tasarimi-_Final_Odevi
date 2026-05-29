const typeLabels = {
    exam: 'Sınav',
    event: 'Etkinlik',
    food: 'Yemekhane',
    library: 'Kütüphane'
};

document.addEventListener('DOMContentLoaded', () => {
    if (!checkAuth()) return;
    if (getRole() !== 'student') {
        window.location.href = 'login.html';
        return;
    }
    document.getElementById('userName').textContent = getName();
    loadMyAnnouncements();
});

function showTab(tab) {
    document.querySelectorAll('.tab').forEach(t => t.classList.remove('active'));
    document.querySelectorAll('[id^="tab-"]').forEach(s => s.classList.add('hidden'));
    document.getElementById(`tab-${tab}`).classList.remove('hidden');
    event.target.classList.add('active');
}

async function loadMyAnnouncements() {
    try {
        const res = await fetch('/api/announcement/my', {
            headers: authHeaders()
        });
        const data = await res.json();

        renderLastNotification(data);
        renderAllAnnouncements(data);

    } catch (e) {
        console.error('Duyurular yüklenemedi:', e);
    }
}

function renderLastNotification(data) {
    const container = document.getElementById('lastNotification');

    if (data.length === 0) {
        container.innerHTML = '<p class="empty">Henüz bildirim yok.</p>';
        return;
    }

    const last = data[0];
    container.innerHTML = `
        <div class="notification-card">
            <div class="notification-badge">Son Bildirim</div>
            <div class="notification-title">
                ${last.title}
                <span class="type-badge ${last.type}">${typeLabels[last.type] || last.type}</span>
            </div>
            <div class="notification-content">${last.content}</div>
            <div class="notification-date">${new Date(last.createdAt).toLocaleString('tr-TR')}</div>
        </div>
    `;
}

function renderAllAnnouncements(data) {
    const list = document.getElementById('announcementList');

    if (data.length === 0) {
        list.innerHTML = '<p class="empty">Henüz duyuru yok.</p>';
        return;
    }

    list.innerHTML = data.map(a => `
        <div class="announcement-item">
            <div class="ann-title">
                ${a.title}
                <span class="type-badge ${a.type}">${typeLabels[a.type] || a.type}</span>
            </div>
            <div class="ann-meta">${a.content}</div>
            <div class="ann-meta">${new Date(a.createdAt).toLocaleString('tr-TR')}</div>
        </div>
    `).join('');
}