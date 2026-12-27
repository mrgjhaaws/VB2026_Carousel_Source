' Slide 4: CH 2 · VARIABLES & CONSTANTS

Partial Public Class Slide04
    Private Sub btnCalc_Click(sender As Object,
            e As EventArgs) Handles btnCalc.Click
        Dim length, width As Decimal
        If Decimal.TryParse(txtLength.Text, length) AndAlso
           Decimal.TryParse(txtWidth.Text, width) Then
            Dim perimeter = 2D * (length + width)
            lblPerimeter.Text = $"Perimeter: {perimeter:N2}"
        Else
            lblPerimeter.Text = "Numbers only, please."
        End If
    End Sub
End Class
