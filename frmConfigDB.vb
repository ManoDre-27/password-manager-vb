Imports System.Data.Odbc
Imports System.IO

Public Class frmConfigDB
    Private Sub frmConfigDB_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarConfiguracao()
    End Sub

    Private Sub btnTestarLigacao_Click(sender As Object, e As EventArgs) Handles btnTestarLigacao.Click
        Dim servidor As String = txtServidor.Text.Trim()
        Dim utilizador As String = txtUtilizador.Text.Trim()
        Dim senha As String = txtSenha.Text.Trim()

        If String.IsNullOrEmpty(servidor) OrElse String.IsNullOrEmpty(utilizador) Then
            MessageBox.Show("Preencha os campos obrigatórios!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim connStr As String = $"Driver={{SQL Server}};Server={servidor};UID={utilizador};PWD={senha}"
            Using conn As New OdbcConnection(connStr)
                conn.Open()
                MessageBox.Show("Conexão bem-sucedida!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ListarBasesDeDados(conn)
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao conectar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ListarBasesDeDados(conn As OdbcConnection)
        Try
            Dim query As String = "SELECT name FROM sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')"
            Using cmd As New OdbcCommand(query, conn)
                Using reader As OdbcDataReader = cmd.ExecuteReader()
                    cbBaseDeDados.Items.Clear()
                    While reader.Read()
                        cbBaseDeDados.Items.Add(reader("name").ToString())
                    End While
                End Using
            End Using

            If cbBaseDeDados.Items.Count > 0 Then
                cbBaseDeDados.SelectedIndex = 0
            Else
                MessageBox.Show("Nenhuma base de dados encontrada!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao listar bases de dados: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtServidor.Text.Trim() = "" Or cbBaseDeDados.SelectedItem Is Nothing Or txtUtilizador.Text.Trim() = "" Then
            MessageBox.Show("Preencha todos os campos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim linhas As String() = {
            "Server=" & txtServidor.Text.Trim(),
            "Database=" & cbBaseDeDados.SelectedItem.ToString(),
            "User=" & txtUtilizador.Text.Trim(),
            "Password=" & txtSenha.Text.Trim()
        }

            File.WriteAllLines("config.ini", linhas)

            ' Recarregar o cache do ConfigManager
            ConfigManager.CarregarConfigCache()

            MessageBox.Show("Configuração guardada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK ' Indica que a configuração foi salva com sucesso
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Erro ao guardar a configuração: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CarregarConfiguracao()
        If File.Exists("config.ini") Then
            Dim linhas() As String = File.ReadAllLines("config.ini")
            For Each linha In linhas
                Dim partes() As String = linha.Split("=")
                If partes.Length = 2 Then
                    Select Case partes(0).Trim()
                        Case "Server"
                            txtServidor.Text = partes(1).Trim()
                        Case "Database"
                            cbBaseDeDados.Items.Add(partes(1).Trim())
                            cbBaseDeDados.SelectedIndex = 0
                        Case "User"
                            txtUtilizador.Text = partes(1).Trim()
                        Case "Password"
                            txtSenha.Text = partes(1).Trim()
                    End Select
                End If
            Next
        End If
    End Sub
End Class