// The Web API uses the HTTP address from Properties/launchSettings.json.
const streamUrl = "http://localhost:5260/api/notifications/stream";

const connectButton = document.querySelector("#connectButton");
const disconnectButton = document.querySelector("#disconnectButton");
const clearButton = document.querySelector("#clearButton");
const notificationList = document.querySelector("#notificationList");
const emptyMessage = document.querySelector("#emptyMessage");
const statusDot = document.querySelector("#statusDot");
const statusText = document.querySelector("#statusText");

let abortController = null;

connectButton.addEventListener("click", connectToServer);
disconnectButton.addEventListener("click", disconnectFromServer);
clearButton.addEventListener("click", clearNotifications);

async function connectToServer() {
    setConnectionState("connecting");
    abortController = new AbortController();

    try {
        const response = await fetch(streamUrl, {
            signal: abortController.signal
        });

        if (!response.ok) {
            throw new Error(`The server returned status ${response.status}.`);
        }

        if (!response.body) {
            throw new Error("This browser cannot read streaming responses.");
        }

        setConnectionState("connected");
        await readNotificationStream(response.body);
    } catch (error) {
        if (error.name === "AbortError") {
            setConnectionState("disconnected");
            return;
        }

        console.error(error);
        setConnectionState("error");
    } finally {
        abortController = null;
    }
}

async function readNotificationStream(responseBody) {
    const reader = responseBody.getReader();
    const decoder = new TextDecoder();
    let unfinishedText = "";

    while (true) {
        const { value, done } = await reader.read();

        if (done) {
            setConnectionState("disconnected");
            break;
        }

        // A network chunk can contain part of a message or several messages.
        unfinishedText += decoder.decode(value, { stream: true });
        const eventBlocks = unfinishedText.split("\n\n");

        // Keep the last block because it may not be complete yet.
        unfinishedText = eventBlocks.pop();

        for (const eventBlock of eventBlocks) {
            processEventBlock(eventBlock);
        }
    }
}

function processEventBlock(eventBlock) {
    const dataLine = eventBlock
        .split("\n")
        .find(line => line.startsWith("data:"));

    if (!dataLine) {
        return;
    }

    const jsonText = dataLine.slice("data:".length).trim();
    const notification = JSON.parse(jsonText);
    showNotification(notification);
}

function showNotification(notification) {
    emptyMessage.hidden = true;

    const card = document.createElement("article");
    card.className = "notification-card";

    const icon = document.createElement("div");
    icon.className = "notification-icon";
    icon.textContent = "!";

    const content = document.createElement("div");
    const message = document.createElement("p");
    message.className = "notification-message";
    message.textContent = notification.message;

    const label = document.createElement("span");
    label.className = "notification-label";
    label.textContent = `Notification #${notification.id}`;

    const time = document.createElement("time");
    time.className = "notification-time";
    time.textContent = notification.sentAt;

    content.append(message, label);
    card.append(icon, content, time);
    notificationList.prepend(card);
}

function disconnectFromServer() {
    if (abortController) {
        abortController.abort();
    }
}

function clearNotifications() {
    notificationList.replaceChildren();
    emptyMessage.hidden = false;
}

function setConnectionState(state) {
    statusDot.className = "status-dot";
    connectButton.disabled = state === "connecting" || state === "connected";
    disconnectButton.disabled = state !== "connecting" && state !== "connected";

    if (state === "connecting") {
        statusText.textContent = "Connecting...";
    } else if (state === "connected") {
        statusText.textContent = "Connected";
        statusDot.classList.add("connected");
    } else if (state === "error") {
        statusText.textContent = "Connection failed";
        statusDot.classList.add("error");
    } else {
        statusText.textContent = "Disconnected";
    }
}
