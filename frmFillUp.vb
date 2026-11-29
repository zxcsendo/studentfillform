Imports System.Drawing
Imports System.Windows.Forms

Public Class frmFillUp
    Inherits Form

    Private web As WebBrowser

    Public Sub New()
        Me.Text = "Datamex College of Saint Adeline · Student Fill-up"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = True
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(960, 740)
        Me.MaximumSize = Me.Size
        Me.MinimumSize = Me.Size
        Me.BackColor = Color.White

        web = New WebBrowser()
        web.Dock = DockStyle.Fill
        web.ScriptErrorsSuppressed = True
        web.AllowWebBrowserDrop = False
        web.IsWebBrowserContextMenuEnabled = False
        web.WebBrowserShortcutsEnabled = False
        web.ObjectForScripting = New FillUpPageHost()
        Me.Controls.Add(web)

        AddHandler Me.Load, AddressOf OnFormLoad
    End Sub

    Private Sub OnFormLoad(sender As Object, e As EventArgs)
        WebUi.EnableModernBrowser("FillupForm.exe")
        Me.Text = "Datamex · Student Fill-up  →  " & Connection.GetDisplayTarget()
        Dim probe As String = Connection.ProbeDatabase()
        web.DocumentText = WebUi.FillUpPageHtml(probe)
    End Sub
End Class
