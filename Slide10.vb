' Slide 10: CH 8 · PUTTING THE UI TOGETHER

Partial Public Class Slide10
    ' Put the topping CheckBoxes inside grpToppings
    Private Sub btnPrice_Click(sender As Object,
            e As EventArgs) Handles btnPrice.Click
        Dim basePrice = If(radLarge.Checked, 12D, 8D)
        Dim toppings = grpToppings.Controls.
            OfType(Of CheckBox)().
            Count(Function(c) c.Checked)
        lblPrice.Text = $"{basePrice + toppings * 1D:C}"
    End Sub
End Class
