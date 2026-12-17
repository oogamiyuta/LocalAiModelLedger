Imports System.IO
Imports System.Linq

' ダミーモデルファイルだけを使った自動検証。実モデルフォルダには触れない。
Public Module SelfTestRunner
    Private passed As Integer
    Private failed As Integer
    Private ReadOnly lines As New List(Of String)

    Private Sub Check(name As String, condition As Boolean)
        If condition Then
            passed += 1
            lines.Add("[OK] " & name)
        Else
            failed += 1
            lines.Add("[NG] " & name)
        End If
    End Sub

    Private Sub WriteDummy(path As String, size As Integer, Optional fill As Byte = 65)
        Directory.CreateDirectory(IO.Path.GetDirectoryName(path))
        Dim data(size - 1) As Byte
        For i = 0 To data.Length - 1
            data(i) = fill
        Next
        File.WriteAllBytes(path, data)
    End Sub

    Public Function Run(outputDir As String) As Integer
        passed = 0
        failed = 0
        lines.Clear()
        Dim root = Path.Combine(Path.GetTempPath(), "LocalAiModelLedger-selftest-" & Guid.NewGuid().ToString("N"))
        Try
            ' ダミーモデル一式(汎用名のみ)
            WriteDummy(Path.Combine(root, "sample-model-a-Q4_K_M.gguf"), 5000)
            WriteDummy(Path.Combine(root, "sub", "sample-model-b.safetensors"), 3000)
            WriteDummy(Path.Combine(root, "sub", "deep", "sample-model-c.onnx"), 1000)
            WriteDummy(Path.Combine(root, "blobs", "sha256-0123456789abcdef"), 4000)
            WriteDummy(Path.Combine(root, "readme.txt"), 100)
            WriteDummy(Path.Combine(root, "config.json"), 100)
            File.SetLastWriteTime(Path.Combine(root, "sample-model-a-Q4_K_M.gguf"),
                                  New DateTime(2026, 1, 2, 3, 4, 5))

            Dim result = ModelScanner.Scan(root)
            Check("モデルファイルだけを数える(4件)", result.Entries.Count = 4)
            Check("合計容量が合う(13000バイト)", result.TotalBytes = 13000)
            Check("容量の大きい順に並ぶ", result.Entries(0).SizeBytes = 5000 AndAlso
                  result.Entries(3).SizeBytes = 1000)
            Check("GGUF形式を判定する", result.Entries.Any(
                  Function(e) e.Name.EndsWith(".gguf") AndAlso e.Format = "GGUF"))
            Check("SafeTensors形式を判定する", result.Entries.Any(
                  Function(e) e.Format = "SafeTensors"))
            Check("Ollama blobを判定する", result.Entries.Any(
                  Function(e) e.Format = "Ollama blob" AndAlso e.SizeBytes = 4000))
            Check("相対パスが付く", result.Entries.Any(
                  Function(e) e.RelativePath = Path.Combine("sub", "sample-model-b.safetensors")))
            Check("更新日が付く", result.Entries.Any(
                  Function(e) e.Name.EndsWith(".gguf") AndAlso
                               e.LastWriteTime = New DateTime(2026, 1, 2, 3, 4, 5)))
            Check("テキストやjsonは対象外", Not result.Entries.Any(
                  Function(e) e.Name = "readme.txt" OrElse e.Name = "config.json"))

            Check("拡張子の大文字小文字を区別しない", ModelScanner.IsModelFile("X.GGUF"))
            Check("モデル以外は対象外", Not ModelScanner.IsModelFile("memo.md"))

            Dim emptyDir = Path.Combine(root, "empty")
            Directory.CreateDirectory(emptyDir)
            Dim emptyResult = ModelScanner.Scan(emptyDir)
            Check("空フォルダは0件・合計0", emptyResult.Entries.Count = 0 AndAlso emptyResult.TotalBytes = 0)

            Dim threw = False
            Try
                ModelScanner.Scan(Path.Combine(root, "no-such-folder"))
            Catch ex As DirectoryNotFoundException
                threw = True
            End Try
            Check("無いフォルダは例外になる", threw)

            Check("容量表記(B)", SizeFormat.FormatBytes(512) = "512 B")
            Check("容量表記(KB)", SizeFormat.FormatBytes(2048) = "2.00 KB")
            Check("容量表記(GB)", SizeFormat.FormatBytes(1024L * 1024 * 1024) = "1.00 GB")

            ' 走査してもファイルが変わらない(読み取り専用の確認)
            Dim before = File.ReadAllBytes(Path.Combine(root, "sample-model-a-Q4_K_M.gguf")).Length
            ModelScanner.Scan(root)
            Check("走査でファイルを変更しない",
                  File.ReadAllBytes(Path.Combine(root, "sample-model-a-Q4_K_M.gguf")).Length = before)
        Catch ex As Exception
            failed += 1
            lines.Add("[NG] 例外: " & ex.ToString())
        Finally
            Try
                If Directory.Exists(root) Then Directory.Delete(root, True)
            Catch
            End Try
        End Try

        Directory.CreateDirectory(outputDir)
        Dim summary = "selftest(" & Edition.EditionName & "): " & passed.ToString() & "/" &
                      (passed + failed).ToString() & " 合格"
        lines.Insert(0, summary)
        File.WriteAllLines(Path.Combine(outputDir, "selftest-report.txt"), lines,
                           New Text.UTF8Encoding(False))
        Console.WriteLine(summary)
        Return If(failed = 0, 0, 1)
    End Function
End Module
