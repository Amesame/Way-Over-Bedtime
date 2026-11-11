# Batch 02 — Encounter states

Ngày: 10/11/2026. Đã tạo đủ tám asset tiếp nối Batch 01 v02, theo Mother gốc của Hoàng: mảng đen mềm, vệt cọ chìm, hình khối lệch và tư thế hữu cơ. Các file đang ở mức sẵn sàng review; nhóm chưa chốt bản cuối.

- [Xem toàn bộ asset](reviews/contact-sheet-gray.png), [kiểm tra trên nền sáng](reviews/contact-sheet-light.png).
- [Xem storyboard](reviews/storyboard.png): chuỗi Father và ba jumpscare cạnh nhau.
- [Mở preview tương tác](reviews/index.html): đổi nhân vật, cửa, điện thoại, đèn pin, cường độ beam và nền kiểm tra alpha.
- [Tải gói đầy đủ](batch-02-assets.zip), [manifest / SHA-256 / QA](manifest.json), [prompt thực tế](prompts/).

## Tám asset

| ID | File | Tư thế / bố cục |
|---|---|---|
| B01 | [door-open-v01.png](approved/door-open-v01.png) | Mở rộng trên cùng khung và bản lề trái; khoảng cửa có alpha thật. |
| B02 | [mother-jumpscare-v01.png](approved/mother-jumpscare-v01.png) | Mặt nghiêng, tóc quét ngang; giữ vòng răng và khối tóc của Mother. |
| B03 | [father-fake-departure-v01.png](approved/father-fake-departure-v01.png) | Lưng ba phần tư, một chân bước; mặt quay khỏi giường. |
| B04 | [father-recheck-v01.png](approved/father-recheck-v01.png) | Thân xoắn, đầu nghiêng nhìn lại, một tay bám khung cửa. |
| B05 | [father-jumpscare-v01.png](approved/father-jumpscare-v01.png) | Bàn tay lớn lao vào tiền cảnh; mặt ở xa hơn, lệch bên phải. |
| B06 | [shadow-repelled-v01.png](approved/shadow-repelled-v01.png) | Lưng cong, tay che mặt, chân kéo lùi; beam tách riêng. |
| B07 | [shadow-jumpscare-v01.png](approved/shadow-jumpscare-v01.png) | Đầu trống áp sát, mắt nhỏ, tay dài bao quanh; không có miệng/răng. |
| B08 | [flashlight-beam-v01.png](approved/flashlight-beam-v01.png) · [SVG](approved/flashlight-beam-v01.svg) | Cone bất đối xứng, mép mềm và cường độ giảm theo khoảng cách; không gộp thân đèn. |

B01–B07 giữ nguyên PNG RGBA 1254 × 1254 do công cụ trả về. B08 là hiệu ứng SVG chỉnh sửa được và bản PNG RGBA 1024 × 1024 xuất qua Chromium. Không kéo giãn hoặc chỉnh sửa bitmap sau khi sinh. Ba jumpscare được thiết kế cận cảnh, chủ động crop thân/tóc/tay ở biên; ba pose toàn thân B03/B04/B06 giữ đủ đầu, bàn tay và chân trong canvas.

## Đặt lớp và điểm neo

Preview 1280 × 720 dùng background, Phone, Father inspection, Shadow active và thân đèn từ Batch 01; các reference cần thiết đã copy vào gói này, không cần checkout bên cạnh.

- Ba trạng thái cửa dùng chung crop nguồn `[376, 112, 872, 1146]`, đặt tại `(1017, 162)`, cao 374 px. Không căn riêng theo bbox từng cửa vì sẽ làm khung nhảy vị trí. Vệt cọ ở viền có sai khác nhỏ; chưa dùng làm animation từng frame.
- Father dùng cùng tỷ lệ nguồn `345 / 1198` và đường chân `y = 536`. Recheck đặt trước lớp cửa để bàn tay bám jamb; departure nằm sau khung. Crop và tọa độ nằm trong HTML/manifest.
- Thứ tự thông thường: phòng → nhân vật trong cửa → khung cửa → beam/nhân vật nhô ra trước khung → vùng game → Phone/tay → thân đèn → jumpscare.
- Beam có gốc nguồn `(512, 948)`, hướng lên trên; điểm đặt trong preview `(1106, 580)`. Giữ pivot này khi xoay. Opacity của PNG nằm trong khoảng 0–119/255 để ánh sáng xuyên qua nền; không cần tăng thành ảnh đục. Preview cho chỉnh opacity lớp độc lập.
- Ảnh ghép dùng scale đồng đều và crop trong trình duyệt, không thay đổi file nguồn. Canvas 20:9 và ngân sách texture runtime vẫn cần kiểm tra khi tích hợp.

## Kiểm tra và giới hạn

Đã kiểm tra tám PNG mở được và đều có alpha thật; khoảng cửa mở tại pixel nguồn `(700, 700)` có alpha 0. B03/B04/B06 nằm gọn trong canvas. Đã xem contact sheet nền xám/sáng và các bố cục ghép phòng, gồm chuỗi Father, ba jumpscare, cửa mở với Phone, Shadow bị đẩy lùi với đèn. SHA-256 của reference giữ nguyên so với nguồn.

Trang review chuyển trạng thái thủ công, không chạy nhạc, gesture, threat clock hoặc logic thắng/thua. Nhạc vẫn là tín hiệu báo nguy duy nhất theo thiết kế; fake departure không thêm all-clear. Beam chỉ minh họa phản hồi thao tác phòng vệ Shadow, không xuất hiện để báo nguy sớm. Nhãn chẩn đoán nằm ngoài khung chơi.

Chưa kiểm thử Unity, thiết bị hoặc usability. Batch 02 **chưa nhập Figma**; lần tích hợp trước chạm quota MCP Starter. Ảnh review được render từ HTML, không phải screenshot Figma.

## Nguồn và đóng góp

Mother và Phone gốc do Hoàng vẽ. B01–B07 dùng công cụ `image_gen` tích hợp, mỗi asset một lượt với reference thật; prompt đã lưu trong `prompts/`. Công cụ không trả tên model nên manifest để `model: null`. Không dùng CLI/API fallback. Trợ lý chọn bố cục, tạo beam SVG, ghép preview và kiểm tra kỹ thuật. `mother-on-gray.png` là bản hiển thị Mother gốc trên nền xám, dùng để đọc silhouette; PNG gốc không bị sửa.

Gói ZIP chứa PNG, SVG, prompt, reference, manifest, HTML và ảnh review. Sau khi giải nén, mở `reviews/index.html`; các liên kết trong manifest ghi tương đối từ gốc repo để truy nguồn bản chính.
