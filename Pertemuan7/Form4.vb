Imports MySql.Data.MySqlClient

Public Class Form4
    Dim i As Integer
    Dim dt As MySqlDataReader

    Private Sub LoadDataGrid()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim sql As String = "SELECT id_pendaftaran, no_pendaftaran, id_peserta, id_kursus, tgl_daftar, status_bayar FROM pendaftaran_kursus"
                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvdaftar.DataSource = dt
                    dgvdaftar.Columns("id_pendaftaran").Visible = False
                End Using
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub

    Public Sub Save()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("INSERT INTO `pendaftaran_kursus`(`id_pendaftaran`, `no_pendaftaran`, `id_peserta`, `id_kursus`, `tgl_daftar`, `status_bayar`) VALUES (@id_pendaftaran, @no_pendaftaran, @id_peserta, @id_kursus, @tgl_daftar, @status_bayar)", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id_pendaftaran", txt_idpendaftaran.Text)
                cmd.Parameters.AddWithValue("@no_pendaftaran", txt_nopendaftaran.Text)
                cmd.Parameters.AddWithValue("@id_peserta", txt_idpeserta.Text)
                cmd.Parameters.AddWithValue("@id_kursus", txt_idkursus.Text)
                cmd.Parameters.AddWithValue("@tgl_daftar", CDate(dtp_daftar.Value))
                cmd.Parameters.AddWithValue("@status_bayar", CBool(check_status.Checked.ToString))

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Data Berhasil Disimpan!", "Data Pendaftaran Kursus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Gagal Disimpan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
            End Try
        End Using
    End Sub

    Public Sub Clear()
        txt_idpendaftaran.Clear()
        txt_nopendaftaran.Clear()
        txt_idpeserta.Clear()
        txt_idkursus.Clear()
        dtp_daftar.Value = Now
        check_status.CheckState = False
    End Sub

    Public Sub Edit()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("INSERT TO `pendaftaran_kursus` SET `no_pendaftaran`= @no_pendaftaran,`id_peserta`= @id_peserta,`id_kursus`= @id_kursus,`tgl_daftar`= @tgl_daftar,`status_bayar`= @status_bayar WHERE `id_pendaftaran`= @id_pendaftaran", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id_pendaftaran", txt_idpendaftaran.Text)
                cmd.Parameters.AddWithValue("@no_pendaftaran", txt_nopendaftaran.Text)
                cmd.Parameters.AddWithValue("@id_peserta", txt_idpeserta.Text)
                cmd.Parameters.AddWithValue("@id_kursus", txt_idkursus.Text)
                cmd.Parameters.AddWithValue("@tgl_daftar", CDate(dtp_daftar.Value))
                cmd.Parameters.AddWithValue("@status_bayar", CBool(check_status.Checked.ToString))

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Data Berhasil Diedit!", "Data Pendaftaran Kursus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Gagal Diedit!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub dgvlist_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        txt_idpendaftaran.Text = dgvdaftar.CurrentRow.Cells(0).Value
        txt_nopendaftaran.Text = dgvdaftar.CurrentRow.Cells(1).Value
        txt_idpeserta.Text = dgvdaftar.CurrentRow.Cells(2).Value
        txt_idkursus.Text = dgvdaftar.CurrentRow.Cells(3).Value
        dtp_daftar.Text = dgvdaftar.CurrentRow.Cells(4).Value
        check_status.CheckState = dgvdaftar.CurrentRow.Cells(5).Value

        txt_idpendaftaran.ReadOnly = True
        BtnInsert.Enabled = False
    End Sub

    Public Sub Delete()
        Using conn As New MySqlConnection(Form1.connectionString)
            If MsgBox("Anda Yakin Untuk Menghapus Data Ini?", MsgBoxStyle.Question + vbYesNo) = vbYes Then
                Try
                    conn.Open()
                    Dim cmd As New MySqlCommand("DELETE FROM 'pendaftaran_kursus' WHERE `id_pendaftaran` = @id_pendaftaran", conn)
                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@id_pendaftaran", txt_idpendaftaran.Text)

                    i = cmd.ExecuteNonQuery
                    If i > 0 Then
                        MessageBox.Show("Data Berhasil Dihapus!", "Data Pendaftaran Kursus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Data Gagal Dihapus!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    End If

                Catch ex As Exception
                    MsgBox(ex.Message)
                Finally
                    conn.Close()
                End Try
            Else
                Return
            End If
        End Using
    End Sub

    Private Sub BtnInsert_Click(sender As Object, e As EventArgs) Handles BtnInsert.Click
        Save()
        Clear()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        Edit()
        Clear()
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Delete()
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        Clear()
    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        LoadDataGrid()
    End Sub
End Class