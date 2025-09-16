Public Class ExpenseTracker

    Dim total As Double

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim expense As Double = Double.Parse(TBExpense.Text)

        total += expense
        lblTotal.Text = "Total Expenses: P" & total

    End Sub


End Class