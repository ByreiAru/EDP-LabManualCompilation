Public Class TrafficLightSimulator
    Private Sub TableLayoutPanel1_Paint(sender As Object, e As PaintEventArgs) Handles TableLayoutPanel1.Paint

    End Sub

    Private Sub btnRed_Click(sender As Object, e As EventArgs) Handles btnRed.Click
        lblYellow.BackColor = Color.Gray
        lblGreen.BackColor = Color.Gray
        lblRed.BackColor = Color.Red
    End Sub

    Private Sub btnYellow_Click(sender As Object, e As EventArgs) Handles btnYellow.Click
        lblGreen.BackColor = Color.Gray
        lblRed.BackColor = Color.Gray
        lblYellow.BackColor = Color.Yellow

    End Sub

    Private Sub btnGreen_Click(sender As Object, e As EventArgs) Handles btnGreen.Click
        lblRed.BackColor = Color.Gray
        lblYellow.BackColor = Color.Gray
        lblGreen.BackColor = Color.Green

    End Sub

    Private Sub lblRed_Click(sender As Object, e As EventArgs) Handles lblRed.Click

    End Sub
End Class