Imports System.Data.Odbc

Public Class frmMain
    Private conn As OdbcConnection
    Private utilizadorAtual As String

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DatabaseManager.Initialize()
        AtualizarStatusStrip()
        Timer1.Interval = 1000
        Timer1.Start()
    End Sub

    Public Sub New(utilizador As String)
        InitializeComponent()
        utilizadorAtual = utilizador
    End Sub

    Private Function VerificarConexaoSQL() As Boolean
        Try
            Using conn As OdbcConnection = DatabaseManager.GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro de conexão: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        AtualizarStatusStrip()
    End Sub

    Private Sub AtualizarStatusStrip()
        ToolStripStatusLabelDataHora.Text = "Data/Hora: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        ToolStripStatusLabelUtilizador.Text = "Utilizador: " & utilizadorAtual
        If VerificarConexaoSQL() Then
            ToolStripStatusLabelEstadoConexao.Text = "Conexão: OK"
            ToolStripStatusLabelEstadoConexao.ForeColor = Color.Green
        Else
            ToolStripStatusLabelEstadoConexao.Text = "Conexão: Falhou"
            ToolStripStatusLabelEstadoConexao.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem1.Click
        Application.Exit()
    End Sub

    Private Sub DefinicoesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DefinicoesToolStripMenuItem.Click
        frmConfigDB.Show()
    End Sub

    Private Sub CopiarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopiarToolStripMenuItem.Click
        If TypeOf Me.ActiveControl Is TextBoxBase Then
            Dim selectedText As String = CType(Me.ActiveControl, TextBoxBase).SelectedText
            If Not String.IsNullOrEmpty(selectedText) Then
                Clipboard.SetText(selectedText)
            End If
        End If
    End Sub

    Private Sub ColarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ColarToolStripMenuItem.Click
        If TypeOf Me.ActiveControl Is TextBoxBase Then
            CType(Me.ActiveControl, TextBoxBase).Paste()
        End If
    End Sub

    Private Sub GestãoDeSenhasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GestãoDeSenhasToolStripMenuItem.Click
        frmGesPass.Show()
    End Sub

    Private Sub NovoClienteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NovoClienteToolStripMenuItem.Click
        frmNovoCliente.Show()
    End Sub

    Private Sub ClassificaçõesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClassificaçõesToolStripMenuItem.Click
        frmClassificacoes.Show()
    End Sub

    Private Sub SubClassificaçõesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubClassificaçõesToolStripMenuItem.Click
        frmSubClassificacoes.Show()
    End Sub

    Private Sub RelatóriosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelatóriosToolStripMenuItem.Click
        Dim relatorios As New frmRelatorios()
        relatorios.Show()
    End Sub

    Private Sub EstatísticasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EstatísticasToolStripMenuItem.Click
        Dim estatisticas As New frmEstatisticas()
        estatisticas.Show()
    End Sub
End Class
