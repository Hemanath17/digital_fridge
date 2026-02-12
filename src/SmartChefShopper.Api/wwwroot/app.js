// Smart Chef & Shopper - Frontend JavaScript
// Phase 1: Digital Fridge Dashboard

const API_BASE_URL = '/api';

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    initializeEventListeners();
    loadExpiringItems(7); // Default to 7 days
});

// Event Listeners Setup
function initializeEventListeners() {
    const daysFilter = document.getElementById('days-filter');
    const refreshBtn = document.getElementById('refresh-btn');
    const loadInventoryBtn = document.getElementById('load-inventory-btn');
    const addInventoryForm = document.getElementById('add-inventory-form');
    const inventoryTable = document.getElementById('inventory-table');
    const aiRecipeForm = document.getElementById('ai-recipe-form');
    const editAiIngredientsBtn = document.getElementById('edit-ai-ingredients-btn');
    const saveAiRecipeBtn = document.getElementById('save-ai-recipe-btn');
    const chatForm = document.getElementById('chat-form');

    if (daysFilter) {
        daysFilter.addEventListener('change', (e) => {
            const days = parseInt(e.target.value);
            loadExpiringItems(days);
        });
    }

    if (refreshBtn) {
        refreshBtn.addEventListener('click', () => {
            const days = parseInt(document.getElementById('days-filter').value);
            loadExpiringItems(days);
        });
    }

    if (loadInventoryBtn) {
        loadInventoryBtn.addEventListener('click', loadAllInventory);
    }

    if (addInventoryForm) {
        addInventoryForm.addEventListener('submit', handleAddInventorySubmit);
    }

    if (inventoryTable) {
        inventoryTable.addEventListener('click', handleInventoryTableClick);
    }

    if (aiRecipeForm) {
        aiRecipeForm.addEventListener('submit', handleAiRecipeSubmit);
    }

    if (editAiIngredientsBtn) {
        editAiIngredientsBtn.addEventListener('click', handleEditAiIngredientsClick);
    }

    if (saveAiRecipeBtn) {
        saveAiRecipeBtn.addEventListener('click', handleSaveAiRecipeClick);
    }

    if (chatForm) {
        chatForm.addEventListener('submit', handleChatSubmit);
    }
}

// Load expiring items from API
async function loadExpiringItems(days = 7) {
    const loadingEl = document.getElementById('loading');
    const errorEl = document.getElementById('error-message');
    const tbody = document.getElementById('expiring-items-tbody');

    try {
        showLoading(true);
        hideError();

        const response = await fetch(`${API_BASE_URL}/inventory/expiring?days=${days}`);
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const items = await response.json();
        displayExpiringItems(items);
    } catch (error) {
        console.error('Error loading expiring items:', error);
        showError('Failed to load expiring items. Please check if the API is running.');
        tbody.innerHTML = '<tr><td colspan="5" class="empty-state">No data available</td></tr>';
    } finally {
        showLoading(false);
    }
}

// Display expiring items in table
function displayExpiringItems(items) {
    const tbody = document.getElementById('expiring-items-tbody');

    if (!items || items.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" class="empty-state">No items expiring in the selected timeframe</td></tr>';
        return;
    }

    tbody.innerHTML = items.map(item => {
        const expiryDate = new Date(item.expiryDate);
        const daysUntilExpiry = calculateDaysUntilExpiry(expiryDate);
        const rowClass = getExpiryRowClass(daysUntilExpiry);

        return `
            <tr class="${rowClass}">
                <td>${escapeHtml(item.itemName)}</td>
                <td>${item.quantity} ${item.unit || ''}</td>
                <td>${escapeHtml(item.category || 'N/A')}</td>
                <td>${formatDate(expiryDate)}</td>
                <td>${daysUntilExpiry} ${daysUntilExpiry === 1 ? 'day' : 'days'}</td>
            </tr>
        `;
    }).join('');
}

// Load all inventory items
async function loadAllInventory() {
    const loadingEl = document.getElementById('loading');
    const errorEl = document.getElementById('error-message');
    const table = document.getElementById('inventory-table');
    const tbody = document.getElementById('inventory-tbody');

    try {
        showLoading(true);
        hideError();

        const response = await fetch(`${API_BASE_URL}/inventory`);
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const items = await response.json();
        displayInventoryItems(items);
        table.style.display = 'table';
    } catch (error) {
        console.error('Error loading inventory:', error);
        showError('Failed to load inventory. Please check if the API is running.');
        tbody.innerHTML = '<tr><td colspan="6" class="empty-state">No data available</td></tr>';
    } finally {
        showLoading(false);
    }
}

