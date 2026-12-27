' Slide 19: NEW IN 2026 · DARK MODE + ASYNC

Partial Public Class Slide19
    ' Dark mode: Project Properties > Application >
    ' Application events > ApplyApplicationDefaults:
    '     e.ColorMode = SystemColorMode.System

    Private Async Sub btnWork_Click(sender As Object,
            e As EventArgs) Handles btnWork.Click
        btnWork.Enabled = False
        lblStatus.Text = "Working..."
        Await Task.Delay(3000)   ' stands in for slow work
        lblStatus.Text = "Done"
        btnWork.Enabled = True
    End Sub
End Class
