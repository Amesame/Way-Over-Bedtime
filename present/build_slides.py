from pathlib import Path
from pptx import Presentation
from pptx.util import Inches,Pt
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE
from pptx.oxml.xmlchemy import OxmlElement
R=Path(__file__).resolve().parent; p=Presentation();p.slide_width=Inches(13.333);p.slide_height=Inches(7.5)
N='10273B';BG='F7F5EF';W='FFFFFF';M='637482';A='E8AD49';T='087C83';L='E6EBE9';RED='B34F40';F='Liberation Sans'
def shape(s,x,y,w,h,c,typ=MSO_SHAPE.RECTANGLE):
 a=s.shapes.add_shape(typ,Inches(x),Inches(y),Inches(w),Inches(h));a.fill.solid();a.fill.fore_color.rgb=RGBColor.from_string(c);a.line.fill.background();
 sp=a._element.spPr; eff=OxmlElement('a:effectLst');sp.append(eff)
 return a
def text(s,x,y,w,h,t,z=24,c=N,b=False):
 a=s.shapes.add_textbox(Inches(x),Inches(y),Inches(w),Inches(h));f=a.text_frame;f.word_wrap=True;f.margin_left=f.margin_right=f.margin_top=f.margin_bottom=0
 for i,v in enumerate(t.split('\n')):
  q=f.paragraphs[0] if i==0 else f.add_paragraph();q.text=v;q.font.name=F;q.font.size=Pt(z);q.font.bold=b;q.font.color.rgb=RGBColor.from_string(c);q.space_after=Pt(8)
 return a
def new(title='',tag='',dark=False):
 s=p.slides.add_slide(p.slide_layouts[6]);s.background.fill.solid();s.background.fill.fore_color.rgb=RGBColor.from_string(N if dark else BG)
 shape(s,12.03,.23,.83,.87,W);s.shapes.add_picture(str(R/'image/HCMUT_official_logo.png'),Inches(12.12),Inches(.29),height=Inches(.71))
 if tag:text(s,.65,.4,10,.3,tag.upper(),11,A if dark else T,True)
 if title:text(s,.65,1.06,11.1,1.2,title,34,W if dark else N,True)
 text(s,.65,7.06,9,.2,'WAY OVER BEDTIME   /   ASSIGNMENT 1',9,'9FB1BE' if dark else M)
 text(s,12.15,7.0,.6,.3,f'{len(p.slides):02}',12,A if dark else T,True)
 return s
def notes(s,t):s.notes_slide.notes_text_frame.text=t
def line(s,y,t):shape(s,.65,y,.08,.48,T);text(s,.92,y,11.5,.6,t,22)
def pic(s,name,x,y,w):s.shapes.add_picture(str(R/'assets'/name),Inches(x),Inches(y),width=Inches(w))
def label(s,x,y,num,title,body,w=3.5):
 text(s,x,y,w,.65,num,38,T,True);text(s,x,y+.9,w,.65,title,25,N,True);text(s,x,y+1.7,w,1.35,body,22,M)
