' Slide 14: CH 11 · EVENTS

Partial Public Class Slide14
    ' In the designer: lstFiles.AllowDrop = True
    Private Sub txtQty_KeyPress(sender As Object,
            e As KeyPressEventArgs) Handles txtQty.KeyPress
        e.Handled = Not Char.IsDigit(e.KeyChar) AndAlso
                    Not Char.IsControl(e.KeyChar)
    End Sub

    Private Sub lstFiles_DragEnter(sender As Object,
            e As DragEventArgs) Handles lstFiles.DragEnter
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        End If
    End Sub

    Private Sub lstFiles_DragDrop(sender As Object,
            e As DragEventArgs) Handles lstFiles.DragDrop
        Dim files = TryCast(
            e.Data.GetData(DataFormats.FileDrop), String())
        If files IsNot Nothing Then lstFiles.Items.AddRange(files)
    End Sub
End Class
