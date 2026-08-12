Imports System.Data.OleDb
Imports System.IO

Public Class frmAddProduct


    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\ASVC\ecommerce.accdb")
    Dim imagePath As String = ""
    Private Sub btnUploadImage_Click(sender As Object, e As EventArgs) Handles btnUploadImage.Click
        Dim ofd As New OpenFileDialog
        ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        If ofd.ShowDialog() = DialogResult.OK Then
            imagePath = ofd.FileName
            picProduct.Image = Image.FromFile(imagePath)
            picProduct.SizeMode = PictureBoxSizeMode.StretchImage
        End If
    End Sub


    Private Sub btnSaveProduct_Click(sender As Object, e As EventArgs) Handles btnSaveProduct.Click
        Try

            If txtProductName.Text = "" Or txtPrice.Text = "" Or txtQuantity.Text = "" Or imagePath = "" Then
                MsgBox("Please fill all fields and upload image!", MsgBoxStyle.Exclamation)
                Exit Sub
            End If


            Dim imgFolder As String = "C:\ASVC\ProductImages\"
            If Not Directory.Exists(imgFolder) Then Directory.CreateDirectory(imgFolder)
            Dim imgFileName As String = Path.Combine(imgFolder, Path.GetFileName(imagePath))
            File.Copy(imagePath, imgFileName, True)

            ' Insert into Products table
            Dim cmd As New OleDbCommand("INSERT INTO tblProducts (ProductName, Price, Quantity, ImagePath) VALUES (?, ?, ?, ?)", con)
            cmd.Parameters.AddWithValue("?", txtProductName.Text)
            cmd.Parameters.AddWithValue("?", CDbl(txtPrice.Text))
            cmd.Parameters.AddWithValue("?", CInt(txtQuantity.Text))
            cmd.Parameters.AddWithValue("?", imgFileName)

            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            MsgBox("Product saved successfully!", MsgBoxStyle.Information)


            txtProductName.Text = ""
            txtPrice.Text = ""
            txtQuantity.Text = ""
            picProduct.Image = Nothing
            imagePath = ""

        Catch ex As Exception
            MsgBox("Error saving product: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


End Class