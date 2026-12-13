
Imports System.Data.SqlClient
Public Class Form7
    Dim con As New SqlConnection
    Dim cmd As New SqlCommand()

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim dr2 As SqlDataReader
        Dim cmd2 As New SqlCommand
        cmd2.Connection = con
        cmd2.CommandText = "select Id,Reqgroup,Quantity from acceptor where Name=" & ComboBox1.Text & ""
        Dim parameterstate As New SqlParameter("Name", SqlDbType.VarChar, 50)
        parameterstate.Direction = ParameterDirection.Input
        parameterstate.Value = ComboBox1.SelectedIndex
        cmd2.Parameters.Add(parameterstate)
        dr2 = cmd2.ExecuteReader
        Do While dr2.Read()
            TextBox1.Text = dr2("Id")
            TextBox2.Text = dr2("Reqgroup")
            TextBox3.Text = dr2("Quantity")
        Loop
        dr2.Close()

    End Sub

    Private Sub Form7_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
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


    Private Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        Form8.Show()

    End Sub

    Private Sub Button1_Click_1(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        If TextBox2.Text = "O+" And TextBox3.Text = "250ml" Then
            RichTextBox1.Text = "450"

        ElseIf TextBox2.Text = "AB+" And TextBox3.Text = "250ml" Then
            RichTextBox1.Text = "450"

        ElseIf TextBox2.Text = "O-" And TextBox3.Text = "250ml" Then
            RichTextBox1.Text = "450"

        ElseIf TextBox2.Text = "AB-" And TextBox3.Text = "250ml" Then
            RichTextBox1.Text = "550"

        ElseIf TextBox2.Text = "B+" And TextBox3.Text = "250ml" Then
            RichTextBox1.Text = "450"

        ElseIf TextBox2.Text = "B-" And TextBox3.Text = "250ml" Then
            RichTextBox1.Text = "450"

        ElseIf TextBox2.Text = "O+" And TextBox3.Text = "350ml" Then
            RichTextBox1.Text = "550"

        ElseIf TextBox2.Text = "AB+" And TextBox3.Text = "350ml" Then
            RichTextBox1.Text = "550"

        ElseIf TextBox2.Text = "O-" And TextBox3.Text = "350ml" Then
            RichTextBox1.Text = "550"

        ElseIf TextBox2.Text = "A-" And TextBox3.Text = "350ml" Then
            RichTextBox1.Text = "650"

        ElseIf TextBox2.Text = "B+" And TextBox3.Text = "350ml" Then
            RichTextBox1.Text = "550"

        ElseIf TextBox2.Text = "B-" And TextBox3.Text = "350ml" Then
            RichTextBox1.Text = "550"

        End If
        MsgBox(TextBox2.Text + TextBox3.Text)

        If ((TextBox2.Text = "O+") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "450"

        ElseIf ((TextBox2.Text = "AB+") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "450"

        ElseIf ((TextBox2.Text = "O-") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "450"

        ElseIf ((TextBox2.Text = "AB-") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "550"

        ElseIf ((TextBox2.Text = "B+") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "450"

        ElseIf ((TextBox2.Text = "B-") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "450"

        ElseIf ((TextBox2.Text = "A-") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "500"
        ElseIf ((TextBox2.Text = "A+") And (TextBox3.Text = "250ml")) Then
            RichTextBox1.Text = "500"

        ElseIf ((TextBox2.Text = "O+") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "550"

        ElseIf ((TextBox2.Text = "AB+") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "550"

        ElseIf ((TextBox2.Text = "O-") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "550"

        ElseIf ((TextBox2.Text = "A-") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "650"

        ElseIf ((TextBox2.Text = "B+") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "550"

        ElseIf ((TextBox2.Text = "B-") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "550"
        ElseIf ((TextBox2.Text = "AB-") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "600"
        ElseIf ((TextBox2.Text = "A+") And (TextBox3.Text = "350ml")) Then
            RichTextBox1.Text = "600"

        End If

    End Sub

    Private Sub TextBox4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class