' Slide 18: CH 15 · REPORTS

Partial Public Class Slide18
    Private Sub btnLabels_Click(sender As Object,
            e As EventArgs) Handles btnLabels.Click
        Dim people = {"Asha, 12 Lake Road", "Ravi, 4 Hill St"}
        Dim cells = people.Select(Function(p) _
            $"<div>{Net.WebUtility.HtmlEncode(p)}</div>")
        Dim html = "<style>div{display:inline-block;" &
            "width:45%;padding:20px}</style>" &
            String.Join("", cells)
        IO.File.WriteAllText("labels.html", html)
        Process.Start(New ProcessStartInfo("labels.html") With {
            .UseShellExecute = True})
    End Sub
End Class