def pill(s,x,y,w,t,c=T):shape(s,x,y,w,.65,c);text(s,x+.17,y+.13,w-.3,.44,t,18,W,True)
s=new(tag='Mobile Development',dark=True)
text(s,.7,1.65,6.4,1.9,'Way Over\nBedtime',56,W,True)
text(s,.73,4.03,5.7,1.2,'Play in secret.\nHide before you get caught.',28,'D5E0E7')
pill(s,.73,5.86,3.83,'Assignment 1 · Game design',T)
pic(s,'mockup-active.png',7,2.1,6.05)
notes(s,'15 giây. Em xin giới thiệu Way Over Bedtime. Người chơi lén dùng điện thoại sau giờ ngủ và phải giấu trước khi bố mẹ phát hiện. Assignment 1 trình bày thiết kế và yêu cầu cho bản mobile. Đây là thiết kế mobile của nhóm. Nguồn code, hình và âm thanh được ghi riêng tại phụ lục Source credits của report. Thông tin nhóm và giảng viên chưa có trong report, cần bổ sung trước khi nộp.')
s=new('One phone. Two things to do.','The idea')
shape(s,.65,2.5,5.85,3.52,N);text(s,.95,2.84,5.1,.55,'FIGHT THE PANDA',27,A,True);text(s,.95,3.79,4.95,1.5,'Take out the phone\nand deal damage.',30,W)
shape(s,6.8,2.5,5.85,3.52,T);text(s,7.1,2.84,5.1,.55,'HIDE FROM THE PARENT',27,W,True);text(s,7.1,3.79,4.95,1.5,'Put the phone away\nand pretend to sleep.',30,W)
text(s,.8,6.3,11.8,.4,'The tension comes from choosing when to attack and when to stop.',22,M)
notes(s,'25 giây. Trò chơi có hai việc đối nghịch: lấy điện thoại ra để đánh Panda và cất đi để tránh bố mẹ. Căng thẳng đến từ quyết định lúc nào tiếp tục và lúc nào dừng. Điện thoại thật là đạo cụ của trò chơi, nên thao tác có ý nghĩa trực tiếp trong bối cảnh.')
s=new('Made for short, tense play sessions','Players & experience')
text(s,.75,2.45,5.25,2.5,'Easy to start.\nHard to stay calm.',40,N,True)
for y,a,b in [(2.5,'Students and young adults','Quick sessions between other activities.'),(3.85,'Simple touch controls','Four actions to learn in a short tutorial.'),(5.2,'Clear warnings','Players can still follow the danger with sound off.')]:
 text(s,6.5,y,5.8,.55,a,25,T,True);text(s,6.5,y+.62,5.8,.85,b,21,M)
notes(s,'25 giây. Đối tượng hướng tới là sinh viên và người trẻ muốn chơi ngắn. Thiết kế dùng ít thao tác, có hướng dẫn từng bước và cảnh báo nhìn thấy được khi tắt âm thanh. Đây là định hướng thiết kế, chưa có nghiên cứu người dùng để xác nhận nhu cầu hoặc khả năng học thao tác.')
s=new('What do we need to learn from players?','User research · planned')
label(s,.8,2.5,'01','Playing habits','When do they play?\nHow often is sound off?',3.55)
label(s,4.95,2.5,'02','Comfort','Are the gestures clear?\nIs holding two fingers tiring?',3.55)
label(s,9.1,2.5,'03','Understanding','Do they know when to hide\nand when to open their eyes?',3.55)
text(s,.8,6.25,11.7,.5,'Plan: five short interviews, then review the screen designs. No interviews completed yet.',21,M)
notes(s,'25 giây. Theo quy trình thiết kế, nhóm lên kế hoạch phỏng vấn năm người chơi để tìm hiểu thói quen chơi ngắn, chơi tắt âm, cách xử lý gián đoạn và sự thoải mái với hai ngón. Hỏi thói quen trước khi cho xem ý tưởng để tránh dẫn dắt câu trả lời. Đây mới là kế hoạch, chưa có phỏng vấn hoặc kết quả. Persona và điểm khác biệt hiện là giả thuyết thiết kế. Các phương án nút ảo và nghiêng máy đã được cân nhắc; nhóm chọn cử chỉ vì phù hợp câu chuyện, nhưng phải kiểm chứng tính dễ học.')
s=new('Four actions. No gamepad.','How to play')
for x,num,t,b in [(.75,'↑','Swipe up','Take out the phone.'),(3.9,'•','Tap','Hit the Panda.'),(7.05,'↓','Swipe down','Put the phone away.'),(10.2,'Ⅱ','Hold 2 fingers','Close your eyes.')]:
 shape(s,x,2.6,2.35,1.15,N);text(s,x+.83,2.74,1,.8,num,43,A,True);text(s,x,4.16,2.6,.8,t,26,N,True);text(s,x,5.22,2.5,1,b,22,M)
