# Ghi chú thuyết trình - thiết kế 1.0

25 slide chính và 1 phụ lục. Khớp deck standard-v3; thiết kế, không phải gameplay hoặc backend đã triển khai.

## Slide 01

25 giây. Way Over Bedtime là thiết kế game mobile ba đêm trong một phòng. Mỗi đêm có một minigame riêng: Fight Panda, Jumping Panda và Bomb Flags. Mẹ có từ đêm 1, bố có từ đêm 2 và Shadow chỉ có ở đêm 3. Đây là tài liệu thiết kế Assignment 1, không phải tuyên bố gameplay hay backend đã chạy. Các hình trong slide là vector tự tạo, có thể chỉnh sửa.

## Slide 02

25 giây. Nhóm hướng tới sinh viên và người trẻ muốn một lượt chơi hồi hộp ngắn trên điện thoại. Mục tiêu là luật dễ hiểu, motif nhạc phân biệt được và quay lại an toàn khi bị gián đoạn. Âm thanh là bắt buộc; không có tín hiệu hình hoặc rung tương đương để chơi tắt âm. Đây là giả định thiết kế, chưa phải persona đã được xác thực.

## Slide 03

25 giây. Người dùng xác nhận năm cuộc hỏi đáp trực tiếp về game kinh dị nói chung. Nội dung về thói quen, nỗi sợ, công bằng và lưu tiến trình giúp định hướng thiết kế. Chưa ghi nhận ngày và cách tuyển người; chưa ai được tính là đã thử game này. Bước tiếp theo là kiểm tra ba mục tiêu, luật bố quay lại và khả năng hiểu Resume, đồng thời ghi cả ý kiến trái chiều.

## Slide 04

30 giây. Vòng lặp chung là lấy điện thoại chơi minigame, nghe motif nhạc, chọn phòng thủ, giải quyết toàn bộ encounter rồi tiếp tục trạng thái cũ. MusicLeadIn dài bốn giây và vẫn cho phép chơi minigame. An toàn và điều kiện thua được xét trước chiến thắng. Giấu điện thoại, nhắm mắt hoặc bị kiểm tra làm dừng mô phỏng minigame nhưng không dừng thời gian thành tích hay nhạc enemy. Không có banner, chớp hình, rung hoặc nhãn đếm ngược báo nguy.

## Slide 05

30 giây. Vuốt lên hoặc xuống đạt 48 dp để lấy hoặc giấu điện thoại. Chạm đúng vùng minigame để đánh, nhảy hoặc thao tác ô. Giữ ít nhất hai ngón để nhắm mắt và hủy thao tác một ngón đang chờ. Nút Open / Flag và Flashlight chiếm contact riêng, không phát thêm swipe hay hành động game. Không cần nhấn giữ để cắm cờ. Chỉ nhận input khi điện thoại mở, mắt mở, không pause và đang Playing hoặc MusicLeadIn.

## Slide 06

25 giây. Đêm 1 là Fight Panda và chỉ có mẹ. Panda có 60 HP. Mỗi chạm hợp lệ gây 1 sát thương, cách nhau ít nhất một giây; chạm sớm không xếp hàng. Chỉ đánh khi điện thoại mở và mắt mở. Cooldown dừng cùng minigame, không thể gây sát thương lúc đang giấu điện thoại. HP về 0 mới thắng và kết quả chỉ được chốt một lần.

## Slide 07

35 giây. Đêm 2 là Jumping Panda, có mẹ và bố nhưng không có Shadow. Panda tự chạy trên đường cố định. Người chơi chỉ nhảy khi đang chạm đất, không có nhảy đôi hoặc hàng đợi. Mỗi cú nhảy dài 0,8 giây, vị trí vượt chướng ngại an toàn ở giữa khoảng 0,4 giây; va chạm dùng hitbox thực tế, không chỉ kiểm tra đang trên không. Chướng ngại đầu đi qua lúc hai giây và lặp mỗi hai giây mô phỏng. Mỗi lần vượt an toàn chỉ cộng một điểm; đủ 100 thì thắng, va chạm bất kỳ thì thua. Khi tạm dừng minigame, cả vị trí chạy, nhảy và chướng ngại đều giữ nguyên.

## Slide 08

