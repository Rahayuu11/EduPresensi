Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Public Class Form4

    Private Sub BtnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click
        ' Validasi input (pastikan kontrol ada dengan nama ini di Designer)
        If String.IsNullOrWhiteSpace(Label1.Text) OrElse String.IsNullOrWhiteSpace(Label3.Text) OrElse String.IsNullOrWhiteSpace(cmbStatus.Text) Then
            MessageBox.Show("Harap isi semua data terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            BukaKoneksi()
            Dim query As String = "INSERT INTO tb_user (nama_lengkap, email, status) VALUES (@nama_lengkap, @email, @status)"
            Dim cmd As New MySqlCommand(query, con)
            cmd.Parameters.AddWithValue("@nama_lengkap", Label1.Text.Trim())
            cmd.Parameters.AddWithValue("@email", Label3.Text.Trim())
            cmd.Parameters.AddWithValue("@status", cmbStatus.Text.Trim())
            cmd.ExecuteNonQuery()
            MessageBox.Show("Akun berhasil dibuat!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TutupKoneksi()

            ' Arahkan sesuai status
            Select Case cmbStatus.Text.Trim().ToLower()
                Case "mahasiswa"
                    Dim f5 As New Form5
                    Form5.Show()
                Case "dosen"
                    Dim f3 As New Form3
                    Form3.Show()
                Case "admin"
                    Dim f2 As New Form2
                    Form2.Show()
                Case Else
                    MessageBox.Show("Status tidak dikenali. Pilih Mahasiswa / Dosen / Admin.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
            End Select

            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Try
                TutupKoneksi()
            Catch
            End Try
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Form1.Show()
        Me.Hide()
    End Sub

End Class
