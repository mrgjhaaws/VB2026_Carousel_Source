' Slide 13: CH 10 · ARRAYS & STRUCTURES

Partial Public Class Slide13
    ' In the designer set numPop.Maximum = 50000000
    Private Structure City
        Public Name As String
        Public Population As Integer
    End Structure

    Private ReadOnly _cities As New List(Of City)

    Private Sub btnAdd_Click(sender As Object,
            e As EventArgs) Handles btnAdd.Click
        _cities.Add(New City With {
            .Name = txtCity.Text,
            .Population = CInt(numPop.Value)})
        lstCities.Items.Clear()
        For Each c In _cities.OrderByDescending(
                Function(x) x.Population)
            lstCities.Items.Add($"{c.Name}: {c.Population:N0}")
        Next
    End Sub
End Class
