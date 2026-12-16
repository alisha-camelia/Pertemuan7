<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        BtnLoad = New Button()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txt_idpeserta = New TextBox()
        txt_idkursus = New TextBox()
        txt_nopendaftaran = New TextBox()
        txt_idpendaftaran = New TextBox()
        BtnDelete = New Button()
        BtnSimpan = New Button()
        BtnInsert = New Button()
        BtnClear = New Button()
        dgvdaftar = New DataGridView()
        dtp_daftar = New DateTimePicker()
        check_status = New CheckBox()
        CType(dgvdaftar, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnLoad
        ' 
        BtnLoad.BackColor = Color.LavenderBlush
        BtnLoad.Cursor = Cursors.Hand
        BtnLoad.FlatStyle = FlatStyle.Flat
        BtnLoad.ForeColor = Color.Plum
        BtnLoad.Location = New Point(788, 24)
        BtnLoad.Name = "BtnLoad"
        BtnLoad.Size = New Size(88, 44)
        BtnLoad.TabIndex = 59
        BtnLoad.Text = "Load"
        BtnLoad.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(31, 289)
        Label5.Name = "Label5"
        Label5.Size = New Size(84, 15)
        Label5.TabIndex = 56
        Label5.Text = "Tanggal Daftar"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(31, 234)
        Label4.Name = "Label4"
        Label4.Size = New Size(56, 15)
        Label4.TabIndex = 55
        Label4.Text = "ID Kursus"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(31, 177)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 15)
        Label3.TabIndex = 54
        Label3.Text = "ID Peserta"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(31, 122)
        Label2.Name = "Label2"
        Label2.Size = New Size(90, 15)
        Label2.TabIndex = 53
        Label2.Text = "No Pendaftaran"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(31, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 15)
        Label1.TabIndex = 52
        Label1.Text = "ID Pendaftaran"
        ' 
        ' txt_idpeserta
        ' 
        txt_idpeserta.Location = New Point(31, 195)
        txt_idpeserta.Name = "txt_idpeserta"
        txt_idpeserta.Size = New Size(250, 23)
        txt_idpeserta.TabIndex = 49
        ' 
        ' txt_idkursus
        ' 
        txt_idkursus.Location = New Point(31, 252)
        txt_idkursus.Name = "txt_idkursus"
        txt_idkursus.Size = New Size(250, 23)
        txt_idkursus.TabIndex = 48
        ' 
        ' txt_nopendaftaran
        ' 
        txt_nopendaftaran.Location = New Point(31, 140)
        txt_nopendaftaran.Name = "txt_nopendaftaran"
        txt_nopendaftaran.Size = New Size(250, 23)
        txt_nopendaftaran.TabIndex = 47
        ' 
        ' txt_idpendaftaran
        ' 
        txt_idpendaftaran.Location = New Point(31, 87)
        txt_idpendaftaran.Name = "txt_idpendaftaran"
        txt_idpendaftaran.Size = New Size(250, 23)
        txt_idpendaftaran.TabIndex = 46
        ' 
        ' BtnDelete
        ' 
        BtnDelete.BackColor = Color.Tomato
        BtnDelete.FlatStyle = FlatStyle.Flat
        BtnDelete.ForeColor = Color.Firebrick
        BtnDelete.Location = New Point(566, 24)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(88, 44)
        BtnDelete.TabIndex = 45
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = False
        ' 
        ' BtnSimpan
        ' 
        BtnSimpan.BackColor = Color.PaleGreen
        BtnSimpan.FlatStyle = FlatStyle.Flat
        BtnSimpan.ForeColor = Color.MediumSeaGreen
        BtnSimpan.Location = New Point(453, 24)
        BtnSimpan.Name = "BtnSimpan"
        BtnSimpan.Size = New Size(88, 44)
        BtnSimpan.TabIndex = 44
        BtnSimpan.Text = "Update"
        BtnSimpan.UseVisualStyleBackColor = False
        ' 
        ' BtnInsert
        ' 
        BtnInsert.BackColor = Color.Yellow
        BtnInsert.FlatStyle = FlatStyle.Flat
        BtnInsert.ForeColor = Color.Olive
        BtnInsert.Location = New Point(337, 24)
        BtnInsert.Name = "BtnInsert"
        BtnInsert.Size = New Size(88, 44)
        BtnInsert.TabIndex = 43
        BtnInsert.Text = "Insert"
        BtnInsert.UseVisualStyleBackColor = False
        ' 
        ' BtnClear
        ' 
        BtnClear.BackColor = Color.PaleTurquoise
        BtnClear.Cursor = Cursors.Hand
        BtnClear.FlatStyle = FlatStyle.Flat
        BtnClear.ForeColor = Color.LightSeaGreen
        BtnClear.Location = New Point(679, 24)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(88, 44)
        BtnClear.TabIndex = 42
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = False
        ' 
        ' dgvdaftar
        ' 
        dgvdaftar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvdaftar.Location = New Point(337, 92)
        dgvdaftar.Name = "dgvdaftar"
        dgvdaftar.Size = New Size(650, 331)
        dgvdaftar.TabIndex = 41
        ' 
        ' dtp_daftar
        ' 
        dtp_daftar.Location = New Point(31, 315)
        dtp_daftar.Name = "dtp_daftar"
        dtp_daftar.Size = New Size(207, 23)
        dtp_daftar.TabIndex = 60
        ' 
        ' check_status
        ' 
        check_status.AutoSize = True
        check_status.Location = New Point(31, 368)
        check_status.Name = "check_status"
        check_status.Size = New Size(90, 19)
        check_status.TabIndex = 61
        check_status.Text = "Status Bayar"
        check_status.UseVisualStyleBackColor = True
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(999, 450)
        Controls.Add(check_status)
        Controls.Add(dtp_daftar)
        Controls.Add(BtnLoad)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txt_idpeserta)
        Controls.Add(txt_idkursus)
        Controls.Add(txt_nopendaftaran)
        Controls.Add(txt_idpendaftaran)
        Controls.Add(BtnDelete)
        Controls.Add(BtnSimpan)
        Controls.Add(BtnInsert)
        Controls.Add(BtnClear)
        Controls.Add(dgvdaftar)
        Name = "Form4"
        Text = "Form4"
        CType(dgvdaftar, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents BtnLoad As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_idpeserta As TextBox
    Friend WithEvents txt_idkursus As TextBox
    Friend WithEvents txt_nopendaftaran As TextBox
    Friend WithEvents txt_idpendaftaran As TextBox
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents BtnInsert As Button
    Friend WithEvents BtnClear As Button
    Friend WithEvents dgvdaftar As DataGridView
    Friend WithEvents dtp_daftar As DateTimePicker
    Friend WithEvents check_status As CheckBox
End Class
