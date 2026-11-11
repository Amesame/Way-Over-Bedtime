"use strict";

const sceneWidth = 1280;
const sceneHeight = 720;
const gameWidth = 970;
const gameHeight = 428;
const entries = Object.fromEntries(polish.assets.map(asset => [asset.id, asset]));
const byId = id => document.getElementById(id);
const query = new URLSearchParams(location.search);
const view = query.get("view") || "interactive";
document.body.dataset.view = view;
if (view === "scene") document.body.classList.add("capture");

function picture(source, className = "", alt = "") {
  const image = new Image();
  image.src = source;
  image.className = className;
  image.alt = alt;
  return image;
}

function place(element, x, y, width, height, parentWidth, parentHeight) {
  Object.assign(element.style, {
    left: 100 * x / parentWidth + "%",
    top: 100 * y / parentHeight + "%",
    width: 100 * width / parentWidth + "%",
    height: 100 * height / parentHeight + "%"
  });
}

function crop(parent, source, size, bounds, center, foot, height, className = "", width = sceneWidth, fullHeight = sceneHeight) {
  const [left, top, right, bottom] = bounds;
  const scale = height / (bottom - top);
  const visibleWidth = (right - left) * scale;
  const frame = document.createElement("div");
  frame.className = "sprite " + className;
  place(frame, center - visibleWidth / 2, foot - height, visibleWidth, height, width, fullHeight);
  const image = picture(source, "", source.split("/").pop());
  place(image, -left, -top, size[0], size[1], right - left, bottom - top);
  frame.append(image);
  parent.append(frame);
  return frame;
}

function asset(parent, id, center, foot, height, className) {
  const a = entries[id];
  return crop(parent, "../" + a.file, [a.width, a.height],
    a.visible_bounds_alpha_16, center, foot, height, className);
}

function paired(parent, id, center, foot, height, width = sceneWidth, fullHeight = sceneHeight) {
  const a = entries[id];
  const pair = document.createElement("div");
  pair.className = "pair";
  pair.dataset.pair = id;
  pair.dataset.frame = "A";
  parent.append(pair);
  const reference = "../../../" + a.pair_reference;
  const bounds = a.pair_common_bounds;
  // Generator output for Mother differs in width by one transparent pixel.
  const refSize = id === "E05" ? [1672, 941] : [1254, 1254];
  crop(pair, reference, refSize, bounds, center, foot, height, "frame-a", width, fullHeight);
  crop(pair, "../" + a.file, [a.width, a.height], bounds, center, foot, height, "frame-b", width, fullHeight);
}

function game(mode) {
  const stage = document.createElement("div");
  stage.className = "game";
  if (mode === "fight") {
    stage.append(picture("../../batch-04/approved/fight-arena-v01.png", "full"));
    crop(stage, "../../batch-03/approved/rabbit-idle-v01.png", [1254, 1254],
      [371,82,883,1175], 304, 350, 267, "", gameWidth, gameHeight);
    crop(stage, "../../batch-03/approved/panda-idle-v01.png", [1254, 1254],
      [231,153,906,1109], 584, 350, 234, "", gameWidth, gameHeight);
  } else if (mode === "jump") {
    stage.append(picture("../../batch-03/approved/jump-track-v01.png", "full"));
    crop(stage, "../../batch-03/approved/jump-obstacle-v01.png", [1254,1254],
      [109,433,1149,896], 640, 350, 54, "", gameWidth, gameHeight);
    paired(stage, "E07", 276, 350, 174, gameWidth, gameHeight);
  } else {
    stage.append(picture("../../batch-03/approved/lane-track-v01.png", "full"));
    stage.append(picture("../../batch-03/approved/lane-guides-v01.svg", "full guides"));
    crop(stage, "../../batch-03/approved/lane-obstacle-v01.png", [1254,1254],
      [159,350,1091,982], 606, 290, 70, "", gameWidth, gameHeight);
    paired(stage, "E08", 485, 378, 140, gameWidth, gameHeight);
  }
  return stage;
}

