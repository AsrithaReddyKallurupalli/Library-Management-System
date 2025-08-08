Imports MySql.Data.MySqlClient

Public Class Form10
    Dim connection As New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")

    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReservedBooks()
    End Sub

    ' Load only reserved books
    Private Sub LoadReservedBooks(Optional keyword As String = "")
        Try
            connection.Open()
            Dim query As String = "SELECT * FROM booklist WHERE Availability = 'Reserved'"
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
            MessageBox.Show("Error loading reserved books: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Borrow selected reserved books
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    Dim bookID As Integer = Convert.ToInt32(row.Cells("BookID").Value)
                    Dim bookName As String = row.Cells("BookName").Value.ToString()
                    Dim borrowDate As Date = Date.Today
                    Dim returnDeadline As Date = borrowDate.AddDays(5)

                    ' Update availability
                    Dim updateCmd As New MySqlCommand("UPDATE booklist SET Availability = 'Issued' WHERE BookID = @bookID", connection)
                    updateCmd.Parameters.AddWithValue("@bookID", bookID)
                    updateCmd.ExecuteNonQuery()

                    ' Insert into borrow table
                    Dim insertCmd As New MySqlCommand("INSERT INTO borrow (BookID, BookName, BorrowDate, ReturnDeadline) VALUES (@bookID, @bookName, @borrowDate, @returnDeadline)", connection)
                    insertCmd.Parameters.AddWithValue("@bookID", bookID)
                    insertCmd.Parameters.AddWithValue("@bookName", bookName)
                    insertCmd.Parameters.AddWithValue("@borrowDate", borrowDate)
                    insertCmd.Parameters.AddWithValue("@returnDeadline", returnDeadline)
                    insertCmd.ExecuteNonQuery()
                End If
            Next

            MessageBox.Show("Selected books borrowed.")
            connection.Close()
            LoadReservedBooks()

        Catch ex As Exception
            MessageBox.Show("Error borrowing books: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Unreserve selected books and log them into reserve table
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    Dim bookID As Integer = Convert.ToInt32(row.Cells("BookID").Value)
                    Dim bookName As String = row.Cells("BookName").Value.ToString()
                    Dim reserveDate As Date = Date.Today
                    Dim reservedBy As String = Form2.LoggedInUsername

                    ' Update availability
                    Dim updateCmd As New MySqlCommand("UPDATE booklist SET Availability = 'Available' WHERE BookID = @bookID", connection)
                    updateCmd.Parameters.AddWithValue("@bookID", bookID)
                    updateCmd.ExecuteNonQuery()

                    ' Insert into reserve table
                    Dim insertReserveCmd As New MySqlCommand("INSERT INTO reserve (BookID, BookName, ReservedBy, ReserveDate) VALUES (@bookID, @bookName, @reservedBy, @reserveDate)", connection)
                    insertReserveCmd.Parameters.AddWithValue("@bookID", bookID)
                    insertReserveCmd.Parameters.AddWithValue("@bookName", bookName)
                    insertReserveCmd.Parameters.AddWithValue("@reservedBy", reservedBy)
                    insertReserveCmd.Parameters.AddWithValue("@reserveDate", reserveDate)
                    insertReserveCmd.ExecuteNonQuery()
                End If
            Next

            MessageBox.Show("Selected books unreserved and saved to reserve log.")
            connection.Close()
            LoadReservedBooks()

        Catch ex As Exception
            MessageBox.Show("Error unreserving books: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Optional search
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        LoadReservedBooks(TextBox1.Text)
    End Sub


End Class
