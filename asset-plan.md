# Kế hoạch hoàn thiện asset — Way Over Bedtime

Cập nhật 11/11/2026. Bộ hình tĩnh đã có đủ bốn batch, tám bản vẽ lại của Hoàng và gói Unity gồm 53 sprite cùng 11 prefab UI. Kế hoạch gameplay từ branch Hoang được giữ tại `plan.md`. Kế hoạch asset tiếp tục nằm trong file này.

## 1. Kết quả cần đạt

Hoàn thiện bộ asset theo nét vẽ tay của Hoàng, đủ để thay các hình minh họa tạm trong Figma và thể hiện rõ ba đêm, ba minigame, ba loại kẻ địch cùng các trạng thái chính.

- Giữ bản gốc; mọi chỉnh sửa hoặc hình sinh mới có tên phiên bản riêng.
- Background, nhân vật, điện thoại, hiệu ứng và UI là các lớp độc lập.
- Asset nhìn rõ khi đặt trong màn hình game, đồng bộ góc nhìn, tỷ lệ và độ chi tiết.
- Chữ, nút, thanh tiến trình và icon đơn giản chỉnh sửa được trong Figma.
- Mỗi asset được chọn có nguồn, prompt nếu có, thông số xuất và trạng thái kiểm tra.
- Thống nhất hướng hình ảnh giữa Figma, prototype, report và slide trước khi đóng gói bài nộp.

Nguồn yêu cầu gameplay: [docs/mobile_game_spec.md](docs/mobile_game_spec.md), design 1.1 / `standard-v4`. Asset phải phục vụ thiết kế hiện tại; thay hình không tự thay luật chơi.

## 2. Hiện trạng

