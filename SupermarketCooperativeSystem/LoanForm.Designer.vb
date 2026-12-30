Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoanForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblSavings = New System.Windows.Forms.Label()
        Me.txtSavings = New System.Windows.Forms.TextBox()
        Me.lblYears = New System.Windows.Forms.Label()
        Me.txtYears = New System.Windows.Forms.TextBox()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.btnCheck = New System.Windows.Forms.Button()
        Me.btnRepayment = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblMonthlyCap = New System.Windows.Forms.Label()
        Me.lblMonthly = New System.Windows.Forms.Label()
        Me.lblTotalCap = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        Me.lblName.Name = "lblName"
        Me.lblName.Location = New System.Drawing.Point(25, 23)
        Me.lblName.TabIndex = 0
        Me.lblName.Text = "Member Name:"
        Me.lblName.AutoSize = True
        Me.txtName.Name = "txtName"
        Me.txtName.Location = New System.Drawing.Point(200, 20)
        Me.txtName.TabIndex = 1
        Me.txtName.Size = New System.Drawing.Size(220, 23)
        Me.lblSavings.Name = "lblSavings"
        Me.lblSavings.Location = New System.Drawing.Point(25, 58)
        Me.lblSavings.TabIndex = 2
        Me.lblSavings.Text = "Monthly Savings Contribution:"
        Me.lblSavings.AutoSize = True
        Me.txtSavings.Name = "txtSavings"
        Me.txtSavings.Location = New System.Drawing.Point(200, 55)
        Me.txtSavings.TabIndex = 3
        Me.txtSavings.Size = New System.Drawing.Size(220, 23)
        Me.lblYears.Name = "lblYears"
        Me.lblYears.Location = New System.Drawing.Point(25, 93)
        Me.lblYears.TabIndex = 4
        Me.lblYears.Text = "Years as a Member:"
        Me.lblYears.AutoSize = True
        Me.txtYears.Name = "txtYears"
        Me.txtYears.Location = New System.Drawing.Point(200, 90)
        Me.txtYears.TabIndex = 5
        Me.txtYears.Size = New System.Drawing.Size(220, 23)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Location = New System.Drawing.Point(25, 128)
        Me.lblAmount.TabIndex = 6
        Me.lblAmount.Text = "Loan Amount Requested:"
        Me.lblAmount.AutoSize = True
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Location = New System.Drawing.Point(200, 125)
        Me.txtAmount.TabIndex = 7
        Me.txtAmount.Size = New System.Drawing.Size(220, 23)
        Me.btnCheck.Name = "btnCheck"
        Me.btnCheck.Location = New System.Drawing.Point(25, 175)
        Me.btnCheck.TabIndex = 8
        Me.btnCheck.Size = New System.Drawing.Size(190, 34)
        Me.btnCheck.Text = "Check Eligibility"
        Me.btnRepayment.Name = "btnRepayment"
        Me.btnRepayment.Location = New System.Drawing.Point(230, 175)
        Me.btnRepayment.TabIndex = 9
        Me.btnRepayment.Size = New System.Drawing.Size(190, 34)
        Me.btnRepayment.Text = "Loan Repayment"
        Me.btnRepayment.Enabled = False
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Location = New System.Drawing.Point(25, 235)
        Me.lblStatus.TabIndex = 10
        Me.lblStatus.Text = ""
        Me.lblStatus.AutoSize = True
        Me.lblMonthlyCap.Name = "lblMonthlyCap"
        Me.lblMonthlyCap.Location = New System.Drawing.Point(25, 275)
        Me.lblMonthlyCap.TabIndex = 11
        Me.lblMonthlyCap.Text = "Monthly Repayment:"
        Me.lblMonthlyCap.AutoSize = True
        Me.lblMonthly.Name = "lblMonthly"
        Me.lblMonthly.Location = New System.Drawing.Point(220, 275)
        Me.lblMonthly.TabIndex = 12
        Me.lblMonthly.Text = "-"
        Me.lblMonthly.AutoSize = True
        Me.lblTotalCap.Name = "lblTotalCap"
        Me.lblTotalCap.Location = New System.Drawing.Point(25, 310)
        Me.lblTotalCap.TabIndex = 13
        Me.lblTotalCap.Text = "Total Repayment:"
        Me.lblTotalCap.AutoSize = True
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Location = New System.Drawing.Point(220, 310)
        Me.lblTotal.TabIndex = 14
        Me.lblTotal.Text = "-"
        Me.lblTotal.AutoSize = True
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Location = New System.Drawing.Point(25, 365)
        Me.btnClear.TabIndex = 15
        Me.btnClear.Size = New System.Drawing.Size(190, 34)
        Me.btnClear.Text = "Clear"
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Location = New System.Drawing.Point(230, 365)
        Me.btnBack.TabIndex = 16
        Me.btnBack.Size = New System.Drawing.Size(190, 34)
        Me.btnBack.Text = "Back"
        Me.ClientSize = New System.Drawing.Size(440, 430)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblSavings)
        Me.Controls.Add(Me.txtSavings)
        Me.Controls.Add(Me.lblYears)
        Me.Controls.Add(Me.txtYears)
        Me.Controls.Add(Me.lblAmount)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.btnCheck)
        Me.Controls.Add(Me.btnRepayment)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblMonthlyCap)
        Me.Controls.Add(Me.lblMonthly)
        Me.Controls.Add(Me.lblTotalCap)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBack)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "LoanForm"
        Me.Text = "Cooperative Loan Management"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AcceptButton = Me.btnCheck
        Me.BackColor = System.Drawing.Color.FromArgb(240,228,255)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.btnCheck.BackColor = System.Drawing.Color.DarkViolet
        Me.btnCheck.ForeColor = System.Drawing.Color.White
        Me.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRepayment.BackColor = System.Drawing.Color.DarkOrange
        Me.btnRepayment.ForeColor = System.Drawing.Color.White
        Me.btnRepayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat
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
    Friend WithEvents lblSavings As System.Windows.Forms.Label
    Friend WithEvents txtSavings As System.Windows.Forms.TextBox
    Friend WithEvents lblYears As System.Windows.Forms.Label
    Friend WithEvents txtYears As System.Windows.Forms.TextBox
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents btnCheck As System.Windows.Forms.Button
    Friend WithEvents btnRepayment As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblMonthlyCap As System.Windows.Forms.Label
    Friend WithEvents lblMonthly As System.Windows.Forms.Label
    Friend WithEvents lblTotalCap As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button
End Class
