Imports MySql.Data.MySqlClient

Public Class Form2
    Dim connection As MySqlConnection
    Public Shared LoggedInUsername As String ' Store logged-in username globally

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize the MySQL connection
        connection = New MySqlConnection("server=localhost;user id=root;password=@Password1;database=librarydb;")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()

        If username = "" Or password = "" Then
            MessageBox.Show("Please enter username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            connection.Open()

            Dim query As String = "SELECT * FROM user WHERE username=@username AND password=@password"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@username", username)
            cmd.Parameters.AddWithValue("@password", password)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.HasRows Then
                ' Store the logged-in username globally
                LoggedInUsername = username

                ' Login success - pass username to Form4
                Dim homeForm As New Form4(username)
                homeForm.Show()
                Me.Hide()
            Else
                ' Login failed
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            reader.Close()
            connection.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub
End Class
