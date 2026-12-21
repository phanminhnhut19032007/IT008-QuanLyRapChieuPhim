namespace Cinema.GUI.Controls;

internal sealed class AdminSeatView : SeatView
{
    internal AdminSeatView() => MultiSelect = false;

    protected override bool Editing => true;
    internal void SelectAll() => ExtendSelectionToRows(all: true);
    internal void SelectRows() => ExtendSelectionToRows();
}
