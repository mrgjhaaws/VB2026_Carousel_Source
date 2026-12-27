Partial Public Class Slide09
    Inherits Form

    Friend WithEvents btnSing As New Button
    Friend WithEvents txtSong As New TextBox

    Public Sub New()
        Text = "Slide 9"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnSing.Text = "Sing"
        btnSing.AutoSize = True
        layout.Controls.Add(btnSing)
        txtSong.Multiline = True
        txtSong.ScrollBars = ScrollBars.Vertical
        txtSong.Size = New Size(360, 220)
        layout.Controls.Add(txtSong)
    End Sub
End Class
