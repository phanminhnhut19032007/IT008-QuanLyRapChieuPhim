using System;
using System.Collections.Generic;

namespace Cinema.Model
{
    public class Movie
    {
        public string id { get; set; }
        public string title { get; set; }
        public string genre { get; set; }
        public string nation { get; set; }
        public int duration { get; set; }
        public string age { get; set; }
        public string trailer { get; set; }
        public DateTime? releasedate { get; set; }
        public string? pathposterfile { get; set; }
        public string? description { get; set; }
        public string ? status { get; set; }

        public Movie() { }

        public Movie(string id, string title, string genre, string nation, int duration,
                     string age, string trailer, string pathposterfile, DateTime? releaseDate = null, string? description = null, string? status = "Đang chiếu")
        {
            this.id = id;
            this.title = title;
            this.genre = genre;
            this.nation = nation;
            this.duration = duration;
            this.age = age;
            this.trailer = trailer;
            this.pathposterfile = pathposterfile;
            this.releasedate = releaseDate;
            this.description = description;
            this.status = status;
        }
    }

    public static class SampleData
    {
        public static List<Movie> ShowingMovie = new List<Movie>()
        {
            new Movie("M01", "Mưa Đỏ", "Chiến tranh, Lịch sử", "Việt Nam", 125, "T16", "https://www.youtube.com/watch?v=BD6PoZJdt_M", "M01.jpeg",
                description: "Mưa đỏ là phim điện ảnh chiến tranh Việt Nam ra mắt năm 2025 do Đặng Thái Huyền đạo diễn, chuyển thể từ tiểu thuyết cùng tên của nhà văn Chu Lai và lấy cảm hứng từ trận chiến 81 ngày đêm bảo vệ Thành cổ Quảng Trị năm 1972."),
            new Movie("M02", "Nobita Thám Hiểm Vùng Đất Mới", "Hoạt hình, Phiêu lưu", "Nhật Bản", 109, "P", "https://youtu.be/8ykm3xZFwbM?si=bCaWYaEZWvQgYJ0z", "M02.jpeg",
                description: "Nhóm bạn Nobita và Doraemon tình cờ nhận nuôi chú chó hoang Peko và cùng nhau khám phá vương quốc loài chó bí ẩn ẩn sâu trong rừng rậm châu Phi, đối mặt với âm mưu thôn tính thế giới loài người."),
            new Movie("M03", "Địa Đạo", "Chiến tranh, Hành động", "Việt Nam", 128, "T16", "https://youtu.be/xh6IDHjvytU?si=qxkXpzkKpcKHpi9T", "M03.jpeg",
                description: "Lấy bối cảnh năm 1967 tại vùng đất thép Củ Chi, bộ phim khắc họa cuộc chiến đấu kiên cường và cuộc sống sinh hoạt đầy gian khổ nhưng lạc quan của đội du kích bên dưới hệ thống địa đạo chằng chịt."),
            new Movie("M04", "Bố Già", "Tâm lý, Gia đình", "Việt Nam", 128, "T13", "https://youtu.be/jluSu8Rw6YE?si=iBJx72no_ouTNf-u", "M04.jpeg",
                description: "Câu chuyện cảm động về ông Ba Sang sống trong một con hẻm lao động tại Sài Gòn, luôn hết lòng hy sinh vì gia đình nhưng lại vấp phải khoảng cách thế hệ và mâu thuẫn với cậu con trai Quắn."),
            new Movie("M05", "Đào, Phở và Piano", "Lịch sử, Lãng mạn", "Việt Nam", 100, "T13", "https://youtu.be/qn1t_biQigc?si=xkAcq3xR8SLQhW6j", "M05.jpeg",
                description: "Tái hiện khung cảnh hào hùng của cuộc chiến 60 ngày đêm bảo vệ Hà Nội cuối năm 1946, xoay quanh chuyện tình lãng mạn nhưng bi tráng của anh tự vệ Văn Dân và cô tiểu thư Hà thành."),
            new Movie("M06", "Bò Sữa Bay", "Hoạt hình, Gia đình", "Đức", 95, "P", "https://youtu.be/kKhAo3l2Bb4?si=Q6LUItKlk-mle6jF", "M06.jpeg",
                description: "Cuộc phiêu lưu vui nhộn của chú bò sữa Klara mơ ước trở thành ngôi sao nhạc pop nổi tiếng, vượt qua nhiều thử thách hài hước tại trang trại để chứng minh giá trị của bản thân."),
            new Movie("M07", "Mắt Biếc", "Tình cảm, Lãng mạn", "Việt Nam", 117, "T13", "https://youtu.be/ITlQ0oU7tDA?si=2O_FVCy6Wzz6CH3Z", "M07.jpeg",
                description: "Chuyển thể từ truyện dài cùng tên của nhà văn Nguyễn Nhật Ánh, kể về mối tình đơn phương sâu nặng của chàng trai Ngạn dành cho cô bạn thanh mai trúc mã Hà Lan từ làng Đo Đo đến phố thị."),
            new Movie("M08", "Hôn Lễ Của Em", "Tình cảm, Tâm lý", "Trung Quốc", 115, "T13", "https://youtu.be/8HHwMcCdnJA?si=cZNidVnjr8SwBkPz", "M08.jpeg",
                description: "Hành trình tình yêu kéo dài 15 năm đầy nuối tiếc nhưng chân thành giữa vận động viên bơi lội Châu Tiêu Tề và cô bạn học Vưu Vịnh Từ, từ những rung động tuổi học trò đến khi trưởng thành.")
        };

