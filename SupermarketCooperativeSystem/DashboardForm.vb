Imports System
Imports System.Windows.Forms

' Navigation hub for the two modules.
Public Class DashboardForm

    Public Sub New()
        InitializeComponent()
    End Sub

    ' Hides the dashboard, shows a module, then returns to the dashboard
    Private Sub OpenModule(moduleForm As Form)
        Me.Hide()
        Using moduleForm
            moduleForm.ShowDialog()
        End Using
        Me.Show()
    End Sub

    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        OpenModule(New BillingForm())
    End Sub

    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click
        OpenModule(New LoanForm())
    End Sub

    ' Closing the dashboard returns control to the Login form
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
    End Sub
End Class
