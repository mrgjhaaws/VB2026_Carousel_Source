Partial Public Class Slide18
    Inherits Form

    Friend WithEvents btnLabels As New Button

    Public Sub New()
        Text = "Slide 18"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnLabels.Text = "Make labels"
        btnLabels.AutoSize = True
        layout.Controls.Add(btnLabels)
    End Sub
End Class
