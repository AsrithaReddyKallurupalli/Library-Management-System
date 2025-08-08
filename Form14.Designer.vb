<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form14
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form14))
        lblName = New Label()
        lblNameValue = New Label()
        lblAge = New Label()
        lblAgeValue = New Label()
        lblUsername = New Label()
        lblUsernameValue = New Label()
        lblRegNo = New Label()
        lblRegNoValue = New Label()
        SuspendLayout()
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(233, 97)
        lblName.Name = "lblName"
        lblName.Size = New Size(63, 25)
        lblName.TabIndex = 0
        lblName.Text = "Name:" & vbLf
        ' 
        ' lblNameValue
        ' 
        lblNameValue.AutoSize = True
        lblNameValue.Location = New Point(420, 97)
        lblNameValue.Name = "lblNameValue"
        lblNameValue.Size = New Size(0, 25)
        lblNameValue.TabIndex = 1
        ' 
        ' lblAge
        ' 
        lblAge.AutoSize = True
        lblAge.Location = New Point(233, 152)
        lblAge.Name = "lblAge"
        lblAge.Size = New Size(48, 25)
        lblAge.TabIndex = 2
        lblAge.Text = "Age:"
        ' 
        ' lblAgeValue
        ' 
        lblAgeValue.AutoSize = True
        lblAgeValue.Location = New Point(420, 152)
        lblAgeValue.Name = "lblAgeValue"
        lblAgeValue.Size = New Size(0, 25)
        lblAgeValue.TabIndex = 3
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(233, 203)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(95, 25)
        lblUsername.TabIndex = 4
        lblUsername.Text = "Username:"
        ' 
        ' lblUsernameValue
        ' 
        lblUsernameValue.AutoSize = True
        lblUsernameValue.Location = New Point(420, 203)
        lblUsernameValue.Name = "lblUsernameValue"
        lblUsernameValue.Size = New Size(0, 25)
        lblUsernameValue.TabIndex = 5
        ' 
        ' lblRegNo
        ' 
        lblRegNo.AutoSize = True
        lblRegNo.Location = New Point(233, 255)
        lblRegNo.Name = "lblRegNo"
        lblRegNo.Size = New Size(139, 25)
        lblRegNo.TabIndex = 6
        lblRegNo.Text = "Registration No:" & vbLf
        ' 
        ' lblRegNoValue
        ' 
        lblRegNoValue.AutoSize = True
        lblRegNoValue.Location = New Point(420, 264)
        lblRegNoValue.Name = "lblRegNoValue"
        lblRegNoValue.Size = New Size(0, 25)
        lblRegNoValue.TabIndex = 7
        ' 
        ' Form14
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(lblRegNoValue)
        Controls.Add(lblRegNo)
        Controls.Add(lblUsernameValue)
        Controls.Add(lblUsername)
        Controls.Add(lblAgeValue)
        Controls.Add(lblAge)
        Controls.Add(lblNameValue)
        Controls.Add(lblName)
        Name = "Form14"
        Text = "Form14"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As Label
    Friend WithEvents lblNameValue As Label
    Friend WithEvents lblAge As Label
    Friend WithEvents lblAgeValue As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblUsernameValue As Label
    Friend WithEvents lblRegNo As Label
    Friend WithEvents lblRegNoValue As Label
End Class
