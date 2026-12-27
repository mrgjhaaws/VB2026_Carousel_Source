' Slide 5: CH 3 · WRITING PROGRAMS

Partial Public Class Slide05
    Private Const Football As Decimal = 44.95D
    Private Const Basketball As Decimal = 49.95D
    Private Const Volleyball As Decimal = 39.95D
    Private Const TaxRate As Decimal = 0.05D

    Private Sub btnTotal_Click(sender As Object,
            e As EventArgs) Handles btnTotal.Click
        Dim subtotal = numFoot.Value * Football +
                       numBasket.Value * Basketball +
                       numVolley.Value * Volleyball
        Dim tax = Math.Round(subtotal * TaxRate, 2)
        lblTotal.Text = $"Tax {tax:C}  Total {subtotal + tax:C}"
    End Sub
End Class
