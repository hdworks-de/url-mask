importScripts("common.js");

const HOST = "urlmask.helper";
const COLORS = { off: "#5f6368", connecting: "#b06000", on: "#188038", missing: "#d93025", error: "#d93025", unsure: "#d93025", unsupported: "#d93025" };

let port = null;
let retry = 0;
let retryTimer = null;
let state = "off";
let lastReport = 0;
let doubtSince = 0;

function setState(next) {
  if (next === state) return;
  state = next;
  chrome.runtime.sendMessage({ type: "state", state }).catch(() => {});
  showBadge();
}

async function showBadge() {
  const now = state;
  const t = stringsFor((await getSettings()).lang);
  if (state !== now) return;
  const text = { off: "", connecting: "…", on: t.badge }[now] ?? "!";
  chrome.action.setBadgeText({ text });
  chrome.action.setBadgeBackgroundColor({ color: COLORS[now] });
  chrome.action.setTitle({ title: `${t.name}: ${t[now]}` });
}

async function judge(msg) {
  const windows = await chrome.windows.getAll({ windowTypes: ["normal"] });
  const expected = windows.filter((w) => w.state !== "minimized" && w.state !== "fullscreen").length;
  if (msg.enabled && msg.masked === msg.total && msg.masked >= expected) {
    doubtSince = 0;
    return "on";
  }
  doubtSince ||= Date.now();
  return Date.now() - doubtSince > 4000 ? "unsure" : "connecting";
}

setInterval(() => {
  if (port && Date.now() - lastReport > 7000) setState("unsure");
}, 2000);

async function origin() {
  const windows = await chrome.windows.getAll({ windowTypes: ["normal"] });
  const last = await chrome.windows.getLastFocused().catch(() => null);
  return { windows: windows.length, normal: last?.type === "normal", focused: last?.type === "normal" && last.focused };
}

async function apply(byUser = false) {
  clearTimeout(retryTimer);
  const { windows, normal, focused } = await origin();
  const s = await getSettings();
  if (!s.enabled) {
    if (port) port.disconnect();
    port = null;
    retry = 0;
    setState("off");
    return;
  }
  if (!port) {
    setState("connecting");
    lastReport = Date.now();
    doubtSince = 0;
    const p = chrome.runtime.connectNative(HOST);
    port = p;
    p.onMessage.addListener(async (msg) => {
      if (port !== p) return;
      retry = 0;
      lastReport = Date.now();
      if (msg.profile) saveProfile(msg.profile);
      const verdict = await judge(msg);
      if (port === p) setState(verdict);
    });
    p.onDisconnect.addListener(async () => {
      const reason = chrome.runtime.lastError?.message ?? "";
      if (port !== p) return;
      port = null;
      if (/not found|forbidden/i.test(reason)) {
        const { os } = await chrome.runtime.getPlatformInfo();
        if (!port) setState(os === "win" ? "missing" : "unsupported");
        return;
      }
      console.warn("Helper disconnected:", reason);
      setState("error");
      if (retry < 5) retryTimer = setTimeout(() => apply(), 300 * 2 ** retry++);
    });
  }
  port.postMessage({
    enabled: true,
    tabs: s.tabs,
    match: s.style === "match",
    bar: s.bar,
    text: s.text,
    caption: s.caption,
    names: s.tabName.split(",").map((n) => n.trim()),
    profile: s.profile,
    windows,
    here: byUser && normal,
    focused,
  });
}

async function saveProfile(profile) {
  if ((await getSettings()).profile !== profile) chrome.storage.local.set({ profile });
}

const tabsMoving = () => port?.postMessage({ tabsMoving: true });
for (const event of ["onCreated", "onRemoved", "onMoved", "onAttached", "onDetached"])
  chrome.tabs[event].addListener(tabsMoving);

chrome.windows.onFocusChanged.addListener(async () => {
  const { focused } = await origin();
  port?.postMessage({ focused });
});

chrome.commands.onCommand.addListener(async (command) => {
  if (command !== "toggle-mask") return;
  const { enabled } = await getSettings();
  await chrome.storage.local.set({ enabled: !enabled });
});

chrome.storage.onChanged.addListener((changes, area) => {
  if (area !== "local" || Object.keys(changes).join() === "profile") return;
  retry = 0;
  apply(changes.enabled?.newValue === true);
  if (changes.lang) showBadge();
});

chrome.runtime.onMessage.addListener((msg, _sender, reply) => {
  if (msg.type === "get-state") reply({ state, version: VERSION });
  if (msg.type === "retry") {
    port?.disconnect();
    port = null;
    retry = 0;
    apply();
  }
});

chrome.runtime.onStartup.addListener(() => {});
apply();
