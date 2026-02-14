Public Class Result

    Private Sub Result_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Label11.Text = (Val(Label13.Text) / Val(Label9.Text)) * 100 & " %"
    End Sub
End Class