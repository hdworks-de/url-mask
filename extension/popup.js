const $ = (id) => document.getElementById(id);
const save = (values) => chrome.storage.local.set(values);

let settings = DEFAULTS;
let state = "off";
let shortcut = "";

function render() {
  const t = stringsFor(settings.lang);
  document.documentElement.lang = t === STRINGS.de ? "de" : "en";
  for (const el of document.querySelectorAll("[data-t]")) el.textContent = t[el.dataset.t];

  const bad = ["missing", "error", "unsure", "unsupported"].includes(state);
  $("status").textContent = t[state];
  $("status").className = bad ? "bad" : state === "on" ? "on" : "";
  $("retry").hidden = !bad || state === "unsupported";
  $("helper").hidden = state !== "missing";

  $("enabled").checked = settings.enabled;
  $("tabs").checked = settings.tabs;
  document.querySelector(`[name=style][value=${settings.style}]`).checked = true;
  $("bar-row").hidden = settings.style !== "custom";
  $("bar").value = settings.bar;
  $("text").value = settings.text;
  $("lang").value = settings.lang;
  $("caption").placeholder = t.captionHint;
  $("tabName").placeholder = t.tabNameHint;
  $("tabName").disabled = !settings.tabs;
  for (const id of ["caption", "tabName"]) if (document.activeElement !== $(id)) $(id).value = settings[id];

  const bar = $("preview").firstElementChild;
  bar.textContent = settings.caption;
  bar.style.color = settings.text;
  bar.style.background = settings.style === "custom" ? settings.bar : "none";
  $("shortcut").textContent = shortcut ? t.shortcut + shortcut : t.noShortcut;
}

for (const id of ["enabled", "tabs"]) $(id).addEventListener("change", (e) => save({ [id]: e.target.checked }));
for (const id of ["bar", "text", "caption", "tabName"]) $(id).addEventListener("input", (e) => save({ [id]: e.target.value }));
for (const r of document.querySelectorAll("[name=style]")) r.addEventListener("change", () => save({ style: r.value }));
$("lang").addEventListener("change", (e) => {
  const lang = e.target.value;
  const isAd = Object.values(STRINGS).some((t) => t.ad === settings.caption);
  save(isAd ? { lang, caption: stringsFor(lang).ad } : { lang });
});
$("example").addEventListener("click", () =>
  save({ style: "custom", bar: "#000000", text: "#ffd400", caption: stringsFor(settings.lang).ad }));
$("helper").addEventListener("click", () => chrome.tabs.create({ url: HELPER_URL }));
$("retry").addEventListener("click", () => chrome.runtime.sendMessage({ type: "retry" }));

chrome.runtime.onMessage.addListener((msg) => { if (msg.type === "state") { state = msg.state; render(); } });
chrome.storage.onChanged.addListener(async () => { settings = await getSettings(); render(); });

(async () => {
  settings = await getSettings();
  render();
  const reply = await chrome.runtime.sendMessage({ type: "get-state" });
  if (reply.version !== VERSION && localStorage.getItem("reloadedFor") !== VERSION) {
    localStorage.setItem("reloadedFor", VERSION);
    chrome.runtime.reload();
    return;
  }
  state = reply.state;
  shortcut = (await chrome.commands.getAll()).find((c) => c.name === "toggle-mask")?.shortcut ?? "";
  render();
})();
