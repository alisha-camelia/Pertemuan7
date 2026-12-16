Imports MySql.Data.MySqlClient

Public Class Form2
    Dim i As Integer
    Dim dt As MySqlDataReader

    Private Sub LoadDataGrid()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim sql As String = "SELECT id_kursus, kode_kursus, nama_kursus, level_kursus, instruktur, biaya, jadwal FROM list_kursus"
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
                Dim cmd As New MySqlCommand("INSERT INTO `list_kursus`(`id_kursus`, `kode_kursus`, `nama_kursus`, `level_kursus`, `instruktur`, `biaya`, `jadwal`) VALUES (@id_kursus, @kode_kursus, @nama_kursus, @level_kursus, @instruktur, @biaya, @jadwal)", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id_kursus", txt_idkursus.Text)
                cmd.Parameters.AddWithValue("@kode_kursus", txt_kodekursus.Text)
                cmd.Parameters.AddWithValue("@nama_kursus", txt_namakursus.Text)
                cmd.Parameters.AddWithValue("@level_kursus", txt_lvlkursus.Text)
                cmd.Parameters.AddWithValue("@instruktur", txt_instruktur.Text)
                cmd.Parameters.AddWithValue("@biaya", txt_biaya.Text)
                cmd.Parameters.AddWithValue("@jadwal", txt_jadwal.Text)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Data Berhasil Disimpan!", "Data List Kursus", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        txt_idkursus.Clear()
        txt_kodekursus.Clear()
        txt_namakursus.Clear()
        txt_lvlkursus.Clear()
        txt_instruktur.Clear()
        txt_biaya.Clear()
        txt_jadwal.Clear()

        txt_idkursus.ReadOnly = False
        BtnTambah.Enabled = True
    End Sub

    Public Sub Edit()
        Using conn As New MySqlConnection(Form1.connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("UPDATE `list_kursus` SET `kode_kursus`= @kode_kursus,`nama_kursus`= @nama_kursus,`level_kursus`= @level_kursus,`instruktur`= @instruktur,`biaya`= @biaya,`jadwal`= @jadwal WHERE `id_kursus`= @id_kursus", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id_kursus", txt_idkursus.Text)
                cmd.Parameters.AddWithValue("@kode_kursus", txt_kodekursus.Text)
                cmd.Parameters.AddWithValue("@nama_kursus", txt_namakursus.Text)
                cmd.Parameters.AddWithValue("@level_kursus", txt_lvlkursus.Text)
                cmd.Parameters.AddWithValue("@instruktur", txt_instruktur.Text)
                cmd.Parameters.AddWithValue("@biaya", txt_biaya.Text)
                cmd.Parameters.AddWithValue("@jadwal", txt_jadwal.Text)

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

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        Save()
        Clear()
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        Clear()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        Edit()
    End Sub

    Private Sub dgvlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvlist.CellClick
        txt_idkursus.Text = dgvlist.CurrentRow.Cells(0).Value
        txt_kodekursus.Text = dgvlist.CurrentRow.Cells(1).Value
        txt_namakursus.Text = dgvlist.CurrentRow.Cells(2).Value
        txt_lvlkursus.Text = dgvlist.CurrentRow.Cells(3).Value
        txt_instruktur.Text = dgvlist.CurrentRow.Cells(4).Value
        txt_biaya.Text = dgvlist.CurrentRow.Cells(5).Value
        txt_jadwal.Text = dgvlist.CurrentRow.Cells(6).Value

        txt_idkursus.ReadOnly = True
        BtnTambah.Enabled = False

    End Sub

    Public Sub Delete()
        Using conn As New MySqlConnection(Form1.connectionString)
            If String.IsNullOrWhiteSpace(txt_idkursus.Text) Then
                MessageBox.Show("Pilih data kursus yang ingin dihapus terlebih dahulu!",
                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MsgBox("Anda Yakin Untuk Menghapus Data Ini?", MsgBoxStyle.Question + vbYesNo) = vbYes Then
                Try
                    conn.Open()
                    Dim cmd As New MySqlCommand("DELETE FROM `list_kursus` WHERE `id_kursus` = @id_kursus", conn)
                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@id_kursus", txt_idkursus.Text)

                    i = cmd.ExecuteNonQuery
                    If i > 0 Then
                        MessageBox.Show("Data Berhasil Dihapus!", "Data List Kursus", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        Delete()
    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        LoadDataGrid()
    End Sub
End Class