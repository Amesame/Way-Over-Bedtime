# Ghi chú thuyết trình — v0.9

25 slide chính và 1 phụ lục phân công. Nội dung ngắn gọn; prototype là mô phỏng màn hình.

## Slide 1

25 giây. Way Over Bedtime mở rộng thành ba đêm trong một phòng, với Panda, bố mẹ và Shadow. Bốn cử chỉ gốc giữ nguyên; Shadow thêm nút đèn riêng. A1 trình bày thiết kế, không phải game hoặc backend đã chạy. Code và assets tham khảo vẫn ghi đúng tác giả trong phụ lục.

## Slide 2

Thời lượng gợi ý: 25 giây.

Nhóm hướng tới sinh viên và người trẻ thích game hồi hộp hoặc kinh dị ngắn. Report dùng ba tình huống thiết kế: chơi giữa giờ học, muốn luật công bằng và chơi khi tắt âm hoặc không dùng rung. Đây là persona giả định để định hướng thiết kế, chưa phải người đã được phỏng vấn. Nhóm muốn game dễ học, cảnh báo rõ và có thể quay lại an toàn khi bị gián đoạn.

Chuyển: Để kiểm tra những giả định này, nhóm đề xuất nghiên cứu nhu cầu như sau.

Nguồn: report.pdf, mục 1.1, 1.3–1.5.

## Slide 3

Nhóm xác nhận năm cuộc phỏng vấn hỏi đáp trực tiếp. Những câu trả lời nói về game kinh dị nói chung, chưa phải thử game này. Ngày và cách tuyển người chưa được ghi nhận. Ý kiến về lưu, điều khiển và jumpscare dẫn tới quyết định thiết kế; Shadow và leaderboard là ý tưởng của nhóm cần tiếp tục kiểm tra với người chơi.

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

Bố mẹ và Shadow không tấn công cùng lúc, luôn có ít nhất bốn giây trước threat mới. Standard dùng các danh sách thời gian cố định, không rút ngẫu nhiên để bảng thời gian bớt phụ thuộc may mắn. Parent lặp12,10,15,11 giây; Shadow đêm2 lặp20,24,18,22, đêm3 lặp14,12,18,16. Đổi luật tạo profile mới. Board vẫn chỉ là thành tích client báo, chưa chống gian lận hoàn chỉnh.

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

Pause đóng băng cả thời gian còn lại và phần đèn đã giữ được, rồi xóa contact. Trong ba giây chuẩn bị, nhấn mới Flashlight có thể arm beam nhưng chưa cộng tiến trình. Ví dụ đã giữ1,8 giây và còn0,2giây: khi quay lại đúng cách chỉ cần0,2 giây nữa. Thả tay trong gameplay bình thường vẫn reset. Nếu chậm đặt lại tay sau preparation thì đồng hồ chạy và vẫn có thể thua. Luật này xử lý gián đoạn mà không bắt người chơi làm lại một nhiệm vụ bất khả thi.

## Slide 16

Luồng duy nhất là input gửi tới Player/Threat rules, C7 báo thành công hoặc thất bại, C3 chốt kết quả một lần rồi gọi C6 lưu. C4 chỉ hiển thị và không ghi chiến thắng. C5 chuyển pause qua C3 để dừng C2/C7. C8 chỉ gửi run đã lưu khi người chơi chọn. Hình kiến trúc, sequence và bảng trách nhiệm trong report đã dùng cùng ranh giới.

## Slide 17

Progress lưu sau mỗi kết quả: mở đêm, best, hai badge và lịch sử tối đa20 lượt. Payload đang chờ gửi vẫn giữ ngoài giới hạn lịch sử cho tới khi người chơi gửi hoặc xóa. Không save giữa lượt. File lỗi dùng backup; ghi thất bại báo chưa lưu và cho retry, không giả vờ đã lưu. Guest token nằm trong secure storage, không phải JSON thường.

## Slide 18

25 giây. Kết quả thua nói rõParent hayShadow, thắng cóNextNight, best vàbadge. FirstNight cho thắngđêm1, WideAwake cho thắngđêm3. Không đặt mốc speedbadge chưa có balance. Timer thành tích tính thời gian chơi, warning vàdefence; không tính tải,pause,3giây chuẩn bị. Lịch sử20lượt; runId tránh cấp badge và unlock lặp. Practice không ảnh hưởng thành tíchStandard.

## Slide 19

