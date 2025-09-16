<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StudentEnrollmentSystem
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
        Me.TBStudentName = New System.Windows.Forms.TextBox()
        Me.TBCourse = New System.Windows.Forms.TextBox()
        Me.TBYear = New System.Windows.Forms.TextBox()
        Me.Student_List = New System.Windows.Forms.ListBox()
        Me.EnrollmentSystemPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.btnAddRemove = New System.Windows.Forms.Button()
        Me.EnrollmentSystemPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'TBStudentName
        '
        Me.TBStudentName.Location = New System.Drawing.Point(3, 3)
        Me.TBStudentName.Name = "TBStudentName"
        Me.TBStudentName.Size = New System.Drawing.Size(99, 20)
        Me.TBStudentName.TabIndex = 0
        Me.TBStudentName.Text = "Student Name:"
        '
        'TBCourse
        '
        Me.TBCourse.Location = New System.Drawing.Point(3, 41)
        Me.TBCourse.Name = "TBCourse"
        Me.TBCourse.Size = New System.Drawing.Size(99, 20)
        Me.TBCourse.TabIndex = 1
        Me.TBCourse.Text = "Course:"
        '
        'TBYear
        '
        Me.TBYear.Location = New System.Drawing.Point(3, 79)
        Me.TBYear.Name = "TBYear"
        Me.TBYear.Size = New System.Drawing.Size(99, 20)
        Me.TBYear.TabIndex = 2
        Me.TBYear.Text = "Year:"
        '
        'Student_List
        '
        Me.Student_List.FormattingEnabled = True
        Me.Student_List.Location = New System.Drawing.Point(108, 3)
        Me.Student_List.Name = "Student_List"
        Me.EnrollmentSystemPanel.SetRowSpan(Me.Student_List, 4)
        Me.Student_List.Size = New System.Drawing.Size(152, 147)
        Me.Student_List.TabIndex = 4
        '
        'EnrollmentSystemPanel
        '
        Me.EnrollmentSystemPanel.ColumnCount = 2
        Me.EnrollmentSystemPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.EnrollmentSystemPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.EnrollmentSystemPanel.Controls.Add(Me.TBStudentName, 0, 0)
        Me.EnrollmentSystemPanel.Controls.Add(Me.TBCourse, 0, 1)
        Me.EnrollmentSystemPanel.Controls.Add(Me.TBYear, 0, 2)
        Me.EnrollmentSystemPanel.Controls.Add(Me.btnAddRemove, 0, 3)
        Me.EnrollmentSystemPanel.Controls.Add(Me.Student_List, 1, 0)
        Me.EnrollmentSystemPanel.Location = New System.Drawing.Point(221, 62)
        Me.EnrollmentSystemPanel.Name = "EnrollmentSystemPanel"
        Me.EnrollmentSystemPanel.RowCount = 4
        Me.EnrollmentSystemPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.EnrollmentSystemPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.EnrollmentSystemPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.EnrollmentSystemPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.EnrollmentSystemPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.EnrollmentSystemPanel.Size = New System.Drawing.Size(263, 155)
        Me.EnrollmentSystemPanel.TabIndex = 5
        '
        'btnAddRemove
        '
        Me.btnAddRemove.Location = New System.Drawing.Point(3, 117)
        Me.btnAddRemove.Name = "btnAddRemove"
        Me.btnAddRemove.Size = New System.Drawing.Size(99, 19)
        Me.btnAddRemove.TabIndex = 3
        Me.btnAddRemove.Text = "Add / Remove"
        Me.btnAddRemove.UseVisualStyleBackColor = True
        '
        'StudentEnrollmentSystem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.EnrollmentSystemPanel)
        Me.Name = "StudentEnrollmentSystem"
        Me.Text = "StudentEnrollmentSystem"
        Me.EnrollmentSystemPanel.ResumeLayout(False)
        Me.EnrollmentSystemPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TBStudentName As TextBox
    Friend WithEvents TBCourse As TextBox
    Friend WithEvents TBYear As TextBox
    Friend WithEvents Student_List As ListBox
    Friend WithEvents EnrollmentSystemPanel As TableLayoutPanel
    Friend WithEvents btnAddRemove As Button
End Class
