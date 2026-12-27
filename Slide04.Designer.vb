Partial Public Class Slide04
    Inherits Form

    Friend WithEvents txtLength As New TextBox
    Friend WithEvents txtWidth As New TextBox
    Friend WithEvents btnCalc As New Button
    Friend WithEvents lblPerimeter As New Label

    Public Sub New()
        Text = "Slide 4"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "Length", .AutoSize = True})
        txtLength.Width = 220
        layout.Controls.Add(txtLength)
        layout.Controls.Add(New Label With {.Text = "Width", .AutoSize = True})
        txtWidth.Width = 220
        layout.Controls.Add(txtWidth)
        btnCalc.Text = "Calculate"
        btnCalc.AutoSize = True
        layout.Controls.Add(btnCalc)
        lblPerimeter.AutoSize = True
        layout.Controls.Add(lblPerimeter)
    End Sub
End Class
