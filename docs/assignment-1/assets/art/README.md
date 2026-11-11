# Asset batch 01 — Way Over Bedtime · style v02

Bộ Unity hiện có 53 sprite và 11 prefab từ bốn batch, cùng tám bản vẽ lại của Hoàng. [Gói Unity](../../../../WayOverBedtime/WayOverBedtime-Artwork.unitypackage) · [Batch 4 và hướng dẫn](batch-04/README.md) · [Bản vẽ lại](batch-04/reviews/hoang-redraws.png)

Ngày cập nhật: 10/11/2026. Sáu asset A01–A06 đã được vẽ lại bằng `image_gen` theo phản hồi “quá cứng”: lấy Mother gốc làm tham chiếu chính, dùng mảng đen mềm, contour bất thường, dáng lệch và chi tiết chìm. Các bản v01 vẫn được giữ để so sánh; bản sửa đang chờ người dùng rà lại mỹ thuật. A03 dùng tên v03 vì có thêm một lượt sửa alpha sau bản v02.

**Đã có [Batch 02 — tám asset encounter](batch-02/README.md)**: cửa mở, Mother jumpscare, ba pose Father, hai pose Shadow và beam PNG/SVG. [Xem tổng hợp](batch-02/reviews/contact-sheet-gray.png), [storyboard](batch-02/reviews/storyboard.png), [preview](batch-02/reviews/index.html), [tải ZIP](batch-02/batch-02-assets.zip). Batch 02 phát triển từ style v02 bên dưới và chưa nhập Figma.

**Batch 03 đã có 12 PNG** gồm tám pose Rabbit/Panda, hai đường chạy và hai obstacle, kèm SVG phân làn và review trong Phone gốc. [Batch 03](batch-03/README.md) · [Storyboard](batch-03/reviews/storyboard.png) · [Tải ZIP](batch-03/batch-03-assets.zip)

- [So Mother gốc / v01 / v02](reviews/style-comparison.png) và [trang so sánh](reviews/style-comparison.html).
- [Mở trang review tương tác](reviews/index.html): chuyển v01/v02, chọn cửa, nhân vật, điện thoại và đèn pin; đổi nền để xem alpha.
- [Xem tổng hợp nền sáng](reviews/contact-sheet-light.png) / [nền tối](reviews/contact-sheet-dark.png).
- [Xem frame Father + điện thoại gốc](reviews/scene-father.png), [Shadow + đèn pin](reviews/scene-shadow.png), [cửa đóng](reviews/scene-closed.png) và [cửa hé](reviews/scene-ajar.png).
- [Tải gói bàn giao v02](batch-01-assets-v02.zip). [Gói v01](batch-01-assets.zip) giữ nguyên như lần bàn giao trước.
- [Manifest và kết quả kiểm tra](manifest.json); prompt thực tế nằm trong [prompts](prompts/).

## Sáu file

| ID | PNG | Kích thước native | Nội dung |
|---|---|---|---|
| A01 | [bedroom-base-v02.png](approved/bedroom-base-v02.png) | 1672 × 941, RGB | Phòng ngủ với mảng tối và mép cọ mềm; giữ bố cục cũ. |
| A02 | [door-closed-v02.png](approved/door-closed-v02.png) | 1254 × 1254, RGBA | Cửa đóng, khung hơi méo và viền chìm; bản lề trái. |
| A03 | [door-ajar-v03.png](approved/door-ajar-v03.png) | 1254 × 1254, RGBA | Cửa hé cùng style; nền ngoài và khe mở có alpha thật. |
| A04 | [father-inspect-v02.png](approved/father-inspect-v02.png) | 1254 × 1254, RGBA | Father như silhouette bất an, dáng lệch, mặt chìm. |
| A05 | [shadow-active-v02.png](approved/shadow-active-v02.png) | 1199 × 1312, RGBA | Shadow tay dài với hình khối hữu cơ, bỏ viền sáng. |
| A06 | [flashlight-body-v02.png](approved/flashlight-body-v02.png) | 1254 × 1254, RGBA | Đèn pin vẽ cọ tối, lens không phát sáng; không beam. |

Giữ nguyên ảnh do công cụ trả về, không kéo giãn hay ghi đè tranh gốc. Kích thước native khác các kích thước xuất dự kiến 1920 × 1080 / 1024 × 1024 trong kế hoạch. Bản xuất theo ngân sách texture Unity cần thực hiện ở bước tích hợp sau; các PNG hiện tại dùng được trực tiếp cho mockup. Frame review dùng crop bounds và scale đồng đều, không sửa file nguồn.

## Cách đặt lớp

Canvas review là 1280 × 720. Thứ tự lớp: background → cửa → nhân vật → màn hình game riêng → điện thoại/tay gốc → đèn pin. Không ghép các lớp này vào PNG giao cho người làm game.

- A01 dùng `object-fit: cover` để giữ tỷ lệ trên canvas 16:9.
- A02/A03 dùng chung crop `[379, 112, 869, 1145]` theo pixel nguồn; đặt phần crop tại `(1017, 162)` với chiều cao 374 px. Không crop riêng từng trạng thái vì sẽ làm thay đổi điểm đặt khi chuyển hình.
- Father đặt phần crop `[387, 38, 858, 1236]` tại `(1044, 191)`, cao 345 px.
- Shadow đặt phần crop `[302, 66, 837, 1271]` tại `(1036, 191)`, cao 345 px.
- Điện thoại dùng nguyên `references/hoang/Phone.png`, toàn ảnh tại `(205, 320)`, kích thước 780 × 438.75 px. Hai cánh tay tiếp tục ra ngoài đáy viewport theo góc nhìn thứ nhất.
- Đèn pin dùng crop `[112, 344, 1142, 961]`, tại `(910, 558)`, cao 125 px, tách khỏi tay và beam.

Đây là frame kiểm tra hình. Ví dụ Father cùng điện thoại đang hiện chỉ để kiểm tra che khuất và tỷ lệ; không mô phỏng phản ứng an toàn khi inspection. Trang review không chạy nhạc, threat clock, gesture hoặc Unity.

## Kiểm tra đã thực hiện

- Tám file reference được copy nguyên vẹn từ checkout của Hoàng và đối chiếu SHA-256 với manifest ban đầu.
- Cả sáu file mở được; năm sprite có kênh alpha với giá trị từ 0 đến 255.
- Hai cửa mới cùng canvas; chênh lệch bbox nhìn thấy ở viền cọ 3–4 pixel nguồn. Dùng cùng anchor; đây chưa phải cam kết căn từng pixel cho animation.
- Kiểm tra khe cửa hé: alpha tại pixel nguồn `(790, 700)` bằng 0. Bản `door-ajar-v02.png` có khe tô đen nên được giữ như bản nháp; bản đang dùng là v03 đã sửa alpha.
- Các phần nhìn thấy của nhân vật/đạo cụ còn nằm trong canvas; kiểm tra contact sheet trên nền sáng và tối.
- Ghép background v01 với Phone và Mother gốc trước khi tạo A02; giữ lại [HTML](reviews/initial-fit.html) và [ảnh](reviews/initial-fit.png) của bước này. Bản sửa có frame ghép mới ở các link bên trên.
- Kiểm tra các frame cửa đóng/hé, Father và Shadow sau khi tạo đủ bộ. Không có hiệu ứng beam, glow hoặc UI bị vẽ sẵn vào asset.

## Trạng thái Figma

Khu **02 / Batch 01 · Asset lab** và [frame ghép thử đầu tiên](https://www.figma.com/design/6YiiDavrcF0oA02xelidKY?node-id=23-50) vẫn gồm A01 v01, Phone và Mother gốc. A01 v01 đã upload vào node `23:51`; chưa có asset thuộc bản sửa v02 trong Figma.

Ngay sau bước upload A01, Figma MCP trả giới hạn số lần gọi của gói Starter. A02–A06 chưa nhập vào Figma; screenshot Figma của frame mới cũng chưa lấy được. Các ảnh review trong thư mục này được render bằng Chromium từ HTML có lớp tách biệt, không phải ảnh chụp từ Figma. Mười lăm màn hình cũ chưa được thay asset.

Khi tiếp tục tích hợp Figma: nhập cả sáu PNG hiện hành, dùng crop/anchor ở trên để ghép; chụp kiểm tra frame; cập nhật manifest và tiếp tục M3 trong `plan.md`.

## Nguồn và đóng góp

Hoàng cung cấp tám tranh gốc trong [references/hoang](references/hoang/). [Bảng reference](references/style/index.html) ghi vai trò từng tranh. Bộ mới được sinh bằng công cụ tạo ảnh tích hợp theo prompt trong [prompts](prompts/), có trợ lý chọn bố cục, kiểm tra và dựng trang review. Không sử dụng API/CLI fallback; không đoán tên model mà công cụ không trả về.

Prompt v02 ghi rõ bản v01 là target cần vẽ lại và Mother là style reference chính. `mother-on-gray.png` chỉ là bản hiển thị tranh gốc trên nền xám bằng trình duyệt để thấy silhouette; nội dung PNG gốc không bị sửa. A03 có hai lượt: tạo cửa hé v02 rồi sửa khe alpha thành v03. Manifest hiện hành ghi đầy đủ nguồn và bản thay thế; manifest v01 được lưu riêng. Chưa có kết quả thử nghiệm trên thiết bị hoặc nhận xét usability từ người chơi.
