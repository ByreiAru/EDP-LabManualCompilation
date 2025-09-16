<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UnitConverter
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
        Me.CBConversionType = New System.Windows.Forms.ComboBox()
        Me.btnConver = New System.Windows.Forms.Button()
        Me.lblConverted = New System.Windows.Forms.Label()
        Me.TBValueInput = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'CBConversionType
        '
        Me.CBConversionType.FormattingEnabled = True
        Me.CBConversionType.Items.AddRange(New Object() {"Meters to Kilometers", "Kilometers to Meters", "Grams to Kilograms", "Kilograms to Grams"})
        Me.CBConversionType.Location = New System.Drawing.Point(263, 190)
        Me.CBConversionType.Name = "CBConversionType"
        Me.CBConversionType.Size = New System.Drawing.Size(121, 21)
        Me.CBConversionType.TabIndex = 0
        '
        'btnConver
        '
        Me.btnConver.Location = New System.Drawing.Point(263, 231)
        Me.btnConver.Name = "btnConver"
        Me.btnConver.Size = New System.Drawing.Size(75, 23)
        Me.btnConver.TabIndex = 1
        Me.btnConver.Text = "Convert"
        Me.btnConver.UseVisualStyleBackColor = True
        '
        'lblConverted
        '
        Me.lblConverted.AutoSize = True
        Me.lblConverted.Location = New System.Drawing.Point(263, 276)
        Me.lblConverted.Name = "lblConverted"
        Me.lblConverted.Size = New System.Drawing.Size(37, 13)
        Me.lblConverted.TabIndex = 2
        Me.lblConverted.Text = "Result"
        '
        'TBValueInput
        '
        Me.TBValueInput.Location = New System.Drawing.Point(263, 146)
        Me.TBValueInput.Name = "TBValueInput"
        Me.TBValueInput.Size = New System.Drawing.Size(100, 20)
        Me.TBValueInput.TabIndex = 3
        '
        'UnitConverter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TBValueInput)
        Me.Controls.Add(Me.lblConverted)
        Me.Controls.Add(Me.btnConver)
        Me.Controls.Add(Me.CBConversionType)
        Me.Name = "UnitConverter"
        Me.Text = "UnitConverter"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CBConversionType As ComboBox
    Friend WithEvents btnConver As Button
    Friend WithEvents lblConverted As Label
    Friend WithEvents TBValueInput As TextBox
End Class
