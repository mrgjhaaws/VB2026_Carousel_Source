Partial Public Class Slide08
    Inherits Form

    Friend WithEvents btnSave As New Button
    Friend WithEvents lstYears As New ListBox

    Public Sub New()
        Text = "Slide 8"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnSave.Text = "Run savings"
        btnSave.AutoSize = True
        layout.Controls.Add(btnSave)
        lstYears.Size = New Size(360, 220)
        layout.Controls.Add(lstYears)
    End Sub
End Class
