Partial Public Class Slide07
    Inherits Form

    Friend WithEvents numScore As New NumericUpDown
    Friend WithEvents btnGrade As New Button
    Friend WithEvents lblGrade As New Label

    Public Sub New()
        Text = "Slide 7"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "Score", .AutoSize = True})
        numScore.Width = 220
        layout.Controls.Add(numScore)
        btnGrade.Text = "Grade"
        btnGrade.AutoSize = True
        layout.Controls.Add(btnGrade)
        lblGrade.AutoSize = True
        layout.Controls.Add(lblGrade)
    End Sub
End Class
