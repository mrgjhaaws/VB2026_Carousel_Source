' Slide 6: CH 4 · CONTROLS, SCOPE, COUNTERS

Partial Public Class Slide06
    ' In the designer set numAmount.Maximum = 500000
    ' and give numRate 2 decimal places
    Private _quotes As Integer   ' form-level counter

    Private Sub btnPay_Click(sender As Object,
            e As EventArgs) Handles btnPay.Click
        If numMonths.Value < 1 Then Return
        Dim payment = Financial.Pmt(
            numRate.Value / 1200D, numMonths.Value,
            -numAmount.Value)
        _quotes += 1
        lblPayment.Text = $"Quote {_quotes}: {payment:C}/month"
    End Sub
End Class
