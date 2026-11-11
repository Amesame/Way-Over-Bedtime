"use strict";

const byId = id => document.getElementById(id);
const art = "../..";
const current = "../approved";
const bedroom = art + "/approved/bedroom-base-v02.png";
const assets = Object.fromEntries(batch.assets.map(asset => [asset.id, asset]));
const outcomes = [
  { id: "win-fight", night: 1, title: "Night 1 cleared", description: "Panda reached 0 HP. Night 2 is available.", game: "fight", score: "0 HP", win: true },
  { id: "win-jump", night: 2, title: "Night 2 cleared", description: "Passed 100 obstacles. Night 3 is available.", game: "jump", score: "100 / 100", win: true },
  { id: "win-lane", night: 3, title: "Night 3 cleared", description: "Passed 50 rows. All nights completed.", game: "lane", score: "50 / 50", win: true },
  { id: "mother", night: 1, title: "Caught by Mother", description: "Hide the phone and keep two fingers held through inspection.", portrait: "mother-jumpscare-v01" },
  { id: "father", night: 2, title: "Caught by Father", description: "Keep the phone hidden and eyes closed through his recheck.", portrait: "father-jumpscare-v01" },
  { id: "shadow", night: 3, title: "Caught by Shadow", description: "Keep eyes open and hold Flashlight after hiding the phone.", portrait: "shadow-jumpscare-v01" },
  { id: "jump-obstacle", night: 2, title: "Hit an obstacle", description: "Jumping Panda collided with a rock.", game: "jump", score: "Obstacle" },
  { id: "lane-obstacle", night: 3, title: "Hit an obstacle", description: "Panda ran into a blocked lane.", game: "lane", score: "Obstacle" }
];

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text) node.textContent = text;
  return node;
}
function image(path, className, alt = "") {
  const node = element("img", className);
  node.src = path;
  node.alt = alt;
  return node;
}
function icon(name) {
  return image(current + "/icons/" + name + "-v01.svg");
}
function figure(content, caption) {
  const card = element("figure");
  card.append(content, element("figcaption", "", caption));
  return card;
}

function addSprite(scene, id, x, ground, height) {
  const a = assets[id];
  const [left, top, right, bottom] = a.visible_bounds_alpha_16;
  const w = right - left;
  const h = bottom - top;
  const width = height * w / h * 428 / 970;
  const wrapper = element("div", "sprite");
  Object.assign(wrapper.style, {
    left: (x - width / 2) + "%",
    top: (ground - height) + "%",
    width: width + "%",
    height: height + "%"
  });
  const node = image(art + "/batch-03/" + a.file);
  Object.assign(node.style, {
    left: (-left / w * 100) + "%",
    top: (-top / h * 100) + "%",
    width: (a.width / w * 100) + "%",
    height: (a.height / h * 100) + "%"
  });
  wrapper.append(node);
  scene.append(wrapper);
}

function minigame(outcome) {
  const panel = element("div", "inset");
  if (outcome.game === "fight") {
    panel.append(image(current + "/fight-arena-v01.png", "layer"));
    addSprite(panel, "C01", 34, 82, 59);
    addSprite(panel, "C05", 64, 82, 43);
  } else if (outcome.game === "jump") {
    panel.append(image(art + "/batch-03/" + assets.C09.file, "layer"));
    addSprite(panel, "C10", 43, 82, 14);
    addSprite(panel, outcome.win ? "C07" : "C06", outcome.win ? 44 : 34, outcome.win ? 61 : 82, 39);
  } else {
    panel.append(image(art + "/batch-03/" + assets.C11.file, "layer"));
    panel.append(image(art + "/batch-03/approved/lane-guides-v01.svg", "layer"));
    addSprite(panel, "C12", outcome.win ? 63 : 50, 70, 18);
    addSprite(panel, "C08", 50, 88, 33);
  }
  panel.append(element("span", "score", outcome.score));
  return panel;
}

function action(label, iconName) {
  const node = element("span", iconName ? "action secondary" : "action");
  if (iconName) node.append(icon(iconName));
  node.append(label);
  return node;
}

function result(outcome) {
  const stage = element("article", "scene");
  stage.setAttribute("aria-label", outcome.title);
  stage.append(image(outcome.win ? current + "/bedroom-dawn-v01.png" : bedroom, "layer"));
  stage.append(element("div", "layer tint"));
  if (outcome.portrait) {
    stage.append(image(art + "/batch-02/approved/" + outcome.portrait + ".png", "portrait"));
  } else {
    stage.append(minigame(outcome));
  }
  const copy = element("div", "result-copy");
  copy.append(element("p", "eyebrow", "Night " + outcome.night + (outcome.win ? " · Complete" : " · Defeat")));
  copy.append(element("h3", "result-title", outcome.title));
  copy.append(element("p", "result-description", outcome.description));
  const actions = element("div", "result-actions");
  actions.append(action(outcome.win ? outcome.night === 3 ? "Night select" : "Next night" : "Retry"));
  if (outcome.win) actions.append(action("Replay", "retry"));
  else actions.append(action("Night select", "back"));
  copy.append(actions);
  stage.append(copy);
  return stage;
}

function eyes(state) {
  const stage = element("div", "scene eyes");
  stage.append(image(bedroom, "layer"));
  stage.append(minigame(outcomes[0]));
  stage.append(image(current + "/phone-redraw-v01.png", "phone"));
  if (state) stage.append(image(current + "/overlays/eyes-" + state + "-v01.svg", "layer mask"));
  return stage;
}

const query = new URLSearchParams(location.search);
document.body.dataset.view = query.get("view") || "preview";
for (const outcome of outcomes) {
  const caption = outcome.title + (outcome.id.endsWith("obstacle") ? " · Night " + outcome.night : "");
  byId("outcome").append(new Option(caption, outcome.id));
  byId("results").append(figure(result(outcome), caption));
}
function updateSelection() {
  const selected = outcomes.find(outcome => outcome.id === byId("outcome").value);
  byId("selected").replaceChildren(result(selected));
}
byId("outcome").addEventListener("change", updateSelection);
updateSelection();

for (const [name, caption] of [
  ["swipe-up", "Swipe up · Reveal phone"], ["tap", "Tap · Play"],
  ["swipe-down", "Swipe down · Hide phone"], ["hold-two", "Hold two · Close eyes"],
  ["hold-flashlight", "Hold Flashlight · Eyes open"]
]) {
  byId("gestures").append(figure(image(current + "/gestures/" + name + "-v01.svg"), caption));
}
for (const [name, label] of [
  ["pause", "Pause"], ["sound-on", "Sound on"], ["sound-off", "Sound off"], ["retry", "Retry"],
  ["lock", "Locked"], ["check", "Complete"], ["flashlight", "Flashlight"], ["back", "Back"], ["play", "Play"]
]) {
  byId("icons").append(figure(icon(name), label));
}
for (const [name, text] of [["check", "Completed"], ["play", "Available"], ["lock", "Locked"]]) {
  const badge = element("span", "status");
  badge.append(icon(name), text);
  byId("badges").append(badge);
}
for (const [state, label] of [["", "Eyes open"], ["closing", "Closing"], ["closed", "Fully closed"]]) {
  byId("eyes").append(figure(eyes(state), label));
}
