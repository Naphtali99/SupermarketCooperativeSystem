Imports System
Imports System.Windows.Forms

' Entry point of the application: starts with the Login form.
Module Program
    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New LoginForm())
    End Sub
End Module
