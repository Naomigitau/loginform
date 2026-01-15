Public Class LoginForm
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtPassword.Text.Length <> 6 Then
            Err.SetError(txtPassword, "Password must be 6 characters long.")
        Else
            Err.SetError(txtPassword, "")  ' if correct
            ' Proceed with login logic here
            MessageBox.Show("Login successful!")
        End If
    End Sub
End Class
