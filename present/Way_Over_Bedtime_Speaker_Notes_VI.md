# Ghi chú thuyết trình — report v0.8

24 slides, khoảng 10–12 phút.

## Slide 1

25 giây. Way Over Bedtime mở rộng thành ba đêm trong một phòng, với Panda, bố mẹ và Shadow. Bốn cử chỉ gốc giữ nguyên; Shadow thêm nút đèn riêng. A1 trình bày thiết kế, không phải game hoặc backend đã chạy. Code và assets tham khảo vẫn ghi đúng tác giả trong phụ lục.

## Slide 2

Thời lượng gợi ý: 25 giây.

Nhóm hướng tới sinh viên và người trẻ thích game hồi hộp hoặc kinh dị ngắn. Report dùng ba tình huống thiết kế: chơi giữa giờ học, muốn luật công bằng và chơi khi tắt âm hoặc không dùng rung. Đây là persona giả định để định hướng thiết kế, chưa phải người đã được phỏng vấn. Nhóm muốn game dễ học, cảnh báo rõ và có thể quay lại an toàn khi bị gián đoạn.

Chuyển: Để kiểm tra những giả định này, nhóm đề xuất nghiên cứu nhu cầu như sau.

Nguồn: report.pdf, mục 1.1, 1.3–1.5.

## Slide 3

Report hiện có năm phỏng vấn về game kinh dị mobile và phản hồi công khai của game khác. Các ý kiến về điều khiển, jumpscare và checkpoint cung cấp bối cảnh, không phải xác nhận mockup của chúng ta. Lưu sau mỗi đêm phản hồi một phần nhu cầu checkpoint. Đèn pin, lịch hai enemy và luồng online vẫn cần review với người dùng; không có kết quả usability hay test thiết bị.

## Slide 4

25 giây. Vòng lặp chính vẫn là lấy điện thoại đánh Panda rồi xử lý mối nguy. Bố mẹ đòi cất điện thoại và giữ hai ngón. Shadow đòi cất điện thoại, mở mắt và giữ đèn. Vượt qua thì trở lại đánh. Máu Panda về0 mở kết quả thắng của đêm đó.

## Slide 5

Thời lượng gợi ý: 35 giây.

Vuốt lên bằng một ngón để lấy và bật điện thoại. Chạm rồi thả bên trong điện thoại ảo để đánh. Vuốt xuống để giấu và tắt điện thoại. Giữ ít nhất hai ngón ở bất kỳ đâu để nhắm mắt. Vuốt phải bắt đầu ở nửa phải hoặc nửa dưới màn hình và đạt 80 pixel vật lý theo chiều dọc. Mỗi vuốt chỉ phát một hành động, không biến thành đòn đánh. Nếu ngón thứ hai xuất hiện, thao tác một ngón bị hủy và cần chạm mới. Tutorial dạy từng thao tác riêng.

Chuyển: Sau khi biết cách điều khiển, xem khi nào một đòn đánh được tính.

Nguồn: report.pdf, mục 2.1, 2.4 và Figure 6.5.

## Slide 6

Thời lượng gợi ý: 30 giây.

Panda bắt đầu với 60 máu. Một đòn hợp lệ trừ đúng một máu và phải cách đòn trước ít nhất một giây. Điện thoại phải đang lấy ra, mắt mở và game đang chạy. Chạm quá sớm hoặc sai điều kiện không gây sát thương, không xếp hàng chờ và không đặt lại thời gian chờ. Thanh máu hiển thị máu hiện tại trên 60. Khi máu về không, game vào chiến thắng đúng một lần và dừng các tác vụ gameplay. Không diễn giải 60 đòn thành thời gian hoàn thành cố định vì còn phải trốn bố mẹ.

Chuyển: Phần còn lại của thử thách là sống sót qua các lần kiểm tra.

Nguồn: report.pdf, mục 2.4 và Figure 6.7.

## Slide 7

Thời lượng gợi ý: 40 giây.

Sau khi bắt đầu đêm hoặc kết thúc lần kiểm tra trước, thời gian chờ ngẫu nhiên là 10 đến 15 giây. Tiếp đó có bốn giây cảnh báo, gồm bốn tiếng bước chân và dấu hiệu thị giác. Năm giây kiểm tra bắt đầu ngay sau cảnh báo. Mỗi khung hình đều phải thỏa hai điều kiện: điện thoại đã giấu và ít nhất hai ngón vẫn chạm màn hình. Chỉ một khung hình không an toàn cũng thua ngay, kể cả sửa ngay sau đó. Game phát jumpscare một lần, hiện màn thua sau hai giây. Nếu vừa tấn công vừa không an toàn thì kiểm tra an toàn được ưu tiên.

Chuyển: Với luật chính đã rõ, nhóm giới hạn phạm vi để hoàn thiện một trải nghiệm trọn vẹn.

Nguồn: report.pdf, mục 2.1 và 2.4.

## Slide 8

