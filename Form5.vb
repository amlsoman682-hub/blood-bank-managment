Imports System.Data.SqlClient
Public Class Form5
    
    Dim con As New SqlConnection
    Dim cmd As New SqlCommand()
    Private Sub Form5_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        con.ConnectionString = "Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\yuvashreesarala\documents\visual studio 2012\Projects\bloodbank\bloodbank\Database1.mdf;Integrated Security=True"
        con.Open()
        cmd.Connection = con
        cmd.CommandText = "select id from donor"
        Dim dr1 As SqlDataReader
        dr1 = cmd.ExecuteReader
        Do While (dr1.Read)
            ComboBox1.Items.Add(dr1("id"))
        Loop
        dr1.Close()
    End Sub
End Class