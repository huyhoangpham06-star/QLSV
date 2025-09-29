<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmQLSV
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
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.cboLop = New System.Windows.Forms.DataGridView()
        Me.lblMSV = New System.Windows.Forms.Label()
        Me.lblTen = New System.Windows.Forms.Label()
        Me.lblNgaySinh = New System.Windows.Forms.Label()
        Me.lblLop = New System.Windows.Forms.Label()
        Me.txtMaSV = New System.Windows.Forms.TextBox()
        Me.txtTenSV = New System.Windows.Forms.TextBox()
        Me.txtLop = New System.Windows.Forms.TextBox()
        Me.txtNS = New System.Windows.Forms.TextBox()
        CType(Me.cboLop, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(29, 30)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(62, 16)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Tìm kiếm"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(115, 24)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(355, 22)
        Me.txtSearch.TabIndex = 1
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(492, 23)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = "Tìm kiếm"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(610, 23)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(119, 43)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "Thêm"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Location = New System.Drawing.Point(610, 111)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(119, 43)
        Me.btnUpdate.TabIndex = 4
        Me.btnUpdate.Text = "Sửa"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Location = New System.Drawing.Point(610, 206)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(119, 45)
        Me.btnDelete.TabIndex = 5
        Me.btnDelete.Text = "Xóa"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'cboLop
        '
        Me.cboLop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.cboLop.Location = New System.Drawing.Point(32, 275)
        Me.cboLop.Name = "cboLop"
        Me.cboLop.RowHeadersWidth = 51
        Me.cboLop.RowTemplate.Height = 24
        Me.cboLop.Size = New System.Drawing.Size(581, 229)
        Me.cboLop.TabIndex = 1
        '
        'lblMSV
        '
        Me.lblMSV.AutoSize = True
        Me.lblMSV.Location = New System.Drawing.Point(29, 72)
        Me.lblMSV.Name = "lblMSV"
        Me.lblMSV.Size = New System.Drawing.Size(44, 16)
        Me.lblMSV.TabIndex = 7
        Me.lblMSV.Text = "MaSV"
        '
        'lblTen
        '
        Me.lblTen.AutoSize = True
        Me.lblTen.Location = New System.Drawing.Point(29, 117)
        Me.lblTen.Name = "lblTen"
        Me.lblTen.Size = New System.Drawing.Size(52, 16)
        Me.lblTen.TabIndex = 8
        Me.lblTen.Text = "Tên SV"
        '
        'lblNgaySinh
        '
        Me.lblNgaySinh.AutoSize = True
        Me.lblNgaySinh.Location = New System.Drawing.Point(29, 166)
        Me.lblNgaySinh.Name = "lblNgaySinh"
        Me.lblNgaySinh.Size = New System.Drawing.Size(67, 16)
        Me.lblNgaySinh.TabIndex = 9
        Me.lblNgaySinh.Text = "Ngày sinh"
        '
        'lblLop
        '
        Me.lblLop.AutoSize = True
        Me.lblLop.Location = New System.Drawing.Point(29, 220)
        Me.lblLop.Name = "lblLop"
        Me.lblLop.Size = New System.Drawing.Size(30, 16)
        Me.lblLop.TabIndex = 10
        Me.lblLop.Text = "Lớp"
        '
        'txtMaSV
        '
        Me.txtMaSV.Location = New System.Drawing.Point(115, 66)
        Me.txtMaSV.Name = "txtMaSV"
        Me.txtMaSV.Size = New System.Drawing.Size(355, 22)
        Me.txtMaSV.TabIndex = 11
        '
        'txtTenSV
        '
        Me.txtTenSV.Location = New System.Drawing.Point(115, 111)
        Me.txtTenSV.Name = "txtTenSV"
        Me.txtTenSV.Size = New System.Drawing.Size(355, 22)
        Me.txtTenSV.TabIndex = 12
        '
        'txtLop
        '
        Me.txtLop.Location = New System.Drawing.Point(115, 220)
        Me.txtLop.Name = "txtLop"
        Me.txtLop.Size = New System.Drawing.Size(355, 22)
        Me.txtLop.TabIndex = 13
        '
        'txtNS
        '
        Me.txtNS.Location = New System.Drawing.Point(115, 160)
        Me.txtNS.Name = "txtNS"
        Me.txtNS.Size = New System.Drawing.Size(355, 22)
        Me.txtNS.TabIndex = 14
        '
        'frmQLSV
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 516)
        Me.Controls.Add(Me.txtNS)
        Me.Controls.Add(Me.txtLop)
        Me.Controls.Add(Me.txtTenSV)
        Me.Controls.Add(Me.txtMaSV)
        Me.Controls.Add(Me.lblLop)
        Me.Controls.Add(Me.lblNgaySinh)
        Me.Controls.Add(Me.lblTen)
        Me.Controls.Add(Me.lblMSV)
        Me.Controls.Add(Me.cboLop)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.lblSearch)
        Me.Name = "frmQLSV"
        Me.Text = "QLSV"
        CType(Me.cboLop, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents cboLop As DataGridView
    Friend WithEvents lblMSV As Label
    Friend WithEvents lblTen As Label
    Friend WithEvents lblNgaySinh As Label
    Friend WithEvents lblLop As Label
    Friend WithEvents txtMaSV As TextBox
    Friend WithEvents txtTenSV As TextBox
    Friend WithEvents txtLop As TextBox
    Friend WithEvents txtNS As TextBox
End Class