notes(s,'30 giây. Vuốt lên để lấy điện thoại, chạm trong điện thoại ảo để đánh Panda, vuốt xuống để cất. Giữ ít nhất hai ngón ở bất kỳ vị trí nào để nhắm mắt. Nhấc còn dưới hai ngón thì mắt mở lại ngay. Nhắm mắt không dừng đồng hồ. Vuốt không được tính thành chạm tấn công; chuyển sang nhiều ngón hủy thao tác một ngón đang dở.')
s=new('Attack while the phone is out','Combat')
pic(s,'mockup-active.png',.65,2.5,7.5)
text(s,8.8,2.43,3.8,.9,'60 HP',48,T,True);text(s,8.84,3.41,3.7,.5,'Panda health',23,M)
text(s,8.8,4.32,3.8,.85,'1 hit / second',31,N,True);text(s,8.84,5.27,3.7,.95,'Each valid hit removes 1 HP.',23,M)
notes(s,'25 giây. Người chơi chỉ đánh được khi điện thoại đang mở, chạm đúng vùng và hết hồi chiêu. Panda bắt đầu với 60 máu; mỗi lần đánh hợp lệ giảm một. Chạm sớm hơn một giây bị từ chối, không cộng dồn hoặc reset hồi chiêu. Máu về không thì thắng một lần duy nhất. Hình này là mockup từ report, không phải bằng chứng chạy thực tế.')
s=new('Hear the footsteps. Hide the phone.','The parent cycle',True)
for x,n,cap,sub in [(.8,'10–15 s','PLAY','Find time to attack.'),(5,'4 s','WARNING','Hide and hold two fingers.'),(9.2,'5 s','CHECK','Stay hidden until it ends.')]:
 text(s,x,2.66,3.3,1.1,n,47,A,True);text(s,x,4,3.3,.6,cap,25,W,True);text(s,x,4.82,3.35,1.2,sub,23,'C5D4DE')
shape(s,.8,6.23,11.85,.05,T)
notes(s,'35 giây. Mỗi chu kỳ bắt đầu sau khoảng ngẫu nhiên 10 đến 15 giây. Bốn giây tiếp theo là cảnh báo với bốn tiếng bước chân và dấu hiệu nhìn thấy được. Sau đó bố mẹ kiểm tra trong năm giây. Người chơi phải cất điện thoại và giữ hai ngón trước khi bắt đầu kiểm tra. Qua trọn năm giây an toàn thì có chu kỳ tiếp theo.')
s=new('Stay hidden for the whole check','Survival rule')
pic(s,'mockup-safe.png',.65,2.45,6.5)
text(s,8.4,2.58,4.2,.62,'Phone put away',27,T,True);text(s,9.65,3.36,2,.6,'+',34,A,True);text(s,8.4,4.15,4.2,.7,'At least 2 fingers held',27,T,True)
text(s,.75,6.35,11.7,.65,'Keep holding until “Safe to open your eyes” appears.',27,N,True)
notes(s,'30 giây. Hai điều kiện phải cùng đúng liên tục trong mọi frame của năm giây kiểm tra. Nếu thiếu một ngón dù chỉ một frame được đánh giá, hoặc điện thoại chưa cất, jumpscare xảy ra ngay. Màn hình thua xuất hiện sau hai giây. Thiết kế v0.7 giữ thông báo nhỏ trên lớp che đen: Parent checking—keep holding, rồi Safe to open your eyes sau khi hết kiểm tra an toàn. Do đó tắt cả âm lẫn rung vẫn biết lúc được mở mắt; không lộ căn phòng hay lịch bố mẹ tiếp theo. Nếu cùng lúc có đòn đánh và vi phạm an toàn, vi phạm được xử lý trước.')
s=new('A complete game, with a small scope','What we will build')
for x,y,n,t,b in [(.75,2.45,'01','One bedroom','One Panda fight and a repeating parent check.'),(6.9,2.45,'02','Learn and replay','Tutorial, main menu, win and lose screens.'),(.75,4.6,'03','Mobile support','Pause, settings, touch controls and vibration.'),(6.9,4.6,'04','Offline play','No account, internet connection or cloud save.')]:
 text(s,x,y,.9,.7,n,31,T,True);text(s,x+1.05,y,4.7,.55,t,26,N,True);text(s,x+1.05,y+.77,4.7,1.05,b,22,M)
