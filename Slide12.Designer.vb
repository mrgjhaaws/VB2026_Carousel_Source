Partial Public Class Slide12
    Inherits Form

    Friend WithEvents btnLoad As New Button
    Friend WithEvents lstData As New ListBox

    Public Sub New()
        Text = "Slide 12"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnLoad.Text = "Load file"
        btnLoad.AutoSize = True
        layout.Controls.Add(btnLoad)
        lstData.Size = New Size(360, 220)
        layout.Controls.Add(lstData)
    End Sub
End Class
