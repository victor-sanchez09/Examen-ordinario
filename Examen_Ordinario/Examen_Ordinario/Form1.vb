Public Class Form1
    Dim subt As Integer
    Dim Imp As Integer
    Dim cant As Integer

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Subtotal.Text = Precio.Text + Cantidad.Text
    End Sub

    Private Sub Suma_Click(sender As Object, e As EventArgs) Handles Suma.Click
        Cantidad.Text += 1
    End Sub

    Private Sub Resta_Click(sender As Object, e As EventArgs) Handles Resta.Click

        cant = Cantidad.Text
        If cant = 0 Then
            Cantidad.Text = 0
        Else cant = 1
            Cantidad.Text -= 1
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        IVA.Text = Subtotal.Text * 0.16
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        subt = Subtotal.Text
        Imp = IVA.Text

        Total.Text = subt + Imp

    End Sub
End Class