notes(s,'25 giây. Bản bắt buộc chỉ có một phòng ngủ và một trận Panda, nhưng đủ tutorial, menu, kết quả, cài đặt và xử lý vòng đời mobile. Không có tài khoản, online hay lưu dở lượt chơi. Nhóm giữ lại hình, cảnh và âm thanh từ game gốc; công việc mới là cảm ứng, sửa luật trạng thái, bố cục, rung và lưu tùy chọn. Giảm chớp và rung là tùy chọn ưu tiên thấp hơn.')
s=new('Build the core before adding more content','Feature priorities')
shape(s,.75,2.5,5.85,3.5,N)
text(s,1.05,2.85,5.2,.6,'MUST HAVE',27,A,True)
text(s,1.05,3.8,5.15,1.9,'Reliable controls and clear warnings\nA complete play / hide / result loop\nTutorial, settings and safe pause',24,W)
text(s,7.25,2.85,5.1,.6,'AFTER THE CORE',27,T,True)
text(s,7.25,3.8,5.1,1.9,'Should: reduce flashes and vibration\nOutside this version: extra nights,\nskins and online rankings',24,M)
text(s,.8,6.35,11.7,.45,'Choose features by player value and effort. Hard but essential work stays in scope.',21,M)
notes(s,'25 giây. Nhóm kết hợp mức bắt buộc với ma trận giá trị và công sức. Cảnh báo, nhãn và đường Retry dễ làm nhưng giá trị cao, nên ưu tiên sớm. Input nhiều ngón, luật kiểm tra và pause khó hơn nhưng vẫn bắt buộc. Tùy chọn giảm hiệu ứng là Should. Nội dung thêm và online tốn công nhưng không giải quyết rủi ro chính nên để ngoài bản này. User stories trong report liên kết từng nhu cầu với các yêu cầu cụ thể.')
s=new('A clear path from learning to replaying','Screen flow')
for x,t in [(.8,'MENU'),(4.9,'PLAY'),(9,'RESULT')]:
 shape(s,x,2.6,3.5,1.05,N);text(s,x+.3,2.87,2.9,.6,t,28,W,True)
for x in [4.38,8.48]:text(s,x,2.8,.5,.6,'→',28,T,True)
text(s,.85,4.14,3.4,1.6,'Tutorial\nSettings',25,M)
text(s,4.95,4.14,3.4,1.6,'Pause\nResume or end the night',25,M)
text(s,9.05,4.14,3.4,1.6,'Play again\nBack to menu',25,M)
text(s,.85,6.27,11.6,.5,'Every screen offers a clear next step.',25,T,True)
notes(s,'25 giây. Người chơi mở menu, học tutorial nếu cần rồi bắt đầu. Trong khi chơi có thể pause để đổi cài đặt hoặc kết thúc lượt. Thắng và thua đều cho chơi lại hoặc về menu. Tutorial hoàn tất hoặc bỏ qua sẽ về menu. Settings đóng lại phải trả đúng nơi mở nó.')
s=new('Start with layout. Then add look and flow.','Screen design')
label(s,.8,2.5,'01','Wireframe','Place the phone, warning,\nhealth and Pause.',3.55)
label(s,4.95,2.5,'02','Screen design','Use one visual style\nand clear control states.',3.55)
label(s,9.1,2.5,'03','Linked screens','Follow the player journey\nand check recovery paths.',3.55)
text(s,.8,6.2,11.7,.6,'Readable text • Large touch targets • Safe-area spacing • Clear Retry and Back actions',21,T,True)
notes(s,'25 giây. Wireframe đặt cấu trúc trước, mockup thể hiện màu sắc và bố cục, PDF có liên kết giúp review luồng. Đây là các loại tài liệu thiết kế, không phải tuyên bố đã thử nhiều vòng với người dùng. Report quy định font, spacing, nút tối thiểu 48 đơn vị logic, tương phản 4.5:1 và trạng thái thường, nhấn, vô hiệu hóa, tải, lỗi. PDF không thực thi thao tác chạm hay thời gian thực.')
s=new('Return to the game without a surprise','Pause & interruptions')
label(s,.8,2.45,'01','Game is interrupted','A call, screen lock or app switch.',3.55)
label(s,4.95,2.45,'02','Everything pauses','Timers, sound and vibration stop.',3.55)
label(s,9.1,2.45,'03','Resume when ready','Get 3 seconds to place your fingers.',3.55)
text(s,.82,6.25,11.7,.48,'If the app is closed by the system, the next launch starts at the menu.',21,M)
notes(s,'30 giây. Chuyển app, khóa màn hình hoặc mất audio focus làm game dừng hoàn toàn và xóa input cũ. Quay lại không tự chạy ngay: người chơi chọn Resume rồi có ba giây đặt tay, đồng hồ vẫn đóng băng. Sau đó kiểm tra an toàn áp dụng từ frame đầu. Chạm cũ không thể sinh đòn đánh. Tiến trình bị giết thì bỏ lượt và mở menu.')
s=new('Keep game rules in one place','How the app is organized')
for x,t,b in [(.8,'TOUCH','Read swipes, taps\nand finger holds.'),(4.9,'GAME RULES','Track health, timing\nand safe / unsafe states.'),(9,'FEEDBACK','Show the room,\nplay sound and vibration.')]:
 shape(s,x,2.5,3.5,.09,T);text(s,x,2.96,3.5,.65,t,25,T,True);text(s,x,4,3.5,1.45,b,25,N)
