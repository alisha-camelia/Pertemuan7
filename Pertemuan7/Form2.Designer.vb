<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        dgvlist = New DataGridView()
        BtnClear = New Button()
        BtnTambah = New Button()
        BtnSimpan = New Button()
        BtnHapus = New Button()
        txt_idkursus = New TextBox()
        txt_kodekursus = New TextBox()
        txt_lvlkursus = New TextBox()
        txt_namakursus = New TextBox()
        txt_instruktur = New TextBox()
        txt_jadwal = New TextBox()
        txt_biaya = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        BtnLoad = New Button()
        CType(dgvlist, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvlist
        ' 
        dgvlist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvlist.Location = New Point(353, 90)
        dgvlist.Name = "dgvlist"
        dgvlist.Size = New Size(641, 331)
        dgvlist.TabIndex = 0
        ' 
        ' BtnClear
        ' 
        BtnClear.BackColor = Color.PaleTurquoise
        BtnClear.Cursor = Cursors.Hand
        BtnClear.FlatStyle = FlatStyle.Flat
        BtnClear.ForeColor = Color.LightSeaGreen
        BtnClear.Location = New Point(695, 21)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(88, 44)
        BtnClear.TabIndex = 1
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = False
        ' 
        ' BtnTambah
        ' 
        BtnTambah.BackColor = Color.Yellow
        BtnTambah.FlatStyle = FlatStyle.Flat
        BtnTambah.ForeColor = Color.Olive
        BtnTambah.Location = New Point(358, 21)
        BtnTambah.Name = "BtnTambah"
        BtnTambah.Size = New Size(88, 44)
        BtnTambah.TabIndex = 2
        BtnTambah.Text = "Insert"
        BtnTambah.UseVisualStyleBackColor = False
        ' 
        ' BtnSimpan
        ' 
        BtnSimpan.BackColor = Color.PaleGreen
        BtnSimpan.FlatStyle = FlatStyle.Flat
        BtnSimpan.ForeColor = Color.MediumSeaGreen
        BtnSimpan.Location = New Point(470, 21)
        BtnSimpan.Name = "BtnSimpan"
        BtnSimpan.Size = New Size(88, 44)
        BtnSimpan.TabIndex = 3
        BtnSimpan.Text = "Update"
        BtnSimpan.UseVisualStyleBackColor = False
        ' 
        ' BtnHapus
        ' 
        BtnHapus.BackColor = Color.Tomato
        BtnHapus.FlatStyle = FlatStyle.Flat
        BtnHapus.ForeColor = Color.Firebrick
        BtnHapus.Location = New Point(582, 21)
        BtnHapus.Name = "BtnHapus"
        BtnHapus.Size = New Size(88, 44)
        BtnHapus.TabIndex = 4
        BtnHapus.Text = "Delete"
        BtnHapus.UseVisualStyleBackColor = False
        ' 
        ' txt_idkursus
        ' 
        txt_idkursus.Location = New Point(44, 54)
        txt_idkursus.Name = "txt_idkursus"
        txt_idkursus.Size = New Size(250, 23)
        txt_idkursus.TabIndex = 5
        ' 
        ' txt_kodekursus
        ' 
        txt_kodekursus.Location = New Point(44, 107)
        txt_kodekursus.Name = "txt_kodekursus"
        txt_kodekursus.Size = New Size(250, 23)
        txt_kodekursus.TabIndex = 6
        ' 
        ' txt_lvlkursus
        ' 
        txt_lvlkursus.Location = New Point(44, 219)
        txt_lvlkursus.Name = "txt_lvlkursus"
        txt_lvlkursus.Size = New Size(250, 23)
        txt_lvlkursus.TabIndex = 7
        ' 
        ' txt_namakursus
        ' 
        txt_namakursus.Location = New Point(47, 162)
        txt_namakursus.Name = "txt_namakursus"
        txt_namakursus.Size = New Size(250, 23)
        txt_namakursus.TabIndex = 8
        ' 
        ' txt_instruktur
        ' 
        txt_instruktur.Location = New Point(44, 274)
        txt_instruktur.Name = "txt_instruktur"
        txt_instruktur.Size = New Size(250, 23)
        txt_instruktur.TabIndex = 9
        ' 
        ' txt_jadwal
        ' 
        txt_jadwal.Location = New Point(47, 398)
        txt_jadwal.Name = "txt_jadwal"
        txt_jadwal.Size = New Size(250, 23)
        txt_jadwal.TabIndex = 10
        ' 
        ' txt_biaya
        ' 
        txt_biaya.Location = New Point(47, 335)
        txt_biaya.Name = "txt_biaya"
        txt_biaya.Size = New Size(250, 23)
        txt_biaya.TabIndex = 11
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(44, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 15)
        Label1.TabIndex = 12
        Label1.Text = "ID Kursus"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(44, 89)
        Label2.Name = "Label2"
        Label2.Size = New Size(72, 15)
        Label2.TabIndex = 13
        Label2.Text = "Kode Kursus"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(44, 144)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 15)
        Label3.TabIndex = 14
        Label3.Text = "Nama Kursus"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(44, 201)
        Label4.Name = "Label4"
        Label4.Size = New Size(72, 15)
        Label4.TabIndex = 15
        Label4.Text = "Level Kursus"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(44, 256)
        Label5.Name = "Label5"
        Label5.Size = New Size(58, 15)
        Label5.TabIndex = 16
        Label5.Text = "Instruktur"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(47, 317)
        Label6.Name = "Label6"
        Label6.Size = New Size(35, 15)
        Label6.TabIndex = 17
        Label6.Text = "Biaya"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(47, 380)
        Label7.Name = "Label7"
        Label7.Size = New Size(42, 15)
        Label7.TabIndex = 18
        Label7.Text = "Jadwal"
        ' 
        ' BtnLoad
        ' 
        BtnLoad.BackColor = Color.LavenderBlush
        BtnLoad.Cursor = Cursors.Hand
        BtnLoad.FlatStyle = FlatStyle.Flat
        BtnLoad.ForeColor = Color.Plum
        BtnLoad.Location = New Point(804, 21)
        BtnLoad.Name = "BtnLoad"
        BtnLoad.Size = New Size(88, 44)
        BtnLoad.TabIndex = 19
        BtnLoad.Text = "Load"
        BtnLoad.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightBlue
        ClientSize = New Size(1083, 475)
        Controls.Add(BtnLoad)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txt_biaya)
        Controls.Add(txt_jadwal)
        Controls.Add(txt_instruktur)
        Controls.Add(txt_namakursus)
        Controls.Add(txt_lvlkursus)
        Controls.Add(txt_kodekursus)
        Controls.Add(txt_idkursus)
        Controls.Add(BtnHapus)
        Controls.Add(BtnSimpan)
        Controls.Add(BtnTambah)
        Controls.Add(BtnClear)
        Controls.Add(dgvlist)
        Name = "Form2"
        Text = "List Kursus"
        CType(dgvlist, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvlist As DataGridView
    Friend WithEvents BtnClear As Button
    Friend WithEvents BtnTambah As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents txt_idkursus As TextBox
    Friend WithEvents txt_kodekursus As TextBox
    Friend WithEvents txt_lvlkursus As TextBox
    Friend WithEvents txt_namakursus As TextBox
    Friend WithEvents txt_instruktur As TextBox
    Friend WithEvents txt_jadwal As TextBox
    Friend WithEvents txt_biaya As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents BtnLoad As Button
End Class
