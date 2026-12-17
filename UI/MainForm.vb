Imports System.Drawing
Imports System.Windows.Forms

' 無料版メイン画面: フォルダ走査+一覧(名前/容量/形式/更新日)+合計容量表示
' 読み取り専用。モデルファイルの削除・移動は行わない。
Public Class MainForm
    Inherits Form

    Private ReadOnly txtFolder As New TextBox()
    Private ReadOnly lblSummary As New Label()
    Private ReadOnly listView As New ListView()
    Private ReadOnly demoFolder As String

    Public Sub New(Optional demoFolder As String = Nothing)
        Me.demoFolder = demoFolder
        Text = Edition.AppName & "(" & Edition.EditionName & ") v" & Edition.Version
        Width = 980
        Height = 620
        MinimumSize = New Size(760, 420)
        Font = New Font("Yu Gothic UI", 9.5F)
        StartPosition = FormStartPosition.CenterScreen

        Dim top As New TableLayoutPanel With {
            .Dock = DockStyle.Top, .Height = 86, .ColumnCount = 3, .RowCount = 2,
            .Padding = New Padding(10, 8, 10, 4)
        }
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130))
        top.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        top.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))

        txtFolder.Dock = DockStyle.Fill
        txtFolder.PlaceholderText = "モデルフォルダ(Ollamaのmodelsフォルダ、.gguf等を置いたフォルダ)"
        Dim btnBrowse As New Button With {.Text = "フォルダを選ぶ", .Dock = DockStyle.Fill}
        AddHandler btnBrowse.Click, AddressOf OnBrowse
        Dim btnScan As New Button With {.Text = "走査する", .Dock = DockStyle.Fill}
        AddHandler btnScan.Click, AddressOf OnScan
        top.Controls.Add(txtFolder, 0, 0)
        top.Controls.Add(btnBrowse, 1, 0)
        top.Controls.Add(btnScan, 2, 0)

        lblSummary.Dock = DockStyle.Fill
        lblSummary.TextAlign = ContentAlignment.MiddleLeft
        lblSummary.Text = "フォルダを選んで「走査する」を押してください。ファイルは変更しません(読み取り専用)。"
        top.SetColumnSpan(lblSummary, 3)
        top.Controls.Add(lblSummary, 0, 1)
        Controls.Add(top)

        listView.Dock = DockStyle.Fill
        listView.View = View.Details
        listView.FullRowSelect = True
        listView.GridLines = True
        listView.Columns.Add("名前", 330)
        listView.Columns.Add("容量", 110, HorizontalAlignment.Right)
        listView.Columns.Add("形式", 120)
        listView.Columns.Add("更新日", 150)
        listView.Columns.Add("相対パス", 360)
        Controls.Add(listView)
        listView.BringToFront()

        If Not String.IsNullOrEmpty(demoFolder) Then
            txtFolder.Text = demoFolder
            AddHandler Shown, Sub(sender, e) RunScan()
        End If
    End Sub

    Private Sub OnBrowse(sender As Object, e As EventArgs)
        Using dlg As New FolderBrowserDialog With {.Description = "モデルフォルダを選んでください"}
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                txtFolder.Text = dlg.SelectedPath
                RunScan()
            End If
        End Using
    End Sub

    Private Sub OnScan(sender As Object, e As EventArgs)
        RunScan()
    End Sub

    Private Sub RunScan()
        Dim folder = txtFolder.Text.Trim()
        If folder = "" Then
            MessageBox.Show("フォルダを指定してください。", Edition.AppName,
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Cursor = Cursors.WaitCursor
            Dim result = ModelScanner.Scan(folder)
            listView.BeginUpdate()
            listView.Items.Clear()
            For Each entry In result.Entries
                Dim item As New ListViewItem(entry.Name)
                item.SubItems.Add(SizeFormat.FormatBytes(entry.SizeBytes))
                item.SubItems.Add(entry.Format)
                item.SubItems.Add(entry.LastWriteTime.ToString("yyyy/MM/dd HH:mm"))
                item.SubItems.Add(entry.RelativePath)
                listView.Items.Add(item)
            Next
            listView.EndUpdate()
            Dim skipped = If(result.SkippedCount > 0,
                             " / 読めなかった項目 " & result.SkippedCount.ToString() & "件", "")
            lblSummary.Text = "モデルファイル " & result.Entries.Count.ToString() & "件 / 合計容量 " &
                              SizeFormat.FormatBytes(result.TotalBytes) & skipped &
                              " (容量の大きい順。読み取り専用で、削除・移動はしません)"
        Catch ex As Exception
            MessageBox.Show(ex.Message, Edition.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub
End Class
