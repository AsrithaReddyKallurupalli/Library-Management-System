Public Class Form4
    Private currentUsername As String

    ' Constructor that receives username from login form
    Public Sub New(username As String)
        InitializeComponent()
        currentUsername = username
    End Sub

    Private Sub BooklistToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BooklistToolStripMenuItem.Click
        Dim form5 As New Form5()
        form5.Show()
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub SearchToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles SearchToolStripMenuItem.Click
        Dim form6 As New Form6()
        form6.Show()
    End Sub

    Private Sub BorrowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BorrowToolStripMenuItem.Click
        Dim form7 As New Form7()
        form7.Show()
    End Sub

    Private Sub ReturnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToolStripMenuItem.Click
        Dim form8 As New Form8()
        form8.Show()
    End Sub

    Private Sub ReserveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReserveToolStripMenuItem.Click
        Dim form9 As New Form9()
        form9.Show()
    End Sub

    Private Sub MyBooksToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MyBooksToolStripMenuItem.Click
        Dim form10 As New Form10()
        form10.Show()
    End Sub

    Private Sub FineCalcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FineCalcToolStripMenuItem.Click
        Dim form11 As New Form11()
        form11.Show()
    End Sub

    Private Sub ReportsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReportsToolStripMenuItem.Click
        Dim form12 As New Form12()
        form12.Show()
    End Sub

    Private Sub ViewAccountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewAccountToolStripMenuItem.Click
        Dim form14 As New Form14(currentUsername)
        form14.Show()
    End Sub

    Private Sub MakeChangesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MakeChangesToolStripMenuItem.Click
        Dim form15 As New Form15(currentUsername)
        form15.Show()
    End Sub
End Class