- Đã có [file Figma](https://www.figma.com/design/6YiiDavrcF0oA02xelidKY?node-id=7-46): 15 frame ngang 1280 × 720, 44 liên kết điều hướng, ba component nút dùng chung.
- Đã nhập tám PNG gốc từ `../BTL-Mobile-Hoang/WayOverBedtime/Assets/Sprites/` vào khu **Hoang / Original artwork**.
- Nguồn và SHA-256 của tám file đã lưu trong [assets.json](docs/assignment-1/figma/assets.json); ID frame nằm trong [workspace.json](docs/assignment-1/figma/workspace.json).
- Figma hiện dùng Phone, Title, Mother và Rabbit–Panda; Night 2/3 đang dùng Panda cắt từ tranh ghép. Phòng ngủ vẫn là hình khối tạm.
- Lô A01–A06 đã có bản sửa theo Mother gốc: chủ yếu v02, cửa hé v03; giữ v01 để so sánh tại [assets/art](docs/assignment-1/assets/art/README.md). Theo yêu cầu tiếp tục của người dùng, [Batch 02](docs/assignment-1/assets/art/batch-02/README.md) đã có tám asset encounter cùng prompt, manifest và preview; nhóm chưa chốt mỹ thuật cuối.
- Report, slide và prototype HTML hiện còn hướng pixel trước đó; chưa đồng bộ với Figma vẽ tay.

| Asset gốc | Vai trò và hướng sử dụng |
|---|---|
| `Title.png` | Giữ chữ vẽ phấn và hình giường; tham chiếu cho menu. |
| `Phone.png` | Giữ thiết kế điện thoại, bàn tay và góc nhìn người chơi. |
| `Mother silhouette.png` | Tham chiếu chính cho nét vẽ và tạo hình kẻ địch. |
| `Rabbit and Panda.png` | Tham chiếu nhân vật; tạo bản Rabbit/Panda riêng để bố cục độc lập. |
| `Rabbit stab Panda.png` | Tham chiếu tư thế đánh của Night 1. |
| `Rabbit kill Panda.png` | Tham chiếu kết quả Night 1; không dùng mặc định cho thắng Night 2/3. |
| `Eyelid.png` | Tham chiếu lớp mí mắt; kiểm tra độ che phủ ở trạng thái nhắm mắt. |
| `hand.png` | Giữ như bản phác thảo tham chiếu; không đưa nền trắng của tranh vào gameplay. |

Các mục chưa đánh dấu dưới đây là việc cần làm, không phải kết quả đã có.

## 3. Hướng mỹ thuật cần giữ

- Vẽ tay 2D theo Mother gốc: mảng đen mềm, mép cọ không đều, hình khối hữu cơ và hơi méo, chi tiết chìm. Tránh viền sáng liên tục, nét vector sạch, dáng đứng đối xứng và tay chân quá thẳng. Giữ Title/Phone gốc làm tài liệu riêng; không lấy viền sáng của Phone làm chuẩn cho kẻ địch.
- Phòng ngủ chủ yếu đen và xám; trắng nhạt cho điện thoại, bàn tay và điểm cần đọc rõ.
- Nhân vật kinh dị phân biệt được qua dáng, đầu, vai và tỷ lệ, kể cả khi thu nhỏ. Father và Shadow có silhouette riêng so với Mother.
- Chi tiết màu đỏ đã có trong tranh gốc được giữ có chủ đích ở cảnh kết quả phù hợp; không lan sang UI hoặc tín hiệu báo nguy.
- Phòng ngủ dùng một góc nhìn từ trên giường. Các trạng thái cửa và nhân vật dùng chung phối cảnh, điểm đứng và ánh sáng.
- Tạo một mẫu đạt yêu cầu trước, sau đó dùng mẫu đó cùng tranh gốc làm reference cho những asset liên quan.
- Mỗi lượt sửa chỉ thay một nhóm yếu tố; kiểm tra lại tỷ lệ, nét vẽ và nhận dạng sau khi sửa.

### Ràng buộc hình ảnh từ gameplay

- Nhạc là tín hiệu báo nguy duy nhất: không tạo banner, mũi tên cảnh báo, countdown, nháy sáng hoặc bóng người xuất hiện sớm trong music lead-in.
- Trạng thái cửa hé/mở và hình kẻ địch chỉ dùng ở thời điểm được thiết kế cho encounter. Cửa đóng không được biến thành tín hiệu “đã an toàn”.
- Father's fake departure không có chữ/icon/all-clear; nhạc vẫn tiếp tục qua lần kiểm tra lại.
- Khi nhắm mắt hoàn toàn, lớp che không để lộ bóng kẻ địch hoặc tín hiệu trạng thái. Hình hướng dẫn hai ngón chỉ đặt trong Tutorial.
- Đèn pin và beam-progress là phản hồi của thao tác phòng vệ Shadow; không dùng chúng làm đèn báo Shadow sắp đến.
- Chướng ngại vật của minigame nằm trong màn hình điện thoại, tách khỏi các tín hiệu trong phòng ngủ.

## 4. Danh mục cần hoàn thiện

### Lô đầu: sáu asset để chốt phong cách

Thực hiện theo thứ tự bên dưới. Dựng một frame thử có background, điện thoại gốc và nhân vật trước khi làm các biến thể còn lại.

| ID | File đích | Nội dung và tiêu chí riêng |
|---|---|---|
| A01 | `bedroom-base-v01.png` | Phòng ngủ nhìn từ giường; chừa chỗ cho cửa, nhân vật, điện thoại và HUD. Không vẽ sẵn UI/nhân vật/điện thoại. |
| A02 | `door-closed-v01.png` | Cửa đóng, nền trong suốt; đúng vị trí phối cảnh của A01. |
| A03 | `door-ajar-v01.png` | Cửa hé, cùng canvas, khung cửa và điểm bản lề với A02. |
| A04 | `father-inspect-v01.png` | Father toàn thân, dáng khác Mother; đủ khoảng trống quanh đầu/tay/chân. |
| A05 | `shadow-active-v01.png` | Shadow có tạo hình riêng; đọc được trên nền tối mà không phát sáng như tín hiệu cảnh báo. |
| A06 | `flashlight-body-v01.png` | Đèn pin độc lập, hợp với bàn tay/điện thoại gốc; chưa gộp beam. |

### Bộ hình tĩnh đầy đủ sau khi lô đầu đạt yêu cầu

| Nhóm | Đầu ra cần có | Cách thực hiện |
|---|---|---|
| Phòng ngủ | Background đã chọn; cửa đóng/hé/mở cùng phối cảnh. | Phát triển từ A01–A03; cửa mở là biến thể cùng thiết kế. |
| Mother | Bản inspection và bản jumpscare từ tạo hình gốc. | Tái sử dụng bản gốc khi đủ; tạo bản dẫn xuất nếu cần. |
| Father | Inspection, fake departure, recheck, jumpscare. | Giữ một nhân vật; departure/recheck ưu tiên đổi tư thế/vị trí của cùng asset. |
| Shadow | Active, repelled và jumpscare. | Phát triển từ A05; biến thể repelled thể hiện kết quả phòng vệ. |
| Đèn pin | Body và beam tách lớp. | Tái dùng A06; beam đơn giản có thể dựng bằng vector/gradient. |
| Điện thoại/tay | Phone sạch với vùng game đặt độc lập; hình stowed khi cần cho bố cục. | Tái dùng `Phone.png`; chỉ tạo biến thể còn thiếu, không thay thiết kế điện thoại. |
| Mí mắt | Minh họa closing và lớp fully closed che kín khung chơi. | Dùng `Eyelid.png` làm reference; fully closed có thể là lớp đen đơn giản. |
| Fight Panda | Rabbit idle/strike; Panda idle/hurt/defeated. | Tách hoặc vẽ bản riêng theo tranh ghép; giữ hướng nhìn và tỷ lệ. |
| Jumping Panda | Panda grounded/airborne; nền đường chạy và obstacle. | Dùng Panda đã chốt; không sinh lại một nhân vật khác. |
| Lane Runner | Panda nhìn theo góc của đường chạy; sân ba lane và obstacle. | Chốt góc camera trước khi vẽ; ba lane dùng cùng sprite di chuyển vị trí. |
| Tutorial | Hình swipe up/down, giữ hai ngón và giữ flashlight. | Ưu tiên vector chỉnh sửa được; không gộp chữ vào ảnh. |
| Kết quả | Bố cục thắng đúng từng minigame; hình thua theo Mother/Father/Shadow/Obstacle. | Tái dùng sprite phù hợp; chữ lý do thua là text layer. |
| UI | Icon pause, âm thanh, replay, khóa; trạng thái Completed/Available/Locked. | Component/vector Figma dùng chung, không cần sinh ảnh AI. |

Danh mục này gồm trạng thái/bố cục, không yêu cầu một ảnh sinh mới cho mỗi hàng hoặc mỗi trạng thái. Tái sử dụng cùng sprite khi chỉ cần đổi vị trí, độ che hoặc cách ghép lớp.

## 5. Thông số và tổ chức file

Các kích thước dưới đây là đích xuất; kiểm tra kích thước thực sau khi tạo ảnh và chuẩn hóa có giữ tỷ lệ.

| Loại | Bản xuất dự kiến | Yêu cầu |
|---|---|---|
| Background | 1920 × 1080 PNG | 16:9; kiểm tra thêm khung nhìn 20:9, tránh crop mất cửa/nhân vật. |
| Nhân vật | Canvas 1024 × 1024 PNG RGBA | Cùng nhân vật dùng chung tỷ lệ và vị trí chân; ảnh không bị cắt đầu/tay/chân. |
| Cửa | Canvas chung, tối đa 1024 px mỗi chiều khi đủ chi tiết | Cùng bản lề và điểm đặt qua mọi trạng thái; alpha thật. |
| Đạo cụ | 512 hoặc 1024 px theo mức hiển thị | Không kéo giãn; viền sạch trên nền sáng và tối. |
| Beam/mí mắt | Phù hợp khung gameplay, kiểm tra 16:9 và 20:9 | Không hở mép; beam và lớp che độc lập với nhân vật. |
| Icon/UI | Vector; PNG xuất khi nơi dùng cần | Text tách khỏi ảnh; kiểm tra ở kích thước hiển thị thực. |

Figma tiếp tục dùng frame 1280 × 720; xuất asset nguồn lớn hơn không làm thay đổi kích thước frame. Giữ bản gốc 3840/4096 px trong reference, dùng bản xuất vừa đủ cho nơi tiêu thụ.

Thư mục dự kiến trong repo hiện tại:

```text
docs/assignment-1/assets/art/
  references/hoang/       # bản sao nguyên vẹn tám file gốc
  references/style/       # bảng phong cách và mẫu đã chọn
  drafts/                # thử nghiệm; chỉ giữ bản có ích
  approved/              # hình đã chọn, có phiên bản
  exports/figma/         # bản dùng cho Figma
  exports/web/           # bản dùng cho prototype HTML
  vectors/               # icon, beam và hình hướng dẫn dạng vector
  prompts/               # brief, prompt thực tế và ghi chú các lượt sửa
  manifest.json          # nguồn, phiên bản, đầu ra và kết quả kiểm tra
```

- Đặt tên chữ thường dạng `father-inspect-v01.png`; tăng phiên bản khi tạo phương án mới.
- Không ghi đè file gốc trong checkout của Hoàng hoặc bản reference.
- Khi bắt đầu sản xuất, copy reference cần dùng vào repo để bộ bàn giao không phụ thuộc đường dẫn checkout bên cạnh.
- `docs/assignment-1/figma/assets.json` giữ lịch sử tám bản gốc. Manifest mới theo dõi bộ mở rộng và liên kết về các nguồn này.
- Manifest ghi đường dẫn đầu ra tương đối từ gốc repo; reference bên ngoài phải được ghi rõ là nguồn ngoài repo.

Mỗi mục manifest cần có: `id`, `file`, `version`, `origin` (`original`, `derived`, `generated`, `vector`), `source_refs`, `author`, `tool`, `model` nếu biết, `prompt_file` nếu có, `width`, `height`, `sha256`, `status`, kết quả QA và frame sử dụng. Không đoán model của công cụ tích hợp nếu công cụ không trả thông tin đó.

## 6. Các bước thực hiện

### M0 — Chuẩn bị reference và brief

- [x] Copy tám file reference; đối chiếu SHA-256 với manifest hiện có.
- [x] Lập bảng phong cách gồm Title, Phone, Mother và Rabbit–Panda gốc; ghi rõ vai trò từng reference.
- [x] Dựng phương án bố cục phòng ngủ và điểm đặt nhân vật/cửa/điện thoại trên frame 16:9 để nhóm rà soát.
- [x] Tạo manifest mở rộng và brief cho A01–A06; ghi rõ kích thước, góc nhìn, alpha và phần không được thay đổi.

Hoàn thành khi reference mở được từ repo và brief đủ rõ để người khác tiếp tục làm cùng phong cách.

### M1 — Tạo và chọn sáu asset đầu tiên

- [x] Làm A01; ghép thử với `Phone.png` và Mother gốc trước khi tạo A02.
- [x] Làm A02/A03 từ cùng thiết kế cửa, kiểm tra bản lề, alpha và canvas chung.
- [x] Làm A04; so với Mother và ghép trong phòng ngủ.
- [x] Làm A05; kiểm tra trên background đã chọn và ở kích thước nhỏ.
- [x] Làm A06; ghép với góc nhìn bàn tay/điện thoại gốc.
- [x] Tạo contact sheet nền sáng/tối, các frame ghép thử và trang review tương tác.
- [ ] Nhóm rà soát mỹ thuật, chọn bản cuối hoặc ghi điểm cần sửa.

Kết quả kỹ thuật lô 01: năm sprite có alpha thật; A02/A03 cùng canvas 1254 × 1254, chênh bbox nhìn thấy của outer frame 1–2 pixel nguồn. Giữ kích thước native do công cụ trả về; thông số thực và crop bounds nằm trong manifest. Bản xuất 1920 × 1080 / 1024 × 1024 theo ngân sách runtime chưa được tạo.

Cập nhật mỹ thuật: người dùng phản hồi v01 quá cứng. Đã vẽ lại cả sáu asset theo Mother gốc, lưu chủ yếu tên v02; cửa hé dùng v03 sau lượt sửa alpha. Hai cửa hiện hành dùng cùng anchor, chênh bbox viền cọ tối đa 4 pixel nguồn. Trang review cho chuyển v01/v02 và có ảnh so sánh Mother–bản cũ–bản mới. Bản cũ giữ riêng; bản mới chờ người dùng rà lại.

Đã tạo frame Figma `23:50` và nhập A01 v01. Chưa nhập bản sửa v02; lần tích hợp trước gặp quota Starter. Bộ PNG mới và các bản ghép thử cục bộ đã đầy đủ. M3/M4 bên dưới vẫn là việc tiếp theo.

Chỉ chuyển sang lô biến thể khi sáu asset đạt checklist QA. Nếu một asset lệch phong cách, sửa asset đó và cập nhật reference được chọn.

### M2 — Hoàn thiện trạng thái và minigame

- [x] Tạo đủ hình tĩnh cho các trạng thái cửa, Mother, Father và Shadow trong danh mục; chờ nhóm chốt mỹ thuật và tích hợp.
- [x] Tạo Rabbit/Panda độc lập theo silhouette gốc, với Rabbit đứng chờ/ra đòn và Panda thủ thế/giật lùi/sau trận.
- [x] Tạo pose grounded/airborne cho Jumping Panda và pose nhìn từ sau cho Lane Runner.
- [x] Tạo hai đường chạy, hai vạch chia ba làn và hai obstacle độc lập. Kiểm tra bố cục trong Phone gốc.
- [x] Hoàn thiện beam, mí mắt và năm hình hướng dẫn cử chỉ bằng vector cùng bản PNG cho Unity.
- [x] Dựng tám bố cục kết quả và prefab UI, gồm thắng ba đêm và thua theo từng nguyên nhân.
- [x] Xuất 53 sprite cho Unity, giữ GUID/canvas của tám asset cũ, cập nhật manifest và đóng gói import.

#### Batch 02 — hoàn thành bộ encounter tĩnh

Đã tạo theo yêu cầu tiếp tục của người dùng, lấy Batch 01 v02 và Mother gốc làm chuẩn. Giữ sự khác biệt qua cử chỉ và khoảng cách: Mother tóc quét/mặt nghiêng, Father quay lưng/ngoái lại/vươn tay, Shadow co người/mặt trống áp sát. Không chỉ phóng to cùng một pose.

- [x] B01 — `door-open-v01.png`, cùng canvas/khung/bản lề với hai trạng thái cửa trước; khoảng mở có alpha thật.
- [x] B02 — `mother-jumpscare-v01.png`; inspection tiếp tục tái sử dụng Mother gốc.
- [x] B03 — `father-fake-departure-v01.png`, lưng ba phần tư đang bước đi.
- [x] B04 — `father-recheck-v01.png`, thân xoắn và tay bám khung cửa.
- [x] B05 — `father-jumpscare-v01.png`, tay lớn ở tiền cảnh.
- [x] B06 — `shadow-repelled-v01.png`, tay che mặt và thân co lùi.
- [x] B07 — `shadow-jumpscare-v01.png`, mặt trống sát camera.
- [x] B08 — `flashlight-beam-v01.svg` và PNG alpha; hiệu ứng tách khỏi thân đèn.
- [x] Kiểm tra alpha, biên toàn thân, source hash; dựng preview trạng thái, contact sheet sáng/xám và storyboard so sánh.
- [ ] Nhóm chốt mỹ thuật; tích hợp các file được chọn vào Figma và prototype theo M3/M4.

B01–B07 giữ PNG native 1254 × 1254; beam là 1024 × 1024. Ba jumpscare chủ động crop cận cảnh; B03/B04/B06 đủ toàn thân. Preview dùng chung anchor cửa và đường chân Father; chưa phải animation hoặc bản xuất Unity. [README](docs/assignment-1/assets/art/batch-02/README.md), [manifest](docs/assignment-1/assets/art/batch-02/manifest.json), [storyboard](docs/assignment-1/assets/art/batch-02/reviews/storyboard.png), [ZIP](docs/assignment-1/assets/art/batch-02/batch-02-assets.zip).

#### Batch 03 — hoàn thành bộ hình tĩnh cho ba minigame

Fight có hai pose Rabbit và ba pose Panda. Jump có Panda chạy chạm đất và co chân trên không, đường bờ sông và đá phiến. Lane có Panda nhìn từ sau, đường rừng, gốc cây chặn một làn và SVG chia ba làn. Đã ghép cả ba minigame trong Phone gốc, với trang review cho đổi pose và vị trí. [Batch 03](docs/assignment-1/assets/art/batch-03/README.md) · [Storyboard](docs/assignment-1/assets/art/batch-03/reviews/storyboard.png)

#### Batch 04 — hoàn thiện bộ hình tĩnh và nhập Unity

Đã vẽ lại Title, Phone và Mother, ghép ba cảnh Rabbit/Panda từ sprite Batch 3, thay hand bằng bảng hướng dẫn và dựng lại mí mắt. Đã bổ sung hai background, năm hình cử chỉ, chín icon, ba nhãn trạng thái đêm và tám màn kết quả. [Batch 04](docs/assignment-1/assets/art/batch-04/README.md)

Unity có 53 sprite trong `WayOverBedtime/Assets/Artwork`. Đã giữ tám GUID cũ, kiểm tra bảy tham chiếu scene bằng Unity 6000.3.8f1 headless và xuất một gói `.unitypackage`. Mười một prefab có text, hình và Button chỉnh sửa được. Bước gameplay cần nối sự kiện nút. Việc đồng bộ Figma, report và slide tiếp tục theo M3/M4.

### M3 — Tích hợp và kiểm tra trong Figma

- [ ] Giữ khu original artwork; thêm khu approved assets và bảng trạng thái.
- [ ] Nhập từng artwork độc lập; tạo component cho asset cần tái sử dụng và dùng instance trong màn hình.
- [ ] Thay phòng ngủ hình khối tạm, Panda cắt tạm và các hình minh họa còn thiếu trên 15 frame hiện có.
- [ ] Thêm các frame review còn thiếu: phone hidden, eyes closed, Father recheck, Shadow defence và các kết quả theo đêm/nguyên nhân.
- [ ] Giữ nguyên giới hạn nhạc-only; kiểm tra không có asset báo nguy sớm hoặc all-clear giả.
- [ ] Rà lại prototype sau thay asset; không để hit area mất hoặc link tới frame đã xóa.
- [ ] Tách bản review Night 3 khỏi ví dụ tiến độ đang khóa Night 3; không mở khóa chỉ để thuận tiện trình bày.
- [ ] Kiểm tra screenshot toàn bố cục và các vùng có lỗi; sửa có mục tiêu rồi kiểm tra lại.
- [ ] Cập nhật `figma/overview.png`, `figma/workspace.json` và ghi chú nguồn/thành phần AI trong `figma/README.md`.

Hoàn thành khi mọi frame cần thiết dùng asset được chọn, text/UI còn chỉnh sửa được, và prototype điều hướng đúng phạm vi mô phỏng đã ghi.

### M4 — Đồng bộ tài liệu Assignment 1

- [ ] Cho prototype HTML dùng bản xuất web của bộ vẽ tay, tái dùng cùng nguồn artwork với Figma.
- [ ] Giữ hành vi screen-model hiện tại khi đổi hình; kiểm tra gesture targets và vùng thao tác không bị che.
- [ ] Cập nhật mô tả art direction trong report và slide, bỏ các mô tả pixel đã không còn đúng.
- [ ] Sau khi HTML đã đổi asset, chạy `prototype/capture_mockups.py` để tạo lại mockup. Chạy exporter trước bước đổi HTML sẽ vẫn cho ra bộ pixel cũ.
- [ ] Build lại report và slide theo README tương ứng; xem lại các trang có hình ở kích thước trình chiếu.
- [ ] Cập nhật `SOURCES.md`, phần khai báo AI và đóng góp thực tế: tranh gốc của Hoàng, phần AI hỗ trợ, phần chỉnh sửa thủ công.
- [ ] Đóng gói lại source theo checklist Assignment 1; kiểm tra reference không phụ thuộc checkout bên cạnh.

M4 là việc tiếp nối trong kế hoạch; việc viết file này không đồng nghĩa đã sửa prototype/report/slide.

## 7. Cách dùng công cụ tạo ảnh

- Dùng công cụ tạo ảnh tích hợp cho background, nhân vật và biến thể raster. Dùng tranh tham chiếu thật, không chỉ mô tả lại phong cách bằng chữ.
- Với model/provider khác, thử cùng một brief và reference cho một asset mẫu, so kết quả trong frame game rồi mới chọn cho cả lô.
- Ghi prompt và công cụ thực tế vào manifest. Dùng cùng reference qua các lượt, nêu rõ phần thay đổi và phần phải giữ.
- Tạo mỗi asset độc lập; bảng tổng hợp chỉ dùng để review. Với asset cắt từ bảng, phải kiểm tra lại độ phân giải và alpha trước khi nhận.
- Khi ảnh cần nền trong suốt, yêu cầu alpha thật và kiểm tra đầu ra. Ô caro hoặc nền trắng vẽ sẵn không được xem là transparency.
- Nếu công cụ không hỗ trợ alpha hoặc kết quả vẫn có nền, ghi bước xử lý riêng và kiểm tra viền sau xử lý.
- Hình ảnh sinh ra là bản nháp cho đến khi qua QA. Các icon, nút và text đơn giản tiếp tục dựng bằng vector/component.

Mẫu brief cho Father, kèm Mother làm style reference:

```text
Asset: father-inspect-v01
Purpose: standalone 2D enemy sprite for Way Over Bedtime.
Reference 1: Hoang's Mother illustration, for drawing style only.
Reference 2: approved bedroom composition, for scale and perspective.

Create a tall father figure in plain sleepwear, standing front-facing,
with a suspicious expression and a distinct silhouette from Mother.
Match the rough hand-drawn lines, simple shapes and monochrome palette.
Keep the full body visible, including hands and feet, with clear margins.
Transparent background with real alpha. One character only.
No room, floor, cast shadow, text, UI or warning effects.
No pixel art, 3D rendering or photorealism.

For later variants: keep face, clothing, proportions, line weight,
canvas size and foot position; change only the requested pose.
```

## 8. Checklist QA cho mỗi asset được chọn

- [ ] Đúng đối tượng/trạng thái trong brief và đúng luật của đêm sử dụng.
- [ ] Nét vẽ, palette và mức chi tiết hợp với reference được chọn.
- [ ] Đúng kích thước file, tỷ lệ; nhân vật không bị cắt hoặc kéo giãn.
- [ ] Asset cần alpha có alpha thật; không lẫn nền trắng/ô caro.
- [ ] Viền sạch trên cả nền sáng và tối; không có halo hoặc phần hình thừa.
- [ ] Cùng nhân vật/cửa giữ canvas, tỷ lệ và điểm đặt qua các trạng thái.
- [ ] Nhìn rõ ở tỷ lệ hiển thị trong game, kể cả khi điện thoại/bàn tay che một phần.
- [ ] Không che HUD/vùng chạm hoặc thêm tín hiệu báo nguy ngoài thiết kế.
- [ ] File, SHA-256, nguồn/reference và prompt nếu có đã ghi trong manifest.
- [ ] Ghi người rà soát, bản được chọn, nơi sử dụng và các hạn chế còn lại.

## 9. Bàn giao và điều kiện hoàn tất A1

Gói bàn giao gồm reference gốc, asset được chọn, bản xuất, vector/UI, prompt, manifest, contact sheet, link Figma và screenshot đã đồng bộ.

Được xem là hoàn tất phần asset A1 khi:

1. Sáu asset đầu tiên và các trạng thái cần cho toàn bộ ba đêm đã có bản được chọn hoặc phương án tái sử dụng cụ thể; không còn hình tạm chưa ghi nhận.
2. Từng asset được chọn qua QA; ba kẻ địch và các minigame phân biệt được trong màn hình thật.
3. Figma thể hiện đủ những trạng thái chính; report/slide/prototype cùng hướng mỹ thuật và dùng đúng phiên bản hình.
4. Nguồn và đóng góp được ghi đúng, bài nộp mở được mà không cần checkout riêng của Hoàng.
5. Tài liệu ghi đúng đây là thiết kế/prototype; không biến việc hoàn tất artwork thành tuyên bố đã chạy Unity hoặc test trên thiết bị.

Vai trò đề xuất: Hoàng rà phong cách và nhận dạng nhân vật; người phụ trách bài nộp chốt phạm vi/bản chọn; trợ lý hỗ trợ tạo ảnh, chuẩn hóa, dựng Figma và lập hồ sơ nguồn. Ghi người thực hiện thực tế khi nhận từng việc.

## 10. Sau A1: chuẩn bị cho Assignment 2

- [ ] Chốt danh sách animation thực sự cần; phát triển từ hình tĩnh đã chọn, giữ pivot và tỷ lệ xuyên suốt.
- [ ] Tạo idle/strike/hurt, jump/run và các chuyển trạng thái kẻ địch theo nhu cầu gameplay; kiểm tra từng frame để tránh nhấp nháy/đổi hình nhân vật.
- [ ] Tạo bản xuất Unity và thiết lập import phù hợp với nét vẽ tay; không mặc định dùng cấu hình pixel art.
- [ ] Chốt pivot, sorting layer, atlas, vùng game trong Phone và hitbox độc lập với alpha trang trí.
- [ ] Đo dung lượng texture, bộ nhớ, load time và frame timing trên thiết bị thật; điều chỉnh kích thước bản xuất theo bằng chứng.

Các việc A2 không phải điều kiện để hoàn tất bộ hình tĩnh A1.
