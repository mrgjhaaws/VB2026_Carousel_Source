' Slide 15: CH 12 · OBJECTS & CLASSES

Partial Public Class Slide15
    Private Class Employee
        Public Property Name As String
        Public Property Salary As Decimal
        Public Overridable Function Pay() As Decimal
            Return Salary / 12D
        End Function
    End Class

    Private Class Manager
        Inherits Employee
        Public Property Bonus As Decimal
        Public Overrides Function Pay() As Decimal
            Return MyBase.Pay() + Bonus
        End Function
    End Class

    Private Sub btnPay_Click(sender As Object,
            e As EventArgs) Handles btnPay.Click
        Dim staff As New List(Of Employee) From {
            New Employee With {.Name = "Asha", .Salary = 60000D},
            New Manager With {.Name = "Ravi", .Salary = 90000D,
                              .Bonus = 500D}}
        lstPay.Items.Clear()
        For Each p In staff
            lstPay.Items.Add($"{p.Name}: {p.Pay():C}")
        Next
    End Sub
End Class
