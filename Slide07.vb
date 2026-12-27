' Slide 7: CH 5 · IF & SELECT CASE

Partial Public Class Slide07
    Private Sub btnGrade_Click(sender As Object,
            e As EventArgs) Handles btnGrade.Click
        Dim grade As String
        Select Case numScore.Value
            Case Is >= 90 : grade = "A"
            Case Is >= 80 : grade = "B"
            Case Is >= 70 : grade = "C"
            Case Is >= 60 : grade = "D"
            Case Else : grade = "F"
        End Select
        lblGrade.Text = grade
    End Sub
End Class
