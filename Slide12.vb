' Slide 12: CH 9 · FILE I/O

Partial Public Class Slide12
    Private Async Sub btnLoad_Click(sender As Object,
            e As EventArgs) Handles btnLoad.Click
        Using dlg As New OpenFileDialog
            dlg.Filter = "Text files|*.txt;*.csv"
            If dlg.ShowDialog() <> DialogResult.OK Then Return
            Try
                Dim lines = Await IO.File.ReadAllLinesAsync(
                    dlg.FileName)
                lstData.Items.Clear()
                lstData.Items.AddRange(lines)
            Catch ex As IO.IOException
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub
End Class