35 giây. Đêm 3 là Bomb Flags với bàn 6 x 6, sáu mìn và boardId cố định bomb-v1. Bàn giải được bằng suy luận, bắt đầu từ ô an toàn. Clue đếm tám ô xung quanh; ô 0 mở lan ô an toàn. Chọn Open hoặc Flag rồi chạm ô chưa mở; cờ gỡ được, ô có cờ không thể mở. Thắng khi cả sáu mìn có cờ và không có cờ sai; không cần mở hết ô an toàn. Mở mìn thì thua, không có deadline câu đố. Retry dùng cùng bàn. Mìn ở chỉ số 0,1,2,3,4,6. Mở chỉ số 35 làm lộ 29 ô an toàn, gồm hàng 2 cột 2 với clue 4; hàng 1 cột 6 là ô an toàn còn kín. wrongFlags có miền logic 0..30 và phải bằng 0 để thắng.

## Slide 09

40 giây. Mẹ có motif thấp lặp lại, dẫn nhạc bốn giây rồi kiểm tra năm giây. Bố có motif thấp hơn, chưa giải quyết: bốn giây dẫn nhạc, kiểm tra đầu năm giây, giả rời một giây rồi kiểm tra lại ngay ba giây. Motif của bố tiếp tục xuyên suốt lần đầu, giả rời và recheck; không có cue, grace hay âm báo an toàn mới trước recheck. Điện thoại phải giấu và ít nhất hai ngón giữ liên tục mọi frame trong cả ba giai đoạn kiểm tra. Nhạc bình thường chỉ trở lại khi toàn bộ encounter thành công. Đây là timing thiết kế, chưa có thử nghiệm cân bằng.

## Slide 10

40 giây. Shadow chỉ ở đêm 3, dùng motif nghịch âm đi lên. Sau bốn giây dẫn nhạc là sáu giây defence: giấu điện thoại, mở mắt và giữ Flashlight đủ hai giây liên tục trong defence. Đặt tay từ lead-in chưa được cộng tiến trình. Thả tay trong gameplay hoặc thêm ngón làm tiến trình về 0. Nhạc bình thường chỉ trở lại sau thành công toàn bộ encounter. Clock mẹ lặp 12,10,15,11 giây; bố 20,24,18,22; Shadow 14,12,18,16. Chỉ chạy clock hợp lệ khi Playing không có threat; hạn sớm nhất thắng, hòa thì mẹ trước bố trước Shadow. Clock khác đóng băng; enemy vừa xong chỉ tăng chỉ số của nó. Grace bốn giây bắt đầu sau toàn bộ encounter, với bố là sau recheck.

## Slide 11

30 giây. Ba đêm không còn dùng chung luật đánh Panda. Đêm 1 thắng ở 60 sát thương và chỉ gặp mẹ. Đêm 2 thắng ở 100 chướng ngại vượt an toàn, gặp mẹ và bố. Đêm 3 thắng ở sáu cờ đúng và không cờ sai, gặp cả ba enemy. Thắng mới mở đêm kế tiếp; có thể chơi lại đêm đã mở. Mỗi đêm và rules version có leaderboard riêng; kết quả v2 cũ không đưa lên standard-v3.

## Slide 12

25 giây. Menu dẫn tới chọn đêm, tutorial, records, leaderboard và settings. Setup, tutorial và settings nêu Sound on - music cues are required. Music slider ảnh hưởng trực tiếp khả năng nghe cue. Chỉ đêm đã mở mới vào được. Bedroom có Pause và ba giây chuẩn bị. Kết quả có Retry, Next Night khi hợp lệ và Submit tùy chọn cho Standard victory. Tạo guest không chặn chiến dịch offline.

## Slide 13

30 giây. Ba hình là mockup vector tự tạo, không dùng ảnh hay tài sản từ repository ngoài. Phone là vùng tương tác: Fight có HP, Jump có điểm, Bomb có bộ đếm cờ và Open / Flag rõ ràng. Bàn Bomb khớp bomb-v1, gồm clue 4 ở hàng 2 cột 2. Không thêm lớp cảnh báo, nhãn an toàn, bóng báo trước hoặc countdown trong gameplay. Cửa, tủ và enemy có thể xuất hiện trong encounter thực tế; thanh beam chỉ là tiến trình phòng thủ, không báo enemy đến.

