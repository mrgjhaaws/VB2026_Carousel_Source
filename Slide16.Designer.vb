Partial Public Class Slide16
    Inherits Form

    Friend WithEvents pnlChart As New Panel
    Friend WithEvents btnDraw As New Button

    Public Sub New()
        Text = "Slide 16"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        pnlChart.Size = New Size(280, 230)
        layout.Controls.Add(pnlChart)
        btnDraw.Text = "Draw"
        btnDraw.AutoSize = True
        layout.Controls.Add(btnDraw)
    End Sub
End Class
