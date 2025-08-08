Imports MySql.Data.MySqlClient

Public Class Form15

    Private currentUsername As String

    Public Sub New(username As String)
        InitializeComponent()
        currentUsername = username
    End Sub

    Private Sub ButtonCommitChanges_Click(sender As Object, e As EventArgs) Handles ButtonCommitChanges.Click
        Dim fullName As String = TextBoxFullName.Text.Trim()
        Dim ageValue As Integer
        Dim regNo As String = TextBoxRegNo.Text.Trim()

        ' Basic input validation
        If fullName = "" Or regNo = "" Or Not Integer.TryParse(TextBoxAge.Text.Trim(), ageValue) Then
            MessageBox.Show("Please enter valid Full Name, Age (number), and Registration Number.")
            Exit Sub
        End If

        Dim connectionString As String = "server=localhost;userid=root;password=@Password1;database=LibraryDB"
        Dim query As String = "UPDATE user SET FullName = @FullName, Age = @Age, RegistrationNumber = @RegNo WHERE Username = @Username"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@FullName", fullName)
                    cmd.Parameters.AddWithValue("@Age", ageValue)
                    cmd.Parameters.AddWithValue("@RegNo", regNo)
                    cmd.Parameters.AddWithValue("@Username", currentUsername)

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Profile updated successfully.")
                        Me.Close()
                    Else
                        MessageBox.Show("No record was updated. Username may not exist.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

End Class
