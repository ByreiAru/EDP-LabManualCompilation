<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TemperatureConverter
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
        Me.rbFahrenheit = New System.Windows.Forms.RadioButton()
        Me.btnConvert = New System.Windows.Forms.Button()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.rbCelsius = New System.Windows.Forms.RadioButton()
        Me.txtTemperature = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'rbFahrenheit
        '
        Me.rbFahrenheit.AutoSize = True
        Me.rbFahrenheit.Location = New System.Drawing.Point(350, 190)
        Me.rbFahrenheit.Name = "rbFahrenheit"
        Me.rbFahrenheit.Size = New System.Drawing.Size(69, 17)
        Me.rbFahrenheit.TabIndex = 9
        Me.rbFahrenheit.TabStop = True
        Me.rbFahrenheit.Text = "Farenheit"
        Me.rbFahrenheit.UseVisualStyleBackColor = True
        '
        'btnConvert
        '
        Me.btnConvert.Location = New System.Drawing.Point(350, 229)
        Me.btnConvert.Name = "btnConvert"
        Me.btnConvert.Size = New System.Drawing.Size(75, 23)
        Me.btnConvert.TabIndex = 8
        Me.btnConvert.Text = "Convert"
        Me.btnConvert.UseVisualStyleBackColor = True
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblResult.Location = New System.Drawing.Point(350, 282)
        Me.lblResult.MinimumSize = New System.Drawing.Size(80, 40)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(80, 40)
        Me.lblResult.TabIndex = 7
        Me.lblResult.Text = "Result"
        Me.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'rbCelsius
        '
        Me.rbCelsius.AutoSize = True
        Me.rbCelsius.Location = New System.Drawing.Point(350, 167)
        Me.rbCelsius.Name = "rbCelsius"
        Me.rbCelsius.Size = New System.Drawing.Size(58, 17)
        Me.rbCelsius.TabIndex = 6
        Me.rbCelsius.TabStop = True
        Me.rbCelsius.Text = "Celsius"
        Me.rbCelsius.UseVisualStyleBackColor = True
        '
        'txtTemperature
        '
        Me.txtTemperature.Location = New System.Drawing.Point(350, 128)
        Me.txtTemperature.Name = "txtTemperature"
        Me.txtTemperature.Size = New System.Drawing.Size(100, 20)
        Me.txtTemperature.TabIndex = 5
        '
        'TemperatureConverter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.rbFahrenheit)
        Me.Controls.Add(Me.btnConvert)
        Me.Controls.Add(Me.lblResult)
        Me.Controls.Add(Me.rbCelsius)
        Me.Controls.Add(Me.txtTemperature)
        Me.Name = "TemperatureConverter"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents rbFahrenheit As RadioButton
    Friend WithEvents btnConvert As Button
    Friend WithEvents lblResult As Label
    Friend WithEvents rbCelsius As RadioButton
    Friend WithEvents txtTemperature As TextBox
End Class