function room({details, phone, enemy, mode, frame = "A", glow = 0.65}) {
  const scene = document.createElement("div");
  scene.className = "stage";
  scene.dataset.frame = frame;
  scene.append(picture("../../approved/bedroom-base-v02.png", "full", "Phòng ngủ"));
  if (details) {
    const curtain = entries.E02;
    const b = curtain.visible_bounds_alpha_16;
    const height = 280 * (b[3] - b[1]) / (b[2] - b[0]);
    asset(scene, "E02", 173, 146 + height, height, "new-layer");
    asset(scene, "E03", 339, 536, 108, "new-layer");
  }
  if (enemy !== "none") {
    paired(scene, enemy === "mother" ? "E05" : "E06", enemy === "mother" ? 1100 : 1112, 536, 345);
    scene.querySelectorAll(".pair").forEach(node => node.style.zIndex = "2");
    crop(scene, "../../batch-02/approved/door-open-v01.png", [1254,1254],
      [376,112,872,1146], 1107, 536, 374, "", sceneWidth, sceneHeight).style.zIndex = "3";
  }
  if (details) scene.append(picture("../approved/blanket-foreground-v01.png", "full blanket"));
  if (phone) {
    const screen = document.createElement("div");
    screen.className = "phone-game";
    screen.append(game(mode));
    const phoneImage = picture("../../batch-04/approved/phone-redraw-v01.png", "phone", "Điện thoại vẽ lại");
    scene.append(screen, phoneImage);
    if (details && glow > 0) {
      const light = picture("../approved/phone-light-spill-v01.png", "full glow");
      light.style.opacity = glow;
      scene.append(light);
    }
  }
  scene.querySelectorAll(".pair").forEach(pair => pair.dataset.frame = frame);
  return scene;
}

function settings() {
  return {
    details: byId("details").checked,
    phone: byId("phone").checked,
    enemy: byId("enemy").value,
    mode: byId("game").value,
    frame: byId("frame").value,
    glow: Number(byId("glow").value) / 100
  };
}

function draw() {
  byId("hero").replaceChildren(room(settings()));
}

let interval;
function updatePlayback() {
  clearInterval(interval);
  if (!byId("play").checked) return;
  const started = performance.now();
  interval = setInterval(() => {
    const elapsed = performance.now() - started;
    for (const pair of byId("hero").querySelectorAll(".pair")) {
      const id = pair.dataset.pair;
      const halfCycle = id === "E05" ? 1600 : id === "E06" ? 1800 : 210;
      pair.dataset.frame = Math.floor(elapsed / halfCycle) % 2 ? "B" : "A";
    }
  }, 70);
}

for (const id of ["game", "enemy", "frame", "glow"]) {
  if (query.has(id)) byId(id).value = query.get(id);
}
for (const id of ["details", "phone"]) {
  if (query.has(id)) byId(id).checked = query.get(id) === "1";
}
for (const control of document.querySelectorAll("input,select")) {
  control.addEventListener("input", () => {
    draw();
    updatePlayback();
  });
}
if (view !== "sheet" && view !== "compare") draw();

for (const a of polish.assets) {
  const card = document.createElement("article");
  card.className = "card";
  const heading = document.createElement("h3");
  heading.textContent = a.name;
  const thumb = document.createElement("div");
  thumb.className = "thumb";
  thumb.append(picture("../" + a.file, "", a.name));
  const link = document.createElement("a");
  link.href = "../" + a.file;
  link.download = "";
  link.textContent = "PNG · " + a.width + " × " + a.height;
  card.append(heading, thumb, link);
  if (a.id === "E04") {
    const svg = document.createElement("a");
    svg.href = "../approved/phone-light-spill-v01.svg";
    svg.textContent = "SVG";
    card.append(" · ", svg);
  }
  byId("cards").append(card);
}

if (view === "compare") {
  for (const [details, phone, mode, label] of [
    [false, false, "fight", "Phòng gốc"],
    [true, false, "fight", "Thêm rèm, đồ vật và chăn tiền cảnh"],
    [true, true, "jump", "Điện thoại bật · ánh sáng nhẹ trên tay và chăn"],
    [true, true, "lane", "Lane Runner · hai pose đổi chân"]
  ]) {
    const figure = document.createElement("figure");
    const caption = document.createElement("figcaption");
    caption.textContent = label;
    figure.append(room({details, phone, enemy:"none", mode, frame:phone ? "B" : "A"}), caption);
    byId("board").append(figure);
  }
}
