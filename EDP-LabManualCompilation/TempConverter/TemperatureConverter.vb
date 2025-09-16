Public Class TemperatureConverter
    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim temperature As Double = Convert.ToDouble(txtTemperature.Text)
        If rbCelsius.Checked Then
            Dim result As Double = (temperature * 9 / 5) + 32
            lblResult.Text = "Result: " & result.ToString() & " °F"
        ElseIf rbFahrenheit.Checked Then
            Dim result As Double = (temperature - 32) * 5 / 9
            lblResult.Text = "Result: " & result.ToString() & " °C"
        Else
            lblResult.Text = "Please select a conversion option."
        End If

    End Sub

    Private Sub lblResult_Click(sender As Object, e As EventArgs) Handles lblResult.Click

    End Sub

    Private Sub rbFahrenheit_CheckedChanged(sender As Object, e As EventArgs) Handles rbFahrenheit.CheckedChanged

    End Sub

    Private Sub rbCelsius_CheckedChanged(sender As Object, e As EventArgs) Handles rbCelsius.CheckedChanged

    End Sub

    Private Sub txtTemperature_TextChanged(sender As Object, e As EventArgs) Handles txtTemperature.TextChanged

    End Sub

    Private Sub TemperatureConverter_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class