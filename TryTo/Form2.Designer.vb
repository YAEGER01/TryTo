<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Label1 = New Label()
        DataGridViewMeals = New DataGridView()
        btnSortByName = New Button()
        btnSortByDynamicRank = New Button()
        btnCloseForm2 = New Button()
        Label2 = New Label()
        CType(DataGridViewMeals, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Black", 10F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(32, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(418, 19)
        Label1.TabIndex = 0
        Label1.Text = "RANKINGS OF THE MOST BOUGHT MEALS ON YOUCHEWS"
        ' 
        ' DataGridViewMeals
        ' 
        DataGridViewMeals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewMeals.Location = New Point(12, 39)
        DataGridViewMeals.Name = "DataGridViewMeals"
        DataGridViewMeals.Size = New Size(461, 272)
        DataGridViewMeals.TabIndex = 1
        ' 
        ' btnSortByName
        ' 
        btnSortByName.Location = New Point(73, 317)
        btnSortByName.Name = "btnSortByName"
        btnSortByName.Size = New Size(75, 23)
        btnSortByName.TabIndex = 2
        btnSortByName.Text = "Alphabetical"
        btnSortByName.UseVisualStyleBackColor = True
        ' 
        ' btnSortByDynamicRank
        ' 
        btnSortByDynamicRank.Location = New Point(154, 317)
        btnSortByDynamicRank.Name = "btnSortByDynamicRank"
        btnSortByDynamicRank.Size = New Size(75, 23)
        btnSortByDynamicRank.TabIndex = 4
        btnSortByDynamicRank.Text = "Rankings"
        btnSortByDynamicRank.UseVisualStyleBackColor = True
        ' 
        ' btnCloseForm2
        ' 
        btnCloseForm2.Location = New Point(386, 317)
        btnCloseForm2.Name = "btnCloseForm2"
        btnCloseForm2.Size = New Size(75, 23)
        btnCloseForm2.TabIndex = 5
        btnCloseForm2.Text = "Close"
        btnCloseForm2.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Location = New Point(23, 321)
        Label2.Name = "Label2"
        Label2.Size = New Size(44, 15)
        Label2.TabIndex = 6
        Label2.Text = "Sort By"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(486, 347)
        Controls.Add(Label2)
        Controls.Add(btnCloseForm2)
        Controls.Add(btnSortByDynamicRank)
        Controls.Add(btnSortByName)
        Controls.Add(DataGridViewMeals)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "YouChews Meal Ranking"
        CType(DataGridViewMeals, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridViewMeals As DataGridView
    Friend WithEvents btnSortByName As Button
    Friend WithEvents btnSortByDynamicRank As Button
    Friend WithEvents btnCloseForm2 As Button
    Friend WithEvents Label2 As Label
End Class
