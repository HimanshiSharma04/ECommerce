Imports System.Data.OleDb
Imports System.Drawing
Imports System.IO
Imports System.Drawing.Printing

Public Class frmOrders


    Private con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\ASVC\ecommerce.accdb")


    Private printOrderText As String = ""


    Private Sub LoadOrders(Optional ByVal searchCustomer As String = "")
        Try
            Dim sql As String = "SELECT * FROM Orders"
            If searchCustomer <> "" Then
                sql &= " WHERE CustomerName LIKE '%" & searchCustomer & "%'"
            End If

            Dim da As New OleDbDataAdapter(sql, con)
            Dim dt As New DataTable()
            da.Fill(dt)

            dgvOrders.DataSource = dt
            dgvOrders.AutoResizeColumns()

        Catch ex As Exception
            MsgBox("Error loading orders: " & ex.Message)
        End Try
    End Sub


    Private Sub frmOrders_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOrders()
    End Sub


    Private Sub dgvOrders_SelectionChanged(sender As Object, e As EventArgs) Handles dgvOrders.SelectionChanged
        Try
            If dgvOrders.CurrentRow Is Nothing Then Exit Sub


            Dim qrPath As String = dgvOrders.CurrentRow.Cells("QrPath").Value.ToString()


            Dim custName As String = dgvOrders.CurrentRow.Cells("CustomerName").Value.ToString()
            Dim totalAmt As Double = Convert.ToDouble(dgvOrders.CurrentRow.Cells("TotalAmount").Value)
            Dim orderDate As DateTime = Convert.ToDateTime(dgvOrders.CurrentRow.Cells("OrderDate").Value)
            printOrderText = $"Order Invoice" & vbCrLf &
                             $"------------------------------" & vbCrLf &
                             $"Customer: {custName}" & vbCrLf &
                             $"Total: ₹{totalAmt:0.00}" & vbCrLf &
                             $"Order Date: {orderDate}" & vbCrLf &
                             $"------------------------------"


            If File.Exists(qrPath) Then
                picQR.Image = Image.FromFile(qrPath)
                picQR.SizeMode = PictureBoxSizeMode.StretchImage
            Else
                picQR.Image = Nothing
            End If

        Catch ex As Exception
            picQR.Image = Nothing
            printOrderText = ""
        End Try
    End Sub


    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadOrders()
    End Sub


    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If printOrderText = "" Then
            MsgBox("Select an order first to print!")
            Exit Sub
        End If


        PrintPreviewDialog49.Document = PrintDocument49
        PrintPreviewDialog49.ShowDialog()
    End Sub
    Private Sub PrintDocument49_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument49.PrintPage
        Try

            e.Graphics.DrawString(printOrderText, New Font("Arial", 12, FontStyle.Bold), Brushes.Black, 50, 50)


            If picQR.Image IsNot Nothing Then
                e.Graphics.DrawImage(picQR.Image, 50, 150, 200, 200)
            End If

        Catch ex As Exception
            MsgBox("Print error: " & ex.Message)
        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class