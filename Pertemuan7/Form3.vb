Imports MySql.Data.MySqlClient

Public Class Form3
    Dim i As Integer
    Dim dt As MySqlDataReader

    Private Sub LoadDataGrid()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim sql As String = "SELECT id_peserta, nama_peserta, kode_peserta, email, jenis_kelamin, alamat, no_hp FROM peserta"
                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvlist.DataSource = dt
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
                Dim cmd As New MySqlCommand("INSERT INTO `peserta`(`id_peserta`, `nama_peserta`, `kode_peserta`, `email`, `jenis_kelamin`, `alamat`, `no_hp`) VALUES (@id_peserta, @nama_peserta, @kode_peserta, @email, @jenis_kelamin, @alamat, @no_hp)", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id_peserta", txt_idpeserta.Text)
                cmd.Parameters.AddWithValue("@nama_peserta", txt_namapeserta.Text)
                cmd.Parameters.AddWithValue("@kode_peserta", txt_kodepeserta.Text)
                cmd.Parameters.AddWithValue("@email", txt_email.Text)
                cmd.Parameters.AddWithValue("@jenis_kelamin", cb_gender.Text)
                cmd.Parameters.AddWithValue("@alamat", txt_alamat.Text)
                cmd.Parameters.AddWithValue("@no_hp", txt_nohp.Text)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Data Berhasil Disimpan!", "Data Peserta", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        txt_idpeserta.Clear()
        txt_namapeserta.Clear()
        txt_kodepeserta.Clear()
        txt_email.Clear()
        cb_gender.SelectedIndex = -1
        txt_alamat.Clear()
        txt_nohp.Clear()

        txt_idpeserta.ReadOnly = False
        BtnInsert.Enabled = True
    End Sub

    Public Sub Edit()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("UPDATE `peserta` SET `nama_peserta`= @nama_peserta,`kode_peserta`= @kode_peserta,`email`= @email,`jenis_kelamin`= @jenis_kelamin,`alamat`= @alamat,`no_hp`= @no_hp WHERE `id_peserta`= @id_peserta", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id_peserta", txt_idpeserta.Text)
                cmd.Parameters.AddWithValue("@nama_peserta", txt_namapeserta.Text)
                cmd.Parameters.AddWithValue("@kode_peserta", txt_kodepeserta.Text)
                cmd.Parameters.AddWithValue("@email", txt_email.Text)
                cmd.Parameters.AddWithValue("@jenis_kelamin", cb_gender.Text)
                cmd.Parameters.AddWithValue("@alamat", txt_alamat.Text)
                cmd.Parameters.AddWithValue("@no_hp", txt_nohp.Text)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Data Berhasil Diedit!", "Data List Kursus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Gagal Diedit!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub dgvlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvlist.CellClick
        If e.RowIndex < 0 OrElse dgvlist.CurrentRow Is Nothing Then Return

        txt_idpeserta.Text = dgvlist.CurrentRow.Cells(0).Value
        txt_namapeserta.Text = dgvlist.CurrentRow.Cells(1).Value
        txt_kodepeserta.Text = dgvlist.CurrentRow.Cells(2).Value
        txt_email.Text = dgvlist.CurrentRow.Cells(3).Value
        cb_gender.Text = dgvlist.CurrentRow.Cells(4).Value
        txt_alamat.Text = dgvlist.CurrentRow.Cells(5).Value
        txt_nohp.Text = dgvlist.CurrentRow.Cells(6).Value

        txt_idpeserta.ReadOnly = True
        BtnInsert.Enabled = False

    End Sub

    Public Sub Delete()
        Using conn As New MySqlConnection(Form1.connectionString)
            If String.IsNullOrWhiteSpace(txt_idpeserta.Text) Then
                MessageBox.Show("Pilih data peserta yang ingin dihapus terlebih dahulu!",
                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MsgBox("Anda Yakin Untuk Menghapus Data Ini?", MsgBoxStyle.Question + vbYesNo) = vbYes Then
                Try
                    conn.Open()
                    Dim cmd As New MySqlCommand("DELETE FROM `peserta` WHERE `id_peserta` = @id_peserta", conn)
                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@id_peserta", txt_idpeserta.Text)

                    i = cmd.ExecuteNonQuery
                    If i > 0 Then
                        MessageBox.Show("Data Berhasil Dihapus!", "Data Peserta", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadDataGrid()
                        Clear()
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

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        LoadDataGrid()
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Delete()
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        Clear()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        Edit()
    End Sub
End Class