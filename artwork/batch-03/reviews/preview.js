"use strict";
const [W,H]=batch.placement.canvas;
const [RW,RH]=batch.placement.room;
const assets=Object.fromEntries(batch.assets.map(a=>[a.id,a]));
const $=id=>document.getElementById(id);
const pct=(n,b)=>100*n/b+"%";
const source=file=>"../"+file;
const games={Fight:"Fight Panda",Jump:"Jumping Panda",Lane:"Panda Lane Runner"};
const states={
  Fight:[["idle","Đứng chờ"],["strike","Ra đòn / giật lùi"],["defeated","Panda sau trận"]],
  Jump:[["ground","Chạy chạm đất"],["air","Qua đá trên không"],["land","Đã vượt qua"]],
  Lane:[["run","Chạy"]]
};
const q=new URLSearchParams(location.search);
const view=q.get("view")||"interactive";
document.body.dataset.view=view;
const capture=view==="room"||view==="screen";
document.body.classList.toggle("capture",capture);
let zoom=view==="screen";
function image(file,cls,alt=""){
  const img=new Image();
  img.src=source(file);
  img.className=cls;
  img.alt=alt;
  return img;
}
function rect(el,x,y,w,h,baseW,baseH){
  Object.assign(el.style,{left:pct(x,baseW),top:pct(y,baseH),width:pct(w,baseW),height:pct(h,baseH)});
}
function sprite(stage,id,x,footY,h){
  const a=assets[id], [x0,y0,x1,y1]=a.visible_bounds_alpha_16;
  const cw=x1-x0,ch=y1-y0,w=h*cw/ch;
  const wrapper=document.createElement("div");
  wrapper.className="sprite";
  wrapper.dataset.asset=id;
  rect(wrapper,x-w/2,footY-h,w,h,W,H);
  const img=image(a.file,"",a.name);
  rect(img,-x0,-y0,a.width,a.height,cw,ch);
  wrapper.append(img);
  stage.append(wrapper);
}
function laneX(index,y){
  const p=batch.placement.lane;
  const width=p.far_half_width+(p.near_half_width-p.far_half_width)*(y-p.horizon_y)/(H-p.horizon_y);
  return p.center_x+(index-1)*2*width/3;
}
function scene({game,pose,lane=1,block=2,hud=true}){
  const node=document.createElement("div");
  node.className="stage stage--"+game;
  node.setAttribute("aria-label",games[game]+" — ghép thử artwork");
  let value;
  if(game==="Fight"){
    const ground=document.createElementNS("http://www.w3.org/2000/svg","svg");
    ground.setAttribute("viewBox","0 0 970 428");
    ground.setAttribute("class","ground");
    ground.setAttribute("aria-hidden","true");
    ground.innerHTML='<path d="M0 351 C138 349 263 354 393 350 S702 351 970 349" fill="none" stroke="#695949" stroke-width="3" opacity=".65"/><path d="M58 372l84-4m570 15 82 3m-610 23 44-1" fill="none" stroke="#796857" stroke-width="2" opacity=".38"/>';
    node.append(ground);
    const y=batch.placement.fight_ground_y;
    sprite(node,pose==="strike"?"C02":"C01",pose==="strike"?405:304,y,pose==="strike"?260:267);
    sprite(node,pose==="strike"?"C04":pose==="defeated"?"C05":"C03",pose==="strike"?598:584,y,
      pose==="defeated"?191:pose==="strike"?248:234);
    value=pose==="defeated"?"0 HP":pose==="strike"?"59 HP":"60 HP";
  }else if(game==="Jump"){
    const y=batch.placement.jump_ground_y;
    node.append(image(assets.C09.file,"plate","Đường ngang bờ sông"));
    sprite(node,"C10",pose==="air"?306:pose==="land"?242:640,y,54);
    sprite(node,pose==="air"?"C07":"C06",pose==="air"?306:pose==="land"?414:276,
      pose==="air"?260:y,pose==="air"?153:174);
    value=pose==="land"?"1 / 100":"0 / 100";
  }else{
    node.append(image(assets.C11.file,"plate","Đường rừng nhìn từ sau"),
      image("approved/lane-guides-v01.svg","guides","Hai vạch chia ba làn"));
    const y=batch.placement.lane;
    sprite(node,"C12",laneX(block,y.row_foot_y),y.row_foot_y,70);
    sprite(node,"C08",laneX(lane,y.player_foot_y),y.player_foot_y,140);
    value="0 / 50";
  }
  if(hud){
    const el=document.createElement("div");
    el.className="hud";
    for(const text of [games[game],value]){
      const label=document.createElement("span");
      label.textContent=text;
      el.append(label);
    }
    node.append(el);
  }
  return node;
}
function room(stage){
  const el=document.createElement("div");el.className="room";
  const phone=image("../references/hoang/Phone.png","phone-layer","Điện thoại và bàn tay gốc của Hoàng");
  rect(stage,...batch.placement.phone_window,RW,RH);
  rect(phone,...batch.placement.phone_layer,RW,RH);
  el.append(image("../approved/bedroom-base-v02.png","room-base","Phòng ngủ Batch 01"),stage,phone);
  return el;
}
function fillPoses(selected){
  const g=$("game").value;
  $("pose").replaceChildren(...states[g].map(([v,t])=>new Option(t,v)));
  if(states[g].some(([v])=>v===selected))$("pose").value=selected;
  $("pose-label").hidden=g==="Lane";
  $("lane-label").hidden=$("block-label").hidden=g!=="Lane";
}
function draw(){
  const stage=scene({game:$("game").value,pose:$("pose").value,
    lane:Number($("lane").value),block:Number($("block").value),hud:$("hud").checked});
  $("hero").replaceChildren(zoom?stage:room(stage));
  $("zoom").setAttribute("aria-pressed",zoom);
  $("zoom").textContent=zoom?"Đặt lại trong Phone":"Phóng màn hình";
}
if(q.has("game")&&Object.hasOwn(games,q.get("game")))$("game").value=q.get("game");
fillPoses(q.get("pose"));
for(const id of ["lane","block"])if(["0","1","2"].includes(q.get(id)))$(id).value=q.get(id);
$("hud").checked=q.get("hud")!=="0";
$("game").addEventListener("change",()=>{fillPoses();draw()});
for(const id of ["pose","lane","block","hud"])$(id).addEventListener("change",draw);
$("zoom").addEventListener("click",()=>{zoom=!zoom;draw()});
$("checker").addEventListener("click",e=>{
  const enabled=document.body.classList.toggle("checker");
  e.currentTarget.setAttribute("aria-pressed",enabled);
});
if(q.get("backdrop")==="checker")document.body.classList.add("checker");
if(view!=="board"&&view!=="sheet")draw();
if(view==="board"){
  const entries=[
    ["Fight","idle",1,2,"Fight · Đứng chờ","Rabbit cao và lệch vai; Panda thấp, giữ thế thủ."],
    ["Jump","ground",1,2,"Jump · Tiếp cận","Một chân chạm đường, phiến đá độc lập ở phía trước."],
    ["Lane","run",0,1,"Lane · Làn trái","Panda nhìn từ sau; gốc cây chỉ chặn làn giữa."],
    ["Fight","strike",1,2,"Fight · Ra đòn","Găng vươn ra, tai hất ngược; Panda dồn người về sau."],
    ["Jump","air",1,2,"Jump · Qua đá","Chân co, khoảng hở giữa Panda và đỉnh obstacle."],
    ["Lane","run",1,2,"Lane · Làn giữa","Cùng một Panda chuyển làn; hàng này chặn làn phải."]
  ];
  for(const [game,pose,lane,block,title,note] of entries){
    const f=document.createElement("figure"),c=document.createElement("figcaption"),s=document.createElement("strong");
    s.textContent=title;c.append(s,note);f.append(scene({game,pose,lane,block}),c);$("board").append(f);
  }
}
if(!capture&&view!=="board")for(const a of batch.assets){
  const card=document.createElement("article");card.className="card";
  const tag=document.createElement("div");tag.className="tag";tag.textContent=a.id+" / "+a.game;
  const h=document.createElement("h3");h.textContent=a.name;
  const thumbnail=document.createElement("div");
  thumbnail.className="thumb"+(a.kind==="track"?" thumb--track":"");
  thumbnail.append(image(a.file,"",a.name));
  const p=document.createElement("p");p.textContent=a.composition;
  const link=document.createElement("a");link.href=source(a.file);link.textContent="PNG · "+a.width+" × "+a.height;
  link.download="";
  card.append(tag,h,thumbnail,p,link);
  if(a.id==="C11"){
    const svg=document.createElement("a");svg.href=source("approved/lane-guides-v01.svg");svg.textContent="SVG phân làn";svg.download="";
    card.append(" · ",svg);
  }
  $("gallery").append(card);
}
