Imports MySql.Data.MySqlClient

Public Class Form12
    Dim connection As MySqlConnection

    Private Sub Form12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connection = New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")
        LoadWeeklyReport()
    End Sub

    Private Sub LoadWeeklyReport()
        Try
            connection.Open()
            Dim query As String =
                "SELECT 'Borrowed' AS Action, BookID, BookName, BorrowedBy AS DoneBy, BorrowDate AS Date " &
                "FROM borrow WHERE BorrowDate >= CURDATE() - INTERVAL 7 DAY " &
                "UNION " &
                "SELECT 'Returned' AS Action, BookID, BookName, BorrowedBy AS DoneBy, ReturnDate AS Date " &
                "FROM borrow WHERE ReturnDate IS NOT NULL AND ReturnDate >= CURDATE() - INTERVAL 7 DAY " &
                "UNION " &
                "SELECT 'Reserved' AS Action, BookID, BookName, ReservedBy AS DoneBy, ReserveDate AS Date " &
                "FROM reserve WHERE ReserveDate >= CURDATE() - INTERVAL 7 DAY " &
                "ORDER BY Date DESC"

            Dim adapter As New MySqlDataAdapter(query, connection)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message)
        Finally
            connection.Close()
        End Try
    End Sub
End Class
