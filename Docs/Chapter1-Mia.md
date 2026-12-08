# Chương 1 — Khu vườn của Mia

Chương gồm đúng 10 màn, chỉ có hướng dương, tulip, cúc, loa kèn và hoa giấy. Mỗi cây dùng một ID riêng. Các cây cùng loài đeo nơ, cà vạt hoặc kẹp tóc để người chơi nhận ra chúng, kể cả khi kéo hoặc sau khi trồng. Tên trong bảng yêu cầu gọi theo phụ kiện tương ứng.

| Màn | Tên | Lưới | Số cây | Số yêu cầu | Số lời giải |
| --- | --- | --- | --- | --- | --- |
| 1 | Hai mầm hoa đầu tiên | 3×2 | 2 | 2 | 9 |
| 2 | Cúc ghé thăm | 3×2 | 3 | 3 | 18 |
| 3 | Giống hoa, khác tính | 3×2 | 4 | 4 | 30 |
| 4 | Nắng bên bờ ao | 3×3 | 4 | 4 | 36 |
| 5 | Chùm hoa giấy hồng | 3×3 | 5 | 6 | 24 |
| 6 | Hai tiếng kèn trắng | 3×3 | 5 | 8 | 3 |
| 7 | Người bạn dưới cỏ | 3×3 | 6 | 10 | 14 |
| 8 | Bữa tiệc dinh dưỡng | 4×3 | 6 | 9 | 26 |
| 9 | Mỗi bạn một góc | 4×3 | 7 | 13 | 23 |
| 10 | Ngày hội ở vườn Mia | 4×3 | 8 | 18 | 1 |

Độ khó tăng bằng số cây, số yêu cầu và các cơ chế được đưa vào lần lượt: vị trí → hàng xóm → nhiều cây cùng loài → nắng/bóng mát/nước → khoảng riêng → giun → dinh dưỡng/mùi → phối hợp. Số lời giải không phải thang đo độ khó độc lập. Màn 10 có đúng một lời giải, với hai Dương, ba Cúc, một Tulip, một Loa kèn và một Hoa giấy.

Bản đồ có 10 nút thực sự tương tác, khóa màn chưa mở và đánh dấu màn hoàn thành. Hiện chỉ có chương 1; không có chương giả hoặc chương trống. Dữ liệu chương lưu trong `Levels.json`: thêm một chapter và đúng 10 level liên tiếp để mở rộng sau này. Mỗi màn tham chiếu `chapterId`; mỗi cây tham chiếu loài bằng `species` và các quan hệ bằng ID cây.

Tiến trình dùng `GardenPuzzle.ProgressV2.Completed` và `GardenPuzzle.ProgressV2.LastLevel`. Bản cũ V1 vẫn được giữ nguyên vì 10 câu đố này thay thế nội dung thử nghiệm trước đó. Hoàn thành màn 10 sẽ về bản đồ đã hoàn thành, không tự xóa tiến trình.

Cập nhật 16/11/2026: mỗi yêu cầu đạt được tính 1 điểm, kể cả khi cây còn yêu cầu khác chưa đạt. Từ `ceil(tổng yêu cầu / 3)` điểm có thể xác nhận sao bạc và qua màn, không cần trồng hết cây. Đủ mọi yêu cầu nhận sao vàng. Ví dụ màn 10 cần ít nhất 7/19 để qua, 19/19 để hoàn hảo. Bản đồ hiển thị sao tốt nhất từng màn; điểm lưu riêng tại `GardenPuzzle.ProgressV2.Score.<levelId>` và không giảm khi chơi lại. Các màn đã hoàn thành trước cập nhật này giữ sao vàng vì luật cũ bắt buộc đạt 100%.

Cập nhật 17/11/2026: giữ nguyên toàn bộ dữ liệu và yêu cầu của 10 màn theo lựa chọn của người dùng. Phân bón nay trồng được cây, nên màn 8 có 4 lời giải và màn 9 có 11; các màn khác không đổi, màn 10 vẫn duy nhất. Chưa gán yêu cầu `nutrition` mới cho cây trong chương này. Các luật cũ như đứng gần phân bón và tránh mùi giữ nguyên khoảng cách Manhattan đã thiết kế.

Cập nhật 18/11/2026: theo yêu cầu mới, mọi yêu cầu gần phân bón chuyển thành dinh dưỡng tối thiểu 1/3; yêu cầu chung cạnh giun chuyển thành 3/3. Gộp các mục dinh dưỡng của một cây thành mức tối thiểu cao nhất theo lựa chọn của người dùng. Tổng cộng 11 mục cũ trở thành 9 mục mới; Loa kèn ở màn 9/10 giảm một mục trùng, nên tổng lần lượt là 13 và 18. Màn 10 cần ít nhất 6/18 để qua, 18/18 để hoàn hảo. Mùi phân bón và các yêu cầu tránh nguồn không đổi. Bảng trên ghi số lời giải hiện tại, đã duyệt lại bằng bộ giải.

Điểm tốt nhất lưu thêm mẫu số `GardenPuzzle.ProgressV2.ScoreTotal.<levelId>`. Điểm cũ được quy đổi khi đọc: giữ nguyên hạng sao bạc/vàng, không nâng một kết quả bạc thành hoàn hảo vì tổng yêu cầu giảm. Khi chơi lại và xác nhận, lưu điểm và mẫu số mới cùng nhau. Không xóa tiến trình cũ.

