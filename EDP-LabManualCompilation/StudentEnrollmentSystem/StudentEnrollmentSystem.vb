Imports System.Reflection.Emit

Public Class StudentEnrollmentSystem
    ' =====================================STUDENT NAME===================================
    Private Sub TBStudentName_Enter(sender As Object, e As EventArgs) Handles TBStudentName.Enter
        If TBStudentName.Text = "Student Name:" Then
            TBStudentName.Text = ""
            TBStudentName.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBStudentName_Leave(sender As Object, e As EventArgs) Handles TBStudentName.Leave
        If TBStudentName.Text = "" Then
            TBStudentName.Text = "Student Name:"
            TBStudentName.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================COURSE===================================
    Private Sub TBCourse_Enter(sender As Object, e As EventArgs) Handles TBCourse.Enter
        If TBCourse.Text = "Course:" Then
            TBCourse.Text = ""
            TBCourse.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBCourse_Leave(sender As Object, e As EventArgs) Handles TBCourse.Leave
        If TBCourse.Text = "" Then
            TBCourse.Text = "Course:"
            TBCourse.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================YEAR=====================================
    Private Sub TBYear_Enter(sender As Object, e As EventArgs) Handles TBYear.Enter
        If TBYear.Text = "Year:" Then
            TBYear.Text = ""
            TBYear.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBYear_Leave(sender As Object, e As EventArgs) Handles TBYear.Leave
        If TBYear.Text = "" Then
            TBYear.Text = "Year:"
            TBYear.ForeColor = Color.Gray
        End If
    End Sub



    '=====================================ADD REMOVE=====================================
    Private Sub btnAddRemove_Click(sender As Object, e As EventArgs) Handles btnAddRemove.Click

        'REMOVE PRIORITY-------------------------------------------------------------
        If Student_List.SelectedIndex <> -1 Then
            Student_List.Items.RemoveAt(Student_List.SelectedIndex)


            'REMOVE PRIORITY-------------------------------------------------------------
        ElseIf TBStudentName.Text <> "" And TBStudentName.Text <> "Student Name:" And TBCourse.Text <> "" And TBCourse.Text <> "Course:" And TBYear.Text <> "" And TBYear.Text <> "Year:" Then

            If Not IsNumeric(TBYear.Text) Then
                MessageBox.Show("Year must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
                Return
            End If

            Student_List.Items.Add(TBStudentName.Text + " - " + TBCourse.Text + " - " + TBYear.Text)
            TBStudentName.Text = "Student Name:"
            TBStudentName.ForeColor = Color.Gray

            TBCourse.Text = "Course:"
            TBCourse.ForeColor = Color.Gray

            TBYear.Text = "Year:"
            TBYear.ForeColor = Color.Gray

        Else
            MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub


End Class