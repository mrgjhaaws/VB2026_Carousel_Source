' Slide 11: CH 8 · STRINGS

Partial Public Class Slide11
    Private Sub btnID_Click(sender As Object,
            e As EventArgs) Handles btnID.Click
        Dim first = txtFirst.Text.Trim()
        Dim last = txtLast.Text.Trim()
        If first = "" OrElse last = "" Then Return
        Dim stem = last.Substring(0, Math.Min(3, last.Length))
        Dim number = Random.Shared.Next(1000, 10000)
        txtID.Text = $"{stem}{first(0)}{number}".ToUpper()
    End Sub
End Class
