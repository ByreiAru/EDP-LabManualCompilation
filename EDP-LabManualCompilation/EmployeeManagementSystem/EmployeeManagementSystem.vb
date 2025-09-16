Public Class EmployeeManagementSystem

    ' =====================================Employee Name===================================
    Private Sub TBEmployeeName_Enter(sender As Object, e As EventArgs) Handles TBEmployeeName.Enter
        If TBEmployeeName.Text = "Employee Name:" Then
            TBEmployeeName.Text = ""
            TBEmployeeName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBEmployeeName_Leave(sender As Object, e As EventArgs) Handles TBEmployeeName.Leave
        If TBEmployeeName.Text = "" Then
            TBEmployeeName.Text = "Employee Name:"
            TBEmployeeName.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================Position===================================
    Private Sub TBPosition_Enter(sender As Object, e As EventArgs) Handles TBPosition.Enter
        If TBPosition.Text = "Position:" Then
            TBPosition.Text = ""
            TBPosition.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBPosition_Leave(sender As Object, e As EventArgs) Handles TBPosition.Leave
        If TBPosition.Text = "" Then
            TBPosition.Text = "Position:"
            TBPosition.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================Salary=====================================
    Private Sub TBSalary_Enter(sender As Object, e As EventArgs) Handles TBSalary.Enter
        If TBSalary.Text = "Salary:" Then
            TBSalary.Text = ""
            TBSalary.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBSalary_Leave(sender As Object, e As EventArgs) Handles TBSalary.Leave
        If TBSalary.Text = "" Then
            TBSalary.Text = "Salary:"
            TBSalary.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================CODES=====================================

    ' =====================================ADD=====================================

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If TBEmployeeName.Text <> "" And TBEmployeeName.Text <> "Employee Name:" And TBPosition.Text <> "" And TBPosition.Text <> "Position:" And TBSalary.Text <> "" And TBSalary.Text <> "Salary:" Then

            If Not IsNumeric(TBSalary.Text) Then
                MessageBox.Show("Salary must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Employee_List.Items.Add(TBEmployeeName.Text + " - " + TBPosition.Text + " - " + TBSalary.Text)
            TBEmployeeName.Text = "Employee Name:"
            TBEmployeeName.ForeColor = Color.Gray
            TBPosition.Text = "Position:"
            TBPosition.ForeColor = Color.Gray
            TBSalary.Text = "Salary:"
            TBSalary.ForeColor = Color.Gray
        Else
            MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub


    ' =====================================DELETE=====================================

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Employee_List.SelectedIndex <> -1 Then
            Employee_List.Items.RemoveAt(Employee_List.SelectedIndex)
        End If
    End Sub


    ' =====================================EDIT=====================================

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ' Make sure an item is selected
        If Employee_List.SelectedIndex <> -1 Then
            ' Get selected employee string
            Dim index As Integer = Employee_List.SelectedIndex
            Dim selectedEmployee As String = Employee_List.Items(index).ToString()

            ' ------------------------Split--------------------------
            Dim parts() As String = selectedEmployee.Split("-"c)

            Dim empName As String = parts(0).Trim()
            Dim empPosition As String = parts(1).Trim()
            Dim empSalary As String = parts(2).Trim()

            ' ------------------------replace ------------------------
            If TBEmployeeName.Text <> "" AndAlso TBEmployeeName.Text <> "Employee Name:" Then
                empName = TBEmployeeName.Text
            End If
            If TBPosition.Text <> "" AndAlso TBPosition.Text <> "Position:" Then
                empPosition = TBPosition.Text
            End If
            If TBSalary.Text <> "" AndAlso TBSalary.Text <> "Salary:" Then
                If Not IsNumeric(TBSalary.Text) Then
                    MessageBox.Show("Salary must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                empSalary = TBSalary.Text
            End If

            ' ------------------------ update and replace ------------------------
            Dim updatedEmployee As String = empName & " - " & empPosition & " - " & empSalary
            Employee_List.Items(index) = updatedEmployee

            TBEmployeeName.Text = "Employee Name:"
            TBEmployeeName.ForeColor = Color.Gray
            TBPosition.Text = "Position:"
            TBPosition.ForeColor = Color.Gray
            TBSalary.Text = "Salary:"
            TBSalary.ForeColor = Color.Gray
        Else
            MessageBox.Show("Please select an employee to edit.", "Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub TBEmployeeName_TextChanged(sender As Object, e As EventArgs) Handles TBEmployeeName.TextChanged

    End Sub
End Class