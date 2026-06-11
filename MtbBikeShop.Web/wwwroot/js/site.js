document.addEventListener("DOMContentLoaded", () => {
    // Инициализация протокола смены тем
    const themeToggle = document.getElementById('theme-toggle');
    const htmlElement = document.documentElement;
    const bodyElement = document.body;

    // Считывание сохраненных данных из локального хранилища браузера
    const savedTheme = localStorage.getItem('theme') || 'light';
    applyTheme(savedTheme);

    // Слушатель событий для кнопки переключения
    if (themeToggle) {
        themeToggle.addEventListener('click', (e) => {
            e.preventDefault();
            const currentTheme = htmlElement.getAttribute('data-bs-theme');
            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
            applyTheme(newTheme);
        });
    }

    function applyTheme(theme) {
        // Интеграция с Bootstrap 5
        htmlElement.setAttribute('data-bs-theme', theme);
        
        // Интеграция с нашими кастомными переменными Enduro Dark
        if (theme === 'dark') {
            bodyElement.classList.add('dark-theme');
        } else {
            bodyElement.classList.remove('dark-theme');
        }
        
        // Фиксация состояния
        localStorage.setItem('theme', theme);
    }
});