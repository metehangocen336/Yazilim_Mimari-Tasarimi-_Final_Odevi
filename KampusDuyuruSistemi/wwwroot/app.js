const API = 'http://localhost:5127/api';
const typeLabels = {
    exam: 'Sınav',
    event: 'Etkinlik',
    food: 'Yemekhane',
    library: 'Kütüphane'
};

async function loadSettings() {
    try {
        const res = await fetch(`${API}/settings`);
        const data = await res.json();
        document.getElementById('appName').textContent = data.appName;
        document.getElementById('university').textContent = data.university;
    } catch (e) {
        console.error('Ayarlar yüklenemedi:', e);
    }
}

async function loadAnnouncements() {
    try {
        const res = await fetch(`${API}/announcement`);
        const data = await res.json();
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
    } catch (e) {
        console.error('Duyurular yüklenemedi:', e);
    }
}

async function loadUsers() {
    try {
        const res = await fetch(`${API}/user`);
        const data = await res.json();
        const list = document.getElementById('userList');

        if (data.length === 0) {
            list.innerHTML = '<p class="empty">Henüz kullanıcı yok.</p>';
            return;
        }

        list.innerHTML = data.map(u => `
            <div class="user-item">
                <div class="user-avatar">${u.name.charAt(0).toUpperCase()}</div>
                <div class="user-info">
                    <div class="user-name">${u.name}</div>
                    <div class="user-role">${u.email}</div>
                </div>
                <span class="badge ${u.role}">${u.role === 'student' ? 'Öğrenci' : u.role === 'teacher' ? 'Öğretmen' : 'Admin'}</span>
            </div>
        `).join('');
    } catch (e) {
        console.error('Kullanıcılar yüklenemedi:', e);
    }
}

async function publishAnnouncement() {
    const type = document.getElementById('type').value;
    const title = document.getElementById('title').value.trim();
    const content = document.getElementById('content').value.trim();
    const btn = document.getElementById('publishBtn');

    if (!title) {
        alert('Lütfen bir başlık girin.');
        return;
    }

    btn.disabled = true;
    btn.textContent = 'Yayınlanıyor...';

    try {
        const res = await fetch(`${API}/announcement`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ type, title, content })
        });

        if (!res.ok) {
            alert('Duyuru oluşturulamadı.');
            return;
        }

        const announcement = await res.json();

        document.getElementById('title').value = '';
        document.getElementById('content').value = '';

        await loadAnnouncements();

        addNotifications(announcement);

    } catch (e) {
        alert('Sunucuya bağlanılamadı.');
        console.error(e);
    } finally {
        btn.disabled = false;
        btn.textContent = 'Duyuru Yayınla';
    }
}

async function addNotifications(announcement) {
    try {
        const res = await fetch(`${API}/user`);
        const users = await res.json();
        const list = document.getElementById('notificationList');

        const observers = users.filter(u => u.role === 'student' || u.role === 'teacher');

        if (observers.length === 0) return;

        const existing = list.innerHTML.includes('empty') ? '' : list.innerHTML;

        const newNotifications = observers.map(u => {
            const channel = u.role === 'teacher' ? 'sms' : 'email';
            const cssClass = channel === 'email' ? 'email' : 'sms';
            const label = channel === 'email' ? 'EMAIL' : 'SMS';
            return `
                <div class="notification-item ${cssClass}">
                    [${label}] ${u.name} → ${announcement.title}
                </div>
            `;
        }).join('');

        list.innerHTML = newNotifications + existing;

    } catch (e) {
        console.error('Bildirimler gösterilemedi:', e);
    }
}

document.addEventListener('DOMContentLoaded', () => {
    loadSettings();
    loadAnnouncements();
    loadUsers();
});