Public Class LogInSystem
    Dim dataBase(,) As String = {
            {"Ascend", "12345678"},
            {"Ash", "AshLagingAbsent"},
            {"Lester", "123456789"},
            {"Kirby", "12345"}
    }

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Try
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
                Throw New FormatException(message:="Invalid Input, Empty Field")
            End If

        Catch formatException As FormatException
            lblStatus.Text = formatException.Message

        Catch exception As Exception
            lblStatus.Text = "Something went wrong"

        End Try



    End Sub
End Class