Imports MySql.Data.MySqlClient

Public Class Form8
    Dim connection As New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBorrowedBooks()
    End Sub

    ' Load all borrowed books from borrow table
    Private Sub LoadBorrowedBooks()
        Try
            connection.Open()
            Dim query As String = "SELECT * FROM borrow"
            Dim adapter As New MySqlDataAdapter(query, connection)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            connection.Close()

            DataGridView1.Columns.Clear()
            DataGridView1.DataSource = dt

            ' Add checkbox column
            Dim checkboxColumn As New DataGridViewCheckBoxColumn()
            checkboxColumn.HeaderText = "Return"
            checkboxColumn.Name = "Return"
            DataGridView1.Columns.Insert(0, checkboxColumn)

        Catch ex As Exception
            MessageBox.Show("Error loading borrowed books: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Return selected books
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Convert.ToBoolean(row.Cells("Return").Value) = True Then
                    Dim bookID As Integer = Convert.ToInt32(row.Cells("BookID").Value)

                    ' Delete from borrow table
                    Dim deleteCmd As New MySqlCommand("DELETE FROM borrow WHERE BookID = @bookID", connection)
                    deleteCmd.Parameters.AddWithValue("@bookID", bookID)
                    deleteCmd.ExecuteNonQuery()

                    ' Update booklist availability to 'Available'
                    Dim updateCmd As New MySqlCommand("UPDATE booklist SET Availability = 'Available' WHERE BookID = @bookID", connection)
                    updateCmd.Parameters.AddWithValue("@bookID", bookID)
                    updateCmd.ExecuteNonQuery()
                End If
            Next

            MessageBox.Show("Selected books have been returned.", "Success")
            connection.Close()
            LoadBorrowedBooks() ' Refresh the list

        Catch ex As Exception
            MessageBox.Show("Error returning books: " & ex.Message)
            connection.Close()
        End Try
    End Sub
End Class
