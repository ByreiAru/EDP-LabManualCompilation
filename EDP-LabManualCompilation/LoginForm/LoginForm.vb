Public Class LoginForm

    Dim dataBase(,) As String = {
            {"Ascend", "12345678"},
            {"Ash", "AshLagingAbsent"}
    }

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim email As String = inputUsername.Text
        Dim password As String = inputPassword.Text
        Dim isValidUser As Boolean = False

        If email <> "" And password <> "" Then
            For i As Integer = 0 To dataBase.GetLength(0) - 1
                If dataBase(i, 0) = email And dataBase(i, 1) = password Then
                    isValidUser = True
                    Exit For
                End If
            Next

            If isValidUser Then
                lblStatus.Text = "You have successfully logged in!! "
            Else
                lblStatus.Text = "Invalid email or password"
            End If
        Else
            lblStatus.Text = "Invalid Input"
        End If

    End Sub


End Class