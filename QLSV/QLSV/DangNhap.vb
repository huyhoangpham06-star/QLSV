Imports System.Data.SqlClient
Public Class DangNhap
    Dim con As String = "Data Source=LAPTOP-JMD6ILJG\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True"

    Private Sub btnDN_Click(sender As Object, e As EventArgs) Handles btnDN.Click
        Dim taiKhoan As String = txtTaiKhoan.Text.Trim()
        Dim matKhau As String = txtMatKhau.Text.Trim()

        If taiKhoan = "" OrElse matKhau = "" Then
            MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If KiemTraDangNhap(taiKhoan, matKhau) Then
            Dim mainForm As New frmQLSV()
            mainForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Tài khoản hoặc mật khẩu không đúng.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtMatKhau.Clear()
            txtMatKhau.Focus()
        End If
    End Sub

    Private Function KiemTraDangNhap(username As String, password As String) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM DangNhap WHERE Username=@Username AND Password=@Password"

        Using conn As New SqlConnection(con)
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Password", password)
                conn.Open()
                Dim count As Integer = CInt(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function
End Class