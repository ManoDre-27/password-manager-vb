<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGesPass
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGesPass))
        Me.btnAdicionar = New System.Windows.Forms.Button()
        Me.btnRemover = New System.Windows.Forms.Button()
        Me.btnEditar = New System.Windows.Forms.Button()
        Me.txtObservacoes = New System.Windows.Forms.TextBox()
        Me.lblob = New System.Windows.Forms.Label()
        Me.txtLink = New System.Windows.Forms.TextBox()
        Me.lbli = New System.Windows.Forms.Label()
        Me.txtPass2 = New System.Windows.Forms.TextBox()
        Me.lblse2 = New System.Windows.Forms.Label()
        Me.txtPass1 = New System.Windows.Forms.TextBox()
        Me.lblse1 = New System.Windows.Forms.Label()
        Me.txtUtilizador2 = New System.Windows.Forms.TextBox()
        Me.lblUT2 = New System.Windows.Forms.Label()
        Me.txtUtilizador1 = New System.Windows.Forms.TextBox()
        Me.lblU1 = New System.Windows.Forms.Label()
        Me.txtDescricao = New System.Windows.Forms.TextBox()
        Me.lblDesc = New System.Windows.Forms.Label()
        Me.lblSub = New System.Windows.Forms.Label()
        Me.lblcla = New System.Windows.Forms.Label()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.lblnumero = New System.Windows.Forms.Label()
        Me.btnAnterior = New System.Windows.Forms.Button()
        Me.btnProximo = New System.Windows.Forms.Button()
        Me.cbRegistros = New System.Windows.Forms.ComboBox()
        Me.btnSalvar = New System.Windows.Forms.Button()
        Me.cbSubClassificacao = New System.Windows.Forms.ComboBox()
        Me.cbClassificacao = New System.Windows.Forms.ComboBox()
        Me.txtPesquisa = New System.Windows.Forms.TextBox()
        Me.btnPesquisar = New System.Windows.Forms.Button()
        Me.lstSugestoes = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'btnAdicionar
        '
        Me.btnAdicionar.Location = New System.Drawing.Point(93, 12)
        Me.btnAdicionar.Name = "btnAdicionar"
        Me.btnAdicionar.Size = New System.Drawing.Size(75, 23)
        Me.btnAdicionar.TabIndex = 1
        Me.btnAdicionar.Text = "Adicionar"
        Me.btnAdicionar.UseVisualStyleBackColor = True
        '
        'btnRemover
        '
        Me.btnRemover.Location = New System.Drawing.Point(174, 12)
        Me.btnRemover.Name = "btnRemover"
        Me.btnRemover.Size = New System.Drawing.Size(75, 23)
        Me.btnRemover.TabIndex = 2
        Me.btnRemover.Text = "Remover"
        Me.btnRemover.UseVisualStyleBackColor = True
        '
        'btnEditar
        '
        Me.btnEditar.Location = New System.Drawing.Point(12, 12)
        Me.btnEditar.Name = "btnEditar"
        Me.btnEditar.Size = New System.Drawing.Size(75, 23)
        Me.btnEditar.TabIndex = 3
        Me.btnEditar.Text = "Editar"
        Me.btnEditar.UseVisualStyleBackColor = True
        '
        'txtObservacoes
        '
        Me.txtObservacoes.BackColor = System.Drawing.SystemColors.Control
        Me.txtObservacoes.Location = New System.Drawing.Point(155, 353)
        Me.txtObservacoes.Multiline = True
        Me.txtObservacoes.Name = "txtObservacoes"
        Me.txtObservacoes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtObservacoes.Size = New System.Drawing.Size(576, 42)
        Me.txtObservacoes.TabIndex = 44
        '
        'lblob
        '
        Me.lblob.AutoSize = True
        Me.lblob.Location = New System.Drawing.Point(79, 368)
        Me.lblob.Name = "lblob"
        Me.lblob.Size = New System.Drawing.Size(70, 13)
        Me.lblob.TabIndex = 43
        Me.lblob.Text = "Observações"
        '
        'txtLink
        '
        Me.txtLink.BackColor = System.Drawing.SystemColors.Control
        Me.txtLink.Location = New System.Drawing.Point(93, 284)
        Me.txtLink.Name = "txtLink"
        Me.txtLink.Size = New System.Drawing.Size(208, 20)
        Me.txtLink.TabIndex = 42
        '
        'lbli
        '
        Me.lbli.AutoSize = True
        Me.lbli.Location = New System.Drawing.Point(52, 284)
        Me.lbli.Name = "lbli"
        Me.lbli.Size = New System.Drawing.Size(27, 13)
        Me.lbli.TabIndex = 41
        Me.lbli.Text = "Link"
        '
        'txtPass2
        '
        Me.txtPass2.BackColor = System.Drawing.SystemColors.Control
        Me.txtPass2.Location = New System.Drawing.Point(351, 256)
        Me.txtPass2.Name = "txtPass2"
        Me.txtPass2.Size = New System.Drawing.Size(100, 20)
        Me.txtPass2.TabIndex = 40
        '
        'lblse2
        '
        Me.lblse2.AutoSize = True
        Me.lblse2.Location = New System.Drawing.Point(298, 259)
        Me.lblse2.Name = "lblse2"
        Me.lblse2.Size = New System.Drawing.Size(47, 13)
        Me.lblse2.TabIndex = 39
        Me.lblse2.Text = "Senha 2"
        '
        'txtPass1
        '
        Me.txtPass1.BackColor = System.Drawing.SystemColors.Info
        Me.txtPass1.Location = New System.Drawing.Point(351, 226)
        Me.txtPass1.Name = "txtPass1"
        Me.txtPass1.Size = New System.Drawing.Size(100, 20)
        Me.txtPass1.TabIndex = 38
        '
        'lblse1
        '
        Me.lblse1.AutoSize = True
        Me.lblse1.Location = New System.Drawing.Point(298, 229)
        Me.lblse1.Name = "lblse1"
        Me.lblse1.Size = New System.Drawing.Size(47, 13)
        Me.lblse1.TabIndex = 37
        Me.lblse1.Text = "Senha 1"
        '
        'txtUtilizador2
        '
        Me.txtUtilizador2.BackColor = System.Drawing.SystemColors.Control
        Me.txtUtilizador2.Location = New System.Drawing.Point(113, 252)
        Me.txtUtilizador2.Name = "txtUtilizador2"
        Me.txtUtilizador2.Size = New System.Drawing.Size(100, 20)
        Me.txtUtilizador2.TabIndex = 36
        '
        'lblUT2
        '
        Me.lblUT2.AutoSize = True
        Me.lblUT2.Location = New System.Drawing.Point(46, 256)
        Me.lblUT2.Name = "lblUT2"
        Me.lblUT2.Size = New System.Drawing.Size(59, 13)
        Me.lblUT2.TabIndex = 35
        Me.lblUT2.Text = "Utilizador 2"
        '
        'txtUtilizador1
        '
        Me.txtUtilizador1.BackColor = System.Drawing.SystemColors.Info
        Me.txtUtilizador1.Location = New System.Drawing.Point(112, 226)
        Me.txtUtilizador1.Name = "txtUtilizador1"
        Me.txtUtilizador1.Size = New System.Drawing.Size(100, 20)
        Me.txtUtilizador1.TabIndex = 34
        '
        'lblU1
        '
        Me.lblU1.AutoSize = True
        Me.lblU1.Location = New System.Drawing.Point(46, 229)
        Me.lblU1.Name = "lblU1"
        Me.lblU1.Size = New System.Drawing.Size(59, 13)
        Me.lblU1.TabIndex = 33
        Me.lblU1.Text = "Utilizador 1"
        '
        'txtDescricao
        '
        Me.txtDescricao.BackColor = System.Drawing.SystemColors.Info
        Me.txtDescricao.Location = New System.Drawing.Point(107, 178)
        Me.txtDescricao.Multiline = True
        Me.txtDescricao.Name = "txtDescricao"
        Me.txtDescricao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDescricao.Size = New System.Drawing.Size(355, 42)
        Me.txtDescricao.TabIndex = 32
        '
        'lblDesc
        '
        Me.lblDesc.AutoSize = True
        Me.lblDesc.Location = New System.Drawing.Point(46, 190)
        Me.lblDesc.Name = "lblDesc"
        Me.lblDesc.Size = New System.Drawing.Size(55, 13)
        Me.lblDesc.TabIndex = 31
        Me.lblDesc.Text = "Descrição"
        '
        'lblSub
        '
        Me.lblSub.AutoSize = True
        Me.lblSub.Location = New System.Drawing.Point(233, 151)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.Size = New System.Drawing.Size(91, 13)
        Me.lblSub.TabIndex = 29
        Me.lblSub.Text = "Sub-Classificação"
        '
        'lblcla
        '
        Me.lblcla.AutoSize = True
        Me.lblcla.Location = New System.Drawing.Point(244, 114)
        Me.lblcla.Name = "lblcla"
        Me.lblcla.Size = New System.Drawing.Size(69, 13)
        Me.lblcla.TabIndex = 27
        Me.lblcla.Text = "Classificação"
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(75, 90)
        Me.txtID.Name = "txtID"
        Me.txtID.ReadOnly = True
        Me.txtID.Size = New System.Drawing.Size(100, 20)
        Me.txtID.TabIndex = 26
        '
        'lblnumero
        '
        Me.lblnumero.AutoSize = True
        Me.lblnumero.Location = New System.Drawing.Point(25, 93)
        Me.lblnumero.Name = "lblnumero"
        Me.lblnumero.Size = New System.Drawing.Size(44, 13)
        Me.lblnumero.TabIndex = 25
        Me.lblnumero.Text = "Número"
        '
        'btnAnterior
        '
        Me.btnAnterior.Location = New System.Drawing.Point(579, 229)
        Me.btnAnterior.Name = "btnAnterior"
        Me.btnAnterior.Size = New System.Drawing.Size(75, 23)
        Me.btnAnterior.TabIndex = 49
        Me.btnAnterior.Text = "Anterior"
        Me.btnAnterior.UseVisualStyleBackColor = True
        '
        'btnProximo
        '
        Me.btnProximo.Location = New System.Drawing.Point(579, 190)
        Me.btnProximo.Name = "btnProximo"
        Me.btnProximo.Size = New System.Drawing.Size(75, 23)
        Me.btnProximo.TabIndex = 50
        Me.btnProximo.Text = "Proximo"
        Me.btnProximo.UseVisualStyleBackColor = True
        '
        'cbRegistros
        '
        Me.cbRegistros.FormattingEnabled = True
        Me.cbRegistros.Location = New System.Drawing.Point(28, 63)
        Me.cbRegistros.Name = "cbRegistros"
        Me.cbRegistros.Size = New System.Drawing.Size(121, 21)
        Me.cbRegistros.TabIndex = 51
        '
        'btnSalvar
        '
        Me.btnSalvar.Location = New System.Drawing.Point(579, 281)
        Me.btnSalvar.Name = "btnSalvar"
        Me.btnSalvar.Size = New System.Drawing.Size(75, 23)
        Me.btnSalvar.TabIndex = 52
        Me.btnSalvar.Text = "Salvar"
        Me.btnSalvar.UseVisualStyleBackColor = True
        '
        'cbSubClassificacao
        '
        Me.cbSubClassificacao.FormattingEnabled = True
        Me.cbSubClassificacao.Items.AddRange(New Object() {""})
        Me.cbSubClassificacao.Location = New System.Drawing.Point(330, 148)
        Me.cbSubClassificacao.Name = "cbSubClassificacao"
        Me.cbSubClassificacao.Size = New System.Drawing.Size(121, 21)
        Me.cbSubClassificacao.TabIndex = 54
        '
        'cbClassificacao
        '
        Me.cbClassificacao.FormattingEnabled = True
        Me.cbClassificacao.Location = New System.Drawing.Point(319, 111)
        Me.cbClassificacao.Name = "cbClassificacao"
        Me.cbClassificacao.Size = New System.Drawing.Size(121, 21)
        Me.cbClassificacao.TabIndex = 53
        '
        'txtPesquisa
        '
        Me.txtPesquisa.BackColor = System.Drawing.SystemColors.Control
        Me.txtPesquisa.Location = New System.Drawing.Point(491, 15)
        Me.txtPesquisa.Name = "txtPesquisa"
        Me.txtPesquisa.Size = New System.Drawing.Size(163, 20)
        Me.txtPesquisa.TabIndex = 56
        '
        'btnPesquisar
        '
        Me.btnPesquisar.Location = New System.Drawing.Point(410, 15)
        Me.btnPesquisar.Name = "btnPesquisar"
        Me.btnPesquisar.Size = New System.Drawing.Size(75, 23)
        Me.btnPesquisar.TabIndex = 57
        Me.btnPesquisar.Text = "Pesquisar"
        Me.btnPesquisar.UseVisualStyleBackColor = True
        '
        'lstSugestoes
        '
        Me.lstSugestoes.FormattingEnabled = True
        Me.lstSugestoes.Location = New System.Drawing.Point(491, 32)
        Me.lstSugestoes.Name = "lstSugestoes"
        Me.lstSugestoes.Size = New System.Drawing.Size(163, 95)
        Me.lstSugestoes.TabIndex = 58
        '
        'frmGesPass
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lstSugestoes)
        Me.Controls.Add(Me.btnPesquisar)
        Me.Controls.Add(Me.txtPesquisa)
        Me.Controls.Add(Me.cbSubClassificacao)
        Me.Controls.Add(Me.cbClassificacao)
        Me.Controls.Add(Me.btnSalvar)
        Me.Controls.Add(Me.cbRegistros)
        Me.Controls.Add(Me.btnProximo)
        Me.Controls.Add(Me.btnAnterior)
        Me.Controls.Add(Me.txtObservacoes)
        Me.Controls.Add(Me.lblob)
        Me.Controls.Add(Me.txtLink)
        Me.Controls.Add(Me.lbli)
        Me.Controls.Add(Me.txtPass2)
        Me.Controls.Add(Me.lblse2)
        Me.Controls.Add(Me.txtPass1)
        Me.Controls.Add(Me.lblse1)
        Me.Controls.Add(Me.txtUtilizador2)
        Me.Controls.Add(Me.lblUT2)
        Me.Controls.Add(Me.txtUtilizador1)
        Me.Controls.Add(Me.lblU1)
        Me.Controls.Add(Me.txtDescricao)
        Me.Controls.Add(Me.lblDesc)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblcla)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(Me.lblnumero)
        Me.Controls.Add(Me.btnEditar)
        Me.Controls.Add(Me.btnRemover)
        Me.Controls.Add(Me.btnAdicionar)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmGesPass"
        Me.Text = "Clientes - Gestor de Senhas"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnAdicionar As Button
    Friend WithEvents btnRemover As Button
    Friend WithEvents btnEditar As Button
    Friend WithEvents txtObservacoes As TextBox
    Friend WithEvents lblob As Label
    Friend WithEvents txtLink As TextBox
    Friend WithEvents lbli As Label
    Friend WithEvents txtPass2 As TextBox
    Friend WithEvents lblse2 As Label
    Friend WithEvents txtPass1 As TextBox
    Friend WithEvents lblse1 As Label
    Friend WithEvents txtUtilizador2 As TextBox
    Friend WithEvents lblUT2 As Label
    Friend WithEvents txtUtilizador1 As TextBox
    Friend WithEvents lblU1 As Label
    Friend WithEvents txtDescricao As TextBox
    Friend WithEvents lblDesc As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents lblcla As Label
    Friend WithEvents txtID As TextBox
    Friend WithEvents lblnumero As Label
    Friend WithEvents btnAnterior As Button
    Friend WithEvents btnProximo As Button
    Friend WithEvents cbRegistros As ComboBox
    Friend WithEvents btnSalvar As Button
    Friend WithEvents cbSubClassificacao As ComboBox
    Friend WithEvents cbClassificacao As ComboBox
    Friend WithEvents txtPesquisa As TextBox
    Friend WithEvents btnPesquisar As Button
    Friend WithEvents lstSugestoes As ListBox
End Class
