Imports System.Data.Odbc
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO

Public Class frmRelatorios
    Private Sub frmRelatorios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If Not ConfigManager.ArquivoConfigValido() Then
                MostrarErro("Configuração inválida. Verifique o arquivo config.ini.")
                Exit Sub
            End If

            CarregarRelatorio()
        Catch ex As Exception
            MostrarErro("Erro ao carregar o formulário: " & ex.Message)
        End Try
    End Sub

    Private Sub CarregarRelatorio()
        Try
            ' Obter a conexão do DatabaseManager
            Using connection As OdbcConnection = DatabaseManager.GetConnection()
                ' Consulta para obter os dados
                Dim query As String = "SELECT id_pass, descricao, id_clas, id_subclass, utiliz1, utiliz2, pass1, pass2, link, obs, classifica, subclassifica FROM dbo.passwords"
                Dim dt As New DataTable()

                ' Preencher o DataTable com os dados da consulta
                Using adapter As New OdbcDataAdapter(query, connection)
                    adapter.Fill(dt)
                End Using

                ' Caminho do relatório
                Dim caminhoRelatorio As String = Path.Combine(Application.StartupPath, "Reports\RelatorioPasswords.rpt")

                ' Verificar se o relatório existe
                If Not File.Exists(caminhoRelatorio) Then
                    MostrarErro("O relatório não foi encontrado. Verifique o caminho.")
                    Exit Sub
                End If

                ' Carregar o relatório no Crystal Reports
                Dim relatorio As New ReportDocument()
                relatorio.Load(caminhoRelatorio)

                ' Associar os dados ao relatório
                relatorio.SetDataSource(dt)

                ' Configurar a conexão com o banco de dados dinamicamente
                Dim loginInfo As New TableLogOnInfo()
                loginInfo.ConnectionInfo.ServerName = ConfigManager.LerConfig("Server")
                loginInfo.ConnectionInfo.DatabaseName = ConfigManager.LerConfig("Database")
                loginInfo.ConnectionInfo.UserID = ConfigManager.LerConfig("User")
                loginInfo.ConnectionInfo.Password = ConfigManager.LerConfig("Password")

                ' Aplicar a conexão nas tabelas do relatório
                For Each tabela As CrystalDecisions.CrystalReports.Engine.Table In relatorio.Database.Tables
                    tabela.ApplyLogOnInfo(loginInfo)
                Next

                ' Exibir o relatório no CrystalReportViewer
                CrystalReportViewer1.ReportSource = relatorio
                CrystalReportViewer1.Refresh()
            End Using
        Catch ex As OdbcException
            MostrarErro("Erro na conexão com o banco de dados: " & ex.Message)
        Catch ex As CrystalReportsException
            MostrarErro("Erro ao processar o relatório: " & ex.Message)
        Catch ex As Exception
            MostrarErro("Erro inesperado: " & ex.Message)
        End Try
    End Sub

    ' Função para exibir mensagens de erro de forma padronizada
    Private Sub MostrarErro(mensagem As String)
        MessageBox.Show(mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Class
