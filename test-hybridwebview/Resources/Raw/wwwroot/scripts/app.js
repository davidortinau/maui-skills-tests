// JavaScript functions that can be called from C#

function addNumbers(a, b) {
    log(`JS: addNumbers(${a}, ${b}) called`);
    return a + b;
}

function greetPerson(name) {
    log(`JS: greetPerson("${name}") called`);
    return `Hello, ${name} from JavaScript!`;
}

function getPerson(id) {
    log(`JS: getPerson(${id}) called`);
    return {
        id: id,
        name: `Person_${id}`,
        email: `person${id}@example.com`
    };
}

function updatePageContent(message) {
    log(`JS: updatePageContent received: ${message}`);
    return true;
}

// Call C# methods from JavaScript using InvokeDotNet

async function callCSharpGreet() {
    try {
        log('JS: Calling C# Greet method...');
        const result = await window.HybridWebView.InvokeDotNet('Greet', ['World']);
        log(`JS: C# Greet returned: ${result}`);
    } catch (error) {
        log(`JS Error: ${error.message}`);
    }
}

async function callCSharpGetPerson() {
    try {
        log('JS: Calling C# GetPerson method...');
        const result = await window.HybridWebView.InvokeDotNet('GetPerson', [42]);
        log(`JS: C# GetPerson returned: ${JSON.stringify(result)}`);
    } catch (error) {
        log(`JS Error: ${error.message}`);
    }
}

function sendRawMessage() {
    log('JS: Sending raw message to C#...');
    window.HybridWebView.SendRawMessage('Hello from JavaScript! Time: ' + new Date().toISOString());
}

// Listen for raw messages from C#
window.addEventListener('HybridWebViewMessageReceived', function(e) {
    log(`JS: Received raw message from C#: ${e.detail.message}`);
});

// Helper to display logs in the page
function log(message) {
    const output = document.getElementById('output');
    const entry = document.createElement('div');
    entry.className = 'log-entry';
    entry.textContent = `[${new Date().toLocaleTimeString()}] ${message}`;
    output.insertBefore(entry, output.firstChild);
    console.log(message);
}

// Initial log when page loads
log('JS: Page loaded and ready');
