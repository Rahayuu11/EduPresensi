Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Validasi input kosong
        If username = "" Or password = "" Then
            MessageBox.Show("Username dan password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Cek tipe user (login sederhana tanpa database)
        Select Case username.ToLower()
            Case "admin"
                If password = "123" Then
                    Form2.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Case "dosen"
                If password = "123" Then
                    Form3.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Case "mahasiswa"
                If password = "123" Then
                    Form5.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Case Else
                MessageBox.Show("Username tidak dikenal!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Form4.Show()
        Me.Hide()
    End Sub
End Class
