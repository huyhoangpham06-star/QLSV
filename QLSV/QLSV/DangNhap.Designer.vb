<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DangNhap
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
        Me.lbltieude = New System.Windows.Forms.Label()
        Me.lblTK = New System.Windows.Forms.Label()
        Me.lblMK = New System.Windows.Forms.Label()
        Me.txtTaiKhoan = New System.Windows.Forms.TextBox()
        Me.txtMatKhau = New System.Windows.Forms.TextBox()
        Me.btnDN = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbltieude
        '
        Me.lbltieude.AutoSize = True
        Me.lbltieude.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltieude.Location = New System.Drawing.Point(201, 50)
        Me.lbltieude.Name = "lbltieude"
        Me.lbltieude.Size = New System.Drawing.Size(422, 46)
        Me.lbltieude.TabIndex = 0
        Me.lbltieude.Text = "QUẢN LÝ SINH VIÊN"
        '
        'lblTK
        '
        Me.lblTK.AutoSize = True
        Me.lblTK.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTK.Location = New System.Drawing.Point(95, 178)
        Me.lblTK.Name = "lblTK"
        Me.lblTK.Size = New System.Drawing.Size(119, 29)
        Me.lblTK.TabIndex = 1
        Me.lblTK.Text = "Tài khoản"
        '
        'lblMK
        '
        Me.lblMK.AutoSize = True
        Me.lblMK.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMK.Location = New System.Drawing.Point(95, 264)
        Me.lblMK.Name = "lblMK"
        Me.lblMK.Size = New System.Drawing.Size(109, 29)
        Me.lblMK.TabIndex = 2
        Me.lblMK.Text = "Mật khẩu"
        '
        'txtTaiKhoan
        '
        Me.txtTaiKhoan.Location = New System.Drawing.Point(251, 185)
        Me.txtTaiKhoan.Name = "txtTaiKhoan"
        Me.txtTaiKhoan.Size = New System.Drawing.Size(372, 22)
        Me.txtTaiKhoan.TabIndex = 3
        '
        'txtMatKhau
        '
        Me.txtMatKhau.Location = New System.Drawing.Point(251, 271)
        Me.txtMatKhau.Name = "txtMatKhau"
        Me.txtMatKhau.Size = New System.Drawing.Size(372, 22)
        Me.txtMatKhau.TabIndex = 4
        '
        'btnDN
        '
        Me.btnDN.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDN.Location = New System.Drawing.Point(269, 339)
        Me.btnDN.Name = "btnDN"
        Me.btnDN.Size = New System.Drawing.Size(251, 76)
        Me.btnDN.TabIndex = 5
        Me.btnDN.Text = "Đăng nhập"
        Me.btnDN.UseVisualStyleBackColor = True
        '
        'DangNhap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnDN)
        Me.Controls.Add(Me.txtMatKhau)
        Me.Controls.Add(Me.txtTaiKhoan)
        Me.Controls.Add(Me.lblMK)
        Me.Controls.Add(Me.lblTK)
        Me.Controls.Add(Me.lbltieude)
        Me.Name = "DangNhap"
        Me.Text = "DangNhap"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbltieude As Label
    Friend WithEvents lblTK As Label
    Friend WithEvents lblMK As Label
    Friend WithEvents txtTaiKhoan As TextBox
    Friend WithEvents txtMatKhau As TextBox
    Friend WithEvents btnDN As Button
End Class
