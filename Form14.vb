Imports MySql.Data.MySqlClient

Public Class Form14

    Private currentUsername As String

    ' Default constructor
    Public Sub New()
        InitializeComponent()
        currentUsername = ""
    End Sub

    ' Constructor that receives the username from the login form
    Public Sub New(ByVal username As String)
        InitializeComponent()
        currentUsername = username
    End Sub

    ' Load user details when the form loads
    Private Sub Form14_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connectionString As String = "server=localhost;userid=root;password=@Password1;database=LibraryDB"
        Dim query As String = "SELECT FullName, Age, Username, RegistrationNumber FROM user WHERE Username = @Username"

        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Username", currentUsername)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        lblNameValue.Text = reader("FullName").ToString()
                        lblAgeValue.Text = reader("Age").ToString()
                        lblUsernameValue.Text = reader("Username").ToString()
                        lblRegNoValue.Text = reader("RegistrationNumber").ToString()
                    End If
                    ' Else block removed to avoid showing "User not found"
                End Using
            End Using
        End Using
    End Sub

End Class
