
Imports System.Data.SqlClient
Public Class Form10
    Dim con As New SqlConnection
    Dim cmd As New SqlCommand()
    Private Sub Form10_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        PictureBox1.Hide()
        Label1.Hide()
        Label2.Hide()
        Label3.Hide()
        Label4.Hide()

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
        cmd2.CommandText = "select Name from donor where IdNo=" & ComboBox1.Text & ""
        Dim parameterstate As New SqlParameter("IdNo", SqlDbType.VarChar, 50)
        parameterstate.Direction = ParameterDirection.Input
        parameterstate.Value = ComboBox1.SelectedIndex
        cmd2.Parameters.Add(parameterstate)
        dr2 = cmd2.ExecuteReader
        Do While dr2.Read()
            Label1.Text = dr2("Name")
           
        Loop
        dr2.Close()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        PictureBox1.Show()
        Label1.Show()
        Label2.Show()
        Label3.Show()
        Label4.Show()
        Label5.Hide()
        Button1.Hide()
        ComboBox1.Hide()
        PictureBox2.Hide()
    End Sub

    Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub PictureBox1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub
End Class
  