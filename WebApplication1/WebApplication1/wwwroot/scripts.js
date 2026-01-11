const carsContainer = document.getElementById('cars-container');
const statusEl = document.getElementById('status');
const searchForm = document.getElementById('search-form');
const searchIdInput = document.getElementById('search-id');
const resetSearchBtn = document.getElementById('reset-search');
const searchResultEl = document.getElementById('search-result');
const searchStatusEl = document.getElementById('search-status');
const cardTemplate = document.getElementById('car-card-template');

function formatPrice(value) {
    return new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB', maximumFractionDigits: 0 }).format(value);
}

function createCard(car) {
    const node = cardTemplate.content.firstElementChild.cloneNode(true);

    node.dataset.id = car.id;
    const img = node.querySelector('.car-image');
    img.src = getPlaceholderImage(car.id);
    img.loading = 'lazy';
    img.decoding = 'async';
    img.alt = `${car.firm} ${car.model}`;
    setCarImage(img, car);

    node.querySelector('.car-name').textContent = `${car.firm} ${car.model}`;
    node.querySelector('.car-year').textContent = car.year;
    node.querySelector('.price').textContent = formatPrice(car.price);
    node.querySelector('.car-color').textContent = car.color;
    node.querySelector('.car-power').textContent = `${car.power} л.с.`;
    node.querySelector('.car-dealer').textContent = car.dealerId ?? '—';

    const editToggle = node.querySelector('.edit-toggle');
    const deleteBtn = node.querySelector('.delete');
    const form = node.querySelector('.edit-form');
    const cancelBtn = node.querySelector('.cancel-edit');
    const inputs = form.querySelectorAll('input');

    fillForm(form, car);

    const setEditMode = (isEditing) => {
        form.hidden = !isEditing;
        node.classList.toggle('editing', isEditing);
        inputs.forEach((input) => {
            input.disabled = !isEditing;
        });
    };

    setEditMode(false);

    editToggle.addEventListener('click', () => {
        setEditMode(form.hidden);
    });

    cancelBtn.addEventListener('click', () => {
        fillForm(form, car);
        setEditMode(false);
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        await updateCar(car.id, new FormData(form));
        setEditMode(false);
    });

    deleteBtn.addEventListener('click', async () => {
        if (!confirm('Удалить этот автомобиль?')) return;
        await deleteCar(car.id);
    });

    return node;
}

function getPlaceholderImage(seed) {
    return `https://upload.wikimedia.org/wikipedia/commons/thumb/7/7e/Automobile_symbol.svg/640px-Automobile_symbol.svg.png#${seed}`;
}

async function fetchWikipediaImageUrl(car) {
    const searchQueries = [
        `${car.firm} ${car.model}`,
        `${car.model} (${car.firm})`,
        `${car.model} (car)`,
    ];

    for (const title of searchQueries) {
        try {
            const response = await fetch(
                `https://en.wikipedia.org/api/rest_v1/page/summary/${encodeURIComponent(title)}`
            );

            if (!response.ok) continue;

            const data = await response.json();
            const imageUrl = data?.originalimage?.source ?? data?.thumbnail?.source;
            if (imageUrl) {
                return imageUrl;
            }
        } catch (error) {
            console.warn('Не удалось получить изображение из Википедии', error);
        }
    }

    return null;
}

async function setCarImage(img, car) {
    const wikipediaImage = await fetchWikipediaImageUrl(car);
    if (wikipediaImage) {
        img.src = wikipediaImage;
    }
}

function fillForm(form, car) {
    form.firm.value = car.firm;
    form.model.value = car.model;
    form.year.value = car.year;
    form.power.value = car.power;
    form.color.value = car.color;
    form.price.value = car.price;
    form.dealerId.value = car.dealerId ?? '';
}

async function loadCars() {
    setStatus(statusEl, 'Загрузка...');
    try {
        const response = await fetch('api/cars');
        if (!response.ok) throw new Error('Не удалось получить список');
        const cars = await response.json();
        renderCards(cars, carsContainer);
        setStatus(statusEl, `Найдено: ${cars.length}`);
    } catch (err) {
        console.error(err);
        setStatus(statusEl, 'Ошибка загрузки данных');
    }
}

function renderCards(cars, target) {
    target.innerHTML = '';
    if (!cars || cars.length === 0) {
        target.innerHTML = '<div class="empty-state">Ничего не найдено</div>';
        return;
    }
    const frag = document.createDocumentFragment();
    cars.forEach(car => frag.appendChild(createCard(car)));
    target.appendChild(frag);
}

async function updateCar(id, formData) {
    const payload = {
        firm: formData.get('firm'),
        model: formData.get('model'),
        year: Number(formData.get('year')),
        power: Number(formData.get('power')),
        color: formData.get('color'),
        price: Number(formData.get('price')),
        dealerId: formData.get('dealerId') ? Number(formData.get('dealerId')) : null,
    };

    const response = await fetch(`api/cars/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
    });

    if (response.ok) {
        await loadCars();
        searchByIdIfNeeded(id);
    } else {
        alert('Не удалось сохранить изменения');
    }
}

async function deleteCar(id) {
    const response = await fetch(`api/cars/${id}`, { method: 'DELETE' });
    if (response.ok) {
        await loadCars();
        if (searchIdInput.value === String(id)) {
            clearSearch();
        }
    } else {
        alert('Удаление не удалось');
    }
}

async function searchById(id) {
    setStatus(searchStatusEl, 'Поиск...');
    try {
        const response = await fetch(`api/cars/${id}`);
        if (response.status === 404) {
            renderCards([], searchResultEl);
            setStatus(searchStatusEl, 'Автомобиль не найден');
            return;
        }
        if (!response.ok) throw new Error('Ошибка запроса');
        const car = await response.json();
        renderCards([car], searchResultEl);
        setStatus(searchStatusEl, 'Найден 1 автомобиль');
    } catch (err) {
        console.error(err);
        setStatus(searchStatusEl, 'Ошибка поиска');
    }
}

function searchByIdIfNeeded(id) {
    if (searchIdInput.value === String(id)) {
        searchById(id);
    }
}

function setStatus(el, text) {
    el.textContent = text || '';
}

function clearSearch() {
    searchIdInput.value = '';
    searchResultEl.innerHTML = '';
    setStatus(searchStatusEl, '');
}

searchForm.addEventListener('submit', (e) => {
    e.preventDefault();
    const id = Number(searchIdInput.value);
    if (Number.isFinite(id) && id > 0) {
        searchById(id);
    }
});

resetSearchBtn.addEventListener('click', clearSearch);

loadCars();
