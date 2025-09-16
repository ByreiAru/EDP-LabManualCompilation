Public Class SimpleCalculator
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim num1 As Double = Convert.ToDouble(txtNumber1.Text)
        Dim num2 As Double = Convert.ToDouble(txtNumber2.Text)
        lblResult.Text = "Result: " & (num1 + num2).ToString()
    End Sub

    Private Sub btnSubtract_Click(sender As Object, e As EventArgs) Handles btnSubtract.Click
        Dim num1 As Double = Convert.ToDouble(txtNumber1.Text)
        Dim num2 As Double = Convert.ToDouble(txtNumber2.Text)
        lblResult.Text = "Result: " & (num1 - num2).ToString()
    End Sub

    Private Sub btnMultiply_Click(sender As Object, e As EventArgs) Handles btnMultiply.Click
        Dim num1 As Double = Convert.ToDouble(txtNumber1.Text)
        Dim num2 As Double = Convert.ToDouble(txtNumber2.Text)
        lblResult.Text = "Result: " & (num1 * num2).ToString()
    End Sub

    Private Sub btnDivide_Click(sender As Object, e As EventArgs) Handles btnDivide.Click
        Dim num1 As Double = Convert.ToDouble(txtNumber1.Text)
        Dim num2 As Double = Convert.ToDouble(txtNumber2.Text)
        If num2 <> 0 Then
            lblResult.Text = "Result: " & (num1 / num2).ToString()
        Else
            lblResult.Text = "Error: Division by zero"
        End If
    End Sub

    Private Sub TableLayoutPanel1_Paint(sender As Object, e As PaintEventArgs) Handles TableLayoutPanel1.Paint

    End Sub

    Private Sub SimpleCalculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub lblResult_Click(sender As Object, e As EventArgs) Handles lblResult.Click

    End Sub

    Private Sub txtNumber1_TextChanged(sender As Object, e As EventArgs) Handles txtNumber1.TextChanged

    End Sub
End Class
