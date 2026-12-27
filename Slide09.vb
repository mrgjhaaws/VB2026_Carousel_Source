' Slide 9: CH 7 · PROCEDURES & FUNCTIONS

Partial Public Class Slide09
    ' In the designer: txtSong.Multiline = True
    Private Function Verse(n As Integer) As String
        Return $"{n} bottles on the wall. " &
               $"Take one down, {n - 1} left."
    End Function

    Private Sub btnSing_Click(sender As Object,
            e As EventArgs) Handles btnSing.Click
        Dim lines = Enumerable.Range(1, 99).
            Reverse().Select(AddressOf Verse)
        txtSong.Lines = lines.ToArray()
    End Sub
End Class
