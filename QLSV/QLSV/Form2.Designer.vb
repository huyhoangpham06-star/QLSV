<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBangDiem
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.dgvBangDiem = New System.Windows.Forms.DataGridView()
        Me.lblMaSV = New System.Windows.Forms.Label()
        Me.lblTA = New System.Windows.Forms.Label()
        Me.lblTin1 = New System.Windows.Forms.Label()
        Me.lblTin2 = New System.Windows.Forms.Label()
        Me.txtMaSV = New System.Windows.Forms.TextBox()
        Me.txtTA = New System.Windows.Forms.TextBox()
        Me.txtTin1 = New System.Windows.Forms.TextBox()
        Me.txtTin2 = New System.Windows.Forms.TextBox()
        CType(Me.dgvBangDiem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnThem
        '
        Me.btnThem.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(537, 371)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(111, 40)
        Me.btnThem.TabIndex = 0
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'txtSua
        '
        Me.txtSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSua.Location = New System.Drawing.Point(708, 371)
        Me.txtSua.Name = "txtSua"
        Me.txtSua.Size = New System.Drawing.Size(107, 40)
        Me.txtSua.TabIndex = 1
        Me.txtSua.Text = "Sửa"
        Me.txtSua.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(874, 371)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(92, 40)
        Me.btnXoa.TabIndex = 2
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'dgvBangDiem
        '
        Me.dgvBangDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBangDiem.Location = New System.Drawing.Point(12, 27)
        Me.dgvBangDiem.Name = "dgvBangDiem"
        Me.dgvBangDiem.RowHeadersWidth = 51
        Me.dgvBangDiem.RowTemplate.Height = 24
        Me.dgvBangDiem.Size = New System.Drawing.Size(495, 424)
        Me.dgvBangDiem.TabIndex = 3
        '
        'lblMaSV
        '
        Me.lblMaSV.AutoSize = True
        Me.lblMaSV.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaSV.Location = New System.Drawing.Point(532, 41)
        Me.lblMaSV.Name = "lblMaSV"
        Me.lblMaSV.Size = New System.Drawing.Size(68, 25)
        Me.lblMaSV.TabIndex = 4
        Me.lblMaSV.Text = "MaSV"
        '
        'lblTA
        '
        Me.lblTA.AutoSize = True
        Me.lblTA.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTA.Location = New System.Drawing.Point(532, 122)
        Me.lblTA.Name = "lblTA"
        Me.lblTA.Size = New System.Drawing.Size(103, 25)
        Me.lblTA.TabIndex = 5
        Me.lblTA.Text = "Tiếng Anh"
        '
        'lblTin1
        '
        Me.lblTin1.AutoSize = True
        Me.lblTin1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTin1.Location = New System.Drawing.Point(532, 195)
        Me.lblTin1.Name = "lblTin1"
        Me.lblTin1.Size = New System.Drawing.Size(56, 25)
        Me.lblTin1.TabIndex = 6
        Me.lblTin1.Text = "Tin1 "
        '
        'lblTin2
        '
        Me.lblTin2.AutoSize = True
        Me.lblTin2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTin2.Location = New System.Drawing.Point(532, 269)
        Me.lblTin2.Name = "lblTin2"
        Me.lblTin2.Size = New System.Drawing.Size(51, 25)
        Me.lblTin2.TabIndex = 7
        Me.lblTin2.Text = "Tin2"
        '
        'txtMaSV
        '
        Me.txtMaSV.Location = New System.Drawing.Point(641, 44)
        Me.txtMaSV.Name = "txtMaSV"
        Me.txtMaSV.Size = New System.Drawing.Size(325, 22)
        Me.txtMaSV.TabIndex = 8
        '
        'txtTA
        '
        Me.txtTA.Location = New System.Drawing.Point(641, 126)
        Me.txtTA.Name = "txtTA"
        Me.txtTA.Size = New System.Drawing.Size(325, 22)
        Me.txtTA.TabIndex = 9
        '
        'txtTin1
        '
        Me.txtTin1.Location = New System.Drawing.Point(641, 198)
        Me.txtTin1.Name = "txtTin1"
        Me.txtTin1.Size = New System.Drawing.Size(325, 22)
        Me.txtTin1.TabIndex = 10
        '
        'txtTin2
        '
        Me.txtTin2.Location = New System.Drawing.Point(641, 273)
        Me.txtTin2.Name = "txtTin2"
        Me.txtTin2.Size = New System.Drawing.Size(325, 22)
        Me.txtTin2.TabIndex = 11
        '
        'frmBangDiem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1016, 480)
        Me.Controls.Add(Me.txtTin2)
        Me.Controls.Add(Me.txtTin1)
        Me.Controls.Add(Me.txtTA)
        Me.Controls.Add(Me.txtMaSV)
        Me.Controls.Add(Me.lblTin2)
        Me.Controls.Add(Me.lblTin1)
        Me.Controls.Add(Me.lblTA)
        Me.Controls.Add(Me.lblMaSV)
        Me.Controls.Add(Me.dgvBangDiem)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.txtSua)
        Me.Controls.Add(Me.btnThem)
        Me.Name = "frmBangDiem"
        Me.Text = "Bang Diem"
        CType(Me.dgvBangDiem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnThem As Button
    Friend WithEvents txtSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents dgvBangDiem As DataGridView
    Friend WithEvents lblMaSV As Label
    Friend WithEvents lblTA As Label
    Friend WithEvents lblTin1 As Label
    Friend WithEvents lblTin2 As Label
    Friend WithEvents txtMaSV As TextBox
    Friend WithEvents txtTA As TextBox
    Friend WithEvents txtTin1 As TextBox
    Friend WithEvents txtTin2 As TextBox
End Class
