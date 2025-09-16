<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmployeeManagementSystem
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
        Me.TBEmployeeName = New System.Windows.Forms.TextBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.Employee_List = New System.Windows.Forms.ListBox()
        Me.TBPosition = New System.Windows.Forms.TextBox()
        Me.TBSalary = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDel = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TBEmployeeName
        '
        Me.TBEmployeeName.Location = New System.Drawing.Point(3, 3)
        Me.TBEmployeeName.Name = "TBEmployeeName"
        Me.TBEmployeeName.Size = New System.Drawing.Size(169, 20)
        Me.TBEmployeeName.TabIndex = 0
        Me.TBEmployeeName.Text = "Employee Name:"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(178, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'Employee_List
        '
        Me.Employee_List.FormattingEnabled = True
        Me.Employee_List.Location = New System.Drawing.Point(3, 93)
        Me.Employee_List.Name = "Employee_List"
        Me.Employee_List.Size = New System.Drawing.Size(169, 251)
        Me.Employee_List.TabIndex = 2
        '
        'TBPosition
        '
        Me.TBPosition.Location = New System.Drawing.Point(3, 33)
        Me.TBPosition.Name = "TBPosition"
        Me.TBPosition.Size = New System.Drawing.Size(169, 20)
        Me.TBPosition.TabIndex = 3
        Me.TBPosition.Text = "Position:"
        '
        'TBSalary
        '
        Me.TBSalary.Location = New System.Drawing.Point(3, 63)
        Me.TBSalary.Name = "TBSalary"
        Me.TBSalary.Size = New System.Drawing.Size(169, 20)
        Me.TBSalary.TabIndex = 4
        Me.TBSalary.Text = "Salary:"
        Me.TBSalary.UseWaitCursor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnEdit, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Employee_List, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnDel, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TBEmployeeName, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TBPosition, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnAdd, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TBSalary, 0, 2)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(26, 12)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 4
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(350, 350)
        Me.TableLayoutPanel1.TabIndex = 5
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(178, 63)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(75, 23)
        Me.btnEdit.TabIndex = 6
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnDel
        '
        Me.btnDel.Location = New System.Drawing.Point(178, 33)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.Size = New System.Drawing.Size(75, 23)
        Me.btnDel.TabIndex = 5
        Me.btnDel.Text = "Delete"
        Me.btnDel.UseVisualStyleBackColor = True
        '
        'EmployeeManagementSystem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "EmployeeManagementSystem"
        Me.Text = "EmployeeManagementSystem"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TBEmployeeName As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents Employee_List As ListBox
    Friend WithEvents TBPosition As TextBox
    Friend WithEvents TBSalary As TextBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDel As Button
End Class
