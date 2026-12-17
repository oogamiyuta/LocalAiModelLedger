Imports System.Collections.Generic

' モデルファイル1件分の台帳レコード(読み取り専用。ファイル自体は変更しない)
Public Class ModelFileEntry
    Public Property Name As String = ""
    Public Property FullPath As String = ""
    Public Property RelativePath As String = ""
    Public Property SizeBytes As Long
    Public Property Format As String = ""
    Public Property LastWriteTime As DateTime
End Class

' フォルダ走査の結果
Public Class ScanResult
    Public Property RootPath As String = ""
    Public Property Entries As New List(Of ModelFileEntry)
    Public Property SkippedCount As Integer

    Public ReadOnly Property TotalBytes As Long
        Get
            Dim total As Long = 0
            For Each e In Entries
                total += e.SizeBytes
            Next
            Return total
        End Get
    End Property
End Class

Public Module SizeFormat
    ' バイト数を読みやすい単位表記にする(例: 4.37 GB)
    Public Function FormatBytes(bytes As Long) As String
        If bytes < 0 Then Return "-"
        Dim units = {"B", "KB", "MB", "GB", "TB"}
        Dim value As Double = bytes
        Dim i = 0
        While value >= 1024.0 AndAlso i < units.Length - 1
            value /= 1024.0
            i += 1
        End While
        If i = 0 Then Return bytes.ToString("#,0") & " B"
        Return value.ToString("0.00") & " " & units(i)
    End Function
End Module
