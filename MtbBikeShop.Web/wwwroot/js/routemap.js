// Локальна база даних текстових описів для кожного вузла маршруту
const trailDescriptions = {
    1: { title: "Етап 1: Базовий чек-ап", desc: "Стартовий майданчик. Перевірка тиску в амортизаторах, калібрування гальмівної системи та підбір екіпірування." },
    2: { title: "Етап 2: Лісовий синглтрек", desc: "Швидкісна лісова траса. Відпрацювання входження у закриті повороти та маневрування між дерева." },
    3: { title: "Етап 3: Кам'янистий підйом", desc: "Технічно складний апхіл. Вимагає правильного розподілу ваги над кареткою та контролю зчеплення заднього колеса." },
    4: { title: "Етап 4: Дроп-лінія", desc: "Секція стрибкових елементів. Перевірка роботи підвіски на приземленнях зі ступенів рельєфу." },
    5: { title: "Етап 5: Гірський траверс", desc: "Вузька стежка вздовж схилу. Високі вимоги до утримання рівноваги та контролю швидкості." },
    6: { title: "Етап 6: Швидкісні берми", desc: "Серія контркулонів. Відпрацювання техніки закладання велосипеда в поворот без втрати накату." },
    7: { title: "Етап 7: Скельна ділянка", desc: "Екстремальний спуск по великих валунах. Перевірка роботи гальм в умовах жорсткої тряски." },
    8: { title: "Етап 8: Фінішний даунхіл", desc: "Максимальний газ. Фінальний швидкісний відрізок до фінішної арки. Час застосувати всі отримані навички." }
};

document.addEventListener('DOMContentLoaded', async () => {
    await refreshMapState();
    initUtilityButtons();
});

// Запит поточного статусу з сервера
async function refreshMapState() {
    try {
        const response = await fetch('/api/route/status');
        if (!response.ok) throw new Error('Помилка при отриманні статусу маршруту з сервера.');
        
        const data = await response.json();
        renderMap(data.currentNode);
    } catch (err) {
        console.error(err);
    }
}

// Модифікація класів та прив'язка подій до вузлів
function renderMap(currentNode) {
    document.querySelectorAll('.node').forEach(node => {
        const id = parseInt(node.getAttribute('data-id'));
        
        node.classList.remove('completed', 'active', 'locked');

        // Будь-який вузол тепер доступний для кліку (перегляд інформації)
        node.onclick = () => displayNodeInfo(id, currentNode);

        if (id < currentNode) {
            node.classList.add('completed');
        } else if (id === currentNode) {
            node.classList.add('active');
        } else {
            node.classList.add('locked');
        }
    });

    // Автоматичне фокусування бокової панелі на поточному активному етапі
    displayNodeInfo(currentNode, currentNode);
}

// Виведення даних у бічну інфо-панель
function displayNodeInfo(id, currentNode) {
    const infoPanel = document.getElementById('info-panel');
    if (!infoPanel) return;

    const content = trailDescriptions[id] || { title: `Вузол ${id}`, desc: "Дані відсутні або засекречені." };
    
    let badge = '';
    let actionBtn = '';

    if (id < currentNode) {
        badge = '<span class="badge bg-success mb-2">Дистанцію пройдено</span>';
    } else if (id === currentNode) {
        badge = '<span class="badge bg-primary mb-2">Поточна ціль</span>';
        actionBtn = `<button class="btn btn-success w-100 mt-3 fw-bold" onclick="triggerUnlock(${id})">Завершити етап</button>`;
    } else {
        badge = '<span class="badge bg-secondary mb-2">Доступ заблоковано</span>';
        actionBtn = `<div class="alert alert-warning p-2 mt-3 small text-center">Пройдіть попередні етапи трейлу для доступу</div>`;
    }

    infoPanel.innerHTML = `
        <div>
            ${badge}
            <h4 class="fw-bold text-dark mt-1">${content.title}</h4>
            <hr class="my-2"/>
            <p class="text-muted small mb-0" style="line-height: 1.4;">${content.desc}</p>
            ${actionBtn}
        </div>
    `;
}

// Надсилання POST-запиту на розблокування наступного рівня
async function triggerUnlock(nodeId) {
    const response = await fetch('/api/route/unlock', { method: 'POST' });
    if (response.ok) {
        const data = await response.json();
        renderMap(data.newNode);
    } else {
        alert('Не вдалося зафіксувати прохождение етапу.');
    }
}

// Ініціалізація обробника для кнопки скидання прогресу
function initUtilityButtons() {
    const btnReset = document.getElementById('btn-reset');
    if (btnReset) {
        btnReset.onclick = async () => {
            if (confirm("Увага! Ви збираєтесь повністю скинути прогрес вашого маршруту. Ця дія є незворотною. Продовжити?")) {
                const response = await fetch('/api/route/reset', { method: 'POST' });
                if (response.ok) {
                    const data = await response.json();
                    renderMap(data.newNode);
                } else {
                    alert('Помилка при скиданні даних.');
                }
            }
        };
    }
}