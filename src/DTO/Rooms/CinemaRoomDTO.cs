namespace Cinema.DTO.SqlServer;

public sealed class CinemaRoomDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    // HasOpenShowtimes xét suất chưa hủy và chưa kết thúc để quyết định ngừng phòng.
    // HasShowtimes tính cả lịch cũ hoặc đã hủy để ngăn xóa phòng có lịch sử.
    public bool HasOpenShowtimes { get; set; }
    public bool HasShowtimes { get; set; }
    public int SeatCount { get; set; }
    public string Status { get; set; } = "";
}