## Slide 14

35 giây. Mẹ dùng motif thấp lặp lại, bố dùng motif thấp hơn chưa giải quyết, Shadow dùng motif nghịch âm đi lên. Không hứa bốn nhịp bước chân đếm được. Người chơi suy ra nguy hiểm và lúc kết thúc bằng nhạc; không có chữ yêu cầu giữ tay trong fake leave hay nhãn safe khi mở mắt. Nhạc bố không giải quyết ở lần kiểm tra đầu hoặc giả rời. Âm thanh bắt buộc là đánh đổi accessibility có chủ đích, không hỗ trợ tắt âm tương đương. Vẫn giữ tương phản, nút lớn và bố cục rõ; hai ngón là giới hạn khác. Rung tùy chọn chỉ cho hit hợp lệ, chuyển điện thoại hoặc defeat, không báo nguy.

## Slide 15

35 giây. Pause hoặc mất audio focus đóng băng cue ở đúng vị trí cùng phase, mọi clock, mô phỏng và beam rồi xóa contact. Ba giây chuẩn bị vẫn giữ cue và phase đóng băng; contact mới không cộng điểm, thời gian hay beam. Resume tiếp tục đúng vị trí cue đã lưu, không phát lại, bỏ qua hoặc chạy trước phase. Beam 1,8 giây cần thêm 0,2 giây sau press mới hợp lệ. Sau preparation, clock chạy dù tay chưa đúng. Active elapsed gồm MusicLeadIn, check, fake, recheck và defence; loại loading, pause và preparation. App bị đóng thì về Menu, lượt chưa xong bắt đầu lại.

## Slide 16

35 giây. C1 giải mã input; C2 sở hữu phone, ba minigame và chỉ âm thanh minigame. C7 sở hữu enemy phase và lịch; C4 trình bày nhạc enemy theo C7. Giấu phone hoặc nhắm mắt không tắt soundtrack enemy. C3 chốt một final result, C5 gửi lifecycle qua C3. Terminal outcome dừng cue đúng một lần; sau đó C6 lưu, C8 submit nếu được yêu cầu. Thứ tự là terminal guard, an toàn và deadline enemy, thua do va chạm hoặc mìn, rồi mới thắng minigame. Không có hai kết quả trong một frame.

## Slide 17

30 giây. Local JSON và backup giữ settings, đêm đã mở, best, badge và 20 lượt gần nhất. Pending upload được giữ riêng, không mất do giới hạn lịch sử. Session chỉ giữ phone, contact, minigame state, clock và phase; không save giữa lượt. Final result có night, minigameId, objectiveProgress, wrongFlags, boardId và ba bộ đếm motherSurvivals, fatherSurvivals, shadowDefences; enemy không có trong đêm thì bộ đếm bằng 0. Bomb dùng bomb-v1, hai game còn lại boardId null và wrongFlags 0. Cả rulesVersion và profileId đều là standard-v3, version tài liệu là 1.0.

## Slide 18

30 giây. Kết quả thắng nói rõ mục tiêu, active elapsed, best và unlock. First Night dành cho thắng đêm 1, Wide Awake cho thắng đêm 3, không thêm speed badge chưa cân bằng. Kết quả thua phải phân biệt Mother, Father, Shadow, Obstacle hoặc Mine. Thua không mở khóa, không gửi public leaderboard. runId tránh cấp thưởng lặp và save lỗi phải hiện Retry. Practice không thay đổi thành tích Standard.

## Slide 19

25 giây. Mục tiêu là 60 FPS, touch p95 không quá 100 mili giây và cold launch vào Menu không quá năm giây, chưa có kết quả thiết bị. Kiểm tra gesture 47,48,49 dp ở ba mật độ, target lớn, tương phản, chữ menu hoặc form 200% và screen reader native. Cần đo thoải mái khi giữ hai ngón. Nhạc bắt buộc và slider nhạc quyết định cue có nghe được không; không tuyên bố người tắt âm hoặc không nghe được vẫn chơi tương đương. Đây là giới hạn tiếp cận cần công bố, không phải test silent thành công.

## Slide 20

