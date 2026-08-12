<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddProduct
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
        txtProductName = New TextBox()
        txtPrice = New TextBox()
        txtQuantity = New TextBox()
        btnUploadImage = New Button()
        btnSaveProduct = New Button()
        picProduct = New PictureBox()
        lblProductName = New Label()
        lblPrice = New Label()
        lblQuantity = New Label()
        Label1 = New Label()
        CType(picProduct, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtProductName
        ' 
        txtProductName.Location = New Point(337, 108)
        txtProductName.Name = "txtProductName"
        txtProductName.Size = New Size(125, 27)
        txtProductName.TabIndex = 0
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(337, 160)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(125, 27)
        txtPrice.TabIndex = 1
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Location = New Point(337, 235)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(125, 27)
        txtQuantity.TabIndex = 2
        ' 
        ' btnUploadImage
        ' 
        btnUploadImage.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnUploadImage.Location = New Point(127, 323)
        btnUploadImage.Name = "btnUploadImage"
        btnUploadImage.Size = New Size(157, 89)
        btnUploadImage.TabIndex = 3
        btnUploadImage.Text = "Upload Product Image"
        btnUploadImage.UseVisualStyleBackColor = True
        ' 
        ' btnSaveProduct
        ' 
        btnSaveProduct.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSaveProduct.Location = New Point(351, 323)
        btnSaveProduct.Name = "btnSaveProduct"
        btnSaveProduct.Size = New Size(111, 79)
        btnSaveProduct.TabIndex = 4
        btnSaveProduct.Text = "Save Product"
        btnSaveProduct.UseVisualStyleBackColor = True
        ' 
        ' picProduct
        ' 
        picProduct.Location = New Point(537, 118)
        picProduct.Name = "picProduct"
        picProduct.Size = New Size(240, 213)
        picProduct.TabIndex = 5
        picProduct.TabStop = False
        ' 
        ' lblProductName
        ' 
        lblProductName.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblProductName.Location = New Point(118, 104)
        lblProductName.Name = "lblProductName"
        lblProductName.Size = New Size(166, 50)
        lblProductName.TabIndex = 6
        lblProductName.Text = "ProductName"
        ' 
        ' lblPrice
        ' 
        lblPrice.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblPrice.Location = New Point(127, 160)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(166, 50)
        lblPrice.TabIndex = 7
        lblPrice.Text = "Price"
        ' 
        ' lblQuantity
        ' 
        lblQuantity.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblQuantity.Location = New Point(127, 235)
        lblQuantity.Name = "lblQuantity"
        lblQuantity.Size = New Size(166, 50)
        lblQuantity.TabIndex = 8
        lblQuantity.Text = "Quantity"
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(198, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(384, 66)
        Label1.TabIndex = 9
        Label1.Text = "ADD a Product!"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmAddProduct
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Beige
        ClientSize = New Size(800, 450)
        Controls.Add(Label1)
        Controls.Add(lblQuantity)
        Controls.Add(lblPrice)
        Controls.Add(lblProductName)
        Controls.Add(picProduct)
        Controls.Add(btnSaveProduct)
        Controls.Add(btnUploadImage)
        Controls.Add(txtQuantity)
        Controls.Add(txtPrice)
        Controls.Add(txtProductName)
        Name = "frmAddProduct"
        Text = "frmAddProduct"
        CType(picProduct, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtProductName As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents btnUploadImage As Button
    Friend WithEvents btnSaveProduct As Button
    Friend WithEvents picProduct As PictureBox
    Friend WithEvents lblProductName As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents Label1 As Label
End Class
