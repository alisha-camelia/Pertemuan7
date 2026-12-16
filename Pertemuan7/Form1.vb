Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Public connectionString As String =
    "Server=localhost;" &
    "Port=3306;" &
    "Database=db_kursus;" &
    "Uid=root;" &
    "Pwd=camisado;"

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Application.Exit()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm As New Form2()
        frm.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm As New Form3()
        frm.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frm As New Form4()
        frm.Show()
    End Sub
End Class
