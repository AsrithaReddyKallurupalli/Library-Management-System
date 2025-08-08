Imports MySql.Data.MySqlClient

Public Class Form7
    Dim connection As New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAvailableBooks()
    End Sub

    ' Load all available books from booklist table
    Private Sub LoadAvailableBooks(Optional keyword As String = "")
        Try
            connection.Open()
            Dim query As String = "SELECT * FROM booklist WHERE Availability = 'Available'"
            If keyword <> "" Then
                query &= " AND (BookName LIKE @kw OR AuthorName LIKE @kw)"
            End If

            Dim cmd As New MySqlCommand(query, connection)
            If keyword <> "" Then
                cmd.Parameters.AddWithValue("@kw", "%" & keyword & "%")
            End If

            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            connection.Close()

            DataGridView1.Columns.Clear()
            DataGridView1.DataSource = dt

            ' Add checkbox column
            Dim checkboxColumn As New DataGridViewCheckBoxColumn()
            checkboxColumn.HeaderText = "Select"
            checkboxColumn.Name = "Select"
            DataGridView1.Columns.Insert(0, checkboxColumn)

        Catch ex As Exception
            MessageBox.Show("Error loading books: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Search as you type
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        LoadAvailableBooks(TextBox1.Text)
    End Sub

    ' Issue selected books and update database
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    Dim bookID As Integer = Convert.ToInt32(row.Cells("BookID").Value)
                    Dim bookName As String = row.Cells("BookName").Value.ToString()
                    Dim borrowDate As Date = Date.Today
                    Dim returnDate As Date = borrowDate.AddDays(5)
                    Dim returnDeadline As Date = borrowDate.AddDays(5)
                    Dim borrowerName As String = Form2.LoggedInUsername

                    ' Update book availability in booklist
                    Dim updateCmd As New MySqlCommand("UPDATE booklist SET Availability = 'Issued' WHERE BookID = @bookID", connection)
                    updateCmd.Parameters.AddWithValue("@bookID", bookID)
                    updateCmd.ExecuteNonQuery()

                    ' Insert into borrow table
                    Dim insertCmd As New MySqlCommand("INSERT INTO borrow (BookID, BookName, BorrowDate, ReturnDate, ReturnDeadline, BorrowedBy) VALUES (@bookid, @bookname, @borrowdate, @returndate, @returndeadline, @borrowedby)", connection)
                    insertCmd.Parameters.AddWithValue("@bookid", bookID)
                    insertCmd.Parameters.AddWithValue("@bookname", bookName)
                    insertCmd.Parameters.AddWithValue("@borrowdate", borrowDate)
                    insertCmd.Parameters.AddWithValue("@returndate", returnDate)
                    insertCmd.Parameters.AddWithValue("@returndeadline", returnDeadline)
                    insertCmd.Parameters.AddWithValue("@borrowedby", borrowerName)
                    insertCmd.ExecuteNonQuery()
                End If
            Next

            MessageBox.Show("Books issued successfully!")
            connection.Close()
            LoadAvailableBooks() ' Refresh list

        Catch ex As Exception
            MessageBox.Show("Error issuing books: " & ex.Message)
            connection.Close()
        End Try
    End Sub
End Class
