Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class ColorChanger
    Private Sub colorPicker_SelectedIndexChanged(sender As Object, e As EventArgs) Handles colorPicker.SelectedIndexChanged
        If colorPicker.SelectedItem.ToString() = "Red" Then
            Me.BackColor = Color.Red
        ElseIf colorPicker.SelectedItem.ToString() = "Orange" Then
            Me.BackColor = Color.Orange
        ElseIf colorPicker.SelectedItem.ToString() = "Yellow" Then
            Me.BackColor = Color.Yellow
        ElseIf colorPicker.SelectedItem.ToString() = "Green" Then
            Me.BackColor = Color.Green
        ElseIf colorPicker.SelectedItem.ToString() = "Blue" Then
            Me.BackColor = Color.Blue
        ElseIf colorPicker.SelectedItem.ToString() = "Violet" Then
            Me.BackColor = Color.Violet
        ElseIf colorPicker.SelectedItem.ToString() = "None" Then
            Me.BackColor = SystemColors.Control
        Else
            Me.BackColor = SystemColors.Control
        End If
    End Sub
End Class