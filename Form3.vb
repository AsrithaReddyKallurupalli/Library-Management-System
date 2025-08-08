Imports MySql.Data.MySqlClient

Public Class Form3
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim connectionString As String = "server=localhost;userid=root;password=@Password1;database=LibraryDB"
        Dim email As String = TextBoxEmail.Text
        Dim username As String = TextBoxUsername.Text
        Dim password As String = TextBoxPassword.Text

        ' Basic validation
        If email = "" Or username = "" Or password = "" Then
            MessageBox.Show("Please fill all fields.")
            Exit Sub
        End If

        Dim connection As New MySqlConnection(connectionString)

        Try
            connection.Open()
            Dim query As String = "INSERT INTO user (email, username, password) VALUES (@Email, @Username, @Password)"
            Dim command As New MySqlCommand(query, connection)

            command.Parameters.AddWithValue("@Email", email)
            command.Parameters.AddWithValue("@Username", username)
            command.Parameters.AddWithValue("@Password", password) ' 🔒 Optional: hash password!

            Dim result As Integer = command.ExecuteNonQuery()

            If result > 0 Then
                MessageBox.Show("Signup successful!")

                ' 🔽 Open Form14 (account form) and pass username
                Dim accountForm As New Form14(username)
                accountForm.Show()
                Me.Hide()

            Else
                MessageBox.Show("Signup failed.")
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            connection.Close()
        End Try
    End Sub
End Class
