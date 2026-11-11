# Ghi chú thuyết trình — thiết kế 1.1

22 slide chính + 1 phụ lục. Năm phần, UI pixel trắng–đen; nội dung thiết kế bám rubric A1; luật standard-v4 không đổi.

## Slide 01

15 giây. Giới thiệu Way Over Bedtime: lén chơi điện thoại sau giờ ngủ. Ba đêm có ba minigame và ba mối nguy. Đây là bản thiết kế A1, chưa phải game Unity hay backend đã triển khai.

## Slide 02

10 giây. Bài nói có năm phần: ý tưởng và phạm vi; cách chơi; màn hình và trải nghiệm; thiết kế app; đánh giá và kế hoạch. Các số phần giúp người nghe biết mình đang ở đâu.

## Slide 03

35 giây. Ví dụ tình huống: một sinh viên chơi trong giờ nghỉ, đang căng thẳng thì có cuộc gọi. App cần giữ trạng thái để họ quay lại công bằng. Đây là tình huống thiết kế của nhóm. Năm cuộc phỏng vấn trực tiếp nói về game kinh dị mobile nói chung. Người chơi đề cập việc bấm trượt, mất tiến trình và jumpscare gây khó chịu. Nhóm chọn vùng chạm rõ, tutorial, lưu sau mỗi đêm và tùy chọn giảm hiệu ứng. Những điều này vẫn cần thử trên chính game của nhóm. Shadow và leaderboard là ý tưởng nhóm đề xuất, không phải yêu cầu đã được người dùng xác nhận. Ngày phỏng vấn và cách tuyển người chưa được ghi nhận.

## Slide 04

25 giây. Must là các tính năng bắt buộc khi triển khai A2: chiến dịch ba đêm, enemy, tutorial, pause an toàn, tiến trình, records, badges và leaderboard. Người chơi vẫn có thể bỏ qua online. Should gồm Practice và giảm hiệu ứng. Could gồm đêm, phòng hoặc skin bổ sung, chưa thuộc nghiệm thu. Không thêm multiplayer, cloud save, ads hay mua hàng. Phạm vi này giúp nhóm tập trung hoàn thiện luồng chính.

## Slide 05

25 giây. Người chơi mở điện thoại để chơi, nghe nhạc rồi chọn cách phòng thủ. Cất điện thoại làm minigame đóng băng nhưng không dừng nhạc enemy hay thời gian thành tích. Vuốt lên/xuống, tap và giữ hai ngón là các thao tác dùng chung. Nút đổi làn và đèn pin giữ contact riêng để không vô tình tạo một hành động khác. Report quy định ngưỡng 48 dp và kiểm tra ở nhiều mật độ màn hình.

## Slide 06

35 giây. Đêm 1 đánh hết 60 HP, mỗi lần một máu và cách nhau ít nhất một giây. Đêm 2 tap khi chạm đất để nhảy qua 100 chướng ngại, mỗi hai giây có một chướng ngại; va chạm thật quyết định thua. Đêm 3 bắt đầu ở làn giữa, tap trái/phải để đổi một làn, vượt 50 hàng. Mỗi ba giây có một hàng chặn một làn theo chu kỳ trái, giữa, phải. Có thể chơi lại đêm đã mở; chỉ thắng mới mở đêm tiếp theo. Đây là cấu hình thiết kế, chưa được chứng minh cân bằng.

## Slide 07

35 giây. Mother kiểm tra năm giây sau bốn giây nhạc báo. Father kiểm tra năm giây, giả rời đi một giây rồi quay lại ngay ba giây. Phải cất điện thoại và giữ ít nhất hai ngón xuyên suốt, chờ nhạc bình thường trở lại. Shadow chỉ có ở đêm 3: cất điện thoại, mở mắt và giữ Flashlight đủ hai giây trong cửa sổ phòng thủ sáu giây. Mỗi loại có một nhạc hiệu riêng. Không có banner hay rung báo nguy; sound required là giới hạn tiếp cận được công bố. Enemy không chồng nhau và có bốn giây nghỉ sau cả encounter.

## Slide 08

30 giây. Đây là sơ đồ use case rút gọn: chọn đêm, sống sót kiểm tra và xem hoặc gửi kết quả. Ví dụ UC-03 có điều kiện đầu là Mother đang kiểm tra. Cất điện thoại và giữ hai ngón trong mọi frame của năm giây thì sống sót. Thiếu một điều kiện ở bất kỳ frame nào thì thua ngay một lần. Vì vậy yêu cầu FR-05 có thể kiểm tra bằng AT-05 ở đầu, giữa và cuối cuộc kiểm tra. User story nói rõ lợi ích: người chơi hiểu vì sao mình sống hoặc thua.

