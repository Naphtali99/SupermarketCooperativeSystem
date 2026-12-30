Imports System
Imports System.Windows.Forms

' Restricts access to authorised staff only.
Public Class LoginForm

    ' Hardcoded credentials required by the assignment
    Private Const ValidUsername As String = "storeadmin"
    Private Const ValidPassword As String = "market300"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' The comparison is case-sensitive
        If txtUsername.Text.Trim() = ValidUsername AndAlso txtPassword.Text = ValidPassword Then
            Me.Hide()
            Using dashboard As New DashboardForm()
                dashboard.ShowDialog()   ' waits here until the user logs out
            End Using
            ' Back from the dashboard: clear the fields and show Login again
            txtUsername.Clear()
            txtPassword.Clear()
            Me.Show()
            txtUsername.Focus()
        Else
            MessageBox.Show("Invalid Login Credentials", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