for x in [4.38,8.48]:text(s,x,3.61,.5,.6,'→',28,T,True)
text(s,.8,6.14,11.7,.65,'One game controller decides the outcome once, then stops all remaining actions.',22,M)
notes(s,'35 giây. Unity và URP 2D giữ được pipeline game gốc. Enhanced Touch nhận dạng từng ngón. Kiến trúc gồm input C1; luật nhân vật C2 và phiên chơi C3; hiển thị C4; màn hình và vòng đời C5; lưu thiết lập C6. Slide gom thành ba phần dễ hiểu. Luật game tách khỏi UI để kiểm thử riêng. C3 chốt thắng thua đúng một lần và chặn callback đến muộn, tránh kết quả xung đột.')
s=new('Save settings. Start each night fresh.','Local data')
shape(s,.75,2.52,5.85,3.6,T);text(s,1.08,2.9,5.1,.6,'SAVED ON THE PHONE',25,W,True);text(s,1.08,3.88,5.1,1.65,'Music and sound volume\nVibration and comfort options\nTutorial status',25,W)
text(s,7.25,2.9,5.1,.6,'ONLY DURING A NIGHT',25,N,True);text(s,7.25,3.88,5.1,1.65,'Panda health\nPhone and eye state\nTimers and current phase',25,M)
notes(s,'25 giây. Chỉ tùy chọn được lưu bền bằng JSON có phiên bản và backup. Máu, pha và đồng hồ chỉ giữ trong RAM. Cấu hình thời gian và máu là nguồn chỉ đọc dùng chung. Nếu file chính lỗi dùng backup, cả hai lỗi thì dùng mặc định và thông báo. Lưu thất bại giữ giá trị trong phiên, có Retry; file schema mới hơn không bị ghi đè. Không cần API mạng; API nội bộ như TryAttack trả kết quả rõ ràng.')
s=new('Fast to respond. Clear on a small screen.','Quality goals')
for x,y,n,t in [(.8,2.48,'60 FPS','Smooth play'),(7.05,2.48,'≤100 ms','Touch response'),(.8,4.62,'≤5 seconds','Open the main menu'),(7.05,4.62,'Sound off','Warnings still make sense')]:
 text(s,x,y,5.4,.85,n,40,T,True);text(s,x,y+.98,5.4,.6,t,24,M)
notes(s,'30 giây. Đây là mục tiêu chưa đo: ít nhất 95 phần trăm frame trong 16,7 mili giây, độ trễ p95 không quá 100 mili giây, mở menu dưới năm giây. Bộ nhớ mục tiêu 400 MB. Hỗ trợ landscape 16:9 và 20:9, safe area và nút đủ lớn. Android API 26 trở lên là nền tảng chính. iOS 13 trở lên có thiết kế nhưng chưa kiểm chứng do thiếu thiết bị. Không thu dữ liệu cá nhân hoặc xin quyền ngoài rung.')
s=new('Can a new player follow the design?','Design review · planned')
items=[('Learn the rules','Find the tutorial and explain the four actions.'),('Read the danger','Explain when to hide and when to let go.'),('Find the next step','Pause, change settings and return to the game.'),('Improve the design','Record confusion, revise the screens and review again.')]
for i,(a,b) in enumerate(items):
 y=2.33+i*1.03;shape(s,.8,y+.08,.14,.14,T,MSO_SHAPE.OVAL);text(s,1.15,y,3.65,.6,a,25,N,True);text(s,5.1,y,7.3,.74,b,24,M)
