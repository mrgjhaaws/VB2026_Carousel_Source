Partial Public Class Slide15
    Inherits Form

    Friend WithEvents btnPay As New Button
    Friend WithEvents lstPay As New ListBox

    Public Sub New()
        Text = "Slide 15"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        btnPay.Text = "Calculate pay"
        btnPay.AutoSize = True
        layout.Controls.Add(btnPay)
        lstPay.Size = New Size(360, 100)
        layout.Controls.Add(lstPay)
    End Sub
End Class