25 giây. Bố mẹ đòi nhắm mắt, còn Shadow đòi mở mắt và chiếu đèn vào tủ. Người chơi phải phân biệt loại đe dọa qua cửa ra vào so với tủ và thông báo. Cảnh báo4 giây rồi có6 giây phòng thủ. Đèn phải giữ liên tục2 giây, thả ra hoặc thêm ngón thì tiến trình reset. Giữ từ cảnh báo được, nhưng chỉ tính2 giây từ khi defence bắt đầu. Nút đèn chiếm touch riêng và không thể đồng thời tạo attack hay swipe. Giữ đúng tới deadline thì thành công.

## Slide 9

25 giây. Hai approach timer chỉ chạy trong Playing không có threat đang hoạt động. Timer hết trước được chọn; bằng nhau ưu tiênParent, timer kia giữ lại. Khi threat kết thúc, timer được phục vụ lấy interval mới, timer kia chạy tiếp. Cógrace4 giây không ai được bắt đầu, nhờ đó không vừa mở mắt đã chết. Pause đóng băng cả grace lẫn mọi deadline. Victory và defeat hủy toàn bộ lịch. Cơ chế này tránh chồng và tránhShadow bị trì hoãn vô hạn.

## Slide 10

25 giây. Phạm vi Must gồm ba đêm, Shadow, lưu tiến trình giữa đêm, records và leaderboard guest thật quaAPI. Practice và giảm hiệu ứng làShould. Không thêm phòng,multiplayer,cloudsave hay email/passwordaccount. Các mục trongA1 phải được làm và test ởA2, nên vẫn giữ một phòng để kiểm soát công sức.

## Slide 11

25 giây. Cả ba đêm dùng một phòng và60HP. Đêm1 không cóShadow. Đêm2 thời gian tiếp cậnShadow18–24 giây; đêm3 là12–18. Parent vẫn10–15 giây. Hoàn thành đêm mở đêm tiếp theo, thua không mở khóa. Đây là cấu hình thiết kế ban đầu, chưa khẳng định đã cân bằng.

## Slide 12

25 giây. Menu mở ChooseNight,Tutorial,Records,Leaderboard hoặcSettings. S7 chỉ cho vào đêm đã mở; thắng mở đêm tiếp, thua Retry cùngđêm. Bedroom mởPause. Kếtquả cóNextNight khi hợp lệ,Retry,Records vàSubmit choStandardvictory. Guestsetup chỉ xuất hiện lúc chọn gửi; không chặn bắt đầu chơi. Leaderboard mấtmạng cócache hoặcRetry.

## Slide 13

Thời lượng gợi ý: 30 giây.

Bên trái là wireframe gốc ghi cấu trúc, bên phải là mockup màu trong report. Pause và Help ở trên trái, cảnh báo ở trên giữa, máu Panda ở trên phải, điện thoại là vùng tương tác trung tâm và cửa là nơi báo mối nguy. Không thêm nút đánh riêng. UI dùng navy, chữ sáng, gold cho cảnh báo và hành động chính; màu luôn đi cùng chữ hoặc hình dạng. Mục tiêu là nút ít nhất 48 đơn vị logic và độ tương phản chữ 4.5 trên 1. PDF liên kết chỉ xem được điều hướng; không thực thi gesture, timer hay rung.

Chuyển: Một điểm cần làm rõ là vẫn chơi được khi tắt âm và rung, kể cả lúc nhắm mắt.

Nguồn: report.pdf, mục 6.2–6.4, Figures 6.2 và 6.7.

## Slide 14

Thời lượng gợi ý: 35 giây.

Cảnh báo không chỉ dựa vào âm thanh: có banner, bóng ở cửa và viền tối. Khi giữ hai ngón, phòng và điện thoại bị che nhưng thông báo nhỏ vẫn nhìn thấy. Trong kiểm tra, nội dung là Parent checking, keep holding. Chỉ sau khi an toàn hết năm giây mới báo Safe to open your eyes. Các trạng thái pause, chuẩn bị và kết quả phải thay nội dung cũ để không gây hiểu nhầm. Không có đồng hồ đếm ngược hay cảnh phòng được hé ra. Giới hạn quan trọng là thiết kế cơ bản vẫn bắt buộc giữ ít nhất hai ngón; chưa có cách một ngón thay thế.

Chuyển: Ngoài tắt âm, gián đoạn từ hệ điều hành cũng cần được xử lý công bằng.

Nguồn: report.pdf, mục 2.4 và 6.6, Figures 6.8 và 6.10.

## Slide 15

Thời lượng gợi ý: 32 giây.

Chuyển app, khóa màn hình hoặc mất audio focus sẽ đóng băng timer giai đoạn, cooldown, âm thanh và rung. Xóa các chạm cũ. Khi quay lại, game hiện Pause, người chơi chủ động bấm Resume. Sau đó có ba giây đặt tay trong khi mô phỏng và kiểm tra vẫn dừng. Ngay khung hình tiếp tục đầu tiên phải đáp ứng luật an toàn. Ngón còn đặt trên kính không được tạo một vuốt hay đòn đánh cũ. Nếu hệ điều hành đóng hẳn tiến trình, mở lại về Menu và bỏ lượt dở.

Chuyển: Để giữ các quy tắc này nhất quán, kiến trúc tách rõ phần đọc input, luật chơi và giao diện.

