' Slide 17: CH 14 · DATABASES
Imports Microsoft.Data.Sqlite

Partial Public Class Slide17
    Private Sub btnShow_Click(sender As Object,
            e As EventArgs) Handles btnShow.Click
        Using con As New SqliteConnection("Data Source=shop.db")
            con.Open()
            Using cmd = con.CreateCommand()
                cmd.CommandText =
                    "CREATE TABLE IF NOT EXISTS Book(Title TEXT, Price REAL);
                     SELECT Title, Price FROM Book
                     WHERE Price <= $max;"
                cmd.Parameters.AddWithValue("$max", 50)
                Using reader = cmd.ExecuteReader()
                    Dim table As New DataTable
                    table.Load(reader)
                    gridBooks.DataSource = table
                End Using
            End Using
        End Using
    End Sub
End Class
