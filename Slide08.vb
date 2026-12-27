' Slide 8: CH 6 · LOOPS

Partial Public Class Slide08
    Private Sub btnSave_Click(sender As Object,
            e As EventArgs) Handles btnSave.Click
        Dim total As Decimal = 0D
        Dim years = 0
        lstYears.Items.Clear()
        Do While total < 1_000_000D AndAlso years < 100
            total = (total + 5000D) * 1.07D
            years += 1
            lstYears.Items.Add($"Year {years}: {total:C0}")
        Loop
    End Sub
End Class
