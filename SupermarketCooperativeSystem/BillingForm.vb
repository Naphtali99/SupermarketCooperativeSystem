Imports System
Imports System.Windows.Forms

' Calculates a supermarket customer's bill.
Public Class BillingForm

    ' Unit prices, in the same order as the items in the drop-down list
    Private ReadOnly UnitPrices As Decimal() = {100D, 500D, 350D}

    ' Additional service fees (charged once per bill)
    Private Const DeliveryFee As Decimal = 80D
    Private Const GiftFee As Decimal = 40D
    Private Const InstallationFee As Decimal = 120D

    Private Const VatRate As Decimal = 0.15D
    Private Const PremiumThreshold As Decimal = 5000D

    Public Sub New()
        InitializeComponent()
        cboCategory.Items.AddRange(New Object() {"Groceries (100 per unit)",
                                                 "Electronics (500 per unit)",
                                                 "Household Appliances (350 per unit)"})
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        ClearResults()

        ' --- Input validation ---
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            ShowError("Please enter the customer name.", txtName)
            Return
        End If
        If cboCategory.SelectedIndex < 0 Then
            ShowError("Please select a product category.", cboCategory)
            Return
        End If
        Dim quantity As Integer
        If Not Integer.TryParse(txtQuantity.Text, quantity) OrElse quantity <= 0 OrElse quantity > 100000 Then
            ShowError("Quantity must be a whole number from 1 to 100,000.", txtQuantity)
            Return
        End If

        ' --- Business logic ---
        Dim productCharges As Decimal = UnitPrices(cboCategory.SelectedIndex) * quantity

        Dim serviceCharges As Decimal = 0D
        If chkDelivery.Checked Then serviceCharges += DeliveryFee
        If chkGift.Checked Then serviceCharges += GiftFee
        If chkInstall.Checked Then serviceCharges += InstallationFee

        Dim subtotal As Decimal = productCharges + serviceCharges
        Dim vat As Decimal = subtotal * VatRate
        Dim finalBill As Decimal = subtotal + vat

        ' --- Output ---
        lblProduct.Text = productCharges.ToString("N2")
        lblService.Text = serviceCharges.ToString("N2")
        lblSubtotal.Text = subtotal.ToString("N2")
        lblVat.Text = vat.ToString("N2")
        lblFinal.Text = finalBill.ToString("N2")

        If finalBill > PremiumThreshold Then
            lblStatus.Text = "Premium Customer Transaction"
            MessageBox.Show("Premium Customer Transaction", "Billing",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ShowError(message As String, field As Control)
        MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        field.Focus()
    End Sub

    Private Sub ClearResults()
        lblProduct.Text = "-"
        lblService.Text = "-"
        lblSubtotal.Text = "-"
        lblVat.Text = "-"
        lblFinal.Text = "-"
        lblStatus.Text = ""
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtName.Clear()
        txtQuantity.Clear()
        cboCategory.SelectedIndex = -1
        chkDelivery.Checked = False
        chkGift.Checked = False
        chkInstall.Checked = False
        ClearResults()
        txtName.Focus()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
End Class
