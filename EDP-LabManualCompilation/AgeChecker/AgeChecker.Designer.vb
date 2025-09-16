<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AgeChecker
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
        Me.calculateAge = New System.Windows.Forms.Button()
        Me.displayAge = New System.Windows.Forms.Label()
        Me.selectBirthDate = New System.Windows.Forms.DateTimePicker()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'calculateAge
        '
        Me.calculateAge.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.calculateAge.Location = New System.Drawing.Point(3, 153)
        Me.calculateAge.Name = "calculateAge"
        Me.calculateAge.Size = New System.Drawing.Size(794, 144)
        Me.calculateAge.TabIndex = 5
        Me.calculateAge.Text = "Calculate"
        Me.calculateAge.UseVisualStyleBackColor = True
        '
        'displayAge
        '
        Me.displayAge.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.displayAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.displayAge.Location = New System.Drawing.Point(3, 300)
        Me.displayAge.MinimumSize = New System.Drawing.Size(50, 30)
        Me.displayAge.Name = "displayAge"
        Me.displayAge.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.displayAge.Size = New System.Drawing.Size(794, 150)
        Me.displayAge.TabIndex = 4
        Me.displayAge.Text = "Result "
        Me.displayAge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'selectBirthDate
        '
        Me.selectBirthDate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.selectBirthDate.Location = New System.Drawing.Point(3, 65)
        Me.selectBirthDate.Name = "selectBirthDate"
        Me.selectBirthDate.Size = New System.Drawing.Size(794, 20)
        Me.selectBirthDate.TabIndex = 3
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.calculateAge, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.displayAge, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.selectBirthDate, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(800, 450)
        Me.TableLayoutPanel1.TabIndex = 6
        '
        'AgeChecker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "AgeChecker"
        Me.Text = "AgeChecker"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents calculateAge As Button
    Friend WithEvents displayAge As Label
    Friend WithEvents selectBirthDate As DateTimePicker
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
End Class
