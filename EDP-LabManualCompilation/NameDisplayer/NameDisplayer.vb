Public Class NameDisplayer
    'GET AND DISPLAY NAME
    Private Sub btnDisplayName_Click(sender As Object, e As EventArgs) Handles btnDisplayName.Click

        If nameInput.Text = "" Then
            MessageBox.Show("Please enter your name.", "Input Error", MessageBoxButtons.OK)
            Return
        Else
            Dim name As String = nameInput.Text
            For index As Integer = 0 To name.Length - 1
                If IsNumeric(name(index)) Then
                    MessageBox.Show("Name cannot contain numbers.", "Input Error", MessageBoxButtons.OK)
                    Exit Sub
                End If
            Next

            displayName.Text = name
        End If

    End Sub

    'ADD REMOVE TEXT GUIDE
    Private Sub nameInput_Enter(sender As Object, e As EventArgs) Handles nameInput.Enter
        If nameInput.Text = "Enter your Name:" Then
            nameInput.Text = ""
            nameInput.ForeColor = Color.Black
        End If
    End Sub

    Private Sub nameInput_Leave(sender As Object, e As EventArgs) Handles nameInput.Leave
        If nameInput.Text = "" Then
            nameInput.Text = "Enter your Name:"
            nameInput.ForeColor = Color.Gray
        End If
    End Sub

End Class