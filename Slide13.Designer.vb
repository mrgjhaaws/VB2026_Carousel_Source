Partial Public Class Slide13
    Inherits Form

    Friend WithEvents txtCity As New TextBox
    Friend WithEvents numPop As New NumericUpDown
    Friend WithEvents btnAdd As New Button
    Friend WithEvents lstCities As New ListBox

    Public Sub New()
        Text = "Slide 13"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "City", .AutoSize = True})
        txtCity.Width = 220
        layout.Controls.Add(txtCity)
        layout.Controls.Add(New Label With {.Text = "Population", .AutoSize = True})
        numPop.Width = 220
        numPop.Maximum = 50000000D
        layout.Controls.Add(numPop)
        btnAdd.Text = "Add city"
        btnAdd.AutoSize = True
        layout.Controls.Add(btnAdd)
        lstCities.Size = New Size(360, 160)
        layout.Controls.Add(lstCities)
    End Sub
End Class