// Display all inventory items
function displayInventoryItems(items) {
    const tbody = document.getElementById('inventory-tbody');

    if (!items || items.length === 0) {
        tbody.innerHTML = '<tr><td colspan="7" class="empty-state">No inventory items found</td></tr>';
        return;
    }

    tbody.innerHTML = items.map(item => {
        const expiryDate = new Date(item.expiryDate);
        const dateAdded = new Date(item.dateAdded);

        return `
            <tr>
                <td>${escapeHtml(item.itemName)}</td>
                <td>${item.quantity}</td>
                <td>${item.unit || 'N/A'}</td>
                <td>${escapeHtml(item.category || 'N/A')}</td>
                <td>${formatDate(expiryDate)}</td>
                <td>${formatDate(dateAdded)}</td>
                <td class="actions-cell">
                    <button type="button" class="btn-danger" data-action="delete" data-id="${item.id}">Delete</button>
                </td>
            </tr>
        `;
    }).join('');
}

// Utility Functions
function calculateDaysUntilExpiry(expiryDate) {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const expiry = new Date(expiryDate);
    expiry.setHours(0, 0, 0, 0);
    const diffTime = expiry - today;
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    return diffDays;
}

function getExpiryRowClass(daysUntilExpiry) {
    if (daysUntilExpiry < 0) return 'expired';
    if (daysUntilExpiry === 0) return 'expiring-today';
    if (daysUntilExpiry <= 3) return 'expiring-soon';
    return '';
}

function formatDate(date) {
    if (!date || isNaN(date.getTime())) return 'N/A';
    return date.toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
    });
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function showLoading(show) {
    const loadingEl = document.getElementById('loading');
    if (loadingEl) {
        loadingEl.style.display = show ? 'block' : 'none';
    }
}

function showError(message) {
    const errorEl = document.getElementById('error-message');
    if (errorEl) {
        errorEl.textContent = message;
        errorEl.style.display = 'block';
    }
}

function hideError() {
    const errorEl = document.getElementById('error-message');
    if (errorEl) {
        errorEl.style.display = 'none';
    }
}

// AI Recipe ingredient extraction
let lastAiRecipe = null;
let aiEditMode = false;

async function handleAiRecipeSubmit(event) {
    event.preventDefault();

    const input = document.getElementById('ai-recipe-name');
    const tbody = document.getElementById('ai-ingredients-tbody');
    const saveBtn = document.getElementById('save-ai-recipe-btn');
    const editBtn = document.getElementById('edit-ai-ingredients-btn');
    if (!input || !tbody) return;

    const dishName = input.value.trim();
    if (!dishName) return;

    try {
        showLoading(true);
        hideError();

        const response = await fetch(`${API_BASE_URL}/ai/recipes/ingredients`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ dishName })
        });

        if (!response.ok) {
            const text = await response.text();
            throw new Error(`AI ingredients failed: ${response.status} ${text}`);
        }

        const data = await response.json();
        const ingredients = data.ingredients || [];

        if (!ingredients.length) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="4" class="empty-state">
                        AI ingredients are not available. Ensure the Gemini API key is configured.
                    </td>
                </tr>
            `;
            return;
        }

        lastAiRecipe = { dishName, ingredients };
        aiEditMode = false;

        if (saveBtn) {
            saveBtn.disabled = false;
        }
        if (editBtn) {
            editBtn.disabled = false;
            editBtn.textContent = 'Edit Ingredients';
        }

        tbody.innerHTML = ingredients.map(i => `
            <tr>
                <td>${escapeHtml(i.ingredientName)}</td>
                <td>${i.quantity}</td>
                <td>${i.unit || ''}</td>
                <td>${escapeHtml(i.notes || '')}</td>
            </tr>
        `).join('');
    } catch (error) {
        console.error('Error getting AI ingredients:', error);
        tbody.innerHTML = `
            <tr>
                <td colspan="4" class="empty-state">
                    Failed to analyze recipe. Please try again.
                </td>
            </tr>
        `;
    } finally {
        showLoading(false);
    }
}

function handleEditAiIngredientsClick() {
    const tbody = document.getElementById('ai-ingredients-tbody');
    const btn = document.getElementById('edit-ai-ingredients-btn');
    if (!tbody || !btn) return;

    const rows = Array.from(tbody.querySelectorAll('tr'));
    if (!rows.length) return;

    // If currently in edit mode, turn it off and sync back into lastAiRecipe.
    if (aiEditMode) {
        const ingredients = [];
        for (const row of rows) {
            const cells = row.querySelectorAll('td');
            if (cells.length < 4) continue;

            const name = cells[0].textContent.trim();
            if (!name) continue;

            const quantityText = cells[1].textContent.trim();
            const quantity = parseFloat(quantityText) || 0;
            const unit = cells[2].textContent.trim() || null;
            const notes = cells[3].textContent.trim() || null;

            ingredients.push({
                ingredientName: name,
                quantity,
                unit,
                notes
            });

            for (const cell of cells) {
                cell.contentEditable = 'false';
            }
        }

        if (lastAiRecipe) {
            lastAiRecipe.ingredients = ingredients;
        }

        aiEditMode = false;
        btn.textContent = 'Edit Ingredients';
        return;
    }

    // Enable edit mode
    for (const row of rows) {
        const cells = row.querySelectorAll('td');
        if (cells.length < 4) continue;
        for (const cell of cells) {
            cell.contentEditable = 'true';
        }
    }

    aiEditMode = true;
    btn.textContent = 'Done Editing';
}

async function handleSaveAiRecipeClick() {
    if (!lastAiRecipe || !lastAiRecipe.ingredients || !lastAiRecipe.ingredients.length) {
        showError('Analyze a recipe first, then save it.');
        return;
    }

    try {
        showLoading(true);
        hideError();

        const payload = {
            recipeName: lastAiRecipe.dishName,
            description: 'AI-generated recipe ingredients',
            instructions: null,
            prepTimeMinutes: null,
            cookTimeMinutes: null,
            servings: 2,
            ingredients: lastAiRecipe.ingredients.map(i => ({
                ingredientName: i.ingredientName,
                quantity: i.quantity,
                unit: i.unit,
                notes: i.notes
            }))
        };

        const response = await fetch(`${API_BASE_URL}/recipes`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(payload)
        });

        if (!response.ok) {
            const text = await response.text();
            throw new Error(`Saving recipe failed: ${response.status} ${text}`);
        }

        window.alert('Recipe saved successfully. You can now chat about it with the Kitchen Assistant.');
    } catch (error) {
        console.error('Error saving AI recipe:', error);
        showError('Failed to save recipe. Please try again.');
    } finally {
        showLoading(false);
    }
}

// Add / Delete inventory items
async function handleAddInventorySubmit(event) {
    event.preventDefault();

    const form = event.target;
    const itemNameInput = document.getElementById('item-name');
    const quantityInput = document.getElementById('quantity');
    const unitInput = document.getElementById('unit');
    const categoryInput = document.getElementById('category');
    const expiryDateInput = document.getElementById('expiry-date');

    const itemName = itemNameInput.value.trim();
    const quantity = parseFloat(quantityInput.value);
    const unit = unitInput.value.trim();
    const category = categoryInput.value.trim();
    const expiryDate = expiryDateInput.value;

    if (!itemName || !expiryDate || isNaN(quantity) || quantity <= 0) {
        showError('Please provide a valid item name, positive quantity, and expiry date.');
        return;
    }

    try {
        showLoading(true);
        hideError();

        const response = await fetch(`${API_BASE_URL}/inventory`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                itemName,
                quantity,
                unit: unit || null,
                category: category || null,
                expiryDate
            })
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Failed to add item: ${response.status} ${errorText}`);
        }

        form.reset();
        // Refresh lists
        const days = parseInt(document.getElementById('days-filter').value);
        await loadExpiringItems(days);
        await loadAllInventory();
    } catch (error) {
        console.error('Error adding inventory item:', error);
        showError('Failed to add inventory item. Please try again.');
    } finally {
        showLoading(false);
    }
}

