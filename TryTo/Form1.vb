Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Created a variable for  Form2
        Dim frm2 As New Form2

        ' Display Form2
        frm2.Show()

    End Sub
    Private Sub btnCloseForm1_Click(sender As Object, e As EventArgs) Handles btnCloseForm1.Click
        Me.Close() ' Close Form
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub
End Class