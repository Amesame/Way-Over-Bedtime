# Batch 03 — Rabbit, Panda và đường chạy

12 PNG phát triển từ tranh Rabbit/Panda của Hoàng. Giữ mảng mực đen, tai cong của Rabbit và vẻ cau có của Panda. Các lớp trong điện thoại dùng nền giấy sáng để silhouette và vật cản dễ đọc khi thu nhỏ.

- [Tải ZIP](batch-03-assets.zip) gồm asset, tham chiếu, prompt và trang review. Giải nén rồi mở `reviews/index.html` bằng trình duyệt.
- [Preview tương tác](reviews/index.html) cho đổi pose, chọn làn Panda, chọn làn có obstacle và phóng cửa sổ Phone.
- [Storyboard ba minigame](reviews/storyboard.png) và [bảng 12 asset](reviews/contact-sheet.png).

| ID | File | Nội dung |
|---|---|---|
| C01 | [rabbit-idle-v01.png](approved/rabbit-idle-v01.png) | Rabbit đứng chờ, tai cong, quay phải. |
| C02 | [rabbit-strike-v01.png](approved/rabbit-strike-v01.png) | Rabbit dồn người tới trước, vươn găng, tai hất ngược. |
| C03 | [panda-idle-v01.png](approved/panda-idle-v01.png) | Panda thủ thế, quay trái về phía Rabbit. |
| C04 | [panda-hurt-v01.png](approved/panda-hurt-v01.png) | Panda ngả ra sau, nhắm mắt và nhấc một chân. |
| C05 | [panda-defeated-v01.png](approved/panda-defeated-v01.png) | Panda ngồi bệt sau trận. |
| C06 | [panda-grounded-v01.png](approved/panda-grounded-v01.png) | Panda chạy ngang, tay chân so le, một chân chạm đất. |
| C07 | [panda-airborne-v01.png](approved/panda-airborne-v01.png) | Panda co hai chân dưới bụng ở đỉnh cú nhảy. |
| C08 | [panda-lane-run-v01.png](approved/panda-lane-run-v01.png) | Panda chạy xa camera, nhìn từ sau hơi cao. |
| C09 | [jump-track-v01.png](approved/jump-track-v01.png) | Đường bờ sông nhìn ngang, vạch đất liền mạch. |
| C10 | [jump-obstacle-v01.png](approved/jump-obstacle-v01.png) | Phiến đá thấp có chân phẳng. |
| C11 | [lane-track-v01.png](approved/lane-track-v01.png) | Đường rừng thu về điểm tụ, ghép với [hai vạch phân làn SVG](approved/lane-guides-v01.svg). |
| C12 | [lane-obstacle-v01.png](approved/lane-obstacle-v01.png) | Gốc cây cắt nhìn hơi từ trên, đặt trong một làn. |

## Ghép lớp

- Dùng mười sprite RGBA native 1254 × 1254. Giữ nguyên tỷ lệ, dùng tâm cạnh dưới của vùng alpha làm điểm neo. Manifest lưu kích thước, vùng alpha và hash từng file. [Manifest](manifest.json)
- Hai nền đường chạy là ảnh RGB tỷ lệ khoảng 2.27:1. Đặt sprite và HUD lên lớp riêng. Đường bờ sông là một nền minh họa toàn khung cho mockup. Khi cuộn trong game cần xử lý chỗ nối và chuyển động nền.
- Cửa sổ review là 970 × 428, thu về vùng 486 × 214 trong Phone gốc. Fight và Jump dùng đường chân `y = 350`. Lane dùng cùng phép phối cảnh cho hai vạch, ba điểm giữa làn và vị trí gốc cây. C08 tái dùng ở cả ba làn. Thông số đặt lớp và cách tính tọa độ có trong mã review. [Preview JS](reviews/preview.js)
- Đã kiểm tra bố cục trong Phone ở kích thước 1280 × 720. Cảnh Fight có pose ra đòn và sau trận, Jump có khoảng hở trên phiến đá, Lane có đủ ba vị trí Panda. [Fight](reviews/phone-fight.png) · [Sau trận](reviews/phone-fight-result.png) · [Jump](reviews/phone-jump.png) · [Lane trái](reviews/phone-lane-left.png) · [Lane giữa](reviews/phone-lane.png) · [Lane phải](reviews/phone-lane-right.png)

## Nguồn và trạng thái

Hoàng vẽ Rabbit, Panda và Phone gốc. Ảnh tham chiếu nền giấy được render từ các PNG gốc. Codex dùng công cụ `image_gen` tích hợp cho 12 PNG, rồi dựng lớp vạch phân làn bằng SVG và ghép review trong Chromium. Prompt lưu theo ID, kèm nguồn sử dụng ở manifest. [Prompt](prompts/) · [Tham chiếu](references/)

Đây là bộ pose tĩnh sẵn sàng để nhóm chọn bản. Trang review dùng chuyển trạng thái thủ công. Va chạm, nhịp chuyển động và độ đọc trên thiết bị cần kiểm tra khi tích hợp. Figma và prototype A1 đang ở bước chờ nhập asset.
