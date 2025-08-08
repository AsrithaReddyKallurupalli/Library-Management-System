Imports MySql.Data.MySqlClient

Public Class Form11
    Dim connection As New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")

    Private Sub Form11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBorrowedBooks()
    End Sub

    Private Sub LoadBorrowedBooks()
        Try
            connection.Open()
            Dim borrower As String = Form2.LoggedInUsername
            Dim query As String = "SELECT BookID, BookName, BorrowDate, ReturnDeadline, ReturnDate FROM borrow WHERE BorrowedBy = @borrower"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@borrower", borrower)

            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            connection.Close()

            dt.Columns.Add("LateFee", GetType(Integer)) ' Add LateFee column

            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading books: " & ex.Message)
            connection.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("ReturnDeadline").Value IsNot DBNull.Value Then
                Dim deadline As Date = Convert.ToDateTime(row.Cells("ReturnDeadline").Value)
                Dim actualReturn As Date

                If row.Cells("ReturnDate").Value IsNot DBNull.Value Then
                    actualReturn = Convert.ToDateTime(row.Cells("ReturnDate").Value)
                Else
                    actualReturn = Date.Today ' Not returned yet, assume today
                End If

                Dim lateDays As Integer = (actualReturn - deadline).Days
                Dim fine As Integer = If(lateDays > 0, lateDays * 5, 0)
                row.Cells("LateFee").Value = fine
            End If
        Next
    End Sub
End Class
