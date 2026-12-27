Partial Public Class Slide10
    Inherits Form

    Friend WithEvents radSmall As New RadioButton
    Friend WithEvents radLarge As New RadioButton
    Friend WithEvents grpToppings As New GroupBox
    Friend WithEvents btnPrice As New Button
    Friend WithEvents lblPrice As New Label

    Public Sub New()
        Text = "Slide 10"
        ClientSize = New Size(420, 520)
        Dim layout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False, .AutoScroll = True, .Padding = New Padding(16)}
        Controls.Add(layout)
        radSmall.Text = "Small"
        radSmall.Checked = True
        layout.Controls.Add(radSmall)
        radLarge.Text = "Large"
        layout.Controls.Add(radLarge)
        grpToppings.Text = "Toppings ($1 each)"
        grpToppings.Size = New Size(220, 120)
        grpToppings.Controls.Add(New CheckBox With {.Text = "Pepperoni", .Location = New Point(12, 24), .AutoSize = True})
        grpToppings.Controls.Add(New CheckBox With {.Text = "Mushroom", .Location = New Point(12, 54), .AutoSize = True})
        grpToppings.Controls.Add(New CheckBox With {.Text = "Olive", .Location = New Point(12, 84), .AutoSize = True})
        layout.Controls.Add(grpToppings)
        btnPrice.Text = "Price"
        btnPrice.AutoSize = True
        layout.Controls.Add(btnPrice)
        lblPrice.AutoSize = True
        layout.Controls.Add(lblPrice)
    End Sub
End Class
