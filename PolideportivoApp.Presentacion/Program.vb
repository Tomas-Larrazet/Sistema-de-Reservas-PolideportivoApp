Imports System
Imports System.Windows.Forms

Friend Module Program
    <STAThread()>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Using login As New frmLogin()
            If login.ShowDialog() = DialogResult.OK Then
                Application.Run(New frmPrincipal())
            Else
                Application.Exit()
            End If
        End Using
    End Sub
End Module
