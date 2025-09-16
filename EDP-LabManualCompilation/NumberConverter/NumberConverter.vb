Public Class NumberConverter
    Private Sub buttonCheck_Click(sender As Object, e As EventArgs) Handles buttonCheck.Click
        Try
            Dim input As String = textBoxInput.Text
            Dim placeholder As Int64 = 0

            If Not String.IsNullOrWhiteSpace(input) Then
                If Int64.TryParse(input, placeholder) And placeholder Mod 1 = 0 Then
                    labelResult.Text = "Valid Input Number is: " & placeholder

                ElseIf Double.TryParse(input, placeholder) Then
                    Throw New FormatException(message:="Invalid number, It must be an Integer not a floating number")

                Else
                    Throw New FormatException(message:="Invalid Input, Only Numbers are allowed")

                End If
            Else
                Throw New FormatException(message:="Invalid Input, Empty Field")
            End If

        Catch formatError As FormatException
            labelResult.Text = "ERROR! " & formatError.Message

        Catch overflowError As OverflowException
            labelResult.Text = "Number too large"

        Catch finalException As Exception
            labelResult.Text = "Something went wrong"

        Finally
            MsgBox("Code Finished")

        End Try


    End Sub

End Class