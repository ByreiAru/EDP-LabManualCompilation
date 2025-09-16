<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TrafficLightSimulator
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
        Me.btnRed = New System.Windows.Forms.Button()
        Me.btnYellow = New System.Windows.Forms.Button()
        Me.btnGreen = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.lblYellow = New System.Windows.Forms.Label()
        Me.lblRed = New System.Windows.Forms.Label()
        Me.lblGreen = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnRed
        '
        Me.btnRed.Location = New System.Drawing.Point(3, 3)
        Me.btnRed.Name = "btnRed"
        Me.btnRed.Size = New System.Drawing.Size(74, 23)
        Me.btnRed.TabIndex = 0
        Me.btnRed.Text = "Red"
        Me.btnRed.UseVisualStyleBackColor = True
        '
        'btnYellow
        '
        Me.btnYellow.Location = New System.Drawing.Point(3, 36)
        Me.btnYellow.Name = "btnYellow"
        Me.btnYellow.Size = New System.Drawing.Size(74, 23)
        Me.btnYellow.TabIndex = 1
        Me.btnYellow.Text = "Yellow"
        Me.btnYellow.UseVisualStyleBackColor = True
        '
        'btnGreen
        '
        Me.btnGreen.Location = New System.Drawing.Point(3, 69)
        Me.btnGreen.Name = "btnGreen"
        Me.btnGreen.Size = New System.Drawing.Size(74, 23)
        Me.btnGreen.TabIndex = 2
        Me.btnGreen.Text = "Green"
        Me.btnGreen.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.lblYellow, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnRed, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnGreen, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnYellow, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.lblRed, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lblGreen, 1, 2)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(213, 100)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(200, 100)
        Me.TableLayoutPanel1.TabIndex = 3
        '
        'lblYellow
        '
        Me.lblYellow.AutoSize = True
        Me.lblYellow.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.lblYellow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblYellow.Location = New System.Drawing.Point(83, 33)
        Me.lblYellow.MinimumSize = New System.Drawing.Size(100, 30)
        Me.lblYellow.Name = "lblYellow"
        Me.lblYellow.Size = New System.Drawing.Size(100, 30)
        Me.lblYellow.TabIndex = 4
        '
        'lblRed
        '
        Me.lblRed.AutoSize = True
        Me.lblRed.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.lblRed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblRed.Location = New System.Drawing.Point(83, 0)
        Me.lblRed.MinimumSize = New System.Drawing.Size(100, 30)
        Me.lblRed.Name = "lblRed"
        Me.lblRed.Size = New System.Drawing.Size(100, 30)
        Me.lblRed.TabIndex = 3
        '
        'lblGreen
        '
        Me.lblGreen.AutoSize = True
        Me.lblGreen.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.lblGreen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblGreen.Location = New System.Drawing.Point(83, 66)
        Me.lblGreen.MinimumSize = New System.Drawing.Size(100, 30)
        Me.lblGreen.Name = "lblGreen"
        Me.lblGreen.Size = New System.Drawing.Size(100, 30)
        Me.lblGreen.TabIndex = 5
        '
        'TrafficLightSimulator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(806, 464)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "TrafficLightSimulator"
        Me.Text = "TrafficLightSimulator"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnRed As Button
    Friend WithEvents btnYellow As Button
    Friend WithEvents btnGreen As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents lblGreen As Label
    Friend WithEvents lblYellow As Label
    Friend WithEvents lblRed As Label
End Class
