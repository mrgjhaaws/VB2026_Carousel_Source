' Slide 16: CH 13 · GRAPHICS

Partial Public Class Slide16
    Private _sales As Integer() = {}

    Private Sub btnDraw_Click(sender As Object,
            e As EventArgs) Handles btnDraw.Click
        _sales = {80, 150, 110, 190}
        pnlChart.Invalidate()
    End Sub

    Private Sub pnlChart_Paint(sender As Object,
            e As PaintEventArgs) Handles pnlChart.Paint
        For i = 0 To _sales.Length - 1
            e.Graphics.FillRectangle(Brushes.MediumPurple,
                20 + i * 60, pnlChart.Height - _sales(i),
                40, _sales(i))
        Next
    End Sub
End Class
