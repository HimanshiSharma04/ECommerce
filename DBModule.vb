Imports System.Data.OleDb

Module DBModule
    Public con As New OleDbConnection


    Public Sub ConnectDB()
        Try
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

            con.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\ASVC\Ecommerce.accdb"
            con.Open()

            MsgBox("Database Connected Successfully!")

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Module