Khoảng48dp cho phân loại cử chỉ thay80pixel vật lý để nhất quán theo mật độ màn hình. Kiểm tra cùng chuyển động47/48/49dp ở1x,2x,3x. Nút đèn64dp, không gửi contact đã bắt cho gesture. Menu và form phải đọc được khi phóng chữ200phần trăm. Native screen reader và tốc độ thật vẫn cần kiểm tra thiết bị. Không tuyên bố hỗ trợ hoàn toàn mọi người chơi một tay hoặc khiếm thị.

## Slide 20

Guest không có email hay mật khẩu, nên mất token không có recovery qua email. Local progress vẫn còn, nhưng không chứng minh được sở hữu điểm công khai cũ. Người chơi được báo điều đó trước khi tạo guest mới. Submit có consent, offline giữPending. Xóa guest không xóa localcampaign; mất response có retry cùngdeletionId trong24giờ bằngreceipt chỉ giữhash.

## Slide 21

Lưu kết quả trước, gọiHTTPS sau. Request dùng cùngrunId khi retry, server trả bản cũ nếu đã nhận, không tạo trùng. API cóJSON mẫu vàràng buộcDB trongreport. Xóa guest giữreceipt24giờ chỉ đểretryDELETE, không thể dùng đểsubmit. Sauhạn không xác nhận được thìnói rõkhông biết, không báo thành công giả. Đây là contract, chưa triểnkhai server.

## Slide 22

Mở docs/assignment-1/prototype/index.html để review. Khung ở trên là UI; các nút reviewer dưới khung mô phỏng sự kiện. Đi từ Menu tới thắng, Submit mấtmạng, retry, rồi xem xóa guest mấtresponse. Cócase lateShadowinterruption để thấy1,8+0,2giây vẫn sống. Không gọi đây là gameplay hoặc backend đã chạy. Người thử có thể gõ nickname vànhận thôngbáolỗi thật trongprototype.

## Slide 23

PrototypeHTML đã có menu,nightselection,form nickname,đèn/pause,PendingRetry vàguestdelete. Tám kiểm tra state của bảnmock đã chạy trongbrowser; chúng không phải testUnity,API hay nghiêncứungườidùng. Nhóm còn cần năm buổi walkthrough, ghi đúng nhầm lẫn và yêu cầu trợ giúp. Report ghi các lỗi thiết kế tìm thấy và cách sửa, không tự bịa kết quả thử với người.

## Slide 24

Thời lượng gợi ý: 27 giây.

Sáu tuần là tương đối từ lúc bắt đầu Assignment 2, không phải lịch deadline môn học. Tuần một cấu hình project, kiểm tra quyền tài sản và tạo APK cài được. Tuần hai làm gesture, hủy input và đánh; thử vị trí hai ngón sớm. Tuần ba ghép phòng, boss, bố mẹ và timing. Tuần bốn làm tutorial, settings, lưu dữ liệu, safe area và pause/resume. Tuần năm thêm comfort options, đo và tối ưu trên máy tham chiếu. Tuần sáu chạy toàn bộ kiểm tra bắt buộc, sửa lỗi, xác minh build từ checkout sạch và diễn tập demo. Bằng chứng phải ghi rõ Pass, Fail hoặc Blocked; hiện mọi test vẫn chưa chạy.

Chuyển: Kết lại bằng vòng lặp cốt lõi và ba điều bài thiết kế muốn làm rõ.

Nguồn: report.pdf, Appendix A–B.

## Slide 25

20 giây. Kếtthúc bằng trải nghiệm bađêm,haicáchphòngthủ vàprogress lâu dài. Onlineboard tạo độnglực chơi lại nhưng không chặnoffline. A1 chốt thiết kế và contract; A2 triểnkhai rồi thu evidence. Các bước cân bằng,usability,security vàperformance vẫnphải thực hiện. Ghi nguồn đúng trongphụlục.

## Slide 26

Phụ lục chỉ mở khi cần giải thích phân công. Nguyễn Duy Khang2352475 phụ trách input vàluật, Nguyễn Thành Đạt2352237 phụ trách dữliệu/API, Trương Phước Minh Hoàng2352359 phụ tráchUI/tíchhợpmobile. Chia đều khốilượng, reviewchéo vàcùngprofiling/demo. Đây là phâncôngA2đượcngườidùngduyệt, chưaphảilàcontributionđãhoànthành. Nhật kýthực tếphải dùngcommit vàevidence.
