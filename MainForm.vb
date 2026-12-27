Public Class MainForm
    Inherits Form

    Public Sub New()
        Text = "VB 2010 to 2026: slide programs"
        ClientSize = New Size(480, 640)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        AddSlide(layout, "3. CH 1 · INPUT → PROCESS → OUTPUT", Function() New Slide03())
        AddSlide(layout, "4. CH 2 · VARIABLES & CONSTANTS", Function() New Slide04())
        AddSlide(layout, "5. CH 3 · WRITING PROGRAMS", Function() New Slide05())
        AddSlide(layout, "6. CH 4 · CONTROLS, SCOPE, COUNTERS", Function() New Slide06())
        AddSlide(layout, "7. CH 5 · IF & SELECT CASE", Function() New Slide07())
        AddSlide(layout, "8. CH 6 · LOOPS", Function() New Slide08())
        AddSlide(layout, "9. CH 7 · PROCEDURES & FUNCTIONS", Function() New Slide09())
        AddSlide(layout, "10. CH 8 · PUTTING THE UI TOGETHER", Function() New Slide10())
        AddSlide(layout, "11. CH 8 · STRINGS", Function() New Slide11())
        AddSlide(layout, "12. CH 9 · FILE I/O", Function() New Slide12())
        AddSlide(layout, "13. CH 10 · ARRAYS & STRUCTURES", Function() New Slide13())
        AddSlide(layout, "14. CH 11 · EVENTS", Function() New Slide14())
        AddSlide(layout, "15. CH 12 · OBJECTS & CLASSES", Function() New Slide15())
        AddSlide(layout, "16. CH 13 · GRAPHICS", Function() New Slide16())
        AddSlide(layout, "17. CH 14 · DATABASES", Function() New Slide17())
        AddSlide(layout, "18. CH 15 · REPORTS", Function() New Slide18())
        AddSlide(layout, "19. NEW IN 2026 · DARK MODE + ASYNC", Function() New Slide19())
    End Sub

    Private Sub AddSlide(layout As FlowLayoutPanel, caption As String,
                         create As Func(Of Form))
        Dim b As New Button With {.Text = caption, .Width = 420, .Height = 32}
        AddHandler b.Click, Sub(sender, e) create().Show()
        layout.Controls.Add(b)
    End Sub
End Class
