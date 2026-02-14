const API_BASE = 'http://localhost:5000/api/messenger';

let currentUser = null;
let currentSection = 'send';

// Инициализация
document.addEventListener('DOMContentLoaded', () => {
    setupTabs();
    checkAuthStatus();
    setInterval(checkAuthStatus, 5000); // Проверка статуса каждые 5 секунд
});

// Настройка вкладок авторизации
function setupTabs() {
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            const tab = btn.dataset.tab;
            
            // Обновляем активные вкладки
            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            document.querySelectorAll('.auth-form').forEach(f => f.classList.remove('active'));
            
            btn.classList.add('active');
            document.getElementById(tab + 'Form').classList.add('active');
        });
    });
}

// Проверка статуса авторизации
async function checkAuthStatus() {
    try {
        const response = await fetch(`${API_BASE}/status`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        });
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const data = await response.json();
        
        if (data.isLoggedIn) {
            currentUser = data.username;
            showMessenger();
        } else {
            showAuth();
        }
    } catch (error) {
        console.error('Ошибка проверки статуса:', error);
        // Показываем экран авторизации при ошибке
        showAuth();
        
        // Показываем предупреждение только если это не первая загрузка
        const authScreen = document.getElementById('authScreen');
        if (authScreen && authScreen.classList.contains('active')) {
            const errorDiv = document.getElementById('loginError');
            if (errorDiv && !errorDiv.textContent) {
                errorDiv.textContent = 'Не удалось подключиться к серверу. Проверьте, что сервер запущен.';
                errorDiv.classList.add('show');
                setTimeout(() => {
                    errorDiv.textContent = '';
                    errorDiv.classList.remove('show');
                }, 5000);
            }
        }
    }
}

// Показать экран авторизации
function showAuth() {
    document.getElementById('authScreen').classList.add('active');
    document.getElementById('messengerScreen').classList.remove('active');
    currentUser = null;
}

// Показать мессенджер
function showMessenger() {
    document.getElementById('authScreen').classList.remove('active');
    document.getElementById('messengerScreen').classList.add('active');
    document.getElementById('currentUsername').textContent = currentUser || 'Пользователь';
    
    // Загружаем сообщения при входе
    if (currentSection === 'incoming') {
        loadIncomingMessages();
    } else if (currentSection === 'outgoing') {
        loadOutgoingMessages();
    }
}

// Регистрация
async function handleRegister() {
    const username = document.getElementById('registerUsername').value;
    const password = document.getElementById('registerPassword').value;
    const errorDiv = document.getElementById('registerError');
    
    errorDiv.textContent = '';
    errorDiv.classList.remove('show');
    
    if (!username || !password) {
        errorDiv.textContent = 'Заполните все поля';
        errorDiv.classList.add('show');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE}/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ username, password })
        });
        
        const data = await response.json();
        
        if (response.ok) {
            errorDiv.textContent = '';
            errorDiv.classList.remove('show');
            alert('Регистрация успешна! Теперь вы можете войти.');
            // Переключаемся на вкладку входа
            document.querySelector('[data-tab="login"]').click();
            document.getElementById('registerUsername').value = '';
            document.getElementById('registerPassword').value = '';
        } else {
            // Показываем детальную информацию об ошибке
            let errorMessage = data.error || 'Ошибка регистрации';
            if (data.details) {
                errorMessage += '\n' + data.details;
            }
            if (response.status === 503) {
                errorMessage = '⚠️ ' + errorMessage + '\n\nПроверьте:\n- PostgreSQL запущен\n- База данных encryptiondb создана\n- Правильные настройки подключения';
            }
            errorDiv.textContent = errorMessage;
            errorDiv.classList.add('show');
        }
    } catch (error) {
        errorDiv.textContent = 'Ошибка подключения к серверу: ' + error.message;
        errorDiv.classList.add('show');
    }
}

// Вход
async function handleLogin() {
    const username = document.getElementById('loginUsername').value;
    const password = document.getElementById('loginPassword').value;
    const errorDiv = document.getElementById('loginError');
    
    errorDiv.textContent = '';
    errorDiv.classList.remove('show');
    
    if (!username || !password) {
        errorDiv.textContent = 'Заполните все поля';
        errorDiv.classList.add('show');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE}/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ username, password })
        });
        
        const data = await response.json();
        
        if (response.ok) {
            currentUser = data.username;
            showMessenger();
            document.getElementById('loginUsername').value = '';
            document.getElementById('loginPassword').value = '';
        } else {
            // Показываем детальную информацию об ошибке
            let errorMessage = data.error || 'Ошибка входа';
            if (data.details) {
                errorMessage += '\n' + data.details;
            }
            if (response.status === 503) {
                errorMessage = '⚠️ ' + errorMessage + '\n\nПроверьте:\n- PostgreSQL запущен\n- База данных encryptiondb создана\n- Правильные настройки подключения';
            }
            errorDiv.textContent = errorMessage;
            errorDiv.classList.add('show');
        }
    } catch (error) {
        errorDiv.textContent = 'Ошибка подключения к серверу: ' + error.message;
        errorDiv.classList.add('show');
    }
}

