Imports System.IO
Imports System.Text

Public Class ConfigManager
    Private Shared configFile As String = "config.ini"
    Private Shared configCache As Dictionary(Of String, String)

    Shared Sub New()
        configCache = New Dictionary(Of String, String)
        CarregarConfigCache()
    End Sub

    Public Shared Sub CarregarConfigCache()
        configCache = New Dictionary(Of String, String)
        If File.Exists(configFile) Then
            Dim linhas() As String = File.ReadAllLines(configFile, Encoding.UTF8)
            For Each linha In linhas
                Dim partes() As String = linha.Split("="c)
                If partes.Length = 2 Then
                    configCache(partes(0).Trim()) = partes(1).Trim()
                End If
            Next
        End If
    End Sub

    Public Shared Function LerConfig(chave As String) As String
        If configCache.ContainsKey(chave) Then
            Return configCache(chave)
        End If
        Return ""
    End Function

    Public Shared Sub GuardarConfig(chave As String, valor As String)
        configCache(chave) = valor
        File.WriteAllLines(configFile, configCache.Select(Function(kvp) $"{kvp.Key}={kvp.Value}").ToArray(), Encoding.UTF8)
    End Sub

    ' Método para verificar se o arquivo config.ini é válido
    Public Shared Function ArquivoConfigValido() As Boolean
        If Not File.Exists(configFile) Then
            Return False
        End If

        ' Verificar se todas as configurações necessárias estão presentes
        Dim chavesNecessarias As String() = {"Server", "Database", "User", "Password"}
        For Each chave In chavesNecessarias
            If String.IsNullOrEmpty(LerConfig(chave)) Then
                Return False
            End If
        Next

        Return True
    End Function
End Class