Public Class GradeCalculator
    Private Sub btnCalcAverage_Click(sender As Object, e As EventArgs) Handles btnCalcAverage.Click
        Dim grade1 As Double = txtGrade1.Text
        Dim grade2 As Double = txtGrade5.Text
        Dim grade3 As Double = txtGrade4.Text
        Dim grade4 As Double = txtGrade3.Text
        Dim grade5 As Double = txtGrade2.Text

        Dim average As Double = (grade1 + grade2 + grade3 + grade4 + grade5) / 5
        lblAverage.Text = average

    End Sub

    Private Sub GradeCalculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtGrade1_TextChanged(sender As Object, e As EventArgs) Handles txtGrade1.TextChanged

    End Sub
End Class