        public static List<Movie> UpcomingMovie = new List<Movie>()
        {
            new Movie("U01", "Lật Mặt 8: Vòng Tay Nắng", "Hành động, Gia đình", "Việt Nam", 122, "T13", "https://youtu.be/hUlBTt3NyGI?si=NJJIwF-76b_mozuI", "U01.jpg", new DateTime(2026, 12, 5),
                description: "Phần phim tiếp theo của thương hiệu Lật Mặt do Lý Hải đạo diễn, khai thác những xung đột thế hệ trong gia đình miền Trung nắng gió cùng hành trình theo đuổi đam mê âm nhạc của giới trẻ."),
            new Movie("U02", "Avatar: Lửa Và Tro Tàn", "Khoa học viễn tưởng, Hành động", "Mỹ", 165, "T13", "https://youtu.be/wIiASgAkk7g?si=iCXgA-7LDnTxE0R9", "U02.jpeg", new DateTime(2026, 12, 18),
                description: "Gia đình Jake Sully và Neytiri tiếp tục hành trình khám phá những vùng đất mới trên hành tinh Pandora, đối mặt với tộc Người Tro hung hãn mang nguyên tố lửa đầy nguy hiểm."),
            new Movie("U03", "Zootopia 2", "Hoạt hình, Phiêu lưu, Hài", "Mỹ", 105, "P", "https://youtu.be/BjkIOU5PhyQ?si=lew18WL6kTN-ajRS", "U03.jpg", new DateTime(2026, 12, 24),
                description: "Bộ đôi cảnh sát thỏ Judy Hopps và cáo Nick Wilde tái hợp trong một vụ án hóc búa hoàn toàn mới, đưa cả hai thâm nhập vào những khu vực chưa từng được biết đến của thành phố Zootopia."),
            new Movie("U04", "Thám Tử Lừng Danh Conan: Dư Ảnh Của Độc Nhãn", "Hoạt hình, Trinh thám", "Nhật Bản", 110, "K", "https://youtu.be/2FCnwZJRvuc?si=JxJGm8C8C0D0yVi1", "U04.jpeg", new DateTime(2027, 1, 1),
                description: "Conan cùng thanh tra Yamato Kansuke của sở cảnh sát Nagano bị cuốn vào vụ án bí ẩn giữa vùng núi tuyết hiểm trở, hé lộ những ký ức bị chôn vùi liên quan đến vết sẹo trên mắt trái."),
            new Movie("U05", "Đất Rừng Phương Nam 2", "Phiêu lưu, Tâm lý", "Việt Nam", 118, "K", "https://youtu.be/hktzirCnJmQ?si=L0W-ZiMGWMU4JaoT", "U05.jpeg", new DateTime(2027, 1, 15),
                description: "Tiếp nối hành trình tìm cha của cậu bé An qua các tỉnh miền Tây Nam Bộ, đồng hành cùng người bạn thân Cò giữa thiên nhiên sông nước trù phú và tình người hào sảng."),
            new Movie("U06", "Avengers: Doomsday", "Hành động, Siêu anh hùng", "Mỹ", 155, "T13", "https://youtu.be/Wb8Tq_HD4E8?si=tx-0PmjU0XwOkUO6", "U06.jpeg", new DateTime(2027, 2, 1),
                description: "Biệt đội siêu anh hùng Avengers buộc phải tập hợp lực lượng mạnh nhất từ đa vũ trụ để ngăn chặn âm mưu thống trị thực tại của phản diện thiên tài Doctor Doom.")
        };

        public static readonly string[] Slots = { "09:30", "11:45", "14:00", "16:15", "19:30", "21:45" };
    }
}