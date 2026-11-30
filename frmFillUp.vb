Imports System.Drawing
Imports System.IO
Imports System.Text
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
        Me.ClientSize = New Size(1180, 980)
        Me.MaximumSize = Me.Size
        Me.MinimumSize = Me.Size
        Me.BackColor = Color.FromArgb(128, 0, 32)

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
        ' Write to disk so local Geist TTF @font-face paths resolve (DocumentText cannot)
        Dim htmlPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fillup.html")
        File.WriteAllText(htmlPath, WebUi.FillUpPageHtml(probe), Encoding.UTF8)
        web.Navigate(htmlPath)
    End Sub
End Class
