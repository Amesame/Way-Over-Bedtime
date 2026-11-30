implement the plan  
# Nâng cấp Way Over Bedtime với chuẩn mỹ thuật tham chiếu Don’t Starve Together

## Mục tiêu artwork đang áp dụng

- Hoàn thiện toàn bộ các đề xuất mỹ thuật: tỷ lệ/biểu cảm, chuỗi chuyển động, diễn xuất threat, jumpscare góc nhìn người nằm trên giường, kết quả, chăn/phòng/ánh sáng, FX, tutorial và UI.
- Ưu tiên cao nhất: làm **Fight Panda, Jumping Panda và Lane Runner** đẹp, có bản sắc và có bản phối cảnh hoàn chỉnh, không chỉ bổ sung sprite rời.
- Được mở rộng bối cảnh, đạo cụ, vật cản và trang trí ngoài cấu trúc code hiện tại khi có ích cho mỹ thuật. Các thiết kế bổ sung là lựa chọn artwork, không tự thay luật chơi.
- Phạm vi hiện tại chỉ là artwork: giữ nguyên nguồn cũ, không sửa code game hoặc tích hợp runtime. Các bước tích hợp phía dưới là mục tiêu kỹ thuật riêng, không phải bằng chứng đã triển khai.
- Bộ bàn giao hiện tại: `artwork/visual-polish-v2/assets/complete-edition/`, nguồn tại `sources/complete-edition/`, ảnh/clip duyệt tại `reviews/complete-edition/`, catalog tại `manifests/complete-edition.json` bên trong cùng thư mục artwork.


## 1. Mục tiêu và thay đổi so với kế hoạch trước

Chuyển mục tiêu từ UI đẹp hơn sang một game có ngôn ngữ mỹ thuật thống nhất, nhân vật có diễn xuất và chuyển động được chăm chút như chuẩn tham chiếu Don’t Starve Together. Phạm vi gồm toàn bộ menu, phòng ngủ, điện thoại, nhân vật, tutorial, kết quả và ba minigame.

Giữ Schoolbell cho toàn bộ chữ người chơi nhìn thấy. Giữ luật chơi, độ khó, save, API và cơ chế nghe âm thanh hiện tại. Các quyết định mỹ thuật và nghiệm thu được thực hiện tự chủ, không cần người dùng duyệt từng bước.

Định hướng áp dụng cho dự án: minh họa kinh dị bằng mực, nét viền có chủ đích, hình khối cách điệu, chất liệu giấy tiết chế, phòng ngủ xanh lạnh và điểm sáng vàng ấm. Giảm cảm giác tranh tả thực nhiều texture; tăng silhouette, biểu cảm và độ rõ khi chơi trên điện thoại. Đây là đề xuất mỹ thuật cho Way Over Bedtime dựa trên nghiên cứu, không phải mô tả nguyên xi pipeline của Klei.

DST là benchmark cho chất lượng thiết kế và chuyển động. Ngưỡng hoàn thành phải được chứng minh bằng ảnh và clip runtime đối chiếu; không dùng điểm tự chấm để tuyên bố đã ngang chất lượng đó.

## 2. Nguồn đã tra và cách áp dụng cho từng phần

