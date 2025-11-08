<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Button1 = New Button()
        Label1 = New Label()
        btnCloseForm1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Label2 = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI Black", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button1.Location = New Point(158, 344)
        Button1.Name = "Button1"
        Button1.Size = New Size(111, 31)
        Button1.TabIndex = 0
        Button1.Text = "LET'S CHEWS"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Black", 40F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = SystemColors.MenuText
        Label1.Location = New Point(66, 47)
        Label1.Name = "Label1"
        Label1.Size = New Size(299, 72)
        Label1.TabIndex = 1
        Label1.Text = "YouChews"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnCloseForm1
        ' 
        btnCloseForm1.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnCloseForm1.Location = New Point(176, 409)
        btnCloseForm1.Name = "btnCloseForm1"
        btnCloseForm1.Size = New Size(71, 29)
        btnCloseForm1.TabIndex = 2
        btnCloseForm1.Text = "Close"
        btnCloseForm1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(125, 210)
        Button2.Name = "Button2"
        Button2.Size = New Size(185, 33)
        Button2.TabIndex = 3
        Button2.Text = "Login"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(125, 249)
        Button3.Name = "Button3"
        Button3.Size = New Size(185, 33)
        Button3.TabIndex = 4
        Button3.Text = "Signup"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Black", 10F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(268, 58)
        Label2.Name = "Label2"
        Label2.Size = New Size(97, 19)
        Label2.TabIndex = 5
        Label2.Text = "Ikaw Bahala"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI Black", 10F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(55, 322)
        Label3.Name = "Label3"
        Label3.Size = New Size(324, 19)
        Label3.TabIndex = 6
        Label3.Text = "Check out the rankings of the meals on site!!!"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(434, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(btnCloseForm1)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Name = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCloseForm1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label

End Class
