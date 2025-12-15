const BASE_URL = 'http://localhost:8000'; 

async function makeRequest(method, path, body = null) {
    const url = `${BASE_URL}${path}`;
    const options = {
        method: method,
        headers: {
            'Content-Type': 'application/json',
        },
    };

    if (body && method === 'POST') {
        options.body = body;
    }

    try {
        const response = await fetch(url, options);

        const textResponse = await response.text();
        
        let responseData;
        try {
            responseData = JSON.parse(textResponse);
        } catch (e) {
            responseData = textResponse;
        }

        if (!response.ok) {
            console.error(`HTTP Помилка: ${response.status} ${response.statusText}`, responseData);
            return { 
                error: `HTTP Помилка: ${response.status}`, 
                details: responseData 
            };
        }

        return responseData;

    } catch (error) {
        console.error('Помилка виконання запиту:', error);
        return { error: 'Мережева помилка або CORS', details: error.message };
    }
}

// --- 1. POST /addfile ---
window.handleAddFile = async function() {
    const inputElement = document.getElementById('addFileInput');
    const responseElement = document.getElementById('addFileResponse');
    const body = inputElement.value; 

    if (!body.trim()) {
        responseElement.textContent = "Помилка: Введіть тіло запиту (JSON).";
        return;
    }

    responseElement.textContent = 'Надсилання...';

    const result = await makeRequest('POST', '/addfile', body);

    responseElement.textContent = JSON.stringify(result, null, 2);
}

// --- 2. GET /search ---
window.handleSearch = async function() {
    const inputElement = document.getElementById('searchInput');
    const responseElement = document.getElementById('searchResponse');
    const searchPhrase = inputElement.value;

    if (!searchPhrase.trim()) {
        responseElement.textContent = "Помилка: Введіть фразу для пошуку.";
        return;
    }

    responseElement.textContent = 'Пошук...';

    const path = `/search?phrase=${encodeURIComponent(searchPhrase)}`;
    
    const result = await makeRequest('GET', path);

    if (result && result.results && Array.isArray(result.results)) {
        let displayHtml = `<h4>Знайдено ${result.results.length} входжень:</h4>`;
        
        if (result.results.length === 0) {
             displayHtml += "Не знайдено жодного входження.";
        } else {
             result.results.forEach(item => {
                displayHtml += `
                    <div class="search-result-item">
                        <strong>ID:</strong> ${item.fileid || 'N/A'}<br>
                        <strong>Файл:</strong> ${item.filename || 'Невідомий файл'}<br>
                        <strong>Частина тексту:</strong>
                        <div class="search-context">${item.textpart}</div>
                    </div>
                `;
            });
        }
        responseElement.innerHTML = displayHtml;
        
    } else {
        responseElement.textContent = JSON.stringify(result, null, 2);
    }
}

// --- 3. GET /file ---
window.handleGetFile = async function() {
    const inputElement = document.getElementById('getFileInput');
    const responseElement = document.getElementById('getFileResponse');
    
    const fileId = inputElement.value; 

    if (!fileId.trim()) {
        responseElement.textContent = "Помилка: Введіть ID файлу.";
        return;
    }

    responseElement.textContent = 'Отримання...';
    
    const path = `/file?id=${encodeURIComponent(fileId)}`;

    const result = await makeRequest('GET', path);

    if (typeof result === 'string') {
        responseElement.innerHTML = `
            <h4>Вміст файлу (ID: ${fileId}):</h4>
            <div style="background: #383838ff; padding: 10px;">${result.replace(/</g, '&lt;').replace(/>/g, '&gt;')}</div>
        `;
    } else {
        responseElement.textContent = JSON.stringify(result, null, 2);
    }
}