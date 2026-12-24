namespace Cinema.GUI.Controls;

// Dùng chung cách vẽ với màn đặt vé. Admin mặc định chọn từng vị trí và có thể mở rộng ra cả hàng hoặc cả phòng.
internal sealed class AdminSeatView : SeatView
{
    internal AdminSeatView() => MultiSelect = false;

    // Cho phép admin chọn cả ô trống và ghế bị khóa để đưa chúng trở lại sử dụng.
    protected override bool Editing => true;
    internal void SelectAll() => ExtendSelectionToRows(all: true);
    internal void SelectRows() => ExtendSelectionToRows();
}
