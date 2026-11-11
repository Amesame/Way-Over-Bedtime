# Batch 4 và bộ artwork Unity

Đã hoàn thiện bộ hình tĩnh gồm bốn batch và tám bản vẽ lại từ tranh gốc của Hoàng. Unity có 53 sprite và 11 prefab UI trong `WayOverBedtime/Assets/Artwork`.

- Gói import duy nhất chứa cả hình, metadata và prefab. Trong Unity chọn **Assets → Import Package → Custom Package** rồi mở file. [WayOverBedtime-Artwork.unitypackage](../../../../../WayOverBedtime/WayOverBedtime-Artwork.unitypackage)
- Bảng tám bản vẽ lại gồm Title, Phone, Mother, ba cảnh Rabbit/Panda, hand và Eyelid. [Xem hình](reviews/hoang-redraws.png)
- Batch 4 có mí mắt, năm hình cử chỉ, chín icon và tám bố cục kết quả. [Preview](reviews/index.html) · [Tutorial và icon](reviews/tutorial.png) · [Kết quả](reviews/results.png) · [Mí mắt](reviews/eyelids.png)

## Nội dung mới

| Nhóm | Nội dung |
|---|---|
| Vẽ lại | Title dùng chữ phấn ngà, Phone và tay có sắc giấy ấm, Mother theo chất cọ mềm của Batch 2. |
| Cảnh Rabbit/Panda | Ghép các pose Batch 3 thành ba hình tương thích với scene cũ, gồm đứng chờ, ra đòn bằng găng và ngồi sau trận. |
| Nền | Phòng ngủ lúc rạng sáng và sân Fight Panda trên giấy. |
| Mí mắt | Một lớp mí trên cho animation cũ, một lớp đang nhắm và một lớp nhắm kín. |
| Cử chỉ | Vuốt lên, chạm, vuốt xuống, giữ hai ngón, giữ Flashlight. |
| Icon | Pause, sound on, sound off, retry, lock, check, flashlight, back và play. |
| Trạng thái đêm | Completed, Available và Locked. |
| Kết quả | Thắng Đêm 1/2/3, thua Mother/Father/Shadow và va chạm obstacle riêng cho Đêm 2/3. |

## Thư mục Unity

`Assets/Artwork/Hoang` chứa tám bản thay thế với canvas, GUID và sprite local ID tương thích scene cũ. `Bedroom`, `Encounters` và `Minigames` chứa bản chọn từ bốn batch. `Tutorial`, `UI` và `Overlays` chứa PNG xuất từ vector. Các vector nguồn nằm trong thư mục `approved` của Batch 4.

Prefab kết quả nằm trong `Assets/Artwork/Prefabs/Results`. Tutorial, Pause và NightStateBadges nằm ngay trong `Prefabs`. Text, Image và Button là component Unity chỉnh sửa được. Cần nối các sự kiện Button vào controller gameplay khi dùng prefab. Thông số CanvasScaler dùng khung 1280 × 720 và tỷ lệ theo màn hình.

Các scene đang tham chiếu tranh cũ đã nhận bản vẽ lại qua GUID được giữ nguyên. Bộ prefab cung cấp bố cục cho phần gameplay tiếp theo của Hoang. Phạm vi gameplay đang có được ghi trong README của project. [Unity README](../../../../../WayOverBedtime/README.md)

## Kiểm tra và nguồn

Unity 6000.3.8f1 đã chạy headless, import đủ 53 sprite, kiểm tra bảy tham chiếu sprite trong TitleScene, GameScene và WinScene, tạo 11 prefab rồi xuất gói. SHA-256, file nguồn và danh mục nằm trong manifest và catalog. Ảnh preview được render từ HTML. Kiểm tra thiết bị thuộc bước gameplay. [Manifest](manifest.json) · [Catalog Unity](../../../../../WayOverBedtime/Assets/Artwork/asset-catalog.json)

Hoàng cung cấp tạo hình gốc. Năm PNG mới dùng công cụ `image_gen` tích hợp, mỗi hình có prompt riêng. Mother, Title và Phone là bản vẽ lại, hai nền là hình bổ sung. Cử chỉ, icon và mí mắt dùng SVG. Các cảnh ghép tương thích được xuất bằng Chromium từ những sprite đã chọn. [Prompt](prompts/) · [Vector nguồn](approved/)

Kế hoạch asset được chuyển sang `asset-plan.md` ở gốc repo. `plan.md` giữ kế hoạch gameplay từ branch Hoang.
