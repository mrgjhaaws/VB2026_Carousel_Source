Partial Public Class Slide11
    Inherits Form

    Friend WithEvents txtFirst As New TextBox
    Friend WithEvents txtLast As New TextBox
    Friend WithEvents btnID As New Button
    Friend WithEvents txtID As New TextBox

    Public Sub New()
        Text = "Slide 11"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "First name", .AutoSize = True})
        txtFirst.Width = 220
        layout.Controls.Add(txtFirst)
        layout.Controls.Add(New Label With {.Text = "Last name", .AutoSize = True})
        txtLast.Width = 220
        layout.Controls.Add(txtLast)
        btnID.Text = "Make ID"
        btnID.AutoSize = True
        layout.Controls.Add(btnID)
        layout.Controls.Add(New Label With {.Text = "ID", .AutoSize = True})
        txtID.Width = 220
        layout.Controls.Add(txtID)
    End Sub
End Class
