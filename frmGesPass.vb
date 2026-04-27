Imports System.Data.SqlClient

Public Class frmGesPass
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

    Dim connectionString As String = CarregarConfiguracoes()

    ' Variáveis para armazenar o ID atual e a lista de IDs
    Dim currentId As Integer = 0
    Dim ids As List(Of Integer)

    ' Evento de carregamento do formulário
    Private Sub frmGesPass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarIds()
        If ids.Count > 0 Then
            currentId = ids(0)
            CarregarDados(currentId)
        End If

        ' Carregar a ComboBox com os últimos 5 registros editados
        CarregarComboBox()
    End Sub
    Private Sub txtPesquisa_TextChanged(sender As Object, e As EventArgs) Handles txtPesquisa.TextChanged
        Dim termo As String = txtPesquisa.Text.Trim()
        If Not String.IsNullOrEmpty(termo) Then
            CarregarSugestoes(termo)
        Else
            lstSugestoes.Items.Clear() ' Limpa a lista se o campo estiver vazio
        End If
    End Sub
    Private Sub lstSugestoes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSugestoes.SelectedIndexChanged
        If lstSugestoes.SelectedItem IsNot Nothing Then
            Dim selecionado As String = lstSugestoes.SelectedItem.ToString()
            Dim partes As String() = selecionado.Split(New String() {" - "}, StringSplitOptions.None)
            Dim descricao As String = partes(0)
            Dim utilizador As String = partes(1)

            ' Pesquisar o registro com base na descrição e no utilizador
            PesquisarRegistros(descricao, utilizador)
        End If
    End Sub
    Private Sub PesquisarRegistros(descricao As String, utilizador As String)
        Try
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "SELECT id_pass, descricao, id_clas, id_subclass, utiliz1, utiliz2, pass1, pass2, link, obs, classifica, subclassifica " &
                              "FROM dbo.passwords WHERE descricao = @descricao AND utiliz1 = @utilizador"
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@descricao", descricao)
                    command.Parameters.AddWithValue("@utilizador", utilizador)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        ' Carregar os dados no formulário
                        txtID.Text = reader("id_pass").ToString()
                        txtDescricao.Text = reader("descricao").ToString()
                        cbClassificacao.Text = reader("classifica").ToString()
                        cbSubClassificacao.Text = reader("subclassifica").ToString()
                        txtUtilizador1.Text = reader("utiliz1").ToString()
                        txtUtilizador2.Text = reader("utiliz2").ToString()
                        txtPass1.Text = reader("pass1").ToString()
                        txtPass2.Text = reader("pass2").ToString()
                        txtLink.Text = reader("link").ToString()
                        txtObservacoes.Text = reader("obs").ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao pesquisar registros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub CarregarSugestoes(termo As String)
        Try
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "SELECT descricao, utiliz1 FROM dbo.passwords WHERE descricao LIKE @termo OR utiliz1 LIKE @termo"
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@termo", "%" & termo & "%")
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    lstSugestoes.Items.Clear() ' Limpa as sugestões anteriores
                    While reader.Read()
                        ' Adiciona a descrição e o utilizador como sugestão
                        lstSugestoes.Items.Add(reader("descricao").ToString() & " - " & reader("utiliz1").ToString())
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar sugestões: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub PesquisarRegistros(termo As String)
        Try
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "SELECT id_pass, descricao, id_clas, id_subclass, utiliz1, utiliz2, pass1, pass2, link, obs, classifica, subclassifica " &
                              "FROM dbo.passwords WHERE descricao LIKE @termo ORDER BY id_pass"
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@termo", "%" & termo & "%")
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    ids.Clear() ' Limpa a lista de IDs
                    While reader.Read()
                        ids.Add(Convert.ToInt32(reader("id_pass")))
                    End While
                End Using
            End Using

            ' Se houver resultados, carregar o primeiro registro
            If ids.Count > 0 Then
                currentId = 0
                CarregarDados(ids(currentId))
            Else
                MessageBox.Show("Nenhum registro encontrado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao pesquisar registros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ' Carregar a lista de IDs disponíveis
    Private Sub CarregarIds()
        ids = New List(Of Integer)
        Try
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "SELECT id_pass FROM dbo.passwords ORDER BY id_pass"
                Using command As New SqlCommand(query, connection)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        ids.Add(Convert.ToInt32(reader("id_pass")))
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar IDs: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Carregar os dados de um registro específico
    Public Sub CarregarDados(id As Integer)
        Try
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "SELECT id_pass, descricao, id_clas, id_subclass, utiliz1, utiliz2, pass1, pass2, link, obs, classifica, subclassifica " &
                              "FROM dbo.passwords WHERE id_pass = @id_pass"
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@id_pass", id)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        txtID.Text = reader("id_pass").ToString()
                        txtDescricao.Text = reader("descricao").ToString()
                        cbClassificacao.Text = reader("classifica").ToString()
                        cbSubClassificacao.Text = reader("subclassifica").ToString()
                        txtUtilizador1.Text = reader("utiliz1").ToString()
                        txtUtilizador2.Text = reader("utiliz2").ToString()
                        txtPass1.Text = reader("pass1").ToString()
                        txtPass2.Text = reader("pass2").ToString()
                        txtLink.Text = reader("link").ToString()
                        txtObservacoes.Text = reader("obs").ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar dados: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Navegar para o próximo registro
    Private Sub btnProximo_Click(sender As Object, e As EventArgs) Handles btnProximo.Click
        If currentId < ids.Count - 1 Then
            currentId += 1
            CarregarDados(ids(currentId))
            AtualizarComboBoxSelection(ids(currentId)) ' Atualiza a seleção da ComboBox
        Else
            MessageBox.Show("Último registro alcançado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Navegar para o registro anterior
    Private Sub btnAnterior_Click(sender As Object, e As EventArgs) Handles btnAnterior.Click
        If currentId > 0 Then
            currentId -= 1
            CarregarDados(ids(currentId))
            AtualizarComboBoxSelection(ids(currentId)) ' Atualiza a seleção da ComboBox
        Else
            MessageBox.Show("Primeiro registro alcançado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub AtualizarComboBoxSelection(id As Integer)
        For i As Integer = 0 To cbRegistros.Items.Count - 1
            Dim item As KeyValuePair(Of Integer, String) = CType(cbRegistros.Items(i), KeyValuePair(Of Integer, String))
            If item.Key = id Then
                cbRegistros.SelectedIndex = i
                Exit For
            End If
        Next
    End Sub

    ' Botão para adicionar um novo registro
    Private Sub btnAdicionar_Click(sender As Object, e As EventArgs) Handles btnAdicionar.Click
        Dim frm As New frmNovoCliente()
        If frm.ShowDialog() = DialogResult.OK Then
            CarregarIds() ' Recarrega a lista de IDs após adicionar um novo registro
            currentId = ids.Count - 1 ' Define o ID atual como o último adicionado
            CarregarDados(ids(currentId))
            CarregarComboBox() ' Recarrega a ComboBox após adicionar um novo registro
        End If
    End Sub

    ' Botão para editar o registro atual
    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        Dim frm As New frmNovoCliente()
        frm.CarregarDados(ids(currentId))
        If frm.ShowDialog() = DialogResult.OK Then
            CarregarDados(ids(currentId)) ' Recarrega os dados após edição
            CarregarComboBox() ' Recarrega a ComboBox após editar um registro
        End If
    End Sub

    ' Botão para remover o registro atual
    Private Sub btnRemover_Click(sender As Object, e As EventArgs) Handles btnRemover.Click
        Dim resultado As DialogResult = MessageBox.Show("Tem certeza que deseja remover este registo?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If resultado = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    Dim query As String = "DELETE FROM dbo.passwords WHERE id_pass = @id_pass"
                    Using command As New SqlCommand(query, connection)
                        command.Parameters.AddWithValue("@id_pass", ids(currentId))
                        connection.Open()
                        command.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Registo removido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CarregarIds() ' Recarrega a lista de IDs após remoção
                If ids.Count > 0 Then
                    currentId = 0
                    CarregarDados(ids(currentId))
                Else
                    LimparCampos()
                End If
                CarregarComboBox() ' Recarrega a ComboBox após remover um registro
            Catch ex As Exception
                MessageBox.Show("Erro ao remover registo: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Limpar os campos quando não há registos
    Private Sub LimparCampos()
        txtDescricao.Clear()
        txtUtilizador1.Clear()
        txtUtilizador2.Clear()
        txtPass1.Clear()
        txtPass2.Clear()
        txtLink.Clear()
        txtObservacoes.Clear()
    End Sub

    ' Carregar a ComboBox com os últimos 5 registros editados
    Private Sub CarregarComboBox()
        Try
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "SELECT TOP 5 id_pass, descricao FROM dbo.passwords ORDER BY id_pass DESC"
                Using command As New SqlCommand(query, connection)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    cbRegistros.Items.Clear()
                    While reader.Read()
                        ' Adicionar o ID e a descrição à ComboBox
                        cbRegistros.Items.Add(New KeyValuePair(Of Integer, String)(reader("id_pass"), reader("descricao").ToString()))
                    End While
                End Using
            End Using

            ' Definir o DisplayMember e ValueMember da ComboBox
            cbRegistros.DisplayMember = "Value"
            cbRegistros.ValueMember = "Key"

            ' Selecionar o primeiro item, se existir
            If cbRegistros.Items.Count > 0 Then
                cbRegistros.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar registros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' Evento ao selecionar um item na ComboBox
    Private Sub cbRegistros_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbRegistros.SelectedIndexChanged
        If cbRegistros.SelectedItem IsNot Nothing Then
            ' Obter o ID do registro selecionado
            Dim id As Integer = CType(cbRegistros.SelectedItem, KeyValuePair(Of Integer, String)).Key

            ' Atualizar o ID atual e carregar as informações
            currentId = ids.IndexOf(id)
            CarregarDados(id)
        End If
    End Sub
    Private Sub CarregarClassificacoes()
        Try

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
    Private Sub btnGravar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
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

            ' Atualizar o registro no banco de dados
            Using connection As New SqlConnection(connectionString)
                Dim query As String = "UPDATE dbo.passwords SET " &
                                  "descricao = @descricao, " &
                                  "id_clas = @id_clas, " &
                                  "classifica = @classifica, " &
                                  "id_subclass = @id_subclass, " &
                                  "subclassifica = @subclassifica, " &
                                  "utiliz1 = @utiliz1, " &
                                  "utiliz2 = @utiliz2, " &
                                  "pass1 = @pass1, " &
                                  "pass2 = @pass2, " &
                                  "link = @link, " &
                                  "obs = @obs " &
                                  "WHERE id_pass = @id_pass"
                Using command As New SqlCommand(query, connection)
                    ' Adicionar os parâmetros para a consulta SQL
                    command.Parameters.AddWithValue("@id_pass", txtID.Text)
                    command.Parameters.AddWithValue("@descricao", txtDescricao.Text)
                    command.Parameters.AddWithValue("@id_clas", idClas)
                    command.Parameters.AddWithValue("@classifica", descricaoClas)
                    command.Parameters.AddWithValue("@id_subclass", idSubclass)
                    command.Parameters.AddWithValue("@subclassifica", descricaoSubclass)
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

            MessageBox.Show("Registro atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erro ao atualizar registro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnPesquisar_Click(sender As Object, e As EventArgs) Handles btnPesquisar.Click
        Dim termo As String = txtPesquisa.Text.Trim()
        If Not String.IsNullOrEmpty(termo) Then
            ' Pesquisar por descrição ou utilizador
            PesquisarRegistros(termo, termo)
        Else
            MessageBox.Show("Digite um termo para pesquisar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class
