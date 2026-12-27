Partial Public Class Slide17
    Inherits Form

    Friend WithEvents btnShow As New Button
    Friend WithEvents gridBooks As New DataGridView

    Public Sub New()
        Text = "Slide 17"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnShow.Text = "Show books"
        btnShow.AutoSize = True
        layout.Controls.Add(btnShow)
        gridBooks.Size = New Size(360, 200)
        layout.Controls.Add(gridBooks)
    End Sub
End Class
