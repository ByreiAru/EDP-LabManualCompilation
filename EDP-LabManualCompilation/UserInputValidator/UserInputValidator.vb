Public Class UserInputValidator
    Private Sub buttonCheck_Click(sender As Object, e As EventArgs) Handles buttonCheck.Click

        Try
            Dim age As Integer = Convert.ToInt16(textBoxInput.Text)

            If age < 0 Then
                Throw New ArgumentOutOfRangeException(Nothing, "Invalid Age, It cannot be negative")

            ElseIf age > 130 Then
                Throw New ArgumentOutOfRangeException(Nothing, "Invalid Age, You would be dead by now")

            Else
                labelResult.Text = "Input Valid: your age is " & age

            End If

        Catch valueError As ArgumentOutOfRangeException
            labelResult.Text = "Error: " & valueError.Message

        Catch hasLetter As FormatException
            labelResult.Text = "Invalid Input, input must be an integer numeric"

        Catch otherError As Exception
            labelResult.Text = "Something went wrong"

        Finally
            MsgBox("Code Execution Complete")

        End Try
    End Sub

    Private Sub textBoxInput_TextChanged(sender As Object, e As EventArgs) Handles textBoxInput.TextChanged

    End Sub
End Class