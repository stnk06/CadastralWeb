document.addEventListener("DOMContentLoaded", function () {
    const sidebar = document.querySelector('.sidebar');
    const toggleBtn = document.getElementById('sidebarToggle');
    const mobileToggleBtn = document.getElementById('mobileSidebarToggle');
    const mainContent = document.querySelector('main');

    // --- 1. Логика меню ---
    const STORAGE_KEY = 'sidebar-state';
    const savedState = localStorage.getItem(STORAGE_KEY);
    if (savedState === 'collapsed' && window.innerWidth > 768) {
        sidebar?.classList.add('collapsed');
    }
    if (toggleBtn) {
        toggleBtn.addEventListener('click', (e) => {
            e.preventDefault();
            sidebar.classList.toggle('collapsed');
            localStorage.setItem(STORAGE_KEY, sidebar.classList.contains('collapsed') ? 'collapsed' : 'expanded');
        });
    }
    if (mobileToggleBtn) {
        mobileToggleBtn.addEventListener('click', (e) => {
            e.preventDefault();
            sidebar.classList.toggle('mobile-active');
        });
    }
    document.addEventListener('click', (e) => {
        if (window.innerWidth <= 768 && sidebar && !sidebar.contains(e.target) && mobileToggleBtn && !mobileToggleBtn.contains(e.target)) {
            sidebar.classList.remove('mobile-active');
        }
    });

    // --- 2. Анимация переходов ---
    document.addEventListener('click', (e) => {
        const link = e.target.closest('a');
        if (link && link.href && link.href.startsWith(window.location.origin) &&
            !link.hasAttribute('download') && link.target !== '_blank' &&
            !link.getAttribute('href').startsWith('#') && !e.ctrlKey && !e.metaKey) {
            e.preventDefault();
            const targetUrl = link.href;
            if (targetUrl === window.location.href) return;
            if (mainContent) mainContent.classList.add('page-exit-active');
            setTimeout(() => window.location.href = targetUrl, 250);
        }
    });

    // --- 3. БЕЗОПАСНЫЙ ЖИВОЙ ПОИСК ---
    const searchInput = document.getElementById('liveSearchInput');

    if (searchInput) {
        // Функция удаления подсветки (восстановление DOM)
        const removeHighlights = (context) => {
            const marks = context.querySelectorAll('mark.highlight');
            marks.forEach(mark => {
                const parent = mark.parentNode;
                parent.replaceChild(document.createTextNode(mark.textContent), mark);
                parent.normalize(); // Склеиваем разорванные текстовые узлы
            });
        };

        // Безопасная подсветка текста внутри узла
        const highlightText = (root, term) => {
            const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT, null, false);
            const nodesToReplace = [];

            while (walker.nextNode()) {
                const node = walker.currentNode;
                // Пропускаем, если родитель уже mark или script/style
                if (node.parentNode.nodeName === 'MARK' ||
                    node.parentNode.nodeName === 'SCRIPT' ||
                    node.parentNode.nodeName === 'STYLE') continue;

                if (node.nodeValue.toLowerCase().includes(term)) {
                    nodesToReplace.push(node);
                }
            }

            let matchFound = false;

            // Заменяем найденные узлы (с конца, чтобы не ломать итерацию, хотя здесь это не критично)
            nodesToReplace.forEach(node => {
                const text = node.nodeValue;
                const lowerText = text.toLowerCase();
                const index = lowerText.indexOf(term);

                if (index >= 0) {
                    matchFound = true;
                    const before = text.substring(0, index);
                    const match = text.substring(index, index + term.length);
                    const after = text.substring(index + term.length);

                    const span = document.createElement('span'); // Временная обертка
                    span.innerHTML = `${escapeHtml(before)}<mark class="highlight">${escapeHtml(match)}</mark>${escapeHtml(after)}`;

                    // Заменяем текстовый узел на новые узлы
                    while (span.firstChild) {
                        node.parentNode.insertBefore(span.firstChild, node);
                    }
                    node.parentNode.removeChild(node);
                }
            });

            return matchFound;
        };

        const escapeHtml = (text) => {
            return text
                .replace(/&/g, "&amp;")
                .replace(/</g, "&lt;")
                .replace(/>/g, "&gt;")
                .replace(/"/g, "&quot;")
                .replace(/'/g, "&#039;");
        };

        searchInput.addEventListener('input', function () {
            const term = this.value.trim().toLowerCase();
            const table = document.querySelector('.table');

            if (!table) return;

            // 1. Очистка
            removeHighlights(table);

            // Убираем старый фокус
            document.querySelectorAll('.search-focus').forEach(row => row.classList.remove('search-focus'));

            if (term.length < 2) return;

            const rows = table.querySelectorAll('tbody tr');
            let firstMatchRow = null;

            rows.forEach(row => {
                // Ищем только в ячейках данных (исключаем последнюю колонку действий)
                const cells = Array.from(row.querySelectorAll('td')).slice(0, -1);
                let rowHasMatch = false;

                cells.forEach(cell => {
                    if (highlightText(cell, term)) {
                        rowHasMatch = true;
                    }
                });

                if (rowHasMatch && !firstMatchRow) {
                    firstMatchRow = row;
                }
            });

            // 2. Скролл
            if (firstMatchRow) {
                // Добавляем класс для подсветки строки
                firstMatchRow.classList.add('search-focus');

                // Скроллим
                firstMatchRow.scrollIntoView({
                    behavior: 'smooth',
                    block: 'center'
                });
            }
        });
    }
});