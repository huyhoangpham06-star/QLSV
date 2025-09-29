Imports System.Data.SqlClient
Public Class frmBangDiem
    Dim con As New SqlConnection("Data Source=LAPTOP-JMD6ILJG\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True")

    ' Load dữ liệu bảng điểm lên DataGridView
    Private Sub LoadData()
        Dim da As New SqlDataAdapter("SELECT * FROM BangDiem", con)
        Dim dt As New DataTable()
        da.Fill(dt)
        dgvBangDiem.DataSource = dt
    End Sub

    Private Sub frmBangDiem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim sql As String = "INSERT INTO BangDiem(MaSV, TiengAnh, Tin1, Tin2) VALUES(@MaSV, @TiengAnh, @Tin1, @Tin2)"
        Dim cmd As New SqlCommand(sql, con)

        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
        cmd.Parameters.AddWithValue("@TiengAnh", txtTA.Text)
        cmd.Parameters.AddWithValue("@Tin1", txtTin1.Text)
        cmd.Parameters.AddWithValue("@Tin2", txtTin2.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        LoadData()
    End Sub

    Private Sub txtSua_Click(sender As Object, e As EventArgs) Handles txtSua.Click
        Dim sql As String = "UPDATE BangDiem SET TiengAnh=@TiengAnh, Tin1=@Tin1, Tin2=@Tin2 WHERE MaSV=@MaSV"
        Dim cmd As New SqlCommand(sql, con)

        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
        cmd.Parameters.AddWithValue("@TiengAnh", txtTA.Text)
        cmd.Parameters.AddWithValue("@Tin1", txtTin1.Text)
        cmd.Parameters.AddWithValue("@Tin2", txtTin2.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        LoadData()
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim sql As String = "DELETE FROM BangDiem WHERE MaSV=@MaSV"
        Dim cmd As New SqlCommand(sql, con)

        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        LoadData()
    End Sub
End Class