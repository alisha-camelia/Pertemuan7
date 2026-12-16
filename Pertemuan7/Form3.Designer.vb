<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txt_alamat = New TextBox()
        txt_nohp = New TextBox()
        txt_kodepeserta = New TextBox()
        txt_email = New TextBox()
        txt_namapeserta = New TextBox()
        txt_idpeserta = New TextBox()
        BtnDelete = New Button()
        BtnSimpan = New Button()
        BtnInsert = New Button()
        BtnClear = New Button()
        dgvlist = New DataGridView()
        cb_gender = New ComboBox()
        CType(dgvlist, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnLoad
        ' 
        BtnLoad.BackColor = Color.LavenderBlush
        BtnLoad.Cursor = Cursors.Hand
        BtnLoad.FlatStyle = FlatStyle.Flat
        BtnLoad.ForeColor = Color.Plum
        BtnLoad.Location = New Point(792, 27)
        BtnLoad.Name = "BtnLoad"
        BtnLoad.Size = New Size(88, 44)
        BtnLoad.TabIndex = 39
        BtnLoad.Text = "Load"
        BtnLoad.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(32, 386)
        Label7.Name = "Label7"
        Label7.Size = New Size(48, 15)
        Label7.TabIndex = 38
        Label7.Text = "No Telp"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(32, 323)
        Label6.Name = "Label6"
        Label6.Size = New Size(45, 15)
        Label6.TabIndex = 37
        Label6.Text = "Alamat"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(32, 262)
        Label5.Name = "Label5"
        Label5.Size = New Size(78, 15)
        Label5.TabIndex = 36
        Label5.Text = "Jenis Kelamin"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(32, 207)
        Label4.Name = "Label4"
        Label4.Size = New Size(36, 15)
        Label4.TabIndex = 35
        Label4.Text = "Email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(32, 150)
        Label3.Name = "Label3"
        Label3.Size = New Size(75, 15)
        Label3.TabIndex = 34
        Label3.Text = "Kode Peserta"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(32, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(80, 15)
        Label2.TabIndex = 33
        Label2.Text = "Nama Peserta"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(32, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(59, 15)
        Label1.TabIndex = 32
        Label1.Text = "ID Peserta"
        ' 
        ' txt_alamat
        ' 
        txt_alamat.Location = New Point(32, 341)
        txt_alamat.Name = "txt_alamat"
        txt_alamat.Size = New Size(250, 23)
        txt_alamat.TabIndex = 31
        ' 
        ' txt_nohp
        ' 
        txt_nohp.Location = New Point(32, 404)
        txt_nohp.Name = "txt_nohp"
        txt_nohp.Size = New Size(250, 23)
        txt_nohp.TabIndex = 30
        ' 
        ' txt_kodepeserta
        ' 
        txt_kodepeserta.Location = New Point(32, 168)
        txt_kodepeserta.Name = "txt_kodepeserta"
        txt_kodepeserta.Size = New Size(250, 23)
        txt_kodepeserta.TabIndex = 28
        ' 
        ' txt_email
        ' 
        txt_email.Location = New Point(32, 225)
        txt_email.Name = "txt_email"
        txt_email.Size = New Size(250, 23)
        txt_email.TabIndex = 27
        ' 
        ' txt_namapeserta
        ' 
        txt_namapeserta.Location = New Point(32, 113)
        txt_namapeserta.Name = "txt_namapeserta"
        txt_namapeserta.Size = New Size(250, 23)
        txt_namapeserta.TabIndex = 26
        ' 
        ' txt_idpeserta
        ' 
        txt_idpeserta.Location = New Point(32, 60)
        txt_idpeserta.Name = "txt_idpeserta"
        txt_idpeserta.Size = New Size(250, 23)
        txt_idpeserta.TabIndex = 25
        ' 
        ' BtnDelete
        ' 
        BtnDelete.BackColor = Color.Tomato
        BtnDelete.FlatStyle = FlatStyle.Flat
        BtnDelete.ForeColor = Color.Firebrick
        BtnDelete.Location = New Point(570, 27)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(88, 44)
        BtnDelete.TabIndex = 24
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = False
        ' 
        ' BtnSimpan
        ' 
        BtnSimpan.BackColor = Color.PaleGreen
        BtnSimpan.FlatStyle = FlatStyle.Flat
        BtnSimpan.ForeColor = Color.MediumSeaGreen
        BtnSimpan.Location = New Point(458, 27)
        BtnSimpan.Name = "BtnSimpan"
        BtnSimpan.Size = New Size(88, 44)
        BtnSimpan.TabIndex = 23
        BtnSimpan.Text = "Update"
        BtnSimpan.UseVisualStyleBackColor = False
        ' 
        ' BtnInsert
        ' 
        BtnInsert.BackColor = Color.Yellow
        BtnInsert.FlatStyle = FlatStyle.Flat
        BtnInsert.ForeColor = Color.Olive
        BtnInsert.Location = New Point(346, 27)
        BtnInsert.Name = "BtnInsert"
        BtnInsert.Size = New Size(88, 44)
        BtnInsert.TabIndex = 22
        BtnInsert.Text = "Insert"
        BtnInsert.UseVisualStyleBackColor = False
        ' 
        ' BtnClear
        ' 
        BtnClear.BackColor = Color.PaleTurquoise
        BtnClear.Cursor = Cursors.Hand
        BtnClear.FlatStyle = FlatStyle.Flat
        BtnClear.ForeColor = Color.LightSeaGreen
        BtnClear.Location = New Point(683, 27)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(88, 44)
        BtnClear.TabIndex = 21
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = False
        ' 
        ' dgvlist
        ' 
        dgvlist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvlist.Location = New Point(341, 96)
        dgvlist.Name = "dgvlist"
        dgvlist.Size = New Size(641, 331)
        dgvlist.TabIndex = 20
        ' 
        ' cb_gender
        ' 
        cb_gender.DropDownStyle = ComboBoxStyle.DropDownList
        cb_gender.FormattingEnabled = True
        cb_gender.Items.AddRange(New Object() {"Laki-Laki", "Perempuan"})
        cb_gender.Location = New Point(32, 280)
        cb_gender.Name = "cb_gender"
        cb_gender.Size = New Size(250, 23)
        cb_gender.TabIndex = 40
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(998, 460)
        Controls.Add(cb_gender)
        Controls.Add(BtnLoad)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txt_alamat)
        Controls.Add(txt_nohp)
        Controls.Add(txt_kodepeserta)
        Controls.Add(txt_email)
        Controls.Add(txt_namapeserta)
        Controls.Add(txt_idpeserta)
        Controls.Add(BtnDelete)
        Controls.Add(BtnSimpan)
        Controls.Add(BtnInsert)
        Controls.Add(BtnClear)
        Controls.Add(dgvlist)
        Name = "Form3"
        Text = "Form3"
        CType(dgvlist, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnLoad As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_alamat As TextBox
    Friend WithEvents txt_nohp As TextBox
    Friend WithEvents txt_kodepeserta As TextBox
    Friend WithEvents txt_email As TextBox
    Friend WithEvents txt_namapeserta As TextBox
    Friend WithEvents txt_idpeserta As TextBox
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents BtnInsert As Button
    Friend WithEvents BtnClear As Button
    Friend WithEvents dgvlist As DataGridView
    Friend WithEvents cb_gender As ComboBox
End Class
