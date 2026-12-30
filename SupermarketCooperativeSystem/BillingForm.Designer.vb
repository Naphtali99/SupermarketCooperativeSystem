Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BillingForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.cboCategory = New System.Windows.Forms.ComboBox()
        Me.lblQty = New System.Windows.Forms.Label()
        Me.txtQuantity = New System.Windows.Forms.TextBox()
        Me.lblServices = New System.Windows.Forms.Label()
        Me.chkDelivery = New System.Windows.Forms.CheckBox()
        Me.chkGift = New System.Windows.Forms.CheckBox()
        Me.chkInstall = New System.Windows.Forms.CheckBox()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblProductCap = New System.Windows.Forms.Label()
        Me.lblProduct = New System.Windows.Forms.Label()
        Me.lblServiceCap = New System.Windows.Forms.Label()
        Me.lblService = New System.Windows.Forms.Label()
        Me.lblSubCap = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblVatCap = New System.Windows.Forms.Label()
        Me.lblVat = New System.Windows.Forms.Label()
        Me.lblFinalCap = New System.Windows.Forms.Label()
        Me.lblFinal = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        Me.lblName.Name = "lblName"
        Me.lblName.Location = New System.Drawing.Point(25, 23)
        Me.lblName.TabIndex = 0
        Me.lblName.Text = "Customer Name:"
        Me.lblName.AutoSize = True
        Me.txtName.Name = "txtName"
        Me.txtName.Location = New System.Drawing.Point(170, 20)
        Me.txtName.TabIndex = 1
        Me.txtName.Size = New System.Drawing.Size(220, 23)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Location = New System.Drawing.Point(25, 58)
        Me.lblCategory.TabIndex = 2
        Me.lblCategory.Text = "Product Category:"
        Me.lblCategory.AutoSize = True
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.Location = New System.Drawing.Point(170, 55)
        Me.cboCategory.TabIndex = 3
        Me.cboCategory.Size = New System.Drawing.Size(220, 23)
        Me.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.lblQty.Name = "lblQty"
        Me.lblQty.Location = New System.Drawing.Point(25, 93)
        Me.lblQty.TabIndex = 4
        Me.lblQty.Text = "Quantity Purchased:"
        Me.lblQty.AutoSize = True
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Location = New System.Drawing.Point(170, 90)
        Me.txtQuantity.TabIndex = 5
        Me.txtQuantity.Size = New System.Drawing.Size(220, 23)
        Me.lblServices.Name = "lblServices"
        Me.lblServices.Location = New System.Drawing.Point(25, 130)
        Me.lblServices.TabIndex = 6
        Me.lblServices.Text = "Additional Services:"
        Me.lblServices.AutoSize = True
        Me.chkDelivery.Name = "chkDelivery"
        Me.chkDelivery.Location = New System.Drawing.Point(170, 128)
        Me.chkDelivery.TabIndex = 7
        Me.chkDelivery.Text = "Home Delivery (80)"
        Me.chkDelivery.AutoSize = True
        Me.chkGift.Name = "chkGift"
        Me.chkGift.Location = New System.Drawing.Point(170, 156)
        Me.chkGift.TabIndex = 8
        Me.chkGift.Text = "Gift Packaging (40)"
        Me.chkGift.AutoSize = True
        Me.chkInstall.Name = "chkInstall"
        Me.chkInstall.Location = New System.Drawing.Point(170, 184)
        Me.chkInstall.TabIndex = 9
        Me.chkInstall.Text = "Product Installation (120)"
        Me.chkInstall.AutoSize = True
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Location = New System.Drawing.Point(25, 220)
        Me.btnCalculate.TabIndex = 10
        Me.btnCalculate.Size = New System.Drawing.Size(120, 34)
        Me.btnCalculate.Text = "Calculate Bill"
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Location = New System.Drawing.Point(150, 220)
        Me.btnClear.TabIndex = 11
        Me.btnClear.Size = New System.Drawing.Size(120, 34)
        Me.btnClear.Text = "Clear"
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Location = New System.Drawing.Point(270, 220)
        Me.btnBack.TabIndex = 12
        Me.btnBack.Size = New System.Drawing.Size(120, 34)
        Me.btnBack.Text = "Back"
        Me.lblProductCap.Name = "lblProductCap"
        Me.lblProductCap.Location = New System.Drawing.Point(25, 280)
        Me.lblProductCap.TabIndex = 13
        Me.lblProductCap.Text = "Product Charges:"
        Me.lblProductCap.AutoSize = True
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Location = New System.Drawing.Point(220, 280)
        Me.lblProduct.TabIndex = 14
        Me.lblProduct.Text = "-"
        Me.lblProduct.AutoSize = True
        Me.lblServiceCap.Name = "lblServiceCap"
        Me.lblServiceCap.Location = New System.Drawing.Point(25, 310)
        Me.lblServiceCap.TabIndex = 15
        Me.lblServiceCap.Text = "Service Charges:"
        Me.lblServiceCap.AutoSize = True
        Me.lblService.Name = "lblService"
        Me.lblService.Location = New System.Drawing.Point(220, 310)
        Me.lblService.TabIndex = 16
        Me.lblService.Text = "-"
        Me.lblService.AutoSize = True
        Me.lblSubCap.Name = "lblSubCap"
        Me.lblSubCap.Location = New System.Drawing.Point(25, 340)
        Me.lblSubCap.TabIndex = 17
        Me.lblSubCap.Text = "Subtotal:"
        Me.lblSubCap.AutoSize = True
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Location = New System.Drawing.Point(220, 340)
        Me.lblSubtotal.TabIndex = 18
        Me.lblSubtotal.Text = "-"
        Me.lblSubtotal.AutoSize = True
        Me.lblVatCap.Name = "lblVatCap"
        Me.lblVatCap.Location = New System.Drawing.Point(25, 370)
        Me.lblVatCap.TabIndex = 19
        Me.lblVatCap.Text = "VAT (15%):"
        Me.lblVatCap.AutoSize = True
        Me.lblVat.Name = "lblVat"
        Me.lblVat.Location = New System.Drawing.Point(220, 370)
        Me.lblVat.TabIndex = 20
        Me.lblVat.Text = "-"
        Me.lblVat.AutoSize = True
        Me.lblFinalCap.Name = "lblFinalCap"
        Me.lblFinalCap.Location = New System.Drawing.Point(25, 400)
        Me.lblFinalCap.TabIndex = 21
        Me.lblFinalCap.Text = "Final Bill:"
        Me.lblFinalCap.AutoSize = True
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Location = New System.Drawing.Point(220, 400)
        Me.lblFinal.TabIndex = 22
        Me.lblFinal.Text = "-"
        Me.lblFinal.AutoSize = True
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Location = New System.Drawing.Point(25, 450)
        Me.lblStatus.TabIndex = 23
        Me.lblStatus.Text = ""
        Me.lblStatus.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(420, 510)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblCategory)
        Me.Controls.Add(Me.cboCategory)
        Me.Controls.Add(Me.lblQty)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.lblServices)
        Me.Controls.Add(Me.chkDelivery)
        Me.Controls.Add(Me.chkGift)
        Me.Controls.Add(Me.chkInstall)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.lblProductCap)
        Me.Controls.Add(Me.lblProduct)
        Me.Controls.Add(Me.lblServiceCap)
        Me.Controls.Add(Me.lblService)
        Me.Controls.Add(Me.lblSubCap)
        Me.Controls.Add(Me.lblSubtotal)
        Me.Controls.Add(Me.lblVatCap)
        Me.Controls.Add(Me.lblVat)
        Me.Controls.Add(Me.lblFinalCap)
        Me.Controls.Add(Me.lblFinal)
        Me.Controls.Add(Me.lblStatus)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "BillingForm"
        Me.Text = "Supermarket Billing"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AcceptButton = Me.btnCalculate
        Me.BackColor = System.Drawing.Color.FromArgb(220,248,228)
        Me.ForeColor = System.Drawing.Color.DarkGreen
        Me.btnCalculate.BackColor = System.Drawing.Color.SeaGreen
        Me.btnCalculate.ForeColor = System.Drawing.Color.White
        Me.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.BackColor = System.Drawing.Color.DarkOrange
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblCategory As System.Windows.Forms.Label
    Friend WithEvents cboCategory As System.Windows.Forms.ComboBox
    Friend WithEvents lblQty As System.Windows.Forms.Label
    Friend WithEvents txtQuantity As System.Windows.Forms.TextBox
    Friend WithEvents lblServices As System.Windows.Forms.Label
    Friend WithEvents chkDelivery As System.Windows.Forms.CheckBox
    Friend WithEvents chkGift As System.Windows.Forms.CheckBox
    Friend WithEvents chkInstall As System.Windows.Forms.CheckBox
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents lblProductCap As System.Windows.Forms.Label
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents lblServiceCap As System.Windows.Forms.Label
    Friend WithEvents lblService As System.Windows.Forms.Label
    Friend WithEvents lblSubCap As System.Windows.Forms.Label
    Friend WithEvents lblSubtotal As System.Windows.Forms.Label
    Friend WithEvents lblVatCap As System.Windows.Forms.Label
    Friend WithEvents lblVat As System.Windows.Forms.Label
    Friend WithEvents lblFinalCap As System.Windows.Forms.Label
    Friend WithEvents lblFinal As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
End Class
