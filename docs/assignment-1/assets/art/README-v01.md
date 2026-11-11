# Asset batch 01 — Way Over Bedtime

Ngày tạo: 10/11/2026. Sáu asset tĩnh A01–A06 được tạo bằng công cụ `image_gen` tích hợp, dựa trên tranh tham chiếu của Hoàng. Đây là bộ đề xuất v01 đã được trợ lý kiểm tra hình và alpha; nhóm chưa chốt mỹ thuật.

- [Mở trang review tương tác](reviews/index.html): chọn cửa, nhân vật, điện thoại và đèn pin; đổi nền sáng/tối để xem alpha.
- [Xem tổng hợp nền sáng](reviews/contact-sheet-light.png) / [nền tối](reviews/contact-sheet-dark.png).
- [Xem frame Father + điện thoại gốc](reviews/scene-father.png), [Shadow + đèn pin](reviews/scene-shadow.png), [cửa đóng](reviews/scene-closed.png) và [cửa hé](reviews/scene-ajar.png).
- [Tải gói bàn giao](batch-01-assets.zip).
- [Manifest và kết quả kiểm tra](manifest.json); prompt thực tế nằm trong [prompts](prompts/).

## Sáu file

| ID | PNG | Kích thước native | Nội dung |
|---|---|---|---|
| A01 | [bedroom-base-v01.png](approved/bedroom-base-v01.png) | 1672 × 941, RGB | Phòng ngủ, cửa sổ trái, khoảng cửa phải; không có người/điện thoại/UI. |
| A02 | [door-closed-v01.png](approved/door-closed-v01.png) | 1254 × 1254, RGBA | Cửa đóng, bản lề trái, nền ngoài trong suốt. |
| A03 | [door-ajar-v01.png](approved/door-ajar-v01.png) | 1254 × 1254, RGBA | Biến thể cửa hé; cả nền ngoài và khe mở có alpha thật. |
| A04 | [father-inspect-v01.png](approved/father-inspect-v01.png) | 1254 × 1254, RGBA | Father toàn thân, đồ ngủ, hai chân riêng, tư thế inspection. |
| A05 | [shadow-active-v01.png](approved/shadow-active-v01.png) | 1199 × 1312, RGBA | Shadow nghiêng người, tay dài, không có glow/beam. |
| A06 | [flashlight-body-v01.png](approved/flashlight-body-v01.png) | 1254 × 1254, RGBA | Thân đèn pin và lens không phát sáng; chưa gộp beam hoặc bàn tay. |

Giữ nguyên ảnh do công cụ trả về, không kéo giãn hay ghi đè tranh gốc. Kích thước native khác các kích thước xuất dự kiến 1920 × 1080 / 1024 × 1024 trong kế hoạch. Bản xuất theo ngân sách texture Unity cần thực hiện ở bước tích hợp sau; các PNG hiện tại dùng được trực tiếp cho mockup. Frame review dùng crop bounds và scale đồng đều, không sửa file nguồn.

## Cách đặt lớp

Canvas review là 1280 × 720. Thứ tự lớp: background → cửa → nhân vật → màn hình game riêng → điện thoại/tay gốc → đèn pin. Không ghép các lớp này vào PNG giao cho người làm game.

- A01 dùng `object-fit: cover` để giữ tỷ lệ trên canvas 16:9.
- A02/A03 dùng chung crop `[395, 115, 858, 1135]` theo pixel nguồn; đặt phần crop tại `(1017, 162)` với chiều cao 374 px. Không crop riêng từng trạng thái vì sẽ làm thay đổi điểm đặt khi chuyển hình.
- Father đặt phần crop `[391, 46, 853, 1226]` tại `(1044, 191)`, cao 345 px.
- Shadow đặt phần crop `[320, 108, 816, 1251]` tại `(1036, 191)`, cao 345 px.
- Điện thoại dùng nguyên `references/hoang/Phone.png`, toàn ảnh tại `(205, 320)`, kích thước 780 × 438.75 px. Hai cánh tay tiếp tục ra ngoài đáy viewport theo góc nhìn thứ nhất.
- Đèn pin dùng crop `[146, 350, 1103, 912]`, tại `(910, 558)`, cao 125 px, tách khỏi tay và beam.

Đây là frame kiểm tra hình. Ví dụ Father cùng điện thoại đang hiện chỉ để kiểm tra che khuất và tỷ lệ; không mô phỏng phản ứng an toàn khi inspection. Trang review không chạy nhạc, threat clock, gesture hoặc Unity.

## Kiểm tra đã thực hiện

- Tám file reference được copy nguyên vẹn từ checkout của Hoàng và đối chiếu SHA-256 với manifest ban đầu.
- Cả sáu file mở được; năm sprite có kênh alpha với giá trị từ 0 đến 255.
- Hai cửa cùng canvas; chênh lệch bbox nhìn thấy của outer frame chỉ 1–2 pixel nguồn. Dùng cùng anchor; đây chưa phải cam kết căn từng pixel cho animation.
- Kiểm tra khe cửa hé: alpha tại pixel nguồn `(810, 700)` bằng 0, trong khi vị trí tương ứng ở cửa đóng có nội dung.
- Các phần nhìn thấy của nhân vật/đạo cụ còn nằm trong canvas; kiểm tra contact sheet trên nền sáng và tối.
- Ghép background với Phone và Mother gốc trước khi tạo A02; giữ lại [HTML](reviews/initial-fit.html) và [ảnh](reviews/initial-fit.png) của bước này.
- Kiểm tra các frame cửa đóng/hé, Father và Shadow sau khi tạo đủ bộ. Không có hiệu ứng beam, glow hoặc UI bị vẽ sẵn vào asset.

## Trạng thái Figma

Đã tạo khu **02 / Batch 01 · Asset lab** và [frame ghép thử đầu tiên](https://www.figma.com/design/6YiiDavrcF0oA02xelidKY?node-id=23-50) gồm A01, Phone và Mother gốc. A01 đã upload vào node `23:51`.

Ngay sau bước upload A01, Figma MCP trả giới hạn số lần gọi của gói Starter. A02–A06 chưa nhập vào Figma; screenshot Figma của frame mới cũng chưa lấy được. Các ảnh review trong thư mục này được render bằng Chromium từ HTML có lớp tách biệt, không phải ảnh chụp từ Figma. Mười lăm màn hình cũ chưa được thay asset.

Khi MCP dùng lại được: nhập năm PNG còn lại, dùng crop/anchor ở trên để ghép; chụp kiểm tra frame; cập nhật manifest và tiếp tục M3 trong `plan.md`.

## Nguồn và đóng góp

Hoàng cung cấp tám tranh gốc trong [references/hoang](references/hoang/). [Bảng reference](references/style/index.html) ghi vai trò từng tranh. Bộ mới được sinh bằng công cụ tạo ảnh tích hợp theo prompt trong [prompts](prompts/), có trợ lý chọn bố cục, kiểm tra và dựng trang review. Không sử dụng API/CLI fallback; không đoán tên model mà công cụ không trả về.

Chỉ sử dụng prompt cuối đã lưu cho từng file; prompt A03 là chỉnh sửa A02, các prompt khác dùng ảnh để tham chiếu phong cách/bố cục. Chưa có kết quả thử nghiệm trên thiết bị hoặc nhận xét usability từ người chơi.