## Slide 09

20 giây. Menu dẫn đến chọn đêm, tutorial, records, leaderboard và settings. Bedroom có Pause và Resume qua ba giây chuẩn bị. Kết quả có Retry, Next Night nếu hợp lệ và Submit tùy chọn cho Standard victory. Settings trả về nơi đã mở nó. Guest setup không chặn chơi offline, và game logic cũng phải từ chối một đêm đang khóa.

## Slide 10

25 giây. Nhóm chọn pixel trắng–đen cho toàn bộ UI và nhân vật. Panda, Mother, Father và Shadow có silhouette khác nhau để vẫn phân biệt được mà không cần màu. Nút và panel vuông, chữ chính dễ đọc; không ép mọi đoạn dài vào font pixel khó đọc. Hình trái là mockup từ prototype, chưa phải Unity. Hình nhân vật bên phải là bảng giới thiệu, không xuất hiện như cảnh báo nguy hiểm trong gameplay. Report giữ nền sáng dễ đọc khi in; slide vẫn nền sáng để trình chiếu rõ.

## Slide 11

20 giây. Ba màn hình dùng cùng ngôn ngữ hình ảnh pixel trắng–đen. Choose Night cho biết đã hoàn thành, có thể chơi và còn khóa. Result nói tiến trình đã lưu và cho chọn hành động tiếp theo. Leaderboard offline có nhãn và giờ cache, nên người chơi biết đây là dữ liệu cũ. Đây là ảnh chụp từ prototype; tên và thời gian là ví dụ. Có thể mở walkthrough để xem lớn và bấm từng bước.

## Slide 12

30 giây, hoặc mở demo khoảng một phút. Demo theo sáu bước: Menu sang Choose Night; mở Night 1 và dùng reviewer control để lấy điện thoại; tap rồi cất; Pause rồi Resume qua preparation; dùng Set objective one action from win, lấy điện thoại và tap cuối để thắng; chuyển offline và Submit để thấy Pending, online lại rồi Retry để thấy Sent. Các nút mô phỏng ở ngoài màn hình game. Lưu kết quả và tiến trình local trước khi gửi online. Nếu mất mạng, hiển thị Pending thay vì Sent và giữ nguyên run ID để Retry. Server có thể đã lưu dù response bị mất; gửi lại cùng ID phải trả bản đã nhận thay vì tạo trùng. Prototype có form nickname, lỗi, trạng thái chờ và xóa guest mất response. Bấm liên kết để mở walkthrough nếu máy trình chiếu cho phép. Đây là mô phỏng màn hình, chưa chứng minh Unity hay API hoạt động thật.

## Slide 13

25 giây. Cuộc gọi, khóa máy hoặc mất audio focus làm timer, nhạc, minigame và tiến trình đèn đóng băng. Xóa contact cũ rồi cho ba giây đặt tay. Nếu đã giữ đèn 1,8 giây và còn 0,2 giây, một press mới có thể tiếp tục phần còn thiếu sau Resume. Trong preparation không cộng tiến trình. Thả tay trong gameplay bình thường vẫn reset. A2 phải kiểm tra việc này trên thiết bị, đặc biệt audio focus và contact thật.

## Slide 14

35 giây. Kiến trúc tổng thể gồm Unity app, FastAPI qua HTTPS/JSON và PostgreSQL. Unity phù hợp scene và animation 2D cùng build mobile. API nhỏ phục vụ leaderboard; cơ sở dữ liệu giữ guest và run. Trong app tách UI, game rules và data. C7 sở hữu enemy và lịch; C3 là nơi duy nhất chốt kết quả; C6 lưu; C8 gọi mạng. UI không tự ghi chiến thắng. Lõi C# tách scene để dễ kiểm thử, và game loop không đợi server. So với native hoặc Flutter, Unity phù hợp animation và âm thanh 2D hơn nhưng build lớn. JSON đủ cho dữ liệu nhỏ nên chưa cần SQLite. FastAPI và PostgreSQL cho phép tự kiểm soát xác thực và chống ghi trùng, đổi lại nhóm phải vận hành service. Report có bảng lựa chọn, phương án khác và đánh đổi.

## Slide 15

30 giây. Sequence chính là C3 chốt một kết quả, C6 lưu result/unlock/badge cùng nhau. Người chơi chọn Submit thì lưu Pending trước, C8 mới gửi. Backend kiểm tra và ghi trong transaction với run ID duy nhất. Nhận acknowledgement mới đánh dấu Sent. Response mất thì giữ Pending; Retry dùng cùng ID và payload. Response về muộn không được mở Victory hoặc cấp badge lần nữa. Đây là luồng thiết kế cần nghiệm thu bằng backend thật ở A2.

