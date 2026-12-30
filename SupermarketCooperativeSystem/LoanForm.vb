Imports System
Imports System.Windows.Forms

' Checks loan eligibility and computes repayments for credit union members.
Public Class LoanForm

    ' Eligibility criteria
    Private Const MinimumSavings As Decimal = 300D
    Private Const MinimumYears As Decimal = 2D

    ' Loan terms: 11% per year for 3 years
    Private Const AnnualRate As Double = 0.11
    Private Const Months As Integer = 36

    Private Const MaximumLoan As Decimal = 1000000000D

    ' Set only after the member passes the eligibility check
    Private approvedAmount As Decimal

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        ResetResults()

        ' --- Input validation ---
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            ShowError("Please enter the member name.", txtName)
            Return
        End If
        Dim savings, years, amount As Decimal
        If Not Decimal.TryParse(txtSavings.Text, savings) OrElse savings < 0 Then
            ShowError("Enter a valid monthly savings contribution.", txtSavings)
            Return
        End If
        If Not Decimal.TryParse(txtYears.Text, years) OrElse years < 0 Then
            ShowError("Enter a valid number of years.", txtYears)
            Return
        End If
        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 OrElse amount > MaximumLoan Then
            ShowError("Enter a loan amount greater than 0 (up to 1,000,000,000).", txtAmount)
            Return
        End If

        ' --- Eligibility: BOTH conditions must be met ---
        If savings >= MinimumSavings AndAlso years >= MinimumYears Then
            approvedAmount = amount
            lblStatus.Text = "Eligible. Click Loan Repayment."
            btnRepayment.Enabled = True
        Else
            lblStatus.Text = "Loan Application Rejected"
            MessageBox.Show("Loan Application Rejected", "Loan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Amortization: M = P * r * (1 + r)^n / ((1 + r)^n - 1)
    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click
        Dim r As Double = AnnualRate / 12
        Dim factor As Double = Math.Pow(1 + r, Months)
        Dim monthly As Decimal = Math.Round(CDec(CDbl(approvedAmount) * r * factor / (factor - 1)),
                                            2, MidpointRounding.AwayFromZero)
        ' Total is based on the rounded monthly amount actually paid
        Dim total As Decimal = monthly * Months

        lblMonthly.Text = monthly.ToString("N2")
        lblTotal.Text = total.ToString("N2")
    End Sub

    ' Any change to the inputs cancels the previous eligibility result
    Private Sub Inputs_TextChanged(sender As Object, e As EventArgs) _
        Handles txtName.TextChanged, txtSavings.TextChanged, txtYears.TextChanged, txtAmount.TextChanged
        ResetResults()
    End Sub

    Private Sub ResetResults()
        btnRepayment.Enabled = False
        approvedAmount = 0D
        lblStatus.Text = ""
        lblMonthly.Text = "-"
        lblTotal.Text = "-"
    End Sub

    Private Sub ShowError(message As String, field As Control)
        MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        field.Focus()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtName.Clear()
        txtSavings.Clear()
        txtYears.Clear()
        txtAmount.Clear()
        ResetResults()
        txtName.Focus()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
End Class
