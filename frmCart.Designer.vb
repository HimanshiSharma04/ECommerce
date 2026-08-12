<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCart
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
        dgvCart = New DataGridView()
        lblTotal = New Label()
        btnRemove = New Button()
        btnPlaceOrder = New Button()
        picQr = New PictureBox()
        TextBox1 = New TextBox()
        Label1 = New Label()
        CType(dgvCart, ComponentModel.ISupportInitialize).BeginInit()
        CType(picQr, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvCart
        ' 
        dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvCart.Location = New Point(46, 131)
        dgvCart.Name = "dgvCart"
        dgvCart.RowHeadersWidth = 51
        dgvCart.Size = New Size(300, 188)
        dgvCart.TabIndex = 0
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(268, 82)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(153, 28)
        lblTotal.TabIndex = 1
        lblTotal.Text = "Custmor Name"
        ' 
        ' btnRemove
        ' 
        btnRemove.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnRemove.Location = New Point(398, 345)
        btnRemove.Name = "btnRemove"
        btnRemove.Size = New Size(191, 80)
        btnRemove.TabIndex = 2
        btnRemove.Text = "Remove Selected Items"
        btnRemove.UseVisualStyleBackColor = True
        ' 
        ' btnPlaceOrder
        ' 
        btnPlaceOrder.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnPlaceOrder.Location = New Point(192, 345)
        btnPlaceOrder.Name = "btnPlaceOrder"
        btnPlaceOrder.Size = New Size(182, 80)
        btnPlaceOrder.TabIndex = 3
        btnPlaceOrder.Text = "Place Order"
        btnPlaceOrder.UseVisualStyleBackColor = True
        ' 
        ' picQr
        ' 
        picQr.Location = New Point(452, 131)
        picQr.Name = "picQr"
        picQr.Size = New Size(300, 174)
        picQr.TabIndex = 4
        picQr.TabStop = False
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(439, 83)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 27)
        TextBox1.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Sienna
        Label1.Location = New Point(268, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(300, 31)
        Label1.TabIndex = 6
        Label1.Text = "Welcome! This is Your Cart"
        ' 
        ' frmCart
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Beige
        ClientSize = New Size(810, 450)
        Controls.Add(Label1)
        Controls.Add(TextBox1)
        Controls.Add(picQr)
        Controls.Add(btnPlaceOrder)
        Controls.Add(btnRemove)
        Controls.Add(lblTotal)
        Controls.Add(dgvCart)
        Name = "frmCart"
        Text = "frmCart"
        CType(dgvCart, ComponentModel.ISupportInitialize).EndInit()
        CType(picQr, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvCart As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnPlaceOrder As Button
    Friend WithEvents picQr As PictureBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label1 As Label
End Class
