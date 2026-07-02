document.getElementById('menuToggle')?.addEventListener('click', () => document.getElementById('sidebar')?.classList.toggle('open'));

document.getElementById('analyzeForm')?.addEventListener('submit', event => {
  const button = event.currentTarget.querySelector('button[type="submit"]');
  if (button) { button.disabled = true; button.textContent = 'Analyzing…'; }
});

document.getElementById('testConnection')?.addEventListener('click', async () => {
  const endpoint = document.getElementById('apiEndpoint')?.value;
  const output = document.getElementById('connectionResult');
  if (!output || !endpoint) return;
  output.textContent = 'Testing connection…';
  try {
    const response = await fetch(endpoint, { method: 'GET', signal: AbortSignal.timeout(3000) });
    output.textContent = response.ok ? 'Connected successfully.' : `Endpoint responded with HTTP ${response.status}.`;
  } catch { output.textContent = 'Not connected. The Razor UI remains in demo mode.'; }
});

document.getElementById('csvFile')?.addEventListener('change', event => {
  const name = event.target.files?.[0]?.name || 'Choose a CSV file';
  const output = document.getElementById('uploadFileName');
  if (output) output.textContent = name;
});
