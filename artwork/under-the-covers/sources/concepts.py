"""Composite live type over the approved concept compositions in Chromium."""
from pathlib import Path
from html import escape

here=Path(__file__).parent
plates=here / 'plates'
art={
 'main-menu':'main-menu.png',
 'settings':'settings.png',
 'night-selection':'night-selection.png',
 'defeat':'defeat.png',
 'style-sheet':'style-sheet.png',
}
def label(text,x,y,size,role='pencil',tone='light',align='center'):
    return f'<span class="{role} {tone} {align}" style="left:{x}px;top:{y}px;font-size:{size}px">{escape(text)}</span>'

screens={
 'main-menu':[
 ('Play Night 1',122,122,26,'pencil','ink'),('Nights',120,152,20),
 ('Sound required',99,182,11,'body','light','left'),
 ('Records',88,255,16,'pencil','light','left'),('Leaderboard',191,255,15,'pencil','light','left'),
 ('Settings',314,255,16,'pencil','light','left'),('Help',413,255,16,'pencil','light','left'),
 ],
 'settings':[
 ('Settings',253,46,36),('Audio',211,80,21,'pencil','ink'),('Display',307,80,21),
 ('Music volume',157,119,15,'body','light','left'),('100%',396,119,15,'strong','light','right'),
 ('Effects volume',157,176,15,'body','light','left'),('100%',396,176,15,'strong','light','right'),
 ('Back',44,260,20,'pencil','light','left'),
 ],
 'night-selection':[
 ('Choose a night',242,27,35),('Night 1',100,166,22,'pencil','ink'),
 ('Night 2',249,166,22,'pencil','ink'),('Night 3',396,173,22,'pencil','ink'),
 ('Past Bedtime',100,184,16,'pencil','ink'),('Something in the Room',249,185,14,'pencil','ink'),
 ('One Last Game',396,191,16,'pencil','ink'),
 ('Available',86,211,12,'strong','ink','left'),('Locked',227,211,12,'strong','light','left'),
 ('Locked',372,215,12,'strong','light','left'),('Back',39,261,18,'pencil','light','left'),
 ],
 'defeat':[
 ('Night 1',36,63,14,'strong','light','left'),('Caught by Mother',31,103,30,'pencil','light','left'),
 ('Fight Panda',33,132,15,'strong','light','left'),
 ('Time',34,152,13,'body','light','left'),('0:16',158,152,14,'strong','light','right'),
 ('Hits',34,171,13,'body','light','left'),('0 / 60',158,171,14,'strong','light','right'),
 ('Progress saved',54,197,12,'strong','sage','left'),
 ('Retry night',84,249,22,'pencil','ink'),('Nights',223,248,18),('How to play',346,248,18),
 ],
 'style-sheet':[
 ('Under the Covers',253,20,31),('Play Night 1',189,60,21,'pencil','ink'),
 ('Play Night 1',307,60,21,'pencil','ink'),('Back',171,95,16),
 ('Locked',247,95,16,'pencil','muted'),('Discard run',330,95,15,'pencil','ink'),
 ('Audio',162,122,13,'pencil','ink'),('Display',216,122,13),
 ('Something in',437,130,19),('the Room',437,148,19),
 ('Keep your eyes open.',437,171,11,'body'),('0:16',437,187,16,'strong'),
 ],
}
for screen,labels in screens.items():
    page=''.join(label(*row) for row in labels)
    img=(plates/art[screen]).as_uri()
    (here/(screen+'.html')).write_text(f"""<!doctype html><meta charset=utf-8><title>{screen}</title>
<style>
@font-face{{font-family:pencil;src:url(../typography/angular/BedroomPencil-Proof.ttf)}}
@font-face{{font-family:body;src:url(../typography/angular/AtkinsonHyperlegibleNext-Regular.ttf)}}
@font-face{{font-family:strong;src:url(../typography/angular/AtkinsonHyperlegibleNext-SemiBold.ttf)}}
*{{box-sizing:border-box}}
html,body{{margin:0;background:#151b23}}
main{{position:relative;width:502px;height:282.375px;zoom:3.187251;overflow:hidden;background:url("{img}") center/100% 100%}}
span{{position:absolute;transform:translate(-50%,-50%);white-space:nowrap;line-height:1}}
.pencil{{font-family:pencil}}.body{{font-family:body}}.strong{{font-family:strong}}
.light{{color:#f4e9d2}}.muted{{color:#98938e}}.ink{{color:#211b18}}.sage{{color:#b7cda7}}
.left{{transform:translate(0,-50%)}}.right{{transform:translate(-100%,-50%)}}
</style><main>{page}</main>""")
