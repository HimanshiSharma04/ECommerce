<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProducts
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
        Data1 = New DataGridView()
        picProduct = New PictureBox()
        Button1 = New Button()
        TextBox1 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        CType(Data1, ComponentModel.ISupportInitialize).BeginInit()
        CType(picProduct, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Data1
        ' 
        Data1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Data1.Location = New Point(32, 76)
        Data1.Name = "Data1"
        Data1.RowHeadersWidth = 51
        Data1.Size = New Size(300, 188)
        Data1.TabIndex = 0
        ' 
        ' picProduct
        ' 
        picProduct.Location = New Point(427, 81)
        picProduct.Name = "picProduct"
        picProduct.Size = New Size(304, 183)
        picProduct.TabIndex = 1
        picProduct.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(287, 374)
        Button1.Name = "Button1"
        Button1.Size = New Size(223, 64)
        Button1.TabIndex = 2
        Button1.Text = "ADD TO CART"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(385, 307)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 27)
        TextBox1.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(248, 306)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 28)
        Label1.TabIndex = 4
        Label1.Text = "Quantity"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(265, 20)
        Label2.Name = "Label2"
        Label2.Size = New Size(342, 28)
        Label2.TabIndex = 5
        Label2.Text = "Welcome! Please select a product ✅"
        ' 
        ' frmProducts
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Beige
        ClientSize = New Size(800, 450)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TextBox1)
        Controls.Add(Button1)
        Controls.Add(picProduct)
        Controls.Add(Data1)
        Name = "frmProducts"
        Text = "frmProducts"
        CType(Data1, ComponentModel.ISupportInitialize).EndInit()
        CType(picProduct, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents picProduct As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Data1 As DataGridView
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
End Class