## Slide 16

30 giây. ERD gọn có Guest với khóa chính guestId và Run với khóa chính runId, khóa ngoại guestId. Một guest có nhiều run. Run ghi đêm, minigame, tiến trình mục tiêu, thời gian và phiên bản luật. Token hash là riêng tư. Trên máy, JSON và backup giữ settings, tiến trình, best, badge, lịch sử và queue. Session chưa hoàn thành chỉ ở RAM. Guest token của client dùng secure storage. Board lấy best theo guest, đêm và phiên bản; không trộn luật cũ với standard-v4.

## Slide 17

35 giây. Có bốn endpoint: tạo guest, gửi run, đọc board và xóa guest. Ví dụ trên slide chỉ lấy các trường dễ thấy của Night 3, không phải toàn bộ JSON. Payload thật còn có runId, mode, outcome, phiên bản, thời gian và ba counter. 201 là nhận mới, 200 là cùng run đã có, 422 là dữ liệu không hợp lệ. 401 yêu cầu kiểm tra guest; 409 là xung đột; 429 giới hạn tần suất; timeout và 5xx giữ Pending. Minimum 59 giây chỉ dùng cho đêm 1. Metadata không chứng minh client trung thực hoàn toàn.

## Slide 18

25 giây. Mục tiêu là 60 FPS, p95 touch dưới 100 mili giây và cold launch vào Menu dưới năm giây. Android tối thiểu API 26, landscape và hai tỷ lệ màn hình. Vùng chạm 48 dp, tương phản rõ và menu/form phóng chữ 200%. Dùng HTTPS và secure token, không xin camera, microphone hay location. iOS mới là mục tiêu chưa có bằng chứng cài đặt. Âm thanh và giữ hai ngón là giới hạn tiếp cận cần công bố. Các số trên slide đều là mục tiêu, chưa đo.

## Slide 19

30 giây. Bảng này cho thấy mỗi yêu cầu có thiết kế và cách kiểm tra. Unlock nối FR-10, UC-06, S7/S5, C2/C3/C5/C6 và AT-11. Shadow nối FR-11, UC-07, S3/S4, C1/C3/C4/C7 và AT-12. Submit nối FR-14, UC-08, S5/S9, C5/C6/C8/backend và AT-15. Các mã đầy đủ ở report; slide dùng tên dễ hiểu. Mốc giữ đèn chỉ có ý nghĩa khi phone hidden, mắt mở và trong cửa sổ defence hợp lệ. Các test vẫn chưa chạy trên Unity hoặc backend.

## Slide 20

25 giây. Năm người dự kiến review prototype khác năm người đã phỏng vấn về thể loại. Mục tiêu bốn trên năm hiểu luật là tiêu chí dự kiến, chưa phải kết quả. Ghi họ làm độc lập hay cần giúp, đi nhầm ở đâu, mong đợi gì và nhóm sửa thế nào. Các assertion đã chạy trong prototype chỉ kiểm tra screen model, không thay thế usability, Unity hay API tests. Những bài kiểm tra thiết bị và hiệu năng thuộc A2.

## Slide 21

20 giây. Kế hoạch sáu tuần bắt đầu từ Assignment 2. Sớm có APK và service nhỏ để phát hiện vấn đề build. Sau đó làm controls, ba game, enemy, dữ liệu và online recovery. Cuối cùng đo thiết bị, nghiệm thu Must, dựng từ checkout sạch và tập demo. Mọi thay đổi luật phải ghi lý do và kiểm tra liên quan. Công việc chia ba người và có review chéo.

## Slide 22

15 giây. Bài thiết kế liên kết nhu cầu với luật chơi, màn hình, kiến trúc và kiểm tra. Game có ba mục tiêu khác nhau nhưng dùng chung điều khiển, cùng một căn phòng và các quy tắc phòng thủ rõ ràng. A1 chốt thiết kế; A2 triển khai và thu bằng chứng. Mời câu hỏi về trải nghiệm, lựa chọn kỹ thuật hoặc cách kiểm tra.

## Slide 23

Chỉ mở khi cần. Khang phụ trách input, ba game, kết quả và enemy. Đạt phụ trách dữ liệu, API và offline recovery. Hoàng phụ trách UI, tutorial và tích hợp mobile. Cả ba review chéo, cùng đo thiết bị, sửa lỗi và demo. Đây là phân công A2 dự kiến, không phải đóng góp đã hoàn thành. Tài sản ngoài nếu sử dụng thực tế vẫn cần ghi tác giả và giấy phép. Logo HCMUT có nguồn riêng; nhân vật pixel trong deck là hình chữ nhật có thể chỉnh sửa; mockup là ảnh chụp từ browser với source đi kèm.
