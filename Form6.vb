Imports System.Data.SqlClient
Public Class Form6
    Dim con As New SqlConnection
    Dim cmd As New SqlCommand()
    Private Sub Form6_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename='C:\Users\Melvin Vincy\Documents\Visual Studio 2008\Projects\blood bank\blood bank\Database1.mdf';Integrated Security=True;User Instance=True"
        con.Open()
        cmd.Connection = con
        cmd.CommandText = "select IdNo from donor"
        Dim dr1 As SqlDataReader
        dr1 = cmd.ExecuteReader
        Do While (dr1.Read)
            ComboBox1.Items.Add(dr1("IdNo"))
        Loop
        dr1.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim dr2 As SqlDataReader
        Dim cmd2 As New SqlCommand
        cmd2.Connection = con
        cmd2.CommandText = "select BloodGroup,Quantity from donor where IdNo=" & ComboBox1.Text & ""
        Dim parameterstate As New SqlParameter("IdNo", SqlDbType.VarChar, 50)
        parameterstate.Direction = ParameterDirection.Input
        parameterstate.Value = ComboBox1.SelectedIndex
        cmd2.Parameters.Add(parameterstate)
        dr2 = cmd2.ExecuteReader
        Do While dr2.Read()
            TextBox1.Text = dr2("BloodGroup")
            TextBox2.Text = dr2("Quantity")

        Loop
        MessageBox.Show("Blood is available")
        dr2.Close()
    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub
End Class