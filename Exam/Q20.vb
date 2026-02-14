Public Class Q20

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label3.Text -= 1
        If Label3.Text = 0 Then
            TextBox3.Text = Val(TextBox3.Text) + 1
            Result.Label13.Text = TextBox1.Text
            Result.Label5.Text = TextBox2.Text
            Result.Label7.Text = TextBox3.Text
            Result.Show()
            Me.Close()
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = Val(TextBox1.Text) + 5
        TextBox2.Text = Val(TextBox2.Text) + 1
        Result.Label13.Text = TextBox1.Text
        Result.Label5.Text = TextBox2.Text
        Result.Label7.Text = TextBox3.Text
        Result.Show()
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox3.Text = Val(TextBox3.Text) + 1
        Result.Label13.Text = TextBox1.Text
        Result.Label5.Text = TextBox2.Text
        Result.Label7.Text = TextBox3.Text
        Result.Show()
        Me.Close()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click

        TextBox3.Text = Val(TextBox3.Text) + 1
        Result.Label13.Text = TextBox1.Text
        Result.Label5.Text = TextBox2.Text
        Result.Label7.Text = TextBox3.Text
        Result.Show()
        Me.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        TextBox3.Text = Val(TextBox3.Text) + 1
        Result.Label13.Text = TextBox1.Text
        Result.Label5.Text = TextBox2.Text
        Result.Label7.Text = TextBox3.Text
        Result.Show()
        Me.Close()
    End Sub

End Class