

Imports System.Data.SqlClient
Public Class Form8
    Dim con As New SqlConnection()
    Dim cmd As New SqlCommand()
    Private Sub Form8_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename='C:\Users\Melvin Vincy\Documents\Visual Studio 2008\Projects\blood bank\blood bank\Database1.mdf';Integrated Security=True;User Instance=True"
        con.Open()
        cmd.Connection = con
        cmd.CommandText = "select Name from acceptor"
        Dim dr1 As SqlDataReader
        dr1 = cmd.ExecuteReader
        Do While (dr1.Read)
            ComboBox1.Items.Add(dr1("Name"))
        Loop
        dr1.Close()

    End Sub

    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked = True Then

            MessageBox.Show("wishing you a speedy recovery")
        End If
        If RadioButton2.Checked = True Then
            InputBox("enter the card number")
            MessageBox.Show("wishing you a speedy recovery")
        End If
    End Sub

    Private Sub Label1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim dr2 As SqlDataReader
        Dim cmd2 As New SqlCommand
        cmd2.Connection = con
        cmd2.CommandText = "select Id from acceptor where Name=" & ComboBox1.Text & ""
        Dim parameterstate As New SqlParameter("Name", SqlDbType.VarChar, 50)
        parameterstate.Direction = ParameterDirection.Input
        parameterstate.Value = ComboBox1.SelectedIndex
        cmd2.Parameters.Add(parameterstate)
        dr2 = cmd2.ExecuteReader
        Do While dr2.Read()
            TextBox1.Text = dr2("Id")

        Loop
        dr2.Close()
    End Sub
End Class