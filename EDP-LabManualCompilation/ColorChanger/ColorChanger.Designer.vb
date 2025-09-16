<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ColorChanger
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
        Me.colorPicker = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'colorPicker
        '
        Me.colorPicker.Dock = System.Windows.Forms.DockStyle.Fill
        Me.colorPicker.FormattingEnabled = True
        Me.colorPicker.Items.AddRange(New Object() {"Red", "Orange", "Yellow", "Green", "Blue", "Violet", "None"})
        Me.colorPicker.Location = New System.Drawing.Point(0, 0)
        Me.colorPicker.Name = "colorPicker"
        Me.colorPicker.Size = New System.Drawing.Size(800, 21)
        Me.colorPicker.TabIndex = 0
        Me.colorPicker.Text = "Select Color"
        '
        'ColorChanger
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.colorPicker)
        Me.Name = "ColorChanger"
        Me.Text = "ColorChanger"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents colorPicker As ComboBox
End Class
