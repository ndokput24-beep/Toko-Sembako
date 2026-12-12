Public Class FormLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Username tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        If Not DatabaseModule.TestConnection() Then
            MessageBox.Show("Tidak dapat terhubung ke database. Pastikan MySQL sudah berjalan.", "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim query As String = $"SELECT * FROM users WHERE username='{txtUsername.Text}' AND password='{txtPassword.Text}'"
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)

        If dt.Rows.Count > 0 Then
            MessageBox.Show("Login berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim mainForm As New FormMain()
            mainForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Username atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtUsername.Focus()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub txtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPassword.KeyPress
        If e.KeyChar = Chr(13) Then
            btnLogin.PerformClick()
        End If
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
        UIHelper.StyleButtonPrimary(btnLogin)
        UIHelper.StyleButtonSecondary(btnExit)
        PanelMain.BackColor = Color.White
        UIHelper.StyleInputs(Me)
        
        Label1.AutoSize = False
        Label1.Width = PanelMain.Width
        Label1.Height = 50
        Label1.Location = New Point(0, 40)
        Label1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label1.TextAlign = ContentAlignment.MiddleCenter
    End Sub
End Class
