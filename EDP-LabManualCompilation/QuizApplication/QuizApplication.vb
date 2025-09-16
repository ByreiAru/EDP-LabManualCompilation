Public Class QuizApplication

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim score As Integer = 0

        score += If(RBQ1C.Checked, 1, 0)
        Question1.BackColor = If(RBQ1C.Checked, Color.LightGreen, Color.Orange)

        score += If(RBQ2A.Checked, 1, 0)
        Question2.BackColor = If(RBQ2A.Checked, Color.LightGreen, Color.Orange)

        score += If(RBQ3A.Checked, 1, 0)
        Question3.BackColor = If(RBQ3A.Checked, Color.LightGreen, Color.Orange)

        score += If(RBQ4D.Checked, 1, 0)
        Question4.BackColor = If(RBQ4D.Checked, Color.LightGreen, Color.Orange)

        score += If(RBQ5B.Checked, 1, 0)
        Question5.BackColor = If(RBQ5B.Checked, Color.LightGreen, Color.Orange)


        lblScore.Text = "Your Score is: " & score & "/5"
    End Sub


End Class