<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form15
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form15))
        ButtonCommitChanges = New Button()
        TextBoxFullName = New TextBox()
        TextBoxAge = New TextBox()
        TextBoxRegNo = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' ButtonCommitChanges
        ' 
        ButtonCommitChanges.Location = New Point(292, 272)
        ButtonCommitChanges.Name = "ButtonCommitChanges"
        ButtonCommitChanges.Size = New Size(179, 34)
        ButtonCommitChanges.TabIndex = 0
        ButtonCommitChanges.Text = "Commit Changes"
        ButtonCommitChanges.UseVisualStyleBackColor = True
        ' 
        ' TextBoxFullName
        ' 
        TextBoxFullName.Location = New Point(374, 75)
        TextBoxFullName.Name = "TextBoxFullName"
        TextBoxFullName.Size = New Size(150, 31)
        TextBoxFullName.TabIndex = 1
        ' 
        ' TextBoxAge
        ' 
        TextBoxAge.Location = New Point(374, 139)
        TextBoxAge.Name = "TextBoxAge"
        TextBoxAge.Size = New Size(150, 31)
        TextBoxAge.TabIndex = 2
        ' 
        ' TextBoxRegNo
        ' 
        TextBoxRegNo.Location = New Point(374, 198)
        TextBoxRegNo.Name = "TextBoxRegNo"
        TextBoxRegNo.Size = New Size(150, 31)
        TextBoxRegNo.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(236, 81)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 25)
        Label1.TabIndex = 4
        Label1.Text = "Full Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(236, 142)
        Label2.Name = "Label2"
        Label2.Size = New Size(48, 25)
        Label2.TabIndex = 5
        Label2.Text = "Age:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(236, 201)
        Label3.Name = "Label3"
        Label3.Size = New Size(74, 25)
        Label3.TabIndex = 6
        Label3.Text = "Reg.No:"
        ' 
        ' Form15
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TextBoxRegNo)
        Controls.Add(TextBoxAge)
        Controls.Add(TextBoxFullName)
        Controls.Add(ButtonCommitChanges)
        Name = "Form15"
        Text = "Form15"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ButtonCommitChanges As Button
    Friend WithEvents TextBoxFullName As TextBox
    Friend WithEvents TextBoxAge As TextBox
    Friend WithEvents TextBoxRegNo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
