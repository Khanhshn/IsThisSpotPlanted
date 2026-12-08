# Vườn có chỗ chưa? — GardenPuzzle

Bản thử game puzzle 2D bằng Unity **6000.4.7f1**, chơi trên PC bằng chuột.

## Chạy trong Unity

1. Mở thư mục project `GardenPuzzle` bằng Unity Hub (Add → Add project from disk).
2. Mở scene `Assets/GardenPuzzle/Scenes/Garden.unity`, rồi nhấn Play.
3. Nếu scene chưa tồn tại sau khi giải nén bản mã nguồn, chọn **Garden Puzzle → Prepare Project**. Lần import đầu cũng tự chuẩn bị scene khi không có cảnh đang sửa.

## Cách chơi

- Nhấp cây để xem tên, tính cách và mọi yêu cầu. Kéo cây vào ô đất hoặc chọn cây rồi nhấp ô trống.
- Thả lên một cây khác để đổi chỗ. Kéo về khay để gỡ cây. Thả ngoài khu vực hợp lệ để hủy thao tác.
- Dùng **Hoàn tác** / `Ctrl+Z`, **Đặt lại**; dùng `Esc` để hủy kéo hoặc đóng hướng dẫn.
- Chọn **Vào vườn** để mở bản đồ chương; chọn một luống đã mở. Trong màn chơi có nút **Bản đồ** để quay lại.
- Cây cùng loài đeo phụ kiện riêng và có yêu cầu riêng. Các ô nắng hoặc bóng râm chung cạnh tạo thành một vùng. Khi kéo cây, viền chỉ hiện ở mép ngoài của vùng.
- Thanh tiến độ đếm từng yêu cầu đã đạt: mỗi yêu cầu bằng 1 điểm. **Xác nhận** bật từ ít nhất 1/3 tổng yêu cầu, không cần đặt hết cây.
- Đạt từ 1/3 nhận **sao bạc** và mở màn tiếp theo; đạt 100% nhận **sao vàng — Hoàn hảo**. Màn kết quả có Sang màn, Chơi lại và Bản đồ.
- Điểm tốt nhất, sao, tiến trình mở màn và tùy chọn âm thanh được lưu bằng PlayerPrefs. Chơi lại điểm thấp hơn vẫn giữ sao tốt nhất. Bố trí đang giải không lưu giữa các lần tắt game trong bản này.

## Quy ước

- Một cây chiếm một ô. Cạnh nhau = chung cạnh, không tính góc chéo.
- Khoảng cách = số bước ngang + dọc, không tính đường đi vòng vật cản.
- Bắc / Nam / Tây / Đông tương ứng hàng / cột biên; khác với có nắng hay có bóng mát.
- Nước và đá chặn ô trồng; **đất phân bón trồng được cây**. Ô phân bón và ô chung cạnh với giun có **3/3** dinh dưỡng; cả **8 ô quanh phân bón có 1/3**; cỏ thường có **0/3**. Các nguồn không cộng dồn, tối đa 3/3. Nước vẫn làm ẩm trong 1 bước; mùi phân bón vẫn lan 2 bước.
- Yêu cầu dinh dưỡng có thể không có hoặc cần ít nhất **1/3, 2/3, 3/3**. Đủ hoặc vượt mức đều đạt, tính là một yêu cầu trong thanh điểm. Ô nước chung cạnh được vẽ liền thành cụm, không có viền giữa; chạm chéo vẫn tách riêng.
- Giun cố định trên cạnh lưới, chỉ ảnh hưởng ô có chung đoạn cạnh; chạm đỉnh không tính.
- Một mình = không có cây ở 4 ô chung cạnh. Nếu thêm cây không có yêu cầu, việc trồng cây đó tính là một mục tiêu.
- Các tính cách là luật hư cấu phục vụ câu đố, không phải hướng dẫn chăm cây thực tế.

## Nội dung bản thử

Chương 1 **Khu vườn của Mia** có đúng 10 màn tăng dần về số cây và cơ chế. Chỉ có hướng dương, tulip, cúc, loa kèn trắng và hoa giấy hồng tím; một màn có thể có nhiều cây cùng loài. Màn cuối có hai hướng dương, ba hoa cúc và ba người bạn khác. Hình cây, thảm cỏ và bản đồ dùng hình in giấy do imagegen tạo, kết hợp UI Toolkit và nét vẽ vector cho phần tương tác. Hiện chưa có chương khác.

Tiến trình chương mới lưu riêng trong `GardenPuzzle.ProgressV2`, giữ nguyên dữ liệu của bản thử V1. Hoàn thành màn 10 sẽ về bản đồ có đủ dấu hoàn thành. Thiết kế và số lời giải: `Docs/Chapter1-Mia.md`.

## Chỉnh màn và kiểm tra

- Dữ liệu: `Assets/GardenPuzzle/Resources/Garden/Levels.json`.
- Tọa độ dữ liệu: x từ 0 sang phải, y từ 0 xuống dưới. Cạnh giun nối hai đỉnh lưới cách nhau đúng 1 bước.
- Trong Editor: **Garden Puzzle → Validate Rules** chạy 43 kiểm tra, bao gồm chuyển đổi yêu cầu dinh dưỡng, bảo toàn sao cũ khi đổi tổng điểm, đất phân bón trồng được và bộ giải duyệt mọi bố trí của cả 10 màn.
- Trong Play Mode: **Validate Mia Chapter** kiểm tra bản đồ, khóa màn, lưu/đọc tiến trình, các cây trùng loài và bố cục ở ba tỷ lệ màn hình.
- **Validate Silver Gold Scoring** kiểm tra qua màn với cây còn trong khay, hai mức sao, chơi lại, lưu điểm tốt nhất và kết thúc chương.
- **Validate Nutrition And Water Clusters** kiểm tra dinh dưỡng 0/1/3, yêu cầu 1/2/3, trồng trên phân bón, ô chéo và đường nối cụm nước ở ba tỷ lệ màn hình. Cách khai báo yêu cầu mới: `Docs/Mechanics-NutritionWater.md`.
- **Capture Blink Transitions** đo vị trí mép gốc cây trên ảnh Unity ở cả lúc nhắm và mở mắt, với chín loài và ba kích thước khay chờ.
- Ngoài Editor: `dotnet run --project Tests/CoreChecks/CoreChecks.csproj --configuration Release` (cần .NET SDK 10).
- **Garden Puzzle → Build Windows** chuẩn bị scene, chạy kiểm tra, rồi xuất bản Windows 64-bit dùng Mono tại `Builds/Windows/GardenPuzzle.exe`.

## Cấu trúc

- `Scripts/Core`: mô hình dữ liệu, trạng thái, luật và bộ giải C# thuần.
- `Scripts/Presentation`: UI Toolkit, thao tác chuột, hình vector, âm thanh và lưu tiến trình.
- `Editor`: chuẩn bị scene / cấu hình panel, kiểm tra và build; không chạy trong bản game.
- `Docs/AI`: thông tin project và bằng chứng kiểm tra.

Phạm vi kiểm tra thực tế được ghi trong `Docs/AI/Validation.md`.
