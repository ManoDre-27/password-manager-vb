<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmNovoCliente
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNovoCliente))
        Me.lblnumero = New System.Windows.Forms.Label()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.lblcla = New System.Windows.Forms.Label()
        Me.cbClassificacao = New System.Windows.Forms.ComboBox()
        Me.lblSub = New System.Windows.Forms.Label()
        Me.cbSubClassificacao = New System.Windows.Forms.ComboBox()
        Me.txtUtilizador1 = New System.Windows.Forms.TextBox()
        Me.lblU1 = New System.Windows.Forms.Label()
        Me.txtUtilizador2 = New System.Windows.Forms.TextBox()
        Me.lblUT2 = New System.Windows.Forms.Label()
        Me.txtPass2 = New System.Windows.Forms.TextBox()
        Me.lblse2 = New System.Windows.Forms.Label()
        Me.txtPass1 = New System.Windows.Forms.TextBox()
        Me.lblse1 = New System.Windows.Forms.Label()
        Me.txtLink = New System.Windows.Forms.TextBox()
        Me.lbli = New System.Windows.Forms.Label()
        Me.lblob = New System.Windows.Forms.Label()
        Me.txtObservacoes = New System.Windows.Forms.TextBox()
        Me.btnGravar = New System.Windows.Forms.Button()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.lblDesc = New System.Windows.Forms.Label()
        Me.txtDescricao = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'lblnumero
        '
        Me.lblnumero.AutoSize = True
        Me.lblnumero.Location = New System.Drawing.Point(13, 13)
        Me.lblnumero.Name = "lblnumero"
        Me.lblnumero.Size = New System.Drawing.Size(44, 13)
        Me.lblnumero.TabIndex = 0
        Me.lblnumero.Text = "Número"
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(64, 9)
        Me.txtID.Name = "txtID"
        Me.txtID.ReadOnly = True
        Me.txtID.Size = New System.Drawing.Size(100, 20)
        Me.txtID.TabIndex = 1
        '
        'lblcla
        '
        Me.lblcla.AutoSize = True
        Me.lblcla.Location = New System.Drawing.Point(215, 16)
        Me.lblcla.Name = "lblcla"
        Me.lblcla.Size = New System.Drawing.Size(69, 13)
        Me.lblcla.TabIndex = 2
        Me.lblcla.Text = "Classificação"
        '
        'cbClassificacao
        '
        Me.cbClassificacao.FormattingEnabled = True
        Me.cbClassificacao.Location = New System.Drawing.Point(301, 13)
        Me.cbClassificacao.Name = "cbClassificacao"
        Me.cbClassificacao.Size = New System.Drawing.Size(121, 21)
        Me.cbClassificacao.TabIndex = 4
        '
        'lblSub
        '
        Me.lblSub.AutoSize = True
        Me.lblSub.Location = New System.Drawing.Point(204, 53)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.Size = New System.Drawing.Size(91, 13)
        Me.lblSub.TabIndex = 5
        Me.lblSub.Text = "Sub-Classificação"
        '
        'cbSubClassificacao
        '
        Me.cbSubClassificacao.FormattingEnabled = True
        Me.cbSubClassificacao.Items.AddRange(New Object() {""})
        Me.cbSubClassificacao.Location = New System.Drawing.Point(301, 50)
        Me.cbSubClassificacao.Name = "cbSubClassificacao"
        Me.cbSubClassificacao.Size = New System.Drawing.Size(121, 21)
        Me.cbSubClassificacao.TabIndex = 6
        '
        'txtUtilizador1
        '
        Me.txtUtilizador1.BackColor = System.Drawing.SystemColors.Info
        Me.txtUtilizador1.Location = New System.Drawing.Point(83, 128)
        Me.txtUtilizador1.Name = "txtUtilizador1"
        Me.txtUtilizador1.Size = New System.Drawing.Size(100, 20)
        Me.txtUtilizador1.TabIndex = 10
        '
        'lblU1
        '
        Me.lblU1.AutoSize = True
        Me.lblU1.Location = New System.Drawing.Point(17, 131)
        Me.lblU1.Name = "lblU1"
        Me.lblU1.Size = New System.Drawing.Size(59, 13)
        Me.lblU1.TabIndex = 9
        Me.lblU1.Text = "Utilizador 1"
        '
        'txtUtilizador2
        '
        Me.txtUtilizador2.BackColor = System.Drawing.SystemColors.Control
        Me.txtUtilizador2.Location = New System.Drawing.Point(84, 154)
        Me.txtUtilizador2.Name = "txtUtilizador2"
        Me.txtUtilizador2.Size = New System.Drawing.Size(100, 20)
        Me.txtUtilizador2.TabIndex = 12
        '
        'lblUT2
        '
        Me.lblUT2.AutoSize = True
        Me.lblUT2.Location = New System.Drawing.Point(17, 158)
        Me.lblUT2.Name = "lblUT2"
        Me.lblUT2.Size = New System.Drawing.Size(59, 13)
        Me.lblUT2.TabIndex = 11
        Me.lblUT2.Text = "Utilizador 2"
        '
        'txtPass2
        '
        Me.txtPass2.BackColor = System.Drawing.SystemColors.Control
        Me.txtPass2.Location = New System.Drawing.Point(322, 158)
        Me.txtPass2.Name = "txtPass2"
        Me.txtPass2.Size = New System.Drawing.Size(100, 20)
        Me.txtPass2.TabIndex = 16
        '
        'lblse2
        '
        Me.lblse2.AutoSize = True
        Me.lblse2.Location = New System.Drawing.Point(269, 161)
        Me.lblse2.Name = "lblse2"
        Me.lblse2.Size = New System.Drawing.Size(47, 13)
        Me.lblse2.TabIndex = 15
        Me.lblse2.Text = "Senha 2"
        '
        'txtPass1
        '
        Me.txtPass1.BackColor = System.Drawing.SystemColors.Info
        Me.txtPass1.Location = New System.Drawing.Point(322, 128)
        Me.txtPass1.Name = "txtPass1"
        Me.txtPass1.Size = New System.Drawing.Size(100, 20)
        Me.txtPass1.TabIndex = 14
        '
        'lblse1
        '
        Me.lblse1.AutoSize = True
        Me.lblse1.Location = New System.Drawing.Point(269, 131)
        Me.lblse1.Name = "lblse1"
        Me.lblse1.Size = New System.Drawing.Size(47, 13)
        Me.lblse1.TabIndex = 13
        Me.lblse1.Text = "Senha 1"
        '
        'txtLink
        '
        Me.txtLink.BackColor = System.Drawing.SystemColors.Control
        Me.txtLink.Location = New System.Drawing.Point(64, 186)
        Me.txtLink.Name = "txtLink"
        Me.txtLink.Size = New System.Drawing.Size(208, 20)
        Me.txtLink.TabIndex = 18
        '
        'lbli
        '
        Me.lbli.AutoSize = True
        Me.lbli.Location = New System.Drawing.Point(23, 186)
        Me.lbli.Name = "lbli"
        Me.lbli.Size = New System.Drawing.Size(27, 13)
        Me.lbli.TabIndex = 17
        Me.lbli.Text = "Link"
        '
        'lblob
        '
        Me.lblob.AutoSize = True
        Me.lblob.Location = New System.Drawing.Point(23, 322)
        Me.lblob.Name = "lblob"
        Me.lblob.Size = New System.Drawing.Size(70, 13)
        Me.lblob.TabIndex = 19
        Me.lblob.Text = "Observações"
        '
        'txtObservacoes
        '
        Me.txtObservacoes.BackColor = System.Drawing.SystemColors.Control
        Me.txtObservacoes.Location = New System.Drawing.Point(99, 307)
        Me.txtObservacoes.Multiline = True
        Me.txtObservacoes.Name = "txtObservacoes"
        Me.txtObservacoes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtObservacoes.Size = New System.Drawing.Size(576, 42)
        Me.txtObservacoes.TabIndex = 20
        '
        'btnGravar
        '
        Me.btnGravar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnGravar.Location = New System.Drawing.Point(632, 415)
        Me.btnGravar.Name = "btnGravar"
        Me.btnGravar.Size = New System.Drawing.Size(75, 23)
        Me.btnGravar.TabIndex = 21
        Me.btnGravar.Text = "Gravar"
        Me.btnGravar.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancelar.Location = New System.Drawing.Point(713, 415)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(75, 23)
        Me.btnCancelar.TabIndex = 22
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'lblDesc
        '
        Me.lblDesc.AutoSize = True
        Me.lblDesc.Location = New System.Drawing.Point(17, 92)
        Me.lblDesc.Name = "lblDesc"
        Me.lblDesc.Size = New System.Drawing.Size(55, 13)
        Me.lblDesc.TabIndex = 7
        Me.lblDesc.Text = "Descrição"
        '
        'txtDescricao
        '
        Me.txtDescricao.BackColor = System.Drawing.SystemColors.Info
        Me.txtDescricao.Location = New System.Drawing.Point(78, 80)
        Me.txtDescricao.Multiline = True
        Me.txtDescricao.Name = "txtDescricao"
        Me.txtDescricao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDescricao.Size = New System.Drawing.Size(355, 42)
        Me.txtDescricao.TabIndex = 8
        '
        'frmNovoCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.btnGravar)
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
        Me.Controls.Add(Me.cbSubClassificacao)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.cbClassificacao)
        Me.Controls.Add(Me.lblcla)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(Me.lblnumero)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmNovoCliente"
        Me.Text = "frmnovocliente"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblnumero As Label
    Friend WithEvents txtID As TextBox
    Friend WithEvents lblcla As Label
    Friend WithEvents cbClassificacao As ComboBox
    Friend WithEvents lblSub As Label
    Friend WithEvents cbSubClassificacao As ComboBox
    Friend WithEvents txtUtilizador1 As TextBox
    Friend WithEvents lblU1 As Label
    Friend WithEvents txtUtilizador2 As TextBox
    Friend WithEvents lblUT2 As Label
    Friend WithEvents txtPass2 As TextBox
    Friend WithEvents lblse2 As Label
    Friend WithEvents txtPass1 As TextBox
    Friend WithEvents lblse1 As Label
    Friend WithEvents txtLink As TextBox
    Friend WithEvents lbli As Label
    Friend WithEvents lblob As Label
    Friend WithEvents txtObservacoes As TextBox
    Friend WithEvents btnGravar As Button
    Friend WithEvents btnCancelar As Button
    Friend WithEvents lblDesc As Label
    Friend WithEvents txtDescricao As TextBox
End Class
