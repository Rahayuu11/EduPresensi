Public Class Form2

    ' Ketika Form2 dibuka
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "Selamat Datang, Admin!"
        Label3.Text = "Silakan pilih menu di bawah untuk melanjutkan."
    End Sub

    ' Label1 (opsional)
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        ' Tidak ada aksi khusus
    End Sub

    ' Label3 (opsional)
    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        ' Tidak ada aksi khusus
    End Sub

    ' Tombol Dashboard
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MessageBox.Show("Ini adalah tampilan Dashboard Admin." & vbCrLf &
                        "Kamu bisa melihat ringkasan data aktivitas absensi di sini.",
                        "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Tombol Kelola Dosen
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form3.Show()   ' Pastikan Form3 sudah ada di proyek
        Me.Hide()
    End Sub

    ' Tombol Kelola Mahasiswa
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form5.Show()   ' Pastikan FormMahasiswa sudah ada di proyek
        Me.Hide()
    End Sub

End Class
