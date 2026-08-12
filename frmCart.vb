Imports System.Data.OleDb
Imports System.Drawing
Imports ZXing.Windows.Compatibility

Public Class frmCart


    Public con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\ASVC\Ecommerce.accdb")


    Private Sub frmCart_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCart()
    End Sub


    Public Sub LoadCart()
        Try
            Dim da As New OleDbDataAdapter("SELECT CartID, ProductName, Price, Quantity FROM tblCart", con)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvCart.DataSource = dt
            dgvCart.AutoResizeColumns()

        Catch ex As Exception
            MsgBox("Error loading cart: " & ex.Message)
        End Try
    End Sub


    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            If dgvCart.CurrentRow Is Nothing Then
                MsgBox("Select a product first!")
                Exit Sub
            End If

            Dim cartID As Integer = Convert.ToInt32(dgvCart.CurrentRow.Cells("CartID").Value)

            Dim cmd As New OleDbCommand("DELETE FROM tblCart WHERE CartID=@id", con)
            cmd.Parameters.AddWithValue("@id", cartID)

            con.Open()
            cmd.ExecuteNonQuery()

            MsgBox("Item removed from cart!")
            LoadCart()

        Catch ex As Exception
            MsgBox("Error removing item: " & ex.Message)

        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


    Private Sub btnPlaceOrder_Click(sender As Object, e As EventArgs) Handles btnPlaceOrder.Click
        Try

            Dim customerName As String = TextBox1.Text.Trim()
            If customerName = "" Then
                MsgBox("Enter customer name!")
                Exit Sub
            End If


            Dim total As Double = 0
            For Each row As DataGridViewRow In dgvCart.Rows
                If Not row.IsNewRow Then
                    total += Convert.ToDouble(row.Cells("Price").Value) *
                             Convert.ToInt32(row.Cells("Quantity").Value)
                End If
            Next

            If total = 0 Then
                MsgBox("Your cart is empty!")
                Exit Sub
            End If


            Dim qrText As String = "Customer: " & customerName & vbCrLf &
                                   "Total: ₹" & total.ToString("0.00")

            Dim qrPath As String = "C:\ASVC\QR_Order_" &
                                   DateTime.Now.ToString("yyyyMMddHHmmss") & ".png"


            Dim writer As New BarcodeWriter()
            writer.Format = ZXing.BarcodeFormat.QR_CODE

            Dim bmpQR As Bitmap = writer.Write(qrText)


            picQr.Image = Nothing
            picQr.Image = bmpQR
            picQr.SizeMode = PictureBoxSizeMode.StretchImage


            bmpQR.Save(qrPath)


            Dim sql As String = "INSERT INTO Orders (CustomerName, TotalAmount, OrderDate, QrPath) VALUES (?, ?, ?, ?)"

            Dim cmdOrder As New OleDbCommand(sql, con)

            cmdOrder.Parameters.Add("?", OleDbType.VarChar).Value = customerName
            cmdOrder.Parameters.Add("?", OleDbType.Double).Value = CDbl(total)
            cmdOrder.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now
            cmdOrder.Parameters.Add("?", OleDbType.VarChar).Value = qrPath

            con.Open()
            cmdOrder.ExecuteNonQuery()

            MsgBox("Order placed successfully! QR generated ✅")



            LoadCart()

        Catch ex As Exception
            MsgBox("Error placing order: " & ex.Message)

        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub
End Class