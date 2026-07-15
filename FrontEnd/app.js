const state = {
  apiUrl: localStorage.getItem("octoApiUrl") || "https://localhost:7010",
  programId: null,
  program: null,
  validation: null,
  selectedPath: null
};

const $ = (id) => document.getElementById(id);
const views = {
  dashboard: $("dashboardView"),
  builder: $("builderView"),
  validation: $("validationView")
};

const sampleProgram = () => ({
  name: "Computer Science",
  rootGroup: {
    nodeType: "group",
    id: crypto.randomUUID(),
    name: "Computer Science",
    rule: "InOrder",
    requiredCount: null,
    children: [
      {
        nodeType: "group", id: crypto.randomUUID(), name: "Foundations", rule: "InOrder", requiredCount: null, children: [
          { nodeType: "step", id: crypto.randomUUID(), name: "Introduction to Computing", stepType: "Session", prerequisiteId: null },
          { nodeType: "step", id: crypto.randomUUID(), name: "Mathematics for Computing", stepType: "Course", prerequisiteId: null }
        ], prerequisiteId: null
      },
      {
        nodeType: "group", id: crypto.randomUUID(), name: "Major", rule: "Choice", requiredCount: 1, children: [
          {
            nodeType: "group", id: crypto.randomUUID(), name: "AI", rule: "InOrder", requiredCount: null, children: [
              { nodeType: "step", id: crypto.randomUUID(), name: "Machine Learning Basics", stepType: "Course", prerequisiteId: null },
              {
                nodeType: "group", id: crypto.randomUUID(), name: "Electives", rule: "Choice", requiredCount: 2, children: [
                  { nodeType: "step", id: crypto.randomUUID(), name: "Computer Vision", stepType: "Course", prerequisiteId: null },
                  { nodeType: "step", id: crypto.randomUUID(), name: "Natural Language Processing", stepType: "Course", prerequisiteId: null },
                  { nodeType: "step", id: crypto.randomUUID(), name: "Robotics", stepType: "Course", prerequisiteId: null }
                ], prerequisiteId: null
              },
              { nodeType: "step", id: crypto.randomUUID(), name: "AI Capstone", stepType: "Project", prerequisiteId: null }
            ], prerequisiteId: null
          },
          {
            nodeType: "group", id: crypto.randomUUID(), name: "IT", rule: "InOrder", requiredCount: null, children: [
              { nodeType: "step", id: crypto.randomUUID(), name: "Networks & Security", stepType: "Course", prerequisiteId: null },
              { nodeType: "step", id: crypto.randomUUID(), name: "Systems Administration", stepType: "Course", prerequisiteId: null }
            ], prerequisiteId: null
          },
          {
            nodeType: "group", id: crypto.randomUUID(), name: "Programming", rule: "InOrder", requiredCount: null, children: [
              { nodeType: "step", id: crypto.randomUUID(), name: "Algorithms & Data Structures", stepType: "Course", prerequisiteId: null },
              { nodeType: "step", id: crypto.randomUUID(), name: "Software Engineering", stepType: "Course", prerequisiteId: null }
            ], prerequisiteId: null
          }
        ], prerequisiteId: null
      },
      { nodeType: "step", id: crypto.randomUUID(), name: "Final Capstone", stepType: "Project", prerequisiteId: null }
    ],
    prerequisiteId: null
  }
});

function wireSamplePrerequisites(program) {
  const foundations = program.rootGroup.children[0];
  const major = program.rootGroup.children[1];
  const ai = major.children[0];
  const electives = ai.children[1];
  const aiCapstone = ai.children[2];
  const finalCapstone = program.rootGroup.children[2];
  major.prerequisiteId = foundations.id;
  aiCapstone.prerequisiteId = electives.id;
  finalCapstone.prerequisiteId = major.id;
  return program;
}

function setView(name) {
  Object.values(views).forEach(v => v.classList.remove("active"));
  views[name].classList.add("active");
  document.querySelectorAll(".nav-item").forEach(b => b.classList.toggle("active", b.dataset.view === name));
  const titles = {
    dashboard: ["PROGRAM DESIGNER", "Build learning paths with confidence."],
    builder: ["PROGRAM BUILDER", "Shape the learning journey."],
    validation: ["VALIDATION LAB", "Catch dependency risks before they ship."]
  };
  $("pageEyebrow").textContent = titles[name][0];
  $("pageTitle").textContent = titles[name][1];
  if (window.innerWidth < 760) $("sidebar").classList.remove("open");
}

document.querySelectorAll("[data-view]").forEach(btn => btn.addEventListener("click", () => setView(btn.dataset.view)));
document.querySelectorAll("[data-view-target]").forEach(btn => btn.addEventListener("click", () => setView(btn.dataset.viewTarget)));

function toast(message, type = "") {
  const el = document.createElement("div");
  el.className = `toast ${type}`;
  el.textContent = message;
  $("toastContainer").appendChild(el);
  setTimeout(() => el.remove(), 3500);
}

function setConnection(ok, text) {
  $("connectionDot").classList.toggle("online", ok);
  $("connectionText").textContent = text;
}

function recordRequest(method, endpoint, payload) {
  $("lastMethod").textContent = method;
  $("lastEndpoint").textContent = endpoint;
  $("lastResponse").textContent = typeof payload === "string" ? payload : JSON.stringify(payload, null, 2);
}

async function apiRequest(path, options = {}) {
  const endpoint = `${state.apiUrl.replace(/\/$/, "")}${path}`;
  try {
    const response = await fetch(endpoint, {
      headers: { "Content-Type": "application/json", ...(options.headers || {}) },
      ...options
    });
    const text = await response.text();
    let data;
    try { data = text ? JSON.parse(text) : null; } catch { data = text; }
    recordRequest(options.method || "GET", endpoint, data);
    if (!response.ok) throw new Error(typeof data === "string" ? data : (data?.title || `HTTP ${response.status}`));
    setConnection(true, "Connected");
    return data;
  } catch (error) {
    setConnection(false, "Connection failed");
    recordRequest(options.method || "GET", endpoint, error.message);
    throw error;
  }
}

function normalizeNode(node) {
  const inferredType = node.nodeType || (Array.isArray(node.children) ? "group" : "step");
  const normalized = { ...node, nodeType: inferredType };
  if (inferredType === "group") normalized.children = (node.children || []).map(normalizeNode);
  return normalized;
}

function normalizeProgram(program) {
  return { ...program, rootGroup: normalizeNode(program.rootGroup) };
}

function countNodes(node) {
  if (!node) return 0;
  return 1 + (node.nodeType === "group" ? (node.children || []).reduce((sum, c) => sum + countNodes(c), 0) : 0);
}

function updateMetrics() {
  $("metricProgram").textContent = state.program?.name || "Not created";
  $("metricNodes").textContent = state.program ? countNodes(state.program.rootGroup) : "0";
  $("metricValidation").textContent = state.validation ? (state.validation.isValid ? "Valid" : "Invalid") : "Not checked";
  $("metricWarnings").textContent = state.validation?.reachabilityWarnings?.length || "0";
  $("currentProgramId").textContent = state.programId || "Not created yet";
  $("builderProgramName").textContent = state.program?.name || "Untitled program";
  $("programNameInput").value = state.program?.name || "Untitled program";

  if (!state.program) {
    $("dashboardProgramEmpty").classList.remove("hidden");
    $("dashboardProgramSummary").classList.add("hidden");
  } else {
    $("dashboardProgramEmpty").classList.add("hidden");
    $("dashboardProgramSummary").classList.remove("hidden");
    $("dashboardProgramSummary").innerHTML = `
      <div class="summary-row"><span>Name</span><strong>${escapeHtml(state.program.name)}</strong></div>
      <div class="summary-row"><span>Program ID</span><strong>${state.programId || "Local draft"}</strong></div>
      <div class="summary-row"><span>Nodes</span><strong>${countNodes(state.program.rootGroup)}</strong></div>
      <div class="summary-row"><span>Status</span><strong>${state.validation ? (state.validation.isValid ? "Valid" : "Invalid") : "Not validated"}</strong></div>`;
  }
}