notes(s,'30 giây. Kế hoạch review dùng năm người với mức quen game khác nhau. Ghi người chơi làm độc lập, cần trợ giúp hay chưa hoàn thành; ghi nhầm lẫn và lý do. Mục tiêu dự kiến là ít nhất bốn trong năm hiểu luật an toàn, cảnh báo và đường quay lại. Đây không phải kết quả đã đạt. PDF chỉ đánh giá hiểu luật và điều hướng. Cảm giác giữ hai ngón, tốc độ phản hồi và pause thật cần prototype chạy được ở giai đoạn sau. Thành viên khác tác giả màn hình sẽ rà tính nhất quán, phản hồi và phục hồi lỗi. Mỗi vấn đề nối với màn hình và yêu cầu để sửa rồi review lại.')
s=new('Build in steps. Test as we go.','Next assignment')
steps=[('WEEK 1','Set up and install'),('WEEK 2','Touch controls'),('WEEK 3','Combat and parent rules'),('WEEK 4','Menus, settings and pause'),('WEEK 5','Improve feel and speed'),('WEEK 6','Full testing and final demo')]
for i,(a,b) in enumerate(steps):
 y=2.17+i*.7;text(s,.85,y,2.2,.45,a,18,T,True);shape(s,3.25,y+.08,.12,.12,A,MSO_SHAPE.OVAL);text(s,3.65,y-.04,8.8,.55,b,25,N,i==5)
notes(s,'25 giây. Kế hoạch sáu tuần bắt đầu từ Assignment 2, không phải deadline lịch học. Đầu tiên phải có APK cài được; rồi input, luật game, giao diện và vòng đời. Sau đó tối ưu và nghiệm thu đầy đủ. Rủi ro chính là giữ hai ngón có thoải mái không, input có xung đột không và tài sản có giấy phép rõ ràng không. Mỗi thay đổi so với đặc tả cần được ghi lại.')
s=new(tag='Way Over Bedtime',dark=True)
text(s,.8,1.92,11.6,1.65,'Simple actions.\nA tense choice every time.',46,W,True)
text(s,.85,4.12,11.5,1.1,'Next: review the design with players.\nThen build and test it on a real phone.',27,'C5D4DE')
shape(s,.85,5.75,1.2,.055,A);text(s,.85,6.05,10,.6,'Thank you. Questions?',30,A,True)
notes(s,'15 giây. Assignment 1 đã xác định trải nghiệm, yêu cầu, kiến trúc, dữ liệu và kế hoạch kiểm chứng. Bước tiếp theo là triển khai và thu bằng chứng trên điện thoại. Em xin cảm ơn và sẵn sàng trả lời câu hỏi. Nguồn chính là docs/assignment-1/report.pdf phiên bản 0.5 ngày 3/11/2026. Các mockup là thiết kế tĩnh. AI hỗ trợ soạn nội dung và trình bày; nhóm cần rà soát và khai báo theo quy định học phần.')
p.core_properties.title='Way Over Bedtime — Assignment 1';p.core_properties.subject='Game design presentation';p.core_properties.author='Way Over Bedtime project team'
p.save(R/'Assignment1_Way_Over_Bedtime.pptx')
(R/'README.md').write_text("""# Assignment 1 presentation

19 English slides with Vietnamese speaker notes, aligned with report v0.7.
Suggested talk: about 8 minutes. Every slide includes the HCMUT logo and page number.

- `Assignment1_Way_Over_Bedtime.pptx`: editable presentation.
- `Assignment1_Way_Over_Bedtime.pdf`: viewing copy.
- `build_slides.py`: generator; requires python-pptx. Run `python present/build_slides.py` from the repository root.
- `assets/`: static UI mockups from the report, including the updated closed-eye status.

The talk covers the game idea, planned research, controls, rules, priorities, screen design, app structure, local data, quality goals, planned design review and A02 roadmap. Interviews and tests remain planned; no results are invented. Source/asset acknowledgements stay in notes and the report credits appendix.
""",encoding='utf8')
