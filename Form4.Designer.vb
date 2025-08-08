<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        MenuStrip1 = New MenuStrip()
        BooklistToolStripMenuItem = New ToolStripMenuItem()
        SearchToolStripMenuItem = New ToolStripMenuItem()
        BookTransactionToolStripMenuItem = New ToolStripMenuItem()
        BorrowToolStripMenuItem = New ToolStripMenuItem()
        ReturnToolStripMenuItem = New ToolStripMenuItem()
        ReserveToolStripMenuItem = New ToolStripMenuItem()
        MyBooksToolStripMenuItem = New ToolStripMenuItem()
        FineCalcToolStripMenuItem = New ToolStripMenuItem()
        ReportsToolStripMenuItem = New ToolStripMenuItem()
        AccountToolStripMenuItem = New ToolStripMenuItem()
        ViewAccountToolStripMenuItem = New ToolStripMenuItem()
        MakeChangesToolStripMenuItem = New ToolStripMenuItem()
        LogoutToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.DarkGoldenrod
        MenuStrip1.Dock = DockStyle.Left
        MenuStrip1.ImageScalingSize = New Size(24, 24)
        MenuStrip1.Items.AddRange(New ToolStripItem() {BooklistToolStripMenuItem, SearchToolStripMenuItem, BookTransactionToolStripMenuItem, FineCalcToolStripMenuItem, ReportsToolStripMenuItem, AccountToolStripMenuItem, LogoutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(168, 450)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' BooklistToolStripMenuItem
        ' 
        BooklistToolStripMenuItem.Name = "BooklistToolStripMenuItem"
        BooklistToolStripMenuItem.Size = New Size(155, 29)
        BooklistToolStripMenuItem.Text = "booklist"
        ' 
        ' SearchToolStripMenuItem
        ' 
        SearchToolStripMenuItem.Name = "SearchToolStripMenuItem"
        SearchToolStripMenuItem.Size = New Size(155, 29)
        SearchToolStripMenuItem.Text = "search"
        ' 
        ' BookTransactionToolStripMenuItem
        ' 
        BookTransactionToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {BorrowToolStripMenuItem, ReturnToolStripMenuItem, ReserveToolStripMenuItem, MyBooksToolStripMenuItem})
        BookTransactionToolStripMenuItem.Name = "BookTransactionToolStripMenuItem"
        BookTransactionToolStripMenuItem.Size = New Size(155, 29)
        BookTransactionToolStripMenuItem.Text = "book transaction"
        ' 
        ' BorrowToolStripMenuItem
        ' 
        BorrowToolStripMenuItem.BackColor = Color.DarkGoldenrod
        BorrowToolStripMenuItem.Name = "BorrowToolStripMenuItem"
        BorrowToolStripMenuItem.Size = New Size(194, 34)
        BorrowToolStripMenuItem.Text = "borrow"
        ' 
        ' ReturnToolStripMenuItem
        ' 
        ReturnToolStripMenuItem.BackColor = Color.DarkGoldenrod
        ReturnToolStripMenuItem.Name = "ReturnToolStripMenuItem"
        ReturnToolStripMenuItem.Size = New Size(194, 34)
        ReturnToolStripMenuItem.Text = "return"
        ' 
        ' ReserveToolStripMenuItem
        ' 
        ReserveToolStripMenuItem.BackColor = Color.DarkGoldenrod
        ReserveToolStripMenuItem.Name = "ReserveToolStripMenuItem"
        ReserveToolStripMenuItem.Size = New Size(194, 34)
        ReserveToolStripMenuItem.Text = "reserve"
        ' 
        ' MyBooksToolStripMenuItem
        ' 
        MyBooksToolStripMenuItem.BackColor = Color.DarkGoldenrod
        MyBooksToolStripMenuItem.Name = "MyBooksToolStripMenuItem"
        MyBooksToolStripMenuItem.Size = New Size(194, 34)
        MyBooksToolStripMenuItem.Text = "My books"
        ' 
        ' FineCalcToolStripMenuItem
        ' 
        FineCalcToolStripMenuItem.Name = "FineCalcToolStripMenuItem"
        FineCalcToolStripMenuItem.Size = New Size(155, 29)
        FineCalcToolStripMenuItem.Text = "fine calc"
        ' 
        ' ReportsToolStripMenuItem
        ' 
        ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem"
        ReportsToolStripMenuItem.Size = New Size(155, 29)
        ReportsToolStripMenuItem.Text = "reports"
        ' 
        ' AccountToolStripMenuItem
        ' 
        AccountToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ViewAccountToolStripMenuItem, MakeChangesToolStripMenuItem})
        AccountToolStripMenuItem.Name = "AccountToolStripMenuItem"
        AccountToolStripMenuItem.Size = New Size(155, 29)
        AccountToolStripMenuItem.Text = "account"
        ' 
        ' ViewAccountToolStripMenuItem
        ' 
        ViewAccountToolStripMenuItem.Name = "ViewAccountToolStripMenuItem"
        ViewAccountToolStripMenuItem.Size = New Size(227, 34)
        ViewAccountToolStripMenuItem.Text = "view account"
        ' 
        ' MakeChangesToolStripMenuItem
        ' 
        MakeChangesToolStripMenuItem.Name = "MakeChangesToolStripMenuItem"
        MakeChangesToolStripMenuItem.Size = New Size(227, 34)
        MakeChangesToolStripMenuItem.Text = "make changes"
        ' 
        ' LogoutToolStripMenuItem
        ' 
        LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        LogoutToolStripMenuItem.Size = New Size(155, 29)
        LogoutToolStripMenuItem.Text = "logout"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form4"
        Text = "Form4"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents BooklistToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BookTransactionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BorrowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReserveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FineCalcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AccountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SearchToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MyBooksToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewAccountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MakeChangesToolStripMenuItem As ToolStripMenuItem
End Class
