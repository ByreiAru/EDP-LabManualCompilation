<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GradeCalculator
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
        Me.txtGrade1 = New System.Windows.Forms.TextBox()
        Me.txtGrade2 = New System.Windows.Forms.TextBox()
        Me.txtGrade3 = New System.Windows.Forms.TextBox()
        Me.txtGrade4 = New System.Windows.Forms.TextBox()
        Me.txtGrade5 = New System.Windows.Forms.TextBox()
        Me.btnCalcAverage = New System.Windows.Forms.Button()
        Me.lblAverage = New System.Windows.Forms.Label()
        Me.TLGradeCalc = New System.Windows.Forms.TableLayoutPanel()
        Me.TLGradeCalc.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtGrade1
        '
        Me.txtGrade1.Location = New System.Drawing.Point(3, 33)
        Me.txtGrade1.Name = "txtGrade1"
        Me.txtGrade1.Size = New System.Drawing.Size(100, 20)
        Me.txtGrade1.TabIndex = 0
        '
        'txtGrade2
        '
        Me.txtGrade2.Location = New System.Drawing.Point(3, 59)
        Me.txtGrade2.Name = "txtGrade2"
        Me.txtGrade2.Size = New System.Drawing.Size(100, 20)
        Me.txtGrade2.TabIndex = 1
        '
        'txtGrade3
        '
        Me.txtGrade3.Location = New System.Drawing.Point(3, 85)
        Me.txtGrade3.Name = "txtGrade3"
        Me.txtGrade3.Size = New System.Drawing.Size(100, 20)
        Me.txtGrade3.TabIndex = 2
        '
        'txtGrade4
        '
        Me.txtGrade4.Location = New System.Drawing.Point(3, 111)
        Me.txtGrade4.Name = "txtGrade4"
        Me.txtGrade4.Size = New System.Drawing.Size(100, 20)
        Me.txtGrade4.TabIndex = 3
        '
        'txtGrade5
        '
        Me.txtGrade5.Location = New System.Drawing.Point(3, 137)
        Me.txtGrade5.Name = "txtGrade5"
        Me.txtGrade5.Size = New System.Drawing.Size(100, 20)
        Me.txtGrade5.TabIndex = 4
        '
        'btnCalcAverage
        '
        Me.btnCalcAverage.Location = New System.Drawing.Point(3, 163)
        Me.btnCalcAverage.Name = "btnCalcAverage"
        Me.btnCalcAverage.Size = New System.Drawing.Size(100, 24)
        Me.btnCalcAverage.TabIndex = 5
        Me.btnCalcAverage.Text = "Average"
        Me.btnCalcAverage.UseVisualStyleBackColor = True
        '
        'lblAverage
        '
        Me.lblAverage.AutoSize = True
        Me.lblAverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblAverage.Location = New System.Drawing.Point(3, 190)
        Me.lblAverage.MinimumSize = New System.Drawing.Size(100, 23)
        Me.lblAverage.Name = "lblAverage"
        Me.lblAverage.Size = New System.Drawing.Size(100, 23)
        Me.lblAverage.TabIndex = 6
        Me.lblAverage.Text = "Average is: "
        Me.lblAverage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TLGradeCalc
        '
        Me.TLGradeCalc.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.TLGradeCalc.ColumnCount = 1
        Me.TLGradeCalc.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLGradeCalc.Controls.Add(Me.txtGrade1, 0, 1)
        Me.TLGradeCalc.Controls.Add(Me.lblAverage, 0, 7)
        Me.TLGradeCalc.Controls.Add(Me.txtGrade2, 0, 2)
        Me.TLGradeCalc.Controls.Add(Me.btnCalcAverage, 0, 6)
        Me.TLGradeCalc.Controls.Add(Me.txtGrade3, 0, 3)
        Me.TLGradeCalc.Controls.Add(Me.txtGrade5, 0, 5)
        Me.TLGradeCalc.Controls.Add(Me.txtGrade4, 0, 4)
        Me.TLGradeCalc.Location = New System.Drawing.Point(156, 103)
        Me.TLGradeCalc.Name = "TLGradeCalc"
        Me.TLGradeCalc.RowCount = 8
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.0!))
        Me.TLGradeCalc.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.0!))
        Me.TLGradeCalc.Size = New System.Drawing.Size(200, 218)
        Me.TLGradeCalc.TabIndex = 8
        '
        'GradeCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TLGradeCalc)
        Me.Name = "GradeCalculator"
        Me.Text = "GradeCalculator"
        Me.TLGradeCalc.ResumeLayout(False)
        Me.TLGradeCalc.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents txtGrade1 As TextBox
    Friend WithEvents txtGrade2 As TextBox
    Friend WithEvents txtGrade3 As TextBox
    Friend WithEvents txtGrade4 As TextBox
    Friend WithEvents txtGrade5 As TextBox
    Friend WithEvents btnCalcAverage As Button
    Friend WithEvents lblAverage As Label
    Friend WithEvents TLGradeCalc As TableLayoutPanel
End Class
