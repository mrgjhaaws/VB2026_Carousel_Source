' Slide 3: CH 1 · INPUT → PROCESS → OUTPUT

Partial Public Class Slide03
    Private Sub btnTuition_Click(sender As Object,
            e As EventArgs) Handles btnTuition.Click
        Dim credits As Integer
        If Not Integer.TryParse(txtCredits.Text, credits) _
                OrElse credits < 0 Then
            MessageBox.Show("Enter a whole number.")
            Return
        End If
        Dim tuition As Decimal = credits * 100D
        lblTuition.Text = tuition.ToString("C")
    End Sub
End Class