// Выход
async function handleLogout() {
    try {
        await fetch(`${API_BASE}/logout`, {
            method: 'POST'
        });
        showAuth();
    } catch (error) {
        console.error('Ошибка выхода:', error);
        showAuth();
    }
}

// Показать секцию
function showSection(section) {
    currentSection = section;
    
    // Обновляем активные кнопки меню
    document.querySelectorAll('.menu-btn').forEach(btn => btn.classList.remove('active'));
    document.querySelectorAll('.content-section').forEach(sec => sec.classList.remove('active'));
    
    event.target.classList.add('active');
    document.getElementById(section + 'Section').classList.add('active');
    
    // Загружаем данные для секции
    if (section === 'incoming') {
        loadIncomingMessages();
    } else if (section === 'outgoing') {
        loadOutgoingMessages();
    }
}

// Отправка сообщения
async function handleSendMessage() {
    const recipient = document.getElementById('recipient').value;
    const content = document.getElementById('messageContent').value;
    const errorDiv = document.getElementById('sendError');
    const successDiv = document.getElementById('sendSuccess');
    
    errorDiv.textContent = '';
    errorDiv.classList.remove('show');
    successDiv.textContent = '';
    successDiv.classList.remove('show');
    
    if (!recipient || !content) {
        errorDiv.textContent = 'Заполните все поля';
        errorDiv.classList.add('show');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE}/send`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ recipient, content })
        });
        
        const data = await response.json();
        
        if (response.ok) {
            successDiv.textContent = 'Сообщение отправлено!';
            successDiv.classList.add('show');
            document.getElementById('recipient').value = '';
            document.getElementById('messageContent').value = '';
            
            // Переключаемся на исходящие сообщения
            setTimeout(() => {
                document.querySelector('[onclick="showSection(\'outgoing\')"]').click();
            }, 1000);
        } else {
            errorDiv.textContent = data.error || 'Ошибка отправки';
            errorDiv.classList.add('show');
        }
    } catch (error) {
        errorDiv.textContent = 'Ошибка подключения к серверу';
        errorDiv.classList.add('show');
    }
}

// Загрузка входящих сообщений
async function loadIncomingMessages() {
    const container = document.getElementById('incomingMessages');
    container.innerHTML = '<p>Загрузка...</p>';
    
    try {
        const response = await fetch(`${API_BASE}/incoming`);
        const data = await response.json();
        
        if (response.ok) {
            if (data.messages.length === 0) {
                container.innerHTML = '<p style="color: #999; text-align: center; padding: 20px;">Нет входящих сообщений</p>';
            } else {
                container.innerHTML = data.messages.map(msg => `
                    <div class="message-item">
                        <div class="message-header">
                            <span class="message-sender">От: ${escapeHtml(msg.sender)}</span>
                            <span class="message-time">${formatDate(msg.timestamp)}</span>
                        </div>
                        <div class="message-content">${escapeHtml(msg.content)}</div>
                    </div>
                `).join('');
            }
            
            // Обновляем счетчик
            const count = data.messages.filter(m => !m.isRead).length;
            const badge = document.getElementById('incomingCount');
            if (count > 0) {
                badge.textContent = count;
                badge.style.display = 'inline-block';
            } else {
                badge.style.display = 'none';
            }
        } else {
            container.innerHTML = '<p style="color: #dc3545;">Ошибка загрузки сообщений</p>';
        }
    } catch (error) {
        container.innerHTML = '<p style="color: #dc3545;">Ошибка подключения к серверу</p>';
    }
}

// Загрузка исходящих сообщений
async function loadOutgoingMessages() {
    const container = document.getElementById('outgoingMessages');
    container.innerHTML = '<p>Загрузка...</p>';
    
    try {
        const response = await fetch(`${API_BASE}/outgoing`);
        const data = await response.json();
        
        if (response.ok) {
            if (data.messages.length === 0) {
                container.innerHTML = '<p style="color: #999; text-align: center; padding: 20px;">Нет исходящих сообщений</p>';
            } else {
                container.innerHTML = data.messages.map(msg => `
                    <div class="message-item">
                        <div class="message-header">
                            <span class="message-sender">Кому: ${escapeHtml(msg.recipient)}</span>
                            <span class="message-time">${formatDate(msg.timestamp)}</span>
                        </div>
                        <div class="message-content">${escapeHtml(msg.content)}</div>
                    </div>
                `).join('');
            }
        } else {
            container.innerHTML = '<p style="color: #dc3545;">Ошибка загрузки сообщений</p>';
        }
    } catch (error) {
        container.innerHTML = '<p style="color: #dc3545;">Ошибка подключения к серверу</p>';
    }
}

// Вспомогательные функции
function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleString('ru-RU', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
    });
}