function escapeHtml(value = "") {
  return String(value).replace(/[&<>"']/g, c => ({ "&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#039;" }[c]));
}

function loadSample() {
  state.program = wireSamplePrerequisites(sampleProgram());
  state.programId = null;
  state.validation = null;
  state.selectedPath = null;
  renderTree();
  updateMetrics();
  resetValidationUI();
  toast("Computer Science sample loaded.");
}

function getNodeByPath(path) {
  if (!state.program) return null;
  if (path === "root") return state.program.rootGroup;
  const indexes = path.split(".").slice(1).map(Number);
  let node = state.program.rootGroup;
  for (const index of indexes) node = node.children[index];
  return node;
}

function getParentInfo(path) {
  if (path === "root") return null;
  const parts = path.split(".");
  const index = Number(parts.pop());
  const parentPath = parts.join(".");
  return { parent: getNodeByPath(parentPath), index, parentPath };
}

function renderTree() {
  const canvas = $("treeCanvas");
  if (!state.program) {
    canvas.innerHTML = `<div class="empty-state"><div class="empty-icon">◇</div><h4>No structure loaded</h4><p>Load the sample or create a new program.</p></div>`;
    return;
  }
  canvas.innerHTML = "";
  canvas.appendChild(renderNode(state.program.rootGroup, "root"));
}

function renderNode(node, path) {
  const wrapper = document.createElement("div");
  wrapper.className = "tree-node";
  const isGroup = node.nodeType === "group";
  const card = document.createElement("div");
  card.className = `node-card ${isGroup ? "group" : "step"} ${state.selectedPath === path ? "selected" : ""}`;
  card.dataset.path = path;

  const toggle = document.createElement("button");
  toggle.className = "node-toggle";
  toggle.textContent = isGroup ? "−" : "·";
  toggle.disabled = !isGroup;

  const icon = document.createElement("span");
  icon.className = "node-type-icon";
  icon.textContent = isGroup ? "◇" : "✓";

  const main = document.createElement("div");
  main.className = "node-main";
  main.innerHTML = `<strong>${escapeHtml(node.name)}</strong><small>${isGroup ? `${node.rule || "InOrder"} group` : `${node.stepType || "Step"}`}</small>`;

  const badges = document.createElement("div");
  badges.className = "node-badges";
  if (isGroup && node.rule === "Choice") badges.innerHTML += `<span class="node-badge">Pick ${node.requiredCount || 1} / ${(node.children || []).length}</span>`;
  if (node.prerequisiteId) badges.innerHTML += `<span class="node-badge">Prerequisite</span>`;

  card.append(toggle, icon, main, badges);
  card.addEventListener("click", (e) => {
    if (e.target === toggle) return;
    selectNode(path);
  });
  wrapper.appendChild(card);

  if (isGroup) {
    const children = document.createElement("div");
    children.className = "node-children";
    (node.children || []).forEach((child, index) => children.appendChild(renderNode(child, `${path}.${index}`)));
    toggle.addEventListener("click", () => {
      children.classList.toggle("collapsed");
      toggle.textContent = children.classList.contains("collapsed") ? "+" : "−";
    });
    wrapper.appendChild(children);
  }
  return wrapper;
}

function selectNode(path) {
  state.selectedPath = path;
  const node = getNodeByPath(path);
  $("inspectorEmpty").classList.add("hidden");
  $("inspectorForm").classList.remove("hidden");
  $("nodePathInput").value = path;
  $("nodeNameInput").value = node.name || "";
  $("nodeTypeInput").value = node.nodeType;
  $("prerequisiteInput").value = node.prerequisiteId || "";
  const isGroup = node.nodeType === "group";
  $("stepTypeField").classList.toggle("hidden", isGroup);
  $("ruleField").classList.toggle("hidden", !isGroup);
  $("requiredCountField").classList.toggle("hidden", !isGroup || node.rule !== "Choice");
  $("groupAddActions").classList.toggle("hidden", !isGroup);
  if (isGroup) {
    $("ruleInput").value = node.rule || "InOrder";
    $("requiredCountInput").value = node.requiredCount ?? "";
  } else {
    $("stepTypeInput").value = node.stepType || "";
  }
  renderTree();
}

$("ruleInput").addEventListener("change", () => {
  $("requiredCountField").classList.toggle("hidden", $("ruleInput").value !== "Choice");
});

$("inspectorForm").addEventListener("submit", (e) => {
  e.preventDefault();
  const node = getNodeByPath(state.selectedPath);
  node.name = $("nodeNameInput").value.trim();
  node.prerequisiteId = $("prerequisiteInput").value.trim() || null;
  if (node.nodeType === "group") {
    node.rule = $("ruleInput").value;
    node.requiredCount = node.rule === "Choice" ? Number($("requiredCountInput").value || 1) : null;
  } else {
    node.stepType = $("stepTypeInput").value.trim() || "Course";
  }
  state.validation = null;
  renderTree(); updateMetrics(); toast("Node updated.");
});

$("deleteNodeBtn").addEventListener("click", () => {
  if (state.selectedPath === "root") return toast("The root group cannot be deleted.", "error");
  const info = getParentInfo(state.selectedPath);
  info.parent.children.splice(info.index, 1);
  state.selectedPath = null;
  $("inspectorForm").classList.add("hidden");
  $("groupAddActions").classList.add("hidden");
  $("inspectorEmpty").classList.remove("hidden");
  renderTree(); updateMetrics(); toast("Node deleted.");
});

function addChild(type) {
  const group = getNodeByPath(state.selectedPath);
  if (!group || group.nodeType !== "group") return;
  const node = type === "group"
    ? { nodeType:"group", id:crypto.randomUUID(), name:"New Group", rule:"InOrder", requiredCount:null, children:[], prerequisiteId:null }
    : { nodeType:"step", id:crypto.randomUUID(), name:"New Step", stepType:"Course", prerequisiteId:null };
  group.children.push(node);
  renderTree(); updateMetrics(); toast(`${type === "group" ? "Group" : "Step"} added.`);
}
$("addStepBtn").addEventListener("click", () => addChild("step"));
$("addGroupBtn").addEventListener("click", () => addChild("group"));

$("programNameInput").addEventListener("input", (e) => {
  if (!state.program) return;
  state.program.name = e.target.value;
  state.program.rootGroup.name = e.target.value;
  updateMetrics(); renderTree();
});

async function createProgram() {
  if (!state.program) loadSample();
  try {
    const payload = { name: state.program.name, rootGroup: state.program.rootGroup };
    const created = await apiRequest("/api/Programs", { method:"POST", body:JSON.stringify(payload) });
    state.program = normalizeProgram(created);
    state.programId = created.id;
    state.validation = null;
    renderTree(); updateMetrics();
    toast("Program created successfully.");
  } catch (error) {
    toast(`Could not create program: ${error.message}`, "error");
  }
}

async function loadProgram(id) {
  try {
    const program = await apiRequest(`/api/Programs/${encodeURIComponent(id)}`);
    state.program = normalizeProgram(program);
    state.programId = program.id;
    state.validation = null;
    state.selectedPath = null;
    renderTree(); updateMetrics(); resetValidationUI();
    toast("Program loaded.");
    return true;
  } catch (error) {
    toast(`Could not load program: ${error.message}`, "error");
    return false;
  }
}

async function validateProgram() {
  if (!state.programId) {
    toast("Create the program via API before validating it.", "error");
    setView("builder");
    return;
  }
  try {
    const result = await apiRequest(`/api/Programs/${encodeURIComponent(state.programId)}/validate`, { method:"POST" });
    state.validation = result;
    renderValidation(result); updateMetrics();
    toast("Validation complete.");
  } catch (error) {
    toast(`Validation failed: ${error.message}`, "error");
  }
}

function renderValidation(result) {
  const errors = result.impossiblePrerequisites || [];
  const warnings = result.reachabilityWarnings || [];
  $("errorCount").textContent = errors.length;
  $("warningCount").textContent = warnings.length;
  $("errorList").innerHTML = errors.length ? errors.map(x => `<div class="result-item">${escapeHtml(x)}</div>`).join("") : `<p class="muted">No impossible prerequisites detected.</p>`;
  $("warningList").innerHTML = warnings.length ? warnings.map(x => `<div class="result-item">${escapeHtml(x)}</div>`).join("") : `<p class="muted">No reachability warnings detected.</p>`;
  const hero = $("validationHero");
  hero.className = "validation-hero " + (!result.isValid ? "invalid" : warnings.length ? "warning" : "valid");
  hero.querySelector(".validation-symbol").textContent = !result.isValid ? "×" : warnings.length ? "!" : "✓";
  hero.querySelector("h2").textContent = !result.isValid ? "Program needs attention" : warnings.length ? "Valid, with reachability risks" : "Program is valid";
  hero.querySelector("p").textContent = !result.isValid ? `${errors.length} impossible prerequisite issue(s) found.` : warnings.length ? `${warnings.length} potential reachability warning(s) found.` : "No errors or warnings were detected.";
}

function resetValidationUI() {
  $("errorCount").textContent = "0"; $("warningCount").textContent = "0";
  $("errorList").innerHTML = `<p class="muted">No validation run yet.</p>`;
  $("warningList").innerHTML = `<p class="muted">No validation run yet.</p>`;
  const hero = $("validationHero");
  hero.className = "validation-hero neutral";
  hero.querySelector(".validation-symbol").textContent = "?";
  hero.querySelector("h2").textContent = "Ready when you are";
  hero.querySelector("p").textContent = "Create or load a program, then run the validation engine.";
}

function openModal(id) { $(id).classList.remove("hidden"); }
function closeModals() { document.querySelectorAll(".modal-backdrop").forEach(m => m.classList.add("hidden")); }
document.querySelectorAll("[data-close-modal]").forEach(b => b.addEventListener("click", closeModals));
document.querySelectorAll(".modal-backdrop").forEach(m => m.addEventListener("click", e => { if (e.target === m) closeModals(); }));

$("openSettings").addEventListener("click", () => openModal("settingsModal"));
$("quickSaveApi").addEventListener("click", () => saveApi($("quickApiUrl").value));
$("saveApiUrl").addEventListener("click", () => { saveApi($("apiUrlInput").value); closeModals(); });
function saveApi(value) {
  state.apiUrl = value.trim().replace(/\/$/, "");
  localStorage.setItem("octoApiUrl", state.apiUrl);
  $("apiUrlInput").value = state.apiUrl; $("quickApiUrl").value = state.apiUrl;
  setConnection(false, "Endpoint saved"); toast("API endpoint saved.");
}

$("loadProgramBtn").addEventListener("click", () => openModal("loadModal"));
$("confirmLoadBtn").addEventListener("click", async () => {
  const id = $("loadProgramId").value.trim();
  if (!id) return toast("Enter a program ID.", "error");
  if (await loadProgram(id)) closeModals();
});

$("newProgramBtn").addEventListener("click", () => { loadSample(); setView("builder"); });
$("heroCreateBtn").addEventListener("click", () => { loadSample(); setView("builder"); });
$("heroSampleBtn").addEventListener("click", () => { loadSample(); setView("builder"); });
$("emptySampleBtn").addEventListener("click", () => { loadSample(); setView("builder"); });
$("resetSampleBtn").addEventListener("click", loadSample);
$("createApiBtn").addEventListener("click", createProgram);
$("validateBtn").addEventListener("click", validateProgram);
$("mobileMenu").addEventListener("click", () => $("sidebar").classList.toggle("open"));

$("expandAllBtn").addEventListener("click", () => document.querySelectorAll(".node-children").forEach(x => x.classList.remove("collapsed")));
$("collapseAllBtn").addEventListener("click", () => document.querySelectorAll(".node-children").forEach(x => x.classList.add("collapsed")));

$("apiUrlInput").value = state.apiUrl;
$("quickApiUrl").value = state.apiUrl;
renderTree();
updateMetrics();
