Imports MySql.Data.MySqlClient

Public Class Form6
    Dim connection As MySqlConnection

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connection = New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")
        LoadData()
    End Sub

    ' Load all data from the books table
    Private Sub LoadData()
        Try
            connection.Open()
            Dim query As String = "SELECT * FROM booklist"
            Dim adapter As New MySqlDataAdapter(query, connection)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
            connection.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Search books by name, author, or genre
    Private Sub SearchBooks(keyword As String)
        Try
            connection.Open()
            Dim query As String = "SELECT * FROM booklist WHERE BookName LIKE @keyword OR AuthorName LIKE @keyword OR Genre LIKE @keyword"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
            connection.Close()
        Catch ex As Exception
            MessageBox.Show("Search Error: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    ' Trigger search on text change
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        SearchBooks(TextBox1.Text)
    End Sub
End Class