async function handleInventoryTableClick(event) {
    const target = event.target;
    if (!(target instanceof HTMLButtonElement)) {
        return;
    }

    const action = target.getAttribute('data-action');
    const id = target.getAttribute('data-id');
    if (action === 'delete' && id) {
        const confirmDelete = window.confirm('Are you sure you want to delete this item?');
        if (!confirmDelete) {
            return;
        }

        await deleteInventoryItem(parseInt(id, 10));
    }
}

async function deleteInventoryItem(id) {
    try {
        showLoading(true);
        hideError();

        const response = await fetch(`${API_BASE_URL}/inventory/${id}`, {
            method: 'DELETE'
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Failed to delete item: ${response.status} ${errorText}`);
        }

        const days = parseInt(document.getElementById('days-filter').value);
        await loadExpiringItems(days);
        await loadAllInventory();
    } catch (error) {
        console.error('Error deleting inventory item:', error);
        showError('Failed to delete inventory item. Please try again.');
    } finally {
        showLoading(false);
    }
}

// Chat assistant
async function handleChatSubmit(event) {
    event.preventDefault();

    const input = document.getElementById('chat-input');
    const messagesEl = document.getElementById('chat-messages');
    if (!input || !messagesEl) return;

    const text = input.value.trim();
    if (!text) return;

    appendChatMessage('user', text);
    input.value = '';

    try {
        const response = await fetch(`${API_BASE_URL}/chat`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ message: text })
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Chat request failed: ${response.status} ${errorText}`);
        }

        const data = await response.json();
        appendChatMessage('bot', data.reply || 'I could not answer that. Please try again.');
    } catch (error) {
        console.error('Error calling chat assistant:', error);
        appendChatMessage('bot', 'Something went wrong while contacting the assistant.');
    }
}

function appendChatMessage(sender, text) {
    const messagesEl = document.getElementById('chat-messages');
    if (!messagesEl) return;

    const wrapper = document.createElement('div');
    wrapper.className = `chat-message ${sender}`;

    const bubble = document.createElement('div');
    bubble.className = 'chat-bubble';
    bubble.textContent = text;

    wrapper.appendChild(bubble);
    messagesEl.appendChild(wrapper);
    messagesEl.scrollTop = messagesEl.scrollHeight;
}

