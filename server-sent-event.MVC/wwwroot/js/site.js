const apiBaseUrl = window.productApiBaseUrl;
const productsUrl = `${apiBaseUrl}/api/products`;
const $ = selector => document.querySelector(selector);
const productForm = $("#productForm");
const productIdInput = $("#productId");
const productNameInput = $("#productName");
const descriptionInput = $("#description");
const priceInput = $("#price");
const stockInput = $("#stockQuantity");
const formTitle = $("#formTitle");
const formMessage = $("#formMessage");
const saveButton = $("#saveButton");
const cancelButton = $("#cancelButton");
const productsTable = $("#productsTable");
const productsBody = $("#productsBody");
const productCount = $("#productCount");
const tableMessage = $("#tableMessage");
const connectionStatus = $("#connectionStatus");
const connectionText = $("#connectionText");
const updateToast = $("#updateToast");
let products = [];
let toastTimer;

productForm.addEventListener("submit", saveProduct);
cancelButton.addEventListener("click", resetForm);
$("#refreshButton").addEventListener("click", loadProducts);
loadProducts();
connectToProductEvents();

async function loadProducts() {
    try {
        const response = await fetch(productsUrl);
        await ensureSuccess(response);
        const result = await response.json();
        products = result.data.products;
        renderProducts();
    } catch (error) {
        productsTable.hidden = true;
        tableMessage.hidden = false;
        tableMessage.textContent = `Could not load products. ${error.message}`;
    }
}

function renderProducts() {
    productsBody.replaceChildren();
    productCount.textContent = products.length;
    if (products.length === 0) {
        productsTable.hidden = true;
        tableMessage.hidden = false;
        tableMessage.textContent = "No products yet. Add the first product using the form.";
        return;
    }
    tableMessage.hidden = true;
    productsTable.hidden = false;
    for (const product of products) {
        const row = document.createElement("tr");
        row.append(createProductCell(product), createCell(formatCurrency(product.price)), createCell(product.stockQuantity), createCell(formatDate(product.updatedAt ?? product.createdAt)), createActionCell(product));
        productsBody.append(row);
    }
}

function createProductCell(product) {
    const cell = document.createElement("td");
    const name = document.createElement("span");
    const description = document.createElement("span");
    name.className = "product-name";
    name.textContent = product.productName;
    description.className = "product-description";
    description.textContent = product.description || "No description";
    cell.append(name, description);
    return cell;
}

function createCell(value) { const cell = document.createElement("td"); cell.textContent = value; return cell; }

function createActionCell(product) {
    const cell = document.createElement("td");
    const actions = document.createElement("div");
    const editButton = document.createElement("button");
    const deleteButton = document.createElement("button");
    actions.className = "actions";
    editButton.className = "row-button";
    editButton.type = "button";
    editButton.textContent = "Edit";
    editButton.addEventListener("click", () => editProduct(product));
    deleteButton.className = "row-button delete";
    deleteButton.type = "button";
    deleteButton.textContent = "Delete";
    deleteButton.addEventListener("click", () => deleteProduct(product));
    actions.append(editButton, deleteButton);
    cell.append(actions);
    return cell;
}

async function saveProduct(event) {
    event.preventDefault();
    formMessage.textContent = "";
    saveButton.disabled = true;
    const productId = productIdInput.value;
    const request = { productName: productNameInput.value, description: descriptionInput.value, price: Number(priceInput.value), stockQuantity: Number(stockInput.value) };
    try {
        const response = await fetch(productId ? `${productsUrl}/${productId}` : productsUrl, { method: productId ? "PUT" : "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(request) });
        await ensureSuccess(response);
        resetForm();
        await loadProducts();
    } catch (error) {
        formMessage.textContent = error.message;
    } finally {
        saveButton.disabled = false;
    }
}

function editProduct(product) {
    productIdInput.value = product.productId;
    productNameInput.value = product.productName;
    descriptionInput.value = product.description || "";
    priceInput.value = product.price;
    stockInput.value = product.stockQuantity;
    formTitle.textContent = "Edit product";
    saveButton.textContent = "Update product";
    cancelButton.hidden = false;
    formMessage.textContent = "";
    productNameInput.focus();
    window.scrollTo({ top: 0, behavior: "smooth" });
}

async function deleteProduct(product) {
    if (!window.confirm(`Delete “${product.productName}”?`)) return;
    try {
        const response = await fetch(`${productsUrl}/${product.productId}`, { method: "DELETE" });
        await ensureSuccess(response);
        await loadProducts();
    } catch (error) { showToast(error.message); }
}

function resetForm() {
    productForm.reset();
    productIdInput.value = "";
    formTitle.textContent = "Add a product";
    saveButton.textContent = "Save product";
    cancelButton.hidden = true;
    formMessage.textContent = "";
}

function connectToProductEvents() {
    const eventSource = new EventSource(`${productsUrl}/events`);
    eventSource.addEventListener("connected", () => setConnectionState(true));
    eventSource.addEventListener("product-changed", async event => {
        const productEvent = JSON.parse(event.data);
        await loadProducts();
        showToast(`Product ${productEvent.Action}. Live data refreshed.`);
    });
    eventSource.onerror = () => setConnectionState(false);
}

function setConnectionState(isConnected) {
    connectionStatus.className = isConnected ? "connection-status connected" : "connection-status disconnected";
    connectionText.textContent = isConnected ? "Live updates connected" : "Reconnecting to updates...";
}

async function ensureSuccess(response) {
    if (response.ok) return;
    let message = `Request failed with status ${response.status}.`;
    try { const error = await response.json(); message = error.message || message; } catch { }
    throw new Error(message);
}

function formatCurrency(value) { return new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" }).format(value); }
function formatDate(value) { return new Intl.DateTimeFormat("en-US", { dateStyle: "medium", timeStyle: "short" }).format(new Date(value)); }
function showToast(message) { clearTimeout(toastTimer); updateToast.textContent = message; updateToast.classList.add("visible"); toastTimer = setTimeout(() => updateToast.classList.remove("visible"), 2600); }
