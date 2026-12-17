Imports System.Collections.Generic
Imports System.IO

' ローカルAIモデルファイルの走査(読み取り専用。削除・移動は行わない)
' 対象: .gguf / .safetensors 等のモデルファイルと、Ollamaのblob(sha256-...)ファイル
Public Module ModelScanner
    Private ReadOnly KnownExtensions As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        ".gguf", ".safetensors", ".ggml", ".onnx", ".ckpt", ".pt", ".pth", ".bin"
    }

    Public Function IsModelFile(filePath As String) As Boolean
        Dim name = Path.GetFileName(filePath)
        If name.StartsWith("sha256-", StringComparison.OrdinalIgnoreCase) Then Return True
        Return KnownExtensions.Contains(Path.GetExtension(filePath))
    End Function

    Public Function FormatOf(filePath As String) As String
        Dim name = Path.GetFileName(filePath)
        If name.StartsWith("sha256-", StringComparison.OrdinalIgnoreCase) Then Return "Ollama blob"
        Select Case Path.GetExtension(filePath).ToLowerInvariant()
            Case ".gguf" : Return "GGUF"
            Case ".safetensors" : Return "SafeTensors"
            Case ".ggml" : Return "GGML"
            Case ".onnx" : Return "ONNX"
            Case ".ckpt" : Return "Checkpoint"
            Case ".pt", ".pth" : Return "PyTorch"
            Case ".bin" : Return "BIN"
            Case Else : Return "その他"
        End Select
    End Function

    ' フォルダ以下を再帰走査し、モデルファイルだけを容量の大きい順に返す。
    ' アクセスできないフォルダ/ファイルは数えて飛ばす(例外で全体を止めない)。
    Public Function Scan(rootPath As String) As ScanResult
        If String.IsNullOrWhiteSpace(rootPath) Then
            Throw New ArgumentException("フォルダが指定されていません。")
        End If
        Dim root = Path.GetFullPath(rootPath)
        If Not Directory.Exists(root) Then
            Throw New DirectoryNotFoundException("フォルダが見つかりません: " & root)
        End If

        Dim result As New ScanResult With {.RootPath = root}
        Dim stack As New Stack(Of String)
        stack.Push(root)
        While stack.Count > 0
            Dim dir = stack.Pop()
            Dim files As String()
            Try
                files = Directory.GetFiles(dir)
            Catch
                result.SkippedCount += 1
                Continue While
            End Try
            For Each f In files
                If Not IsModelFile(f) Then Continue For
                Try
                    Dim info As New FileInfo(f)
                    result.Entries.Add(New ModelFileEntry With {
                        .Name = info.Name,
                        .FullPath = info.FullName,
                        .RelativePath = Path.GetRelativePath(root, info.FullName),
                        .SizeBytes = info.Length,
                        .Format = FormatOf(f),
                        .LastWriteTime = info.LastWriteTime
                    })
                Catch
                    result.SkippedCount += 1
                End Try
            Next
            Try
                For Each subDir In Directory.GetDirectories(dir)
                    stack.Push(subDir)
                Next
            Catch
                result.SkippedCount += 1
            End Try
        End While

        result.Entries.Sort(Function(a, b)
                                Dim bySize = b.SizeBytes.CompareTo(a.SizeBytes)
                                If bySize <> 0 Then Return bySize
                                Return String.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase)
                            End Function)
        Return result
    End Function
End Module
