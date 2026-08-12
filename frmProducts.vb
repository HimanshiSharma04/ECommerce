Imports System.Data.OleDb

Public Class frmProducts

    Private Sub frmProducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        LoadProducts()
    End Sub

    Public Sub LoadProducts()
        Try

            Dim da As New OleDbDataAdapter("SELECT ProductName, Price, Quantity, ImagePath FROM tblProducts", con)
            Dim dt As New DataTable()
            da.Fill(dt)


            Data1.DataSource = dt


            If Data1.Columns.Contains("ImagePath") Then
                Data1.Columns("ImagePath").Visible = False
            End If


            Data1.AutoResizeColumns()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub


    Private Sub Data1_SelectionChanged(sender As Object, e As EventArgs) Handles Data1.SelectionChanged
        Try
            If Data1.CurrentRow IsNot Nothing Then
                Dim imgPath As String = Data1.CurrentRow.Cells("ImagePath").Value.ToString()
                If IO.File.Exists(imgPath) Then
                    picProduct.Image = Image.FromFile(imgPath)
                    picProduct.SizeMode = PictureBoxSizeMode.StretchImage
                Else
                    picProduct.Image = Nothing
                End If
            End If
        Catch ex As Exception
            picProduct.Image = Nothing
        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            If Data1.CurrentRow Is Nothing Then
                MsgBox("Please select a product first!")
                Exit Sub
            End If


            Dim prodName As String = Data1.CurrentRow.Cells("ProductName").Value.ToString()
            Dim price As Double = Convert.ToDouble(Data1.CurrentRow.Cells("Price").Value)
            Dim stockQty As Integer = Convert.ToInt32(Data1.CurrentRow.Cells("Quantity").Value)


            Dim qty As Integer
            If Not Integer.TryParse(TextBox1.Text, qty) Then
                MsgBox("Enter valid quantity!")
                Exit Sub
            End If


            If qty > stockQty Then
                MsgBox("Not enough stock!")
                Exit Sub
            End If


            If con.State = ConnectionState.Closed Then
                con.Open()
            End If


            Dim sql As String = "INSERT INTO [tblProducts] ([ProductName], [Price], [Quantity]) VALUES (@name, @price, @qty)"
            Dim cmd As New OleDbCommand(sql, con)
            cmd.Parameters.AddWithValue("@name", prodName)
            cmd.Parameters.AddWithValue("@price", price)
            cmd.Parameters.AddWithValue("@qty", qty)
            cmd.ExecuteNonQuery()

            MsgBox("Product added to cart successfully!")

        Catch ex As Exception
            MsgBox("Error adding to cart: " & ex.Message)
        End Try
    End Sub



End Class