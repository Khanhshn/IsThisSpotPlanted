# Dinh dưỡng và cụm nước — 17/11/2026

Cập nhật 18/11/2026: chương Mia hiện đã chuyển toàn bộ yêu cầu gần phân bón sang `nutrition` mức 1, và yêu cầu chung cạnh giun sang mức 3. Nếu một cây có cả hai, chỉ giữ một mục mức 3. Phần mô tả giữ nguyên dữ liệu ở cuối tài liệu là lịch sử của lượt cập nhật ngày 17/11. Yêu cầu tránh mùi/giun vẫn giữ ý nghĩa cũ.

Ô phân bón trồng được cây. Nước và đá vẫn chặn trồng. Dinh dưỡng được tính từ địa hình cố định, không phụ thuộc cây đang chiếm ô:

| Nguồn của ô | Mức |
| --- | --- |
| Chính ô phân bón | 3/3 |
| Có chung đoạn cạnh với giun, kể cả cạnh ngoài vườn | 3/3 |
| Một trong 8 ô quanh phân bón, gồm ô chéo | 1/3 |
| Cỏ còn lại | 0/3 |

Lấy mức cao nhất, không cộng nguồn: hai phân bón gần nhau vẫn cho ô xung quanh 1/3; giun kết hợp phân bón hoặc ô cạnh phân bón vẫn 3/3. Hiện các nguồn tạo mức 0, 1 hoặc 3; cây yêu cầu mức 2 được đáp ứng bằng nguồn 3. Nước/đá không phải ô trồng và không cấp dinh dưỡng cho cây.

Yêu cầu dinh dưỡng được khai báo như các yêu cầu khác trong `PlantData.rules`:

```json
{ "kind": "nutrition", "minNutrition": 2 }
```

`minNutrition` chỉ nhận 1, 2 hoặc 3. Không thêm rule này nếu cây không yêu cầu dinh dưỡng. Mỗi rule đạt được tính một điểm, không phải cộng số đơn vị dinh dưỡng vào điểm; đặt ở 3/3 đáp ứng yêu cầu 1/3 hoặc 2/3. Cây chưa trồng vẫn chờ và chưa có điểm.

Bảng yêu cầu hiển thị ba vạch và mức dinh dưỡng hiện tại; khi chưa trồng là `—/3`. Mốc cây yêu cầu được viền đậm, còn mục không yêu cầu được ghi rõ. Di chuột lên ô cho biết mức của ô đó. Gỡ cây, đổi chỗ, hoàn tác và đặt lại đều dùng chung luật hiện có. Luật cũ `near_fertilizer`/`avoid_fertilizer` vẫn giữ khoảng cách Manhattan để không đổi yêu cầu đã thiết kế.

Các ô nước chung cạnh được lấp liền qua khoảng cách giữa ô; chỉ vẽ viền ở bờ ngoài. Hỗ trợ ngang, dọc, khối 2×2 và hình chữ L. Hai ô chỉ chạm chéo vẫn tách riêng. Khi kéo cây cũng không hiện đường lưới bên trong nước. Ô logic và kiểm tra thả cây vẫn độc lập nên cả cụm đều chặn trồng.

Theo lựa chọn của người dùng, `Levels.json` giữ nguyên hoàn toàn, gồm cả yêu cầu và địa hình 10 màn Mia. Khả năng yêu cầu dinh dưỡng và cụm nước được xác nhận bằng màn thử Editor không lưu vào chiến dịch. Chưa thêm các yêu cầu dinh dưỡng mới hay cụm nước mới vào 10 màn. Các nguồn trồng được làm tăng số lời giải màn 8/9; xem `Chapter1-Mia.md`.

Thực hiện: `GardenRules.NutritionAt`, rule `nutrition`, `GardenGame.BuildNutritionMeter`, `GardenWaterArt`. Không đổi scene, package hoặc định dạng lưu tiến trình. Không cần cấu hình Inspector.

Kiểm tra: `Docs/AI/NutritionCoreChecks.json`; `Docs/Art/NutritionWater/Checks.txt` và ảnh chụp Unity. Chạy **Garden Puzzle → Validate Nutrition And Water Clusters** trong Play Mode để kiểm tra lại màn thử; dữ liệu chiến dịch và render target được khôi phục sau khi chạy.
