
Imports System.Data.SqlClient
Public Class Form4

    
    Private Sub Label4_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Form4_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("A+")
        ComboBox1.Items.Add("A-")
        ComboBox1.Items.Add("B+")
        ComboBox1.Items.Add("B-")
        ComboBox1.Items.Add("AB+")
        ComboBox1.Items.Add("AB-")
        ComboBox1.Items.Add("O+")
        ComboBox1.Items.Add("O-")
        ComboBox2.Items.Add("250ml")
        ComboBox2.Items.Add("350ml")
        Dim con As New SqlConnection
        Dim constring As String = "Data Source=.\SQLEXPRESS;AttachDbFilename='C:\Users\Melvin Vincy\Documents\Visual Studio 2008\Projects\blood bank\blood bank\Database1.mdf';Integrated Security=True;User Instance=True"
        con = New SqlConnection(constring)
        con.Open()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim con As New SqlConnection

        Dim cmd As New SqlCommand()
        Dim constring As String = "Data Source=.\SQLEXPRESS;AttachDbFilename='C:\Users\Melvin Vincy\Documents\Visual Studio 2008\Projects\blood bank\blood bank\Database1.mdf';Integrated Security=True;User Instance=True "
        con = New SqlConnection(constring)

        con.Open()

        cmd.Connection = con
        cmd.CommandText = "insert into acceptor(Id,Name,Reqgroup,Quantity,Dob) values(@Id,@Name,@Reqgroup,@Quantity,@Dob)"
        Dim paramId As New SqlParameter("@Id", SqlDbType.VarChar, 50)

        paramId.Value = TextBox2.Text
        Dim paramName As New SqlParameter("@Name", SqlDbType.VarChar, 50)

        paramName.Value = TextBox1.Text
        Dim paramReqgroup As New SqlParameter("@Reqgroup", SqlDbType.VarChar, 50)

        paramReqgroup.Value = ComboBox1.SelectedItem
        Dim paramQuantity As New SqlParameter("@Quantity", SqlDbType.VarChar, 50)

        paramQuantity.Value = ComboBox2.SelectedItem
        Dim paramDob As New SqlParameter("@Dob", SqlDbType.DateTime)
        paramDob.Value = DateTimePicker1.Value.Date

        cmd.Parameters.Add(paramid)
        cmd.Parameters.Add(paramName)
        cmd.Parameters.Add(paramReqgroup)
        cmd.Parameters.Add(paramQuantity)
        cmd.Parameters.Add(paramDob)
        Dim da As New SqlDataAdapter
        da.InsertCommand = cmd
        da.InsertCommand.ExecuteNonQuery()
        MessageBox.Show("INSERT")

    End Sub
End Class