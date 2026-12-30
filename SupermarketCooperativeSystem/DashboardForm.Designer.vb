Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DashboardForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnBilling = New System.Windows.Forms.Button()
        Me.btnLoan = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Location = New System.Drawing.Point(135, 20)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Select a module"
        Me.lblWelcome.AutoSize = True
        Me.btnBilling.Name = "btnBilling"
        Me.btnBilling.Location = New System.Drawing.Point(60, 55)
        Me.btnBilling.TabIndex = 1
        Me.btnBilling.Size = New System.Drawing.Size(260, 40)
        Me.btnBilling.Text = "Supermarket Billing"
        Me.btnLoan.Name = "btnLoan"
        Me.btnLoan.Location = New System.Drawing.Point(60, 105)
        Me.btnLoan.TabIndex = 2
        Me.btnLoan.Size = New System.Drawing.Size(260, 40)
        Me.btnLoan.Text = "Cooperative Loan Management"
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Location = New System.Drawing.Point(60, 165)
        Me.btnLogout.TabIndex = 3
        Me.btnLogout.Size = New System.Drawing.Size(260, 40)
        Me.btnLogout.Text = "Logout"
        Me.ClientSize = New System.Drawing.Size(380, 230)
        Me.Controls.Add(Me.lblWelcome)
        Me.Controls.Add(Me.btnBilling)
        Me.Controls.Add(Me.btnLoan)
        Me.Controls.Add(Me.btnLogout)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "DashboardForm"
        Me.Text = "Dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = System.Drawing.Color.FromArgb(255,243,205)
        Me.ForeColor = System.Drawing.Color.SaddleBrown
        Me.btnBilling.BackColor = System.Drawing.Color.SeaGreen
        Me.btnBilling.ForeColor = System.Drawing.Color.White
        Me.btnBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoan.BackColor = System.Drawing.Color.DarkViolet
        Me.btnLoan.ForeColor = System.Drawing.Color.White
        Me.btnLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.BackColor = System.Drawing.Color.Crimson
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents btnBilling As System.Windows.Forms.Button
    Friend WithEvents btnLoan As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
End Class
