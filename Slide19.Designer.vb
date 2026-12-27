Partial Public Class Slide19
    Inherits Form

    Friend WithEvents btnWork As New Button
    Friend WithEvents lblStatus As New Label

    Public Sub New()
        Text = "Slide 19"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnWork.Text = "Start work"
        btnWork.AutoSize = True
        layout.Controls.Add(btnWork)
        lblStatus.AutoSize = True
        layout.Controls.Add(lblStatus)
    End Sub
End Class
