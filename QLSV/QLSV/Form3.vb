Imports System.Data.SqlClient
Public Class frmQLSV
    Dim con As SqlConnection
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim cmd As SqlCommand

    Private Sub QLSV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        
        con = New SqlConnection("Data Source=LAPTOP-JMD6ILJG\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True")
        LoadData()

    End Sub

    Private Sub LoadData()
        da = New SqlDataAdapter("SELECT * FROM SinhVien", con)
        dt = New DataTable()
        da.Fill(dt)
        cboLop.DataSource = dt
    End Sub



    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim sql As String = "INSERT INTO SinhVien(MaSV, Hoten, Ngaysinh, Lop) VALUES(@MaSV, @Hoten, @Ngaysinh, @Lop)"
        cmd = New SqlCommand(sql, con)
        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
        cmd.Parameters.AddWithValue("@Hoten", txtTenSV.Text)
        cmd.Parameters.AddWithValue("@Ngaysinh", txtNS.Text)
        cmd.Parameters.AddWithValue("@Lop", txtLop.Text)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        LoadData()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim sql As String = "UPDATE SinhVien SET Hoten=@Hoten, NgaySinh=@NgaySinh, Lop=@Lop WHERE MaSV=@MaSV"
        cmd = New SqlCommand(sql, con)
        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
        cmd.Parameters.AddWithValue("@Hoten", txtTenSV.Text)
        cmd.Parameters.AddWithValue("@NgaySinh", txtNS.Text)
        cmd.Parameters.AddWithValue("@Lop", txtLop.Text)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        LoadData()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
        cmd = New SqlCommand(sql, con)
        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        LoadData()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim sql As String = "SELECT * FROM SinhVien WHERE Hoten LIKE @Hoten"
        da = New SqlDataAdapter(sql, con)
        da.SelectCommand.Parameters.AddWithValue("@Hoten", "%" & txtSearch.Text & "%")
        dt = New DataTable()
        da.Fill(dt)
        cboLop.DataSource = dt
    End Sub
End Class