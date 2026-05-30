const typeLabels = {
    exam: 'Sınav',
    event: 'Etkinlik',
    food: 'Yemekhane',
    library: 'Kütüphane'
};

document.addEventListener('DOMContentLoaded', () => {
    if (!checkAuth()) return;
    if (getRole() !== 'admin') {
        window.location.href = 'login.html';
        return;
    }
    document.getElementById('userName').textContent = getName();
    loadAnnouncements();
    loadUsers();
});

function showTab(tab) {
    document.querySelectorAll('.tab').forEach(t => t.classList.remove('active'));
    document.querySelectorAll('[id^="tab-"]').forEach(s => s.classList.add('hidden'));
    document.getElementById(`tab-${tab}`).classList.remove('hidden');
    event.target.classList.add('active');
}

async function publishAnnouncement() {
    const type = document.getElementById('type').value;
    const title = document.getElementById('title').value.trim();
    const content = document.getElementById('content').value.trim();
    const targetStudent = document.getElementById('targetStudent').checked;
    const targetTeacher = document.getElementById('targetTeacher').checked;
    const notificationChannel = document.querySelector('input[name="channel"]:checked').value;
    const publishMsg = document.getElementById('publishMsg');

    publishMsg.classList.add('hidden');

    if (!title) {
        alert('Lütfen bir başlık girin.');
        return;
    }

    if (!targetStudent && !targetTeacher) {
        alert('Lütfen en az bir hedef kitle seçin.');
        return;
    }

    let targetRole = 'all';
    if (targetStudent && !targetTeacher) targetRole = 'student';
    if (!targetStudent && targetTeacher) targetRole = 'teacher';
    if (targetStudent && targetTeacher) targetRole = 'all';

    try {
        const res = await fetch('/api/announcement', {
            method: 'POST',
            headers: authHeaders(),
            body: JSON.stringify({ type, title, content, targetRole, notificationChannel })
        });

        if (!res.ok) {
            alert('Duyuru oluşturulamadı.');
            return;
        }

        document.getElementById('title').value = '';
        document.getElementById('content').value = '';

        publishMsg.textContent = `Duyuru başarıyla yayınlandı! Bildirim kanalı: ${notificationChannel.toUpperCase()}`;
        publishMsg.classList.remove('hidden');

        setTimeout(() => publishMsg.classList.add('hidden'), 3000);

        await loadAnnouncements();

    } catch (e) {
        alert('Sunucuya bağlanılamadı.');
    }
}

async function loadAnnouncements() {
    try {
        const res = await fetch('/api/announcement', {
            headers: authHeaders()
        });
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
                    <span class="type-badge target">${targetLabel(a.targetRole)}</span>
                    <span class="type-badge ${a.notificationChannel === 'email' ? 'email-badge' : 'sms-badge'}">
                        ${a.notificationChannel === 'email' ? 'E-POSTA' : 'SMS'}
                    </span>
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
        const res = await fetch('/api/user', {
            headers: authHeaders()
        });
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
                <span class="badge ${u.role}">
                    ${u.role === 'student' ? 'Öğrenci' : u.role === 'teacher' ? 'Öğretmen' : 'Admin'}
                </span>
            </div>
        `).join('');
    } catch (e) {
        console.error('Kullanıcılar yüklenemedi:', e);
    }
}

function targetLabel(role) {
    switch (role) {
        case 'all': return 'Herkese';
        case 'student': return 'Öğrencilere';
        case 'teacher': return 'Öğretmenlere';
        default: return role;
    }
}