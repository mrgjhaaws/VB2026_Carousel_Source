Partial Public Class Slide14
    Inherits Form

    Friend WithEvents txtQty As New TextBox
    Friend WithEvents lstFiles As New ListBox

    Public Sub New()
        Text = "Slide 14"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "Quantity (digits only)", .AutoSize = True})
        txtQty.Width = 220
        layout.Controls.Add(txtQty)
        layout.Controls.Add(New Label With {.Text = "Drop files here", .AutoSize = True})
        lstFiles.AllowDrop = True
        lstFiles.Size = New Size(360, 140)
        layout.Controls.Add(lstFiles)
    End Sub
End Class
