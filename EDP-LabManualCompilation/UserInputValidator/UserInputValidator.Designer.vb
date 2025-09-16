<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserInputValidator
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
        Me.textBoxInput = New System.Windows.Forms.TextBox()
        Me.buttonCheck = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.labelResult = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'textBoxInput
        '
        Me.textBoxInput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.textBoxInput.Location = New System.Drawing.Point(3, 3)
        Me.textBoxInput.Name = "textBoxInput"
        Me.textBoxInput.Size = New System.Drawing.Size(94, 20)
        Me.textBoxInput.TabIndex = 0
        '
        'buttonCheck
        '
        Me.buttonCheck.Location = New System.Drawing.Point(103, 3)
        Me.buttonCheck.Name = "buttonCheck"
        Me.buttonCheck.Size = New System.Drawing.Size(94, 23)
        Me.buttonCheck.TabIndex = 1
        Me.buttonCheck.Text = "Check"
        Me.buttonCheck.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.textBoxInput, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.buttonCheck, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.labelResult, 0, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(286, 165)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(200, 100)
        Me.TableLayoutPanel1.TabIndex = 2
        '
        'labelResult
        '
        Me.labelResult.AutoSize = True
        Me.labelResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TableLayoutPanel1.SetColumnSpan(Me.labelResult, 2)
        Me.labelResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.labelResult.Location = New System.Drawing.Point(3, 50)
        Me.labelResult.Name = "labelResult"
        Me.labelResult.Size = New System.Drawing.Size(194, 50)
        Me.labelResult.TabIndex = 2
        Me.labelResult.Text = "RESULT..."
        Me.labelResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'UserInputValidator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "UserInputValidator"
        Me.Text = "UserInputValidator"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents textBoxInput As TextBox
    Friend WithEvents buttonCheck As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents labelResult As Label
End Class