| Phần việc | Nguồn tham khảo | Áp dụng cụ thể |
|---|---|---|
| Ngôn ngữ hình ảnh | Media chính thức của DST từ Klei | Lập bảng tham chiếu về silhouette, phân cấp nét, màu, độ rõ nhân vật và quan hệ giữa foreground/background. Dùng ảnh gameplay làm chuẩn chính. |
| Thiết kế và animation nhân vật | Talk 2D Animation at Klei và slide gốc | Học quy trình rough animation → chỉnh pose → tách bộ phận → animation bằng symbol → tái sử dụng chuyển động. Chốt pose và nhịp trước khi hoàn thiện nét. |
| Prompt và ảnh tham chiếu | OpenAI image prompting và repo Codex: mẫu prompt game asset | Mỗi prompt xác định mục đích, vai trò ảnh đầu vào, bố cục, chất liệu và những đặc điểm phải giữ. Dùng lại ảnh nhân vật gốc khi đổi hành động. |
| Đồng bộ phong cách và cấu trúc | Tencent IP-Adapter và Diffusers: IP-Adapter/ControlNet | Tham khảo cách tách kiểm soát phong cách khỏi bố cục/pose. Trong workflow hiện tại, thể hiện bằng các reference riêng cho style, nhân vật và layout. |
| Sprite và chống lệch frame | Repo OpenAI: sprite pipeline | Dùng một frame chuẩn, tạo cả chuỗi trong cùng lượt khi cần sprite strip, chuẩn hóa scale và điểm neo rồi kiểm tra trong engine. |
| Phòng ngủ, phân lớp và tích hợp | Unity: 2D Tech Art Essentials | Kiểm soát resolution, PPU, sorting, camera và ánh sáng; đánh giá asset trong cảnh thật thay vì chỉ xem PNG lớn. |
| Rig và pose thay thế | Unity 2D Animation 13 | Dùng cutout animation kết hợp pose vẽ riêng. Repo đã có 2D Animation 13.0.4 và PSD Importer 12.0.1; giữ phiên bản đang dùng. |
| Timing và kiểm tra chuyển động | Krita: Animation workflow | Làm key pose trước, xem onion-skin để tìm lỗi tỷ lệ, chỉnh spacing và kiểm tra vòng lặp. |
| Typography | Unity TMP Font Assets | Dùng Schoolbell SDF, kiểm tra glyph, material, scaling và toàn bộ reference được serialize. |
| Tự đánh giá chất lượng | OpenAI: Image Evals | Tách điều kiện bắt buộc khỏi tiêu chí thẩm mỹ; lưu lỗi cụ thể, so sánh các phương án và kiểm tra phần phải được bảo toàn sau chỉnh sửa. |

Đã kiểm tra thêm ComfyUI_IPAdapter_plus: tác giả ghi repo ở chế độ chỉ bảo trì từ 14/04/2025. Vì vậy, chốt đường triển khai là imagegen có sẵn, ảnh tham chiếu cố định và công cụ animation Unity đang cài. Các repo diffusion phục vụ nghiên cứu phương pháp, không trở thành dependency mới của game.

Mỗi hạng mục triển khai phải ghi lại: nguồn đã xem → nguyên tắc rút ra → cách áp dụng → thử nghiệm runtime → kết quả. Khi gặp điểm yếu mới, tra tiếp nguồn phù hợp trước khi thử sửa mò nhiều lượt.

## 3. Pipeline tạo asset và bộ prompt

### Khóa mẫu chuẩn trước khi sản xuất hàng loạt

Tạo ba phương án mỹ thuật, tự đối chiếu với benchmark và chọn một phương án. Từ phương án đó lập bộ master gồm:

- Style sheet: bảng màu, phân cấp nét, hatching, mức texture, bóng và cách xử lý mép.
- Character sheet: Panda, Rabbit, Mother, Father, Shadow; có tỷ lệ, góc nhìn cần dùng và biểu cảm chính.
- Room sheet: vị trí cửa, cửa sổ, giường, đồ vật và hướng sáng; có các góc máy tương ứng màn hình hiện tại.
- UI sheet: giấy, panel, nút, tab, slider, icon và trạng thái tương tác.
- Một frame gameplay mẫu hoàn chỉnh có phòng, điện thoại, nhân vật và Schoolbell.

Mỗi lượt tạo asset tiếp theo đều gắn lại master liên quan. Ảnh vừa tạo không tự động trở thành chuẩn mới; phải so với master để tránh tích lũy sai lệch.

Tạo riêng background, foreground, ánh sáng, nhân vật và controls. Phần chữ giữ trong TMP. Với animation, ưu tiên bộ phận PNG rời và prefab cutout chỉnh sửa được; các pose khó như impact, xoay người hoặc tiếp đất được vẽ riêng.

### Khung prompt cố định

Các prompt dưới đây là mẫu soạn riêng cho dự án, dựa trên những nguyên tắc đã nghiên cứu. Mỗi lần chạy bổ sung tên asset, góc máy và reference cụ thể.

Khối phong cách dùng chung:

Original 2D gothic bedtime-horror game artwork.
Hand-inked contours with controlled irregularity; bold outer silhouettes,
finer interior strokes, restrained cross-hatching and matte paper texture.
Expressive, slightly exaggerated shapes; readable at mobile gameplay scale.
Cool blue-black bedroom shadows, warm ivory paper, muted moonlit edges.
Preserve clear foreground, subject and background separation.
Match the attached production style master in line weight, palette and detail density.
Avoid photographic rendering, glossy 3D surfaces, heavy bloom and muddy texture.
No lettering, watermark or unrelated props.

Bối cảnh phòng ngủ:

Asset: bedroom background for an existing landscape mobile horror game.
Reference 1: production style master.
Reference 2: room layout and camera guide; use for geometry and framing.
Preserve the established door, window, bed and furniture positions.
Use the child's existing viewpoint, clear perspective and readable object silhouettes.
Keep the marked interface regions visually quiet.
Separate shapes through value and restrained lighting rather than dense texture.
Deliver this background plate without characters, phone, hands, controls or text.

Nhân vật và pose:

Asset: production Panda pose, using the attached character master.
Preserve head-to-body ratio, eye patches, ears, muzzle, limbs and palette.
Match the reference camera, outline weight and ground contact.
Action: [specific pose and direction from the animation storyboard].
Full body visible; maintain the same scale and shared foot anchor.
Readable expression and clean limb separation at the intended gameplay size.
Transparent background; no scenery, labels, extra accessories or cropped limbs.

Yêu cầu riêng theo nhóm asset:

| Nhóm | Nội dung bổ sung vào prompt |
|---|---|
| UI | Chất liệu và mép giấy theo UI master; vùng đặt chữ sạch; tạo từng control riêng cùng biến thể trạng thái. |
| Điện thoại/bàn tay | Giữ khung kính và vị trí ngón tay theo layout; giải phẫu rõ, ánh sáng dịu, không che vùng chơi. |
| Tutorial | Dùng đúng room/phone/character master; chỉ minh họa thao tác của trang đó, chừa vùng cho TMP. |
| Nhân vật địch | Giữ ngoại hình giữa gameplay và kết quả; chỉ đổi pose, biểu cảm và framing cần thiết. |
| Vật cản | Silhouette rõ, cùng phối cảnh với đường chạy; tương phản đủ ở kích thước hiển thị thực. |
| Sprite strip | Khóa số ô, hướng nhìn, scale và baseline; một chuỗi trong cùng yêu cầu, kiểm đếm frame sau khi nhận. |

Prompt sửa một lỗi cụ thể:

Edit only [named defect] in the target image.
Preserve character identity, proportions, camera, palette and all other artwork.
Match the attached production master.
Keep the existing transparent background.
Do not redesign the asset or introduce additional details.

Sau mỗi lượt: kiểm tra silhouette thu nhỏ, tỷ lệ, cạnh alpha trên nền sáng/tối, độ rõ và sự khớp với master. Asset không đạt được sửa hoặc tạo lại trước khi tích hợp. Những yêu cầu như transparency, số frame và giữ nguyên hình dạng phải được kiểm chứng trên output thực tế.

## 4. Triển khai toàn bộ game và vòng lặp tự chủ

### Trình tự thực hiện

1. Bảo toàn baseline: snapshot cả thay đổi chưa commit và file untracked cần thiết; chụp mới các màn, quay ba minigame, chạy kiểm tra nền và ghi thông số. Không dùng ảnh nghiệm thu cũ làm bằng chứng cho phiên bản mới.
2. Hoàn thiện bộ master: nghiên cứu tham chiếu, chọn mỹ thuật, chốt nhân vật, căn phòng, UI và storyboard chuyển động.
3. Đổi Schoolbell toàn diện: sửa theme, TMP mặc định, scene, prefab, HUD, input, nội dung runtime và editor builder. Tick/mũi tên dùng icon riêng; thay cả chữ cũ nằm trong ảnh.
4. Làm một phần hoàn chỉnh: Home, Settings, phòng gameplay, điện thoại và Fight Panda. Tích hợp đủ artwork, animation, HUD, pause và kết quả để kiểm tra chất lượng xuyên suốt.
5. Mở rộng toàn game: áp dụng bộ chuẩn sang chọn đêm, Records/Rankings, tutorial, dialog, kết quả và hai minigame còn lại.
6. Polish theo điểm yếu: sửa bố cục, pose, ánh sáng, chuyển động, crop và độ rõ trên mobile; tối ưu rồi nghiệm thu bản Android.

### Các thay đổi chính

Giao diện: Home có tiêu điểm rõ; card chọn đêm thống nhất crop và CTA; Records căn cột và typography; Settings có slider chính xác, trạng thái chọn rõ; tutorial giữ ba trang nhưng dùng tranh và controls đồng bộ. Các trạng thái trống, offline, loading, lỗi và tên dài đều được thiết kế đầy đủ. Thua/thắng dùng nhân vật hòa vào căn phòng, có thứ tự đọc và hành động chính rõ ràng.

Phòng và điện thoại: vẽ lại phòng gameplay đạt cùng mức hoàn thiện với menu. Giữ các landmark nhất quán giữa góc nhìn. Giảm vùng cháy sáng ở tay/điện thoại; ánh sáng không được che nhân vật, vật cản hoặc chữ. Trang trí không tạo tín hiệu mới tiết lộ threat.

Fight Panda: dựng idle, strike, impact và recovery có pose rõ. HP và hiệu ứng phản hồi ngay khi đòn được chấp nhận. Giữ 60 HP và cooldown một giây; animation không trì hoãn sát thương hoặc đồng hồ gameplay.

Jumping Panda: chạy và nhảy bằng cutout kết hợp pose thay thế; thêm bóng chân, squash/stretch tiết chế và phản ứng tiếp đất. Background phân lớp, vật cản đến đúng mốc model kiểm tra. Giữ 100 obstacles, chu kỳ hai giây và thời gian nhảy 0,8 giây.

Lane Runner: dựng đường ba làn có phối cảnh rõ, run cycle có trọng lượng và đổi làn có nghiêng người nhẹ. Nội suy ngang 120ms nhưng chốt đúng vị trí trước mốc xét va chạm. Giữ 50 rows, chu kỳ ba giây và thứ tự lane bị chặn.

Animation áp dụng phương pháp pose/bộ phận từ nghiên cứu Klei, với tài nguyên gốc của dự án. Không đặt số frame làm đại diện cho chất lượng: phải kiểm tra diễn xuất, timing, tiếp xúc chân và độ rõ hành động.

### Ranh giới kỹ thuật

Giữ nguyên các model luật chơi. Các host hiện tại điều khiển root gameplay; phần hình ảnh nằm dưới visual root riêng. Dùng một cơ chế thống nhất cho việc đổi pose, tránh nhiều hệ animation cùng ghi vào một SpriteRenderer.

Clock animation minigame chỉ tiến khi gameplay tương ứng đang chạy; UI dùng unscaled time khi Pause. Kiểm tra hạ điện thoại, nhắm mắt, threat, pause và terminal không làm lệch trạng thái hoặc chạy bù animation. Giữ ánh xạ input theo phone glass, dữ liệu save và public API hiện có.

### Vòng lặp bắt buộc cho từng batch

Tham khảo → tạo/chỉnh asset → tích hợp → chạy game → thao tác thật → chụp/quay mới → review → ghi lỗi → sửa → kiểm tra lại.

Mỗi batch có lượt review mỹ thuật và lượt review trải nghiệm. Khi nhiều lượt sửa không cải thiện một lỗi, quay lại kiểm tra pose, cấu trúc asset hoặc phương pháp animation thay vì tiếp tục điều chỉnh thông số nhỏ.

Không giới hạn polish ở hai vòng. Hai lượt review cuối chỉ có ý nghĩa sau khi mọi lỗi đã tìm thấy được xử lý; phát hiện điểm yếu đáng kể thì mở lại hạng mục và tiếp tục.

## 5. Ngưỡng nghiệm thu và bằng chứng bàn giao

### Chất lượng hình ảnh

Mỗi màn được đánh giá riêng trên sáu trục: bản sắc, đồng bộ nét/chất liệu, bố cục, chiều sâu, khả năng đọc và chất lượng chuyển động. Không lấy màn Home đẹp để bù một minigame còn sơ sài.

Bộ đối chiếu gồm ảnh DST chính thức, master dự án, baseline và runtime mới ở kích thước sử dụng tương đương. Review cả ảnh toàn cảnh, crop nhân vật/control và clip chuyển động. Các lỗi sau khiến hạng mục chưa đạt:

- Nhân vật đổi tỷ lệ, nét hoặc ngoại hình giữa các màn/frame.
- Asset giống ảnh dán: viền sáng, bóng sai, độ nét hoặc hướng sáng không khớp.
- Pose thiếu lực, chân trượt, loop giật, limb xuyên nhau hoặc chuyển trạng thái đột ngột.
- UI còn font cũ, chữ khó đọc, hierarchy yếu hoặc thiếu trạng thái tương tác.
- Ánh sáng/texture lấn át gameplay, vật cản không rõ hoặc hình ảnh không khớp thời điểm va chạm.
- Một phần của game vẫn mang mức hoàn thiện thấp hơn rõ rệt so với bộ master đã chọn.

Nếu còn những lỗi này thì tiếp tục vẽ/sửa, kể cả toàn bộ test chức năng đã pass. Điểm số chỉ hỗ trợ ghi nhận; kết luận phải dẫn ảnh, clip và lỗi cụ thể.

### Kiểm tra chức năng và responsive

Chạy lại EditMode/PlayMode hiện có; bổ sung kiểm tra freeze/resume của animation, chuyển scene, vòng đời tween, font và chạy lại builder. Tương tác qua input/raycast thực, gồm chạm lặp, hủy chạm, hai ngón, flashlight, pause, retry và save cũ.

Phát triển ưu tiên 1280×720 và 1280×576. Nghiệm thu thêm màn nhỏ, tablet 4:3, màn dài, DPI cao, cutout hai phía, keyboard và text 100/150/200%. Giữ Reduced Motion/Reduced Flash; vùng chạm tối thiểu 48dp.

### Hiệu năng và bản giao

Dùng atlas theo nhóm sử dụng, background riêng, pool FX và giới hạn overdraw. Kiểm tra lại ảnh sau compression trong APK. Mục tiêu Android giữ theo dự án: cold launch dưới 5 giây, p95 phản hồi dưới 100ms, ít nhất 95% frame trong 16,7ms và peak memory không quá 400MB. Chỉ xác nhận chỉ số sau khi đo trên thiết bị; ghi rõ phần chưa thể kiểm chứng.

Lưu nguồn tham khảo, quyết định mỹ thuật, prompt, reference, manifest asset, backlog, checkpoint, ảnh và clip tại docs/visual-polish-v2/; master artwork tại artwork/visual-polish-v2/.

Bàn giao source/prefab chỉnh sửa được, bộ artwork gốc, Schoolbell và giấy phép, báo cáo so sánh trước/sau, clip cả ba minigame, kết quả kiểm thử và APK ARM64/IL2CPP có SHA-256 tại WayOverBedtime/Builds/Android/WayOverBedtime.apk. Không tự commit, push hoặc phát hành công khai.