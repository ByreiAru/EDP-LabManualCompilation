Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class AgeChecker
    Private Sub calculateAge_Click(sender As Object, e As EventArgs) Handles calculateAge.Click
        Dim birthDate As DateTime = selectBirthDate.Value
        Dim currentDate As DateTime = DateTime.Now

        Dim age As Integer = currentDate.Year - birthDate.Year

        If currentDate < birthDate.AddYears(age) Then
            age -= 1
        End If

        displayAge.Text = age
        If age < 0 Then
            displayAge.Text = "Invalid BirthDate"
        End If
    End Sub

End Class