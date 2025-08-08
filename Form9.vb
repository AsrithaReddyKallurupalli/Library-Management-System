Imports MySql.Data.MySqlClient

Public Class Form9
    Dim connection As New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")
    Dim dt As New DataTable()

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAvailableBooks()
    End Sub

    ' Load books with Availability = "Available"
    Private Sub LoadAvailableBooks()
        Try
            connection.Open()
            Dim query As String = "SELECT BookID, BookName, AuthorName, Genre, Availability, PublicationYear FROM booklist WHERE Availability = 'Available'"
            Dim adapter As New MySqlDataAdapter(query, connection)
            dt.Clear()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt

            ' Add checkbox column if not already added
            If Not DataGridView1.Columns.Contains("Select") Then
                Dim checkboxCol As New DataGridViewCheckBoxColumn()
                checkboxCol.HeaderText = "Select"
                checkboxCol.Name = "Select"
                DataGridView1.Columns.Insert(0, checkboxCol)
            End If

            connection.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Reserve selected books
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            connection.Open()
            Dim reservedCount As Integer = 0

            For Each row As DataGridViewRow In DataGridView1.Rows
                Dim isSelected As Boolean = False
                If row.Cells("Select").Value IsNot Nothing Then
                    isSelected = Convert.ToBoolean(row.Cells("Select").Value)
                End If

                If isSelected Then
                    Dim bookID As Integer = Convert.ToInt32(row.Cells("BookID").Value)
                    Dim query As String = "UPDATE booklist SET Availability = 'Reserved' WHERE BookID = @BookID"
                    Dim cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@BookID", bookID)
                    cmd.ExecuteNonQuery()
                    reservedCount += 1
                End If
            Next

            MessageBox.Show(reservedCount & " book(s) reserved.")
            connection.Close()
            LoadAvailableBooks() ' Reload to update list
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            connection.Close()
        End Try
    End Sub
End Class
