Public Class UnitConverter
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBConversionType.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnConver.Click
        Dim conversionType As String = CBConversionType.SelectedItem.ToString()
        Dim value As Double = TBValueInput.Text
        Select Case conversionType
            Case "Meters to Kilometers"
                lblConverted.Text = value / 1000 & " Kilometers"
            Case "Kilometers to Meters"
                lblConverted.Text = value * 1000 & " Meters"
            Case "Grams to Kilograms"
                lblConverted.Text = value / 1000 & " Kilograms"
            Case "Kilograms to Grams"
                lblConverted.Text = value * 1000 & " Grams"

        End Select
    End Sub

    Private Sub TBValueInput_TextChanged(sender As Object, e As EventArgs) Handles TBValueInput.TextChanged

    End Sub
End Class