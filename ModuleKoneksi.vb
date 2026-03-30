Imports MySql.Data.MySqlClient

Module ModuleKoneksi
    Public con As MySqlConnection

    Public Sub BukaKoneksi()
        Try
            Dim connectionString As String = "server=localhost;user id=root;password=;database=db_presensi"
            If con Is Nothing Then
                con = New MySqlConnection(connectionString)
            End If

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Koneksi ke database gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub TutupKoneksi()
        Try
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal menutup koneksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module