30 giây. Leaderboard là tùy chọn sau Standard victory, cần nickname và consent. Không có email hoặc password, nên mất token không có recovery qua email và không chứng minh được sở hữu điểm công khai cũ. Local campaign vẫn chơi được. Khi offline, dùng cache có nhãn và giữ lượt Pending để retry cùng runId. Xóa guest không xóa tiến trình campaign local; tạo guest mới phải báo rõ giới hạn này.

## Slide 21

35 giây. C6 lưu kết quả trước rồi C8 gửi HTTPS. Validation đối chiếu đúng night và minigame: FightPanda với objectiveProgress 60, JumpingPanda với 100, BombFlags với 6, wrongFlags 0 và bomb-v1. Không còn điều kiện toàn cục validHits bằng 60; nếu giữ mốc tối thiểu 59 giây thì chỉ cho đêm 1. Server kiểm tra metadata và tính nhất quán nhưng không thể chứng minh client chơi trung thực. Retry cùng runId trả kết quả đã nhận, không chèn trùng. Receipt xóa guest chỉ dùng retry DELETE trong 24 giờ, không thể dùng submit. Đây là contract thiết kế, chưa có server thật.

## Slide 22

30 giây. Mở docs/assignment-1/prototype/index.html để review điều hướng và trạng thái. Chọn từng đêm xem phone UI, rồi dùng điều khiển reviewer mô phỏng mẹ, cả vòng bố giả rời và Shadow chỉ ở đêm 3. Review quy tắc motif, không dùng caption báo nguy làm cơ chế chơi. Kiểm tra pause cuối defence, nickname, Pending, retry và xóa guest mất response. Prototype là mô phỏng màn hình, không thực thi gameplay Unity hoặc backend thật; nút reviewer không phải nút gameplay.

## Slide 23

35 giây. Dự kiến năm reviewer, mục tiêu ít nhất bốn người giải thích đúng mục tiêu, motif nhạc, cả vòng bố và recovery; chưa phải nghiên cứu hoàn thành. Giữ AT04 ba minigame, AT05 mẹ và bố, AT11 mapping và unlock, AT12 Shadow và lịch. AT06 và AT10 phải kiểm tra giới hạn bắt buộc âm thanh, nhạc enemy không tắt khi giấu phone, pause hoặc mất focus giữ đúng vị trí cue cùng phase và resume không phát lại hoặc nhảy cue. Không có mục tiêu thành công khi tắt âm. Khi triển khai ghi evidence gesture, hitbox, freeze và loss-before-win; không suy prototype thành test gameplay hay API.

## Slide 24

30 giây. Sáu tuần tính tương đối từ lúc bắt đầu Assignment 2. Tuần một setup và quyền sử dụng assets. Tuần hai triển khai input cùng ba minigame. Tuần ba ghép mẹ, fake return của bố, Shadow và lịch. Tuần bốn làm lifecycle, lưu, API và retry. Tuần năm đo comfort, accessibility và performance trên máy tham chiếu. Tuần sáu chạy acceptance, clean build và demo. Mọi bằng chứng phải ghi Pass, Fail hoặc Blocked, không biến kế hoạch thành kết quả đã chạy.

## Slide 25

20 giây. Điểm chính là ba mục tiêu khác nhau nhưng dùng chung điều khiển điện thoại và nhắm mắt. Mẹ kiểm tra trực tiếp, bố giả rời đi để kiểm tra lại, Shadow chỉ ở đêm 3 và buộc dùng đèn khi mở mắt. Assignment 1 chốt thiết kế và contract; Assignment 2 mới triển khai, cân bằng, đo và thu evidence. Online không chặn trải nghiệm offline. Mời câu hỏi về game, enemy, data và evaluation.

## Slide 26

25 giây, chỉ mở khi cần. Nguyễn Duy Khang 2352475 phụ trách input, ba minigame và luật enemy. Nguyễn Thành Đạt 2352237 phụ trách progress, result, API và offline recovery. Trương Phước Minh Hoàng 2352359 phụ trách UI, tutorial và tích hợp mobile. Cả ba cùng review chéo, kiểm tra thiết bị, sửa lỗi và demo. Đây là phân công A2 dự kiến, không phải công việc đã hoàn thành. Art trong deck là vector tự tạo, có thể chỉnh từng shape; tài sản ngoài nếu dùng về sau vẫn phải kiểm tra giấy phép, không nhận là của nhóm.
