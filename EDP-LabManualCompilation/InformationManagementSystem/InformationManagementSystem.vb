Public Class InformationManagementSystem
    Private Sub TBItem_Enter(sender As Object, e As EventArgs) Handles TBItem.Enter
        If TBItem.Text = "Item:" Then
            TBItem.Text = ""
            TBItem.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBItem_Leave(sender As Object, e As EventArgs) Handles TBItem.Leave
        If TBItem.Text = "" Then
            TBItem.Text = "Item:"
            TBItem.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================Position===================================
    Private Sub TBQuantity_Enter(sender As Object, e As EventArgs) Handles TBQuantity.Enter
        If TBQuantity.Text = "Quantity:" Then
            TBQuantity.Text = ""
            TBQuantity.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBQuantity_Leave(sender As Object, e As EventArgs) Handles TBQuantity.Leave
        If TBQuantity.Text = "" Then
            TBQuantity.Text = "Quantity:"
            TBQuantity.ForeColor = Color.Gray
        End If
    End Sub

    ' =====================================Salary=====================================
    Private Sub TBPrice_Enter(sender As Object, e As EventArgs) Handles TBPrice.Enter
        If TBPrice.Text = "Price:" Then
            TBPrice.Text = ""
            TBPrice.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TBTBPrice_Leave(sender As Object, e As EventArgs) Handles TBPrice.Leave
        If TBPrice.Text = "" Then
            TBPrice.Text = "Price:"
            TBPrice.ForeColor = Color.Gray
        End If
    End Sub









    ' =====================================Add=====================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If TBItem.Text <> "" And TBItem.Text <> "Item:" And TBQuantity.Text <> "" And TBQuantity.Text <> "Quantity:" And TBPrice.Text <> "" And TBPrice.Text <> "Price:" Then

            If Not IsNumeric(TBQuantity.Text) OrElse Not IsNumeric(TBPrice.Text) Then
                MessageBox.Show("Quantity and Price must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Item_List.Items.Add(TBItem.Text + " - " + TBQuantity.Text + " - " + TBPrice.Text)
            TBItem.Text = "Item:"
            TBItem.ForeColor = Color.Gray
            TBQuantity.Text = "Quantity:"
            TBQuantity.ForeColor = Color.Gray
            TBPrice.Text = "Price:"
            TBPrice.ForeColor = Color.Gray
        Else
            MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' =====================================Edit=====================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Item_List.SelectedIndex <> -1 Then
            Item_List.Items.RemoveAt(Item_List.SelectedIndex)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ' Make sure an item is selected
        If Item_List.SelectedIndex <> -1 Then
            ' Get selected employee string
            Dim index As Integer = Item_List.SelectedIndex
            Dim selectedItem As String = Item_List.Items(index).ToString()
            ' ------------------------Split--------------------------
            Dim parts() As String = selectedItem.Split("-"c)

            Dim empItem As String = parts(0).Trim()
            Dim empQuantity As String = parts(1).Trim()
            Dim empPrice As String = parts(2).Trim()

            ' ------------------------replace ------------------------
            If TBItem.Text <> "" AndAlso TBItem.Text <> "Item:" Then
                empItem = TBItem.Text
            End If

            If TBQuantity.Text <> "" AndAlso TBQuantity.Text <> "Quantity:" Then
                If Not IsNumeric(TBQuantity.Text) Then
                    MessageBox.Show("Quantity must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                empQuantity = TBQuantity.Text
            End If

            If TBPrice.Text <> "" AndAlso TBPrice.Text <> "Price:" Then
                If Not IsNumeric(TBPrice.Text) Then
                    MessageBox.Show("Price must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                empPrice = TBPrice.Text
            End If

            ' ------------------------ update and replace ------------------------
            Dim updatedItem As String = empItem & " - " & empQuantity & " - " & empPrice
            Item_List.Items(index) = updatedItem

            TBItem.Text = "Item:"
            TBItem.ForeColor = Color.Gray
            TBQuantity.Text = "Quantity:"
            TBQuantity.ForeColor = Color.Gray
            TBPrice.Text = "Price:"
            TBPrice.ForeColor = Color.Gray
        Else
            MessageBox.Show("Please select an Item to edit.", "Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' =====================================Show Value=====================================
    Private Sub Item_List_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Item_List.SelectedIndexChanged
        If Item_List.SelectedIndex = -1 AndAlso Item_List.SelectedItem Is Nothing Then

        ElseIf Item_List.SelectedIndex <> -1 AndAlso Item_List.SelectedItem IsNot Nothing Then

            Dim selectedItem As String = Item_List.SelectedItem.ToString()

            Dim parts() As String = selectedItem.Split("-"c)
            If parts.Length < 3 Then
                lblValue.Text = "Invalid item format"
                Exit Sub
            End If

            Dim empItem As String = parts(0).Trim()
            Dim empQuantity As String = parts(1).Trim()
            Dim empPrice As String = parts(2).Trim()

            Dim qty As Double = If(String.IsNullOrWhiteSpace(empQuantity), 0, Convert.ToDouble(empQuantity))
            Dim price As Double = If(String.IsNullOrWhiteSpace(empPrice), 0, Convert.ToDouble(empPrice))

            Dim value As Double = qty * price
            lblValue.Text = "Total Value of " & empItem & ": " & value
        End If
    End Sub

    Private Sub TBQuantity_TextChanged(sender As Object, e As EventArgs) Handles TBQuantity.TextChanged

    End Sub
End Class