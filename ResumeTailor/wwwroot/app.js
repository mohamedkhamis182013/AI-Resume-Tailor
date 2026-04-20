const dropZone  = document.getElementById('dropZone');
const fileInput = document.getElementById('resumeFile');
const fileName  = document.getElementById('fileName');
const form      = document.getElementById('analyzeForm');
const submitBtn = document.getElementById('submitBtn');
const spinner   = document.getElementById('spinner');
const errorBox  = document.getElementById('errorBox');
const results   = document.getElementById('results');

fileInput.addEventListener('change', () => {
  fileName.textContent = fileInput.files[0]?.name ?? '';
});

dropZone.addEventListener('dragover', e => { e.preventDefault(); dropZone.classList.add('drag-over'); });
dropZone.addEventListener('dragleave', () => dropZone.classList.remove('drag-over'));
dropZone.addEventListener('drop', e => {
  e.preventDefault();
  dropZone.classList.remove('drag-over');
  const file = e.dataTransfer.files[0];
  if (file) {
    const dt = new DataTransfer();
    dt.items.add(file);
    fileInput.files = dt.files;
    fileName.textContent = file.name;
  }
});

form.addEventListener('submit', async e => {
  e.preventDefault();
  const file = fileInput.files[0];
  const jd   = document.getElementById('jobDescription').value.trim();
  if (!file || !jd) return;

  submitBtn.disabled = true;
  spinner.classList.add('visible');
  results.classList.remove('visible');
  errorBox.classList.remove('visible');

  const fd = new FormData();
  fd.append('resumeFile', file);
  fd.append('jobDescription', jd);

  try {
    const res = await fetch('/api/resumetailor/analyze', { method: 'POST', body: fd });
    if (!res.ok) {
      const msg = await res.text();
      throw new Error(msg || `Server error ${res.status}`);
    }
    const data = await res.json();
    renderResults(data);
  } catch (err) {
    errorBox.textContent = `Error: ${err.message}`;
    errorBox.classList.add('visible');
  } finally {
    submitBtn.disabled = false;
    spinner.classList.remove('visible');
  }
});

function renderResults(data) {
  const score = data.matchScore ?? 0;
  const tier  = score >= 70 ? 'high' : score >= 40 ? 'mid' : 'low';

  const scoreEl = document.getElementById('scoreNumber');
  scoreEl.textContent = score + '%';
  scoreEl.className   = 'score-number ' + tier;

  const bar = document.getElementById('scoreBar');
  bar.className = 'score-bar-fill ' + tier;
  setTimeout(() => bar.style.width = score + '%', 50);

  document.getElementById('summaryText').textContent = data.summary ?? '';

  renderTags('matchingTags', data.matchingSkills ?? [], 'match');
  renderTags('missingTags',  data.missingSkills  ?? [], 'missing');

  results.classList.add('visible');
  results.scrollIntoView({ behavior: 'smooth', block: 'start' });
}

function renderTags(containerId, skills, cls) {
  const el = document.getElementById(containerId);
  el.innerHTML = skills.length
    ? skills.map(s => `<span class="tag ${cls}">${s}</span>`).join('')
    : `<span style="color:#475569;font-size:0.85rem">None</span>`;
}
