<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NameDisplayer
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
        Me.btnDisplayName = New System.Windows.Forms.Button()
        Me.nameInput = New System.Windows.Forms.TextBox()
        Me.displayName = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnDisplayName
        '
        Me.btnDisplayName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnDisplayName.Location = New System.Drawing.Point(3, 153)
        Me.btnDisplayName.Name = "btnDisplayName"
        Me.btnDisplayName.Size = New System.Drawing.Size(794, 144)
        Me.btnDisplayName.TabIndex = 0
        Me.btnDisplayName.Text = "Display"
        Me.btnDisplayName.UseVisualStyleBackColor = True
        '
        'nameInput
        '
        Me.nameInput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.nameInput.Location = New System.Drawing.Point(3, 3)
        Me.nameInput.Name = "nameInput"
        Me.nameInput.Size = New System.Drawing.Size(794, 20)
        Me.nameInput.TabIndex = 1
        Me.nameInput.Text = "Enter your Name:"
        '
        'displayName
        '
        Me.displayName.AutoSize = True
        Me.displayName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.displayName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.displayName.Location = New System.Drawing.Point(3, 300)
        Me.displayName.MinimumSize = New System.Drawing.Size(150, 30)
        Me.displayName.Name = "displayName"
        Me.displayName.Size = New System.Drawing.Size(794, 150)
        Me.displayName.TabIndex = 2
        Me.displayName.Text = "Your Name: "
        Me.displayName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.nameInput, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.displayName, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnDisplayName, 0, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(800, 450)
        Me.TableLayoutPanel1.TabIndex = 3
        '
        'NameDisplayer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "NameDisplayer"
        Me.Text = "NameDisplayer"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnDisplayName As Button
    Friend WithEvents nameInput As TextBox
    Friend WithEvents displayName As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
End Class
