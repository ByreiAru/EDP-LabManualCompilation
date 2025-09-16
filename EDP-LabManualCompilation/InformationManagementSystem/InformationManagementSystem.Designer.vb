<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InformationManagementSystem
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
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.TBItem = New System.Windows.Forms.TextBox()
        Me.lblValue = New System.Windows.Forms.Label()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.TBQuantity = New System.Windows.Forms.TextBox()
        Me.TBPrice = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Item_List = New System.Windows.Forms.ListBox()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(3, 44)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(70, 23)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'TBItem
        '
        Me.TBItem.Location = New System.Drawing.Point(3, 3)
        Me.TBItem.Name = "TBItem"
        Me.TBItem.Size = New System.Drawing.Size(70, 20)
        Me.TBItem.TabIndex = 2
        Me.TBItem.Text = "Item:"
        '
        'lblValue
        '
        Me.lblValue.AutoSize = True
        Me.lblValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblValue.Location = New System.Drawing.Point(155, 82)
        Me.lblValue.MinimumSize = New System.Drawing.Size(70, 30)
        Me.lblValue.Name = "lblValue"
        Me.lblValue.Size = New System.Drawing.Size(70, 30)
        Me.lblValue.TabIndex = 3
        Me.lblValue.Text = "Value:"
        Me.lblValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(79, 44)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(70, 23)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(155, 44)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(72, 23)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'TBQuantity
        '
        Me.TBQuantity.Location = New System.Drawing.Point(79, 3)
        Me.TBQuantity.Name = "TBQuantity"
        Me.TBQuantity.Size = New System.Drawing.Size(70, 20)
        Me.TBQuantity.TabIndex = 4
        Me.TBQuantity.Text = "Quantity:"
        '
        'TBPrice
        '
        Me.TBPrice.Location = New System.Drawing.Point(155, 3)
        Me.TBPrice.Name = "TBPrice"
        Me.TBPrice.Size = New System.Drawing.Size(72, 20)
        Me.TBPrice.TabIndex = 5
        Me.TBPrice.Text = "Price:"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 3
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel2.Controls.Add(Me.btnDelete, 2, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.btnEdit, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.btnAdd, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TBItem, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TBPrice, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TBQuantity, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.lblValue, 2, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.Item_List, 0, 2)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(104, 81)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 4
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(230, 167)
        Me.TableLayoutPanel2.TabIndex = 6
        '
        'Item_List
        '
        Me.TableLayoutPanel2.SetColumnSpan(Me.Item_List, 2)
        Me.Item_List.FormattingEnabled = True
        Me.Item_List.Location = New System.Drawing.Point(3, 85)
        Me.Item_List.Name = "Item_List"
        Me.TableLayoutPanel2.SetRowSpan(Me.Item_List, 2)
        Me.Item_List.Size = New System.Drawing.Size(146, 69)
        Me.Item_List.TabIndex = 6
        '
        'InformationManagementSystem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Name = "InformationManagementSystem"
        Me.Text = "InformationManagementSystem"
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblValue As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents TBQuantity As TextBox
    Friend WithEvents TBPrice As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Item_List As ListBox
    Friend WithEvents TBItem As TextBox
End Class
