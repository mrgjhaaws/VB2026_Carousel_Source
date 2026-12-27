Partial Public Class Slide05
    Inherits Form

    Friend WithEvents numFoot As New NumericUpDown
    Friend WithEvents numBasket As New NumericUpDown
    Friend WithEvents numVolley As New NumericUpDown
    Friend WithEvents btnTotal As New Button
    Friend WithEvents lblTotal As New Label

    Public Sub New()
        Text = "Slide 5"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        layout.Controls.Add(New Label With {.Text = "Footballs", .AutoSize = True})
        numFoot.Width = 220
        layout.Controls.Add(numFoot)
        layout.Controls.Add(New Label With {.Text = "Basketballs", .AutoSize = True})
        numBasket.Width = 220
        layout.Controls.Add(numBasket)
        layout.Controls.Add(New Label With {.Text = "Volleyballs", .AutoSize = True})
        numVolley.Width = 220
        layout.Controls.Add(numVolley)
        btnTotal.Text = "Total"
        btnTotal.AutoSize = True
        layout.Controls.Add(btnTotal)
        lblTotal.AutoSize = True
        layout.Controls.Add(lblTotal)
    End Sub
End Class
