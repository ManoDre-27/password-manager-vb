Imports System.Data.Odbc
Imports System.IO

Public Class frmLogin
    Dim utilizadorAtual As String

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        DatabaseManager.Initialize()

        ' Verificar se o arquivo config.ini existe e está completo
        If Not ConfigManager.ArquivoConfigValido() Then
            Dim frmConfig As New frmConfigDB()
            If frmConfig.ShowDialog() = DialogResult.OK Then
                ConfigManager.CarregarConfigCache()

                If Not ConfigManager.ArquivoConfigValido() Then
                    MessageBox.Show("Configuração incompleta. O aplicativo será fechado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Application.Exit()
                End If
            Else
                MessageBox.Show("Configuração não foi salva. O aplicativo será fechado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
            End If
        End If

        ' Carregar bases de dados no ComboBox
        cbBaseDeDados.Items.Clear()
        cbBaseDeDados.Items.Add("BDGES")
        cbBaseDeDados.Items.Add("OutraBaseDeDados")
        cbBaseDeDados.SelectedIndex = 0
    End Sub

    Private Sub btnEntrar_Click(sender As Object, e As EventArgs) Handles btnEntrar.Click
        Dim user As String = txtUtilizador.Text.Trim()
        Dim pass As String = txtSenha.Text.Trim()

        If cbBaseDeDados.SelectedItem Is Nothing Then
            MessageBox.Show("Por favor, selecione uma base de dados!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Desabilitar o botão enquanto o login está em andamento
        btnEntrar.Enabled = False

        Try
            DatabaseManager.Initialize()

            If DatabaseManager.FazerLogin(user, pass) Then
                Dim mainForm As New frmMain(user)
                Me.Hide()
                mainForm.Show()
                ' Limpar campos após login bem-sucedido
                txtUtilizador.Clear()
                txtSenha.Clear()
            Else
                lblErro.Text = "Utilizador ou senha incorretos!"
                lblErro.Visible = True
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao tentar fazer login: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Reabilitar o botão após a tentativa de login
            btnEntrar.Enabled = True
        End Try
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Application.Exit()
    End Sub

    Private Sub frmLogin_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnEntrar.PerformClick()
        ElseIf e.KeyCode = Keys.Escape Then
            btnCancelar.PerformClick()
        End If
    End Sub
End Class