Partial Public Class Slide03
    Inherits Form

    Friend WithEvents txtCredits As New TextBox
    Friend WithEvents btnTuition As New Button
    Friend WithEvents lblTuition As New Label

    Public Sub New()
        Text = "Slide 3"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "Credits", .AutoSize = True})
        txtCredits.Width = 220
        layout.Controls.Add(txtCredits)
        btnTuition.Text = "Calculate tuition"
        btnTuition.AutoSize = True
        layout.Controls.Add(btnTuition)
        lblTuition.AutoSize = True
        layout.Controls.Add(lblTuition)
    End Sub
End Class
