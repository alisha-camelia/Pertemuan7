<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        BtnKeluar = New Button()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(288, 73)
        Label1.Name = "Label1"
        Label1.Size = New Size(208, 15)
        Label1.TabIndex = 1
        Label1.Text = "SISTEM PENGELOLAAN DATA KURSUS"
        ' 
        ' BtnKeluar
        ' 
        BtnKeluar.Location = New Point(574, 169)
        BtnKeluar.Name = "BtnKeluar"
        BtnKeluar.Size = New Size(101, 88)
        BtnKeluar.TabIndex = 2
        BtnKeluar.Text = "Keluar"
        BtnKeluar.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(419, 169)
        Button1.Name = "Button1"
        Button1.Size = New Size(101, 88)
        Button1.TabIndex = 3
        Button1.Text = "List Kursus"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(266, 169)
        Button2.Name = "Button2"
        Button2.Size = New Size(101, 88)
        Button2.TabIndex = 4
        Button2.Text = "Data Peserta"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(104, 169)
        Button3.Name = "Button3"
        Button3.Size = New Size(101, 88)
        Button3.TabIndex = 5
        Button3.Text = "Data Pendaftaran"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(BtnKeluar)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnKeluar As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button

End Class
