Imports System.Data.SqlClient
Public Class Form3
    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("A+")
        ComboBox1.Items.Add("A-")
        ComboBox1.Items.Add("B+")
        ComboBox1.Items.Add("B-")
        ComboBox1.Items.Add("AB+")
        ComboBox1.Items.Add("AB-")
        ComboBox1.Items.Add("O+")
        ComboBox1.Items.Add("O-")
        ComboBox2.Items.Add("voluntary")
        ComboBox2.Items.Add("involuntary")
        ComboBox3.Items.Add("250ml")
        ComboBox3.Items.Add("350ml")
    End Sub
    
    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Form2.Show()
        Me.Visible = False
        Dim con As New SqlConnection

        Dim cmd As New SqlCommand()
        Dim constring As String = "Data Source=.\SQLEXPRESS;AttachDbFilename='C:\Users\Melvin Vincy\Documents\Visual Studio 2008\Projects\blood bank\blood bank\Database1.mdf';Integrated Security=True;User Instance=True"
        con = New SqlConnection(constring)

        con.Open()
        cmd.Connection = con
        cmd.CommandText = "insert into donor(Name,IdNo,doorNo,Gender,BloodGroup,MobileNo,Status,Email,City,Pincode,Quantity)values(@Name,@IdNo,@doorNo,@Gender,@BloodGroup,@MobileNo,@Status,@Email,@City,@Pincode,@Quantity)"
        Dim paramName As New SqlParameter("@Name", SqlDbType.VarChar, 50)
        paramName.Value = TextBox1.Text
        Dim paramIdNo As New SqlParameter("@IdNo", SqlDbType.VarChar, 50)
        paramIdNo.Value = TextBox2.Text
        Dim paramdoorNo As New SqlParameter("@doorNo", SqlDbType.VarChar, 50)
        paramdoorNo.Value = TextBox3.Text
        Dim paramGender As New SqlParameter("@Gender", SqlDbType.VarChar, 50)
        paramGender.Value = RadioButton1.Checked Or RadioButton2.Checked
        Dim paramBloodGroup As New SqlParameter("@BloodGroup", SqlDbType.VarChar, 50)
        paramBloodGroup.Value = ComboBox1.SelectedItem
        Dim paramMobileNo As New SqlParameter("@MobileNo", SqlDbType.VarChar, 50)
        paramMobileNo.Value = TextBox4.Text
        Dim paramStatus As New SqlParameter("@Status", SqlDbType.VarChar, 50)
        paramStatus.Value = ComboBox2.SelectedItem
        Dim paramEmail As New SqlParameter("@Email", SqlDbType.VarChar, 50)
        paramEmail.Value = TextBox5.Text
        Dim paramCity As New SqlParameter("@City", SqlDbType.VarChar, 50)
        paramCity.Value = TextBox6.Text
        Dim paramPincode As New SqlParameter("@Pincode", SqlDbType.VarChar, 50)
        paramPincode.Value = TextBox7.Text
        Dim paramQuantity As New SqlParameter("@Quantity", SqlDbType.VarChar, 50)
        paramQuantity.Value = ComboBox3.SelectedItem
        cmd.Parameters.Add(paramName)
        cmd.Parameters.Add(paramIdNo)
        cmd.Parameters.Add(paramdoorNo)
        cmd.Parameters.Add(paramGender)
        cmd.Parameters.Add(paramBloodGroup)
        cmd.Parameters.Add(paramMobileNo)
        cmd.Parameters.Add(paramStatus)
        cmd.Parameters.Add(paramEmail)
        cmd.Parameters.Add(paramCity)
        cmd.Parameters.Add(paramPincode)
        cmd.Parameters.Add(paramQuantity)
        Dim da As New SqlDataAdapter
        da.InsertCommand = cmd
        da.InsertCommand.ExecuteNonQuery()
        MessageBox.Show("INSERTION SUCCESSFUL")

    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub
End Class