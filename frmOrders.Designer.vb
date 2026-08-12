<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOrders
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOrders))
        dgvOrders = New DataGridView()
        picQR = New PictureBox()
        btnLoad = New Button()
        btnPrint = New Button()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        PrintDocument2 = New Printing.PrintDocument()
        PrintDocument49 = New Printing.PrintDocument()
        PrintPreviewDialog49 = New PrintPreviewDialog()
        Label1 = New Label()
        CType(dgvOrders, ComponentModel.ISupportInitialize).BeginInit()
        CType(picQR, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvOrders
        ' 
        dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvOrders.Location = New Point(33, 162)
        dgvOrders.Margin = New Padding(4, 5, 4, 5)
        dgvOrders.Name = "dgvOrders"
        dgvOrders.RowHeadersWidth = 51
        dgvOrders.Size = New Size(450, 263)
        dgvOrders.TabIndex = 0
        ' 
        ' picQR
        ' 
        picQR.Location = New Point(712, 174)
        picQR.Margin = New Padding(4, 5, 4, 5)
        picQR.Name = "picQR"
        picQR.Size = New Size(366, 201)
        picQR.TabIndex = 1
        picQR.TabStop = False
        ' 
        ' btnLoad
        ' 
        btnLoad.Location = New Point(342, 547)
        btnLoad.Margin = New Padding(4, 5, 4, 5)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(195, 125)
        btnLoad.TabIndex = 2
        btnLoad.Text = "Load Data"
        btnLoad.UseVisualStyleBackColor = True
        ' 
        ' btnPrint
        ' 
        btnPrint.Location = New Point(686, 507)
        btnPrint.Margin = New Padding(4, 5, 4, 5)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(300, 140)
        btnPrint.TabIndex = 3
        btnPrint.Text = " Print Bill"
        btnPrint.UseVisualStyleBackColor = True
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' PrintDocument49
        ' 
        ' 
        ' PrintPreviewDialog49
        ' 
        PrintPreviewDialog49.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog49.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog49.ClientSize = New Size(400, 300)
        PrintPreviewDialog49.Enabled = True
        PrintPreviewDialog49.Icon = CType(resources.GetObject("PrintPreviewDialog49.Icon"), Icon)
        PrintPreviewDialog49.Name = "PrintPreviewDialog49"
        PrintPreviewDialog49.Visible = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(507, 72)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(170, 28)
        Label1.TabIndex = 4
        Label1.Text = "Place Your Order"
        ' 
        ' frmOrders
        ' 
        AutoScaleDimensions = New SizeF(12F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Beige
        ClientSize = New Size(1200, 953)
        Controls.Add(Label1)
        Controls.Add(btnPrint)
        Controls.Add(btnLoad)
        Controls.Add(picQR)
        Controls.Add(dgvOrders)
        Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4, 5, 4, 5)
        Name = "frmOrders"
        Text = "frmOrders"
        CType(dgvOrders, ComponentModel.ISupportInitialize).EndInit()
        CType(picQR, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvOrders As DataGridView
    Friend WithEvents picQR As PictureBox
    Friend WithEvents btnLoad As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintDocument2 As Printing.PrintDocument
    Friend WithEvents PrintDocument49 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog49 As PrintPreviewDialog
    Friend WithEvents Label1 As Label
End Class
