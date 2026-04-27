Imports System.Data.SqlClient

Public Class frmNovoCliente
    Dim id As Integer
    Dim classificacao As String
    Dim subClassificacao As String
    Dim descricao As String
    Dim utilizador1 As String
    Dim utilizador2 As String
    Dim pass1 As String
    Dim pass2 As String
    Dim link As String
    Dim observacoes As String

    Dim server As String
    Dim database As String
    Dim uid As String
    Dim pwd As String

    Private Function CarregarConfiguracoes() As String
        server = ConfigManager.LerConfig("Server")
        database = ConfigManager.LerConfig("Database")
        uid = ConfigManager.LerConfig("User")
        pwd = ConfigManager.LerConfig("Password")
        Return $"Server={server};Database={database};User Id={uid};Password={pwd};"
    End Function

    ' Adicionando o método CarregarDados
    Public Sub CarregarDados(id As Long)
        Dim connectionString As String = CarregarConfiguracoes()
        Using connection As New SqlConnection(connectionString)
            Dim sql As String = "SELECT p.id_pass, p.descricao, p.classifica, p.subclassifica, p.utiliz1, p.utiliz2, p.pass1, p.pass2, p.link, p.obs " &
                                "FROM dbo.passwords p WHERE p.id_pass = @id_pass"
            Using command As New SqlCommand(sql, connection)
                command.Parameters.AddWithValue("@id_pass", id)
                Try
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        txtID.Text = reader("id_pass").ToString()
                        txtDescricao.Text = reader("descricao").ToString()
                        cbClassificacao.SelectedItem = reader("classifica").ToString()
                        cbSubClassificacao.SelectedItem = reader("subclassifica").ToString()
                        txtUtilizador1.Text = reader("utiliz1").ToString()
                        txtUtilizador2.Text = reader("utiliz2").ToString()
                        txtPass1.Text = reader("pass1").ToString()
                        txtPass2.Text = reader("pass2").ToString()
                        txtLink.Text = reader("link").ToString()
                        txtObservacoes.Text = reader("obs").ToString()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Erro ao carregar dados: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    ' Função para gerar o ID automaticamente
    Private Function GerarNumeroAutomático() As Integer
        Dim connectionString As String = CarregarConfiguracoes()
        Using connection As New SqlConnection(connectionString)
            Dim sql As String = "SELECT MAX(id_pass) FROM dbo.passwords"
            Using command As New SqlCommand(sql, connection)
                Try
                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot DBNull.Value Then
                        Return Convert.ToInt32(result) + 1
                    Else
                        Return 1
                    End If
                Catch ex As Exception
                    MessageBox.Show($"Erro ao gerar número automático: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return 1
                End Try
            End Using
        End Using
    End Function

    Private Sub frmNovoCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Gerar automaticamente o ID
        txtID.Text = GerarNumeroAutomático().ToString()

        ' Carregar as classificações e sub-classificações
        CarregarClassificacoes()

        ' Destacar campos obrigatórios com fundo amarelo
        txtDescricao.BackColor = Color.Yellow
        txtUtilizador1.BackColor = Color.Yellow
        txtPass1.BackColor = Color.Yellow
    End Sub

    Private Sub CarregarClassificacoes()
        Try
            ' Limpar os itens anteriores das ComboBoxes
            cbClassificacao.Items.Clear()
            cbSubClassificacao.Items.Clear()

            ' Carregar as classificações
            Using connection As New SqlConnection(CarregarConfiguracoes())
                Dim query As String = "SELECT id_clas, classifica FROM dbo.classifica ORDER BY classifica"
                Using command As New SqlCommand(query, connection)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        cbClassificacao.Items.Add(New KeyValuePair(Of Integer, String)(reader("id_clas"), reader("classifica").ToString()))
                    End While
                End Using
            End Using

            ' Carregar as sub-classificações com os IDs definidos
            Using connection As New SqlConnection(CarregarConfiguracoes())
                Dim query As String = "SELECT id_subclass, subclassifica FROM dbo.subclassif ORDER BY id_subclass"
                Using command As New SqlCommand(query, connection)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        cbSubClassificacao.Items.Add(New KeyValuePair(Of Integer, String)(reader("id_subclass"), reader("subclassifica").ToString()))
                    End While
                End Using
            End Using

            ' Configurar o DisplayMember e ValueMember
            cbClassificacao.DisplayMember = "Value"
            cbClassificacao.ValueMember = "Key"
            cbSubClassificacao.DisplayMember = "Value"
            cbSubClassificacao.ValueMember = "Key"

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar classificações ou sub-classificações: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' Evento para salvar os dados
    Private Sub btnGravar_Click(sender As Object, e As EventArgs) Handles btnGravar.Click
        Try
            ' Verificar se uma classificação e sub-classificação válidas foram selecionadas
            If cbClassificacao.SelectedItem Is Nothing OrElse cbSubClassificacao.SelectedItem Is Nothing Then
                MessageBox.Show("Classificação e Sub-classificação são obrigatórias.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Acessar os valores do KeyValuePair para as classificações e sub-classificações
            Dim idClas As Integer = CType(cbClassificacao.SelectedItem, KeyValuePair(Of Integer, String)).Key
            Dim descricaoClas As String = CType(cbClassificacao.SelectedItem, KeyValuePair(Of Integer, String)).Value
            Dim idSubclass As Integer = CType(cbSubClassificacao.SelectedItem, KeyValuePair(Of Integer, String)).Key
            Dim descricaoSubclass As String = CType(cbSubClassificacao.SelectedItem, KeyValuePair(Of Integer, String)).Value

            ' Obter o ID gerado automaticamente
            Dim idPass As Integer = GerarNumeroAutomático()

            ' Adicionando os dados ao banco de dados
            Using connection As New SqlConnection(CarregarConfiguracoes())
                Dim query As String = "INSERT INTO dbo.passwords (id_pass, descricao, id_clas, classifica, id_subclass, subclassifica, utiliz1, utiliz2, pass1, pass2, link, obs) " &
                          "VALUES (@id_pass, @descricao, @id_clas, @classifica, @id_subclass, @subclassifica, @utiliz1, @utiliz2, @pass1, @pass2, @link, @obs)"
                Using command As New SqlCommand(query, connection)
                    ' Adicionando os parâmetros para a consulta SQL
                    command.Parameters.AddWithValue("@id_pass", idPass)
                    command.Parameters.AddWithValue("@descricao", txtDescricao.Text)
                    command.Parameters.AddWithValue("@id_clas", idClas) ' Salvar ID da classificação
                    command.Parameters.AddWithValue("@classifica", descricaoClas) ' Salvar descrição da classificação
                    command.Parameters.AddWithValue("@id_subclass", idSubclass) ' Salvar ID da sub-classificação
                    command.Parameters.AddWithValue("@subclassifica", descricaoSubclass) ' Salvar descrição da sub-classificação
                    command.Parameters.AddWithValue("@utiliz1", txtUtilizador1.Text)
                    command.Parameters.AddWithValue("@utiliz2", txtUtilizador2.Text)
                    command.Parameters.AddWithValue("@pass1", txtPass1.Text)
                    command.Parameters.AddWithValue("@pass2", txtPass2.Text)
                    command.Parameters.AddWithValue("@link", txtLink.Text)
                    command.Parameters.AddWithValue("@obs", txtObservacoes.Text)

                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Novo registro salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Fechar o formulário após salvar
            Me.Close()

            ' Atualizar o formulário frmGesPass
            Dim frmGesPass As frmGesPass = Application.OpenForms.OfType(Of frmGesPass)().FirstOrDefault()
            If frmGesPass IsNot Nothing Then
                frmGesPass.CarregarDados(idPass) ' Passa o ID do registro recém-salvo
            End If

        Catch ex As Exception
            MessageBox.Show("Erro ao salvar dados: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Hide()
    End Sub

End Class