Nguồn: report.pdf, mục 2.4, 4.4 và Figure 6.11.

## Slide 16

30 giây. C1 đọcinput; C2 kiểmtrađánh; C3 chốtkếtquả. C7 quảnlý hai threat vàgrace. C4 hiểnthị; C5 menu,lifecycle. C6 lưu progress,result,pending cùnggiao dịch. C8 gọiHTTPS tới backendGuest/Run PostgreSQL. Game loop không chờnetwork vàkhông dựa vào response để quyếtđịnhwin.

## Slide 17

Progress lưu sau mỗi kết quả: mở đêm, best, hai badge và lịch sử tối đa20 lượt. Payload đang chờ gửi vẫn giữ ngoài giới hạn lịch sử cho tới khi người chơi gửi hoặc xóa. Không save giữa lượt. File lỗi dùng backup; ghi thất bại báo chưa lưu và cho retry, không giả vờ đã lưu. Guest token nằm trong secure storage, không phải JSON thường.

## Slide 18

25 giây. Kết quả thua nói rõParent hayShadow, thắng cóNextNight, best vàbadge. FirstNight cho thắngđêm1, WideAwake cho thắngđêm3. Không đặt mốc speedbadge chưa có balance. Timer thành tích tính thời gian chơi, warning vàdefence; không tính tải,pause,3giây chuẩn bị. Lịch sử20lượt; runId tránh cấp badge và unlock lặp. Practice không ảnh hưởng thành tíchStandard.

## Slide 19

25 giây. Mục tiêuA2 vẫn60FPS, p95phản hồi100ms vàmenudưới5s. Thêm requesttimeout5s, xửlýoffline,cache,duplicateretry vàguestdeletion. Tokenphải ởsecurestorage,không log hoặcJSONplain. Nickname vàselectedrunlà dữliệuremote cóconsent. Đây là các mục tiêu thiết kế, chưa đo.

## Slide 20

30 giây. Online là tính năngbắt buộc của thiết kế nhưng người dùng không bắt buộc sử dụng. Người chơi chọn nickname3–16kýtự letter/digit/underscore. Board lấybest mỗi guest theo đêm vàrulesVersion, thời gian thấp hơn tốt hơn. Submit do người chơi chọn, không upload ngầm. Mấtmạng vẫn chơi và lưu đượcbìnhthường; pending cóRetry. Guesttoken lưu antoàn, cóxóa guest và remote runs giữ localprogress. Chưa có chốnggianlận hoànchỉnh; server chỉ kiểm dữ liệu vàgiới hạn hợp lý.

## Slide 21

30 giây. Đề xuấtREST HTTPS với PostgreSQL. API tạo guest,gửi run,đọc board vàxóa guest. C6 lưu pending trước khi C8gửi, server dùng unique runId vàtransaction. Nếu đã lưu nhưng response mất, retrycùngpayload trả bảncũ thay vìinsert lần2. Timeout5giây,401 yêu cầu identity,422báorunbịtừchối,429chờRetryAfter,5xxgiữpending. Không có request trên main gameplayframe. Đây là contract thiết kế, chưa deploy server hay chạytest.

## Slide 22

30 giây. Năm người dựkiến review mockup vàđiềuhướng; đây là studykhác với năm interview vềthóiquen gamehorror đã có. Thêm task phânbiệtParent/Shadow, hiểukhóađêm, biết localprogress đãlưu hay submission đangpending. Touchcomfort cầnprototype. TestAT11–15bao gồmunlock,beam1.99/2s,grace4s,savefailure,killrelaunch,timeoutserverđãlưu vàduplicate409. PracticeAT16làShould.

## Slide 23

Thời lượng gợi ý: 27 giây.

Sáu tuần là tương đối từ lúc bắt đầu Assignment 2, không phải lịch deadline môn học. Tuần một cấu hình project, kiểm tra quyền tài sản và tạo APK cài được. Tuần hai làm gesture, hủy input và đánh; thử vị trí hai ngón sớm. Tuần ba ghép phòng, boss, bố mẹ và timing. Tuần bốn làm tutorial, settings, lưu dữ liệu, safe area và pause/resume. Tuần năm thêm comfort options, đo và tối ưu trên máy tham chiếu. Tuần sáu chạy toàn bộ kiểm tra bắt buộc, sửa lỗi, xác minh build từ checkout sạch và diễn tập demo. Bằng chứng phải ghi rõ Pass, Fail hoặc Blocked; hiện mọi test vẫn chưa chạy.

Chuyển: Kết lại bằng vòng lặp cốt lõi và ba điều bài thiết kế muốn làm rõ.

Nguồn: report.pdf, Appendix A–B.

## Slide 24

20 giây. Kếtthúc bằng trải nghiệm bađêm,haicáchphòngthủ vàprogress lâu dài. Onlineboard tạo độnglực chơi lại nhưng không chặnoffline. A1 chốt thiết kế và contract; A2 triểnkhai rồi thu evidence. Các bước cân bằng,usability,security vàperformance vẫnphải thực hiện. Ghi nguồn đúng trongphụlục.
