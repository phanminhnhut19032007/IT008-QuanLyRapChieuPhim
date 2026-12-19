namespace Cinema.GUI.Controls;

internal sealed class AdminSeatView : SeatView
{
    internal AdminSeatView() => MultiSelect = false;

    internal void SelectRows() => ExtendSelectionToRows();
}
