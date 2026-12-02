# Way Over Bedtime — Expansion 89

Hoàn thành bộ **89 thiết kế gốc**, kèm **48 biến thể trạng thái nút**: tổng cộng **137 PNG production**. Tất cả artwork mới dùng built-in `image_gen`, theo bảng màu và chất liệu của Visual Polish V2. Tool không cung cấp model ID; provenance giữ `model: null`.

Mở [ảnh tổng hợp 89 thiết kế](reviews/overview.jpg), [catalog có link từng PNG](CATALOG.md), hoặc [manifest](manifest.json).

| Nhóm | Thiết kế gốc | Bảng xem |
| --- | ---: | --- |
| Panel | 12 | [Panel](reviews/panel-contact.jpg) |
| Button | 12 | [Button](reviews/button-contact.jpg) |
| Background | 8 | [Background](reviews/background-contact.jpg) |
| Card/frame | 9 | [Card](reviews/card-contact.jpg) |
| Control nhỏ | 12 | [Control](reviews/control-contact.jpg) |
| HUD | 12 | [HUD](reviews/hud-contact.jpg) |
| Trang trí | 16 | [Decor](reviews/decor-contact.jpg) |
| Texture/overlay | 8 | [Texture](reviews/texture-contact.jpg) |

## Dùng asset

`assets/` chứa 89 PNG gốc; `assets/button-states/` chứa hover, pressed, focused và disabled cho từng mẫu nút. PNG gốc của nút là normal. Chữ giữ riêng trong UI. Icon nhỏ có thể dùng tiếp bộ SVG hiện có của project.

Giữ nguyên canvas và pivot giữa các trạng thái; tránh trim mỗi state riêng. Các trạng thái cùng kích thước canvas, đường alpha có khác biệt nhỏ do tạo ảnh, không phải bản sao mask tuyệt đối. Số đo trong [button-state-audit.json](reviews/button-state-audit.json). Năm state chỉ được bỏ 1–3 cột pixel hoàn toàn trong suốt ở mép phải để khớp canvas, không resize hay đổi pixel artwork; [log chuẩn hóa](sources/button-states/canvas-normalization.json) ghi đầy đủ.

[layout.json](layout.json) có canvas, alpha bounds, pivot, vùng đặt chữ gợi ý và border cho 15 mẫu phù hợp 9-slice. [Proof 1](reviews/nine-slice-01.jpg), [proof 2](reviews/nine-slice-02.jpg), [proof 3](reviews/nine-slice-03.jpg) kiểm tra góc/viền khi kéo phần giữa. Texture và nhịp đường chỉ có thể giãn theo cạnh; các folio trang trí, nút tròn, mũi tên và góc lật trang nên giữ tỷ lệ. Đây là metadata bàn giao, chưa cài importer trong Unity.

Background là 1672×941; đặt bằng scale đồng đều và crop phù hợp màn ngang. Bốn texture vật liệu là swatch, chưa xác nhận seamless. Bốn overlay còn lại có alpha; dùng opacity/tint phù hợp cảnh, đặc biệt lớp bóng giấy và bóng cành cây.

## Prompt, nguồn và kiểm tra

[designs.json](designs.json) và `prompts/` lưu prompt từng thiết kế. [button-state-designs.json](button-state-designs.json) lưu 48 edit prompt; hai prompt sửa nền/glow được lưu riêng. `sources/` có receipt nguồn; `sources/button-states/raw/` giữ 48 state trước xử lý. Receipt được chọn của hai state sửa lại chỉ tới lần tạo mới, còn receipt lần đầu được giữ dưới tên `attempt-01`.

[Ba bảng trạng thái nút](reviews/button-states-01.jpg): [mẫu 1–4](reviews/button-states-01.jpg), [mẫu 5–8](reviews/button-states-02.jpg), [mẫu 9–12](reviews/button-states-03.jpg). Các proof đặt sprite trên cả nền sáng và nền tối. [Visual review](reviews/visual-review.json) gắn nhận xét với SHA-256 của từng ảnh đã xem. [Final audit](reviews/final-audit.json) kiểm tra đủ scope, kích thước, alpha, lỗ khung ảnh, nguồn/prompt, hash và trạng thái nút.

Chạy lại từ thư mục này, với Python, Pillow và numpy:

```sh
python3 tools/package.py
python3 tools/check_states.py
python3 tools/prepare_layout.py
python3 tools/audit_final.py
```

Đây là gói artwork để tích hợp. Chưa thực hiện thay scene/prefab, importer, nén texture Android hay kiểm thử trên thiết bị. Bộ chọn chính thức trước đó vẫn được mô tả trong handoff cấp trên.
