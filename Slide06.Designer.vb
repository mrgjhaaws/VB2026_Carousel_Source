Partial Public Class Slide06
    Inherits Form

    Friend WithEvents numAmount As New NumericUpDown
    Friend WithEvents numRate As New NumericUpDown
    Friend WithEvents numMonths As New NumericUpDown
    Friend WithEvents btnPay As New Button
    Friend WithEvents lblPayment As New Label

    Public Sub New()
        Text = "Slide 6"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "Loan amount", .AutoSize = True})
        numAmount.Width = 220
        numAmount.Maximum = 500000D
        numAmount.Value = 20000D
        layout.Controls.Add(numAmount)
        layout.Controls.Add(New Label With {.Text = "Annual rate %", .AutoSize = True})
        numRate.Width = 220
        numRate.DecimalPlaces = 2
        numRate.Value = 7D
        layout.Controls.Add(numRate)
        layout.Controls.Add(New Label With {.Text = "Months", .AutoSize = True})
        numMonths.Width = 220
        numMonths.Value = 60D
        layout.Controls.Add(numMonths)
        btnPay.Text = "Calculate pay"
        btnPay.AutoSize = True
        layout.Controls.Add(btnPay)
        lblPayment.AutoSize = True
        layout.Controls.Add(lblPayment)
    End Sub
End Class
