<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConfigDB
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
        Me.txtServidor = New System.Windows.Forms.TextBox()
        Me.lblServidor = New System.Windows.Forms.Label()
        Me.lblUtilizador = New System.Windows.Forms.Label()
        Me.txtUtilizador = New System.Windows.Forms.TextBox()
        Me.txtSenha = New System.Windows.Forms.TextBox()
        Me.lblSenha = New System.Windows.Forms.Label()
        Me.lblBasedeDados = New System.Windows.Forms.Label()
        Me.cbBaseDeDados = New System.Windows.Forms.ComboBox()
        Me.btnTestarLigacao = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtServidor
        '
        Me.txtServidor.Location = New System.Drawing.Point(71, 40)
        Me.txtServidor.Name = "txtServidor"
        Me.txtServidor.Size = New System.Drawing.Size(366, 20)
        Me.txtServidor.TabIndex = 3
        '
        'lblServidor
        '
        Me.lblServidor.AutoSize = True
        Me.lblServidor.Location = New System.Drawing.Point(16, 43)
        Me.lblServidor.Name = "lblServidor"
        Me.lblServidor.Size = New System.Drawing.Size(49, 13)
        Me.lblServidor.TabIndex = 2
        Me.lblServidor.Text = "Servidor:"
        '
        'lblUtilizador
        '
        Me.lblUtilizador.AutoSize = True
        Me.lblUtilizador.Location = New System.Drawing.Point(12, 108)
        Me.lblUtilizador.Name = "lblUtilizador"
        Me.lblUtilizador.Size = New System.Drawing.Size(53, 13)
        Me.lblUtilizador.TabIndex = 4
        Me.lblUtilizador.Text = "Utilizador:"
        '
        'txtUtilizador
        '
        Me.txtUtilizador.Location = New System.Drawing.Point(71, 105)
        Me.txtUtilizador.Name = "txtUtilizador"
        Me.txtUtilizador.Size = New System.Drawing.Size(366, 20)
        Me.txtUtilizador.TabIndex = 5
        '
        'txtSenha
        '
        Me.txtSenha.Location = New System.Drawing.Point(71, 140)
        Me.txtSenha.Name = "txtSenha"
        Me.txtSenha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtSenha.Size = New System.Drawing.Size(366, 20)
        Me.txtSenha.TabIndex = 7
        '
        'lblSenha
        '
        Me.lblSenha.AutoSize = True
        Me.lblSenha.Location = New System.Drawing.Point(12, 143)
        Me.lblSenha.Name = "lblSenha"
        Me.lblSenha.Size = New System.Drawing.Size(41, 13)
        Me.lblSenha.TabIndex = 6
        Me.lblSenha.Text = "Senha:"
        '
        'lblBasedeDados
        '
        Me.lblBasedeDados.AutoSize = True
        Me.lblBasedeDados.Location = New System.Drawing.Point(16, 198)
        Me.lblBasedeDados.Name = "lblBasedeDados"
        Me.lblBasedeDados.Size = New System.Drawing.Size(83, 13)
        Me.lblBasedeDados.TabIndex = 8
        Me.lblBasedeDados.Text = "Base de Dados:"
        '
        'cbBaseDeDados
        '
        Me.cbBaseDeDados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbBaseDeDados.FormattingEnabled = True
        Me.cbBaseDeDados.Location = New System.Drawing.Point(105, 195)
        Me.cbBaseDeDados.Name = "cbBaseDeDados"
        Me.cbBaseDeDados.Size = New System.Drawing.Size(332, 21)
        Me.cbBaseDeDados.TabIndex = 9
        '
        'btnTestarLigacao
        '
        Me.btnTestarLigacao.Location = New System.Drawing.Point(351, 263)
        Me.btnTestarLigacao.Name = "btnTestarLigacao"
        Me.btnTestarLigacao.Size = New System.Drawing.Size(86, 23)
        Me.btnTestarLigacao.TabIndex = 10
        Me.btnTestarLigacao.Text = "Testar Ligação"
        Me.btnTestarLigacao.UseVisualStyleBackColor = True
        '
        'btnGuardar
        '
        Me.btnGuardar.Location = New System.Drawing.Point(34, 310)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(137, 23)
        Me.btnGuardar.TabIndex = 11
        Me.btnGuardar.Text = "Guardar Configuração"
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(177, 310)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(75, 23)
        Me.btnCancelar.TabIndex = 12
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'frmConfigDB
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.btnTestarLigacao)
        Me.Controls.Add(Me.cbBaseDeDados)
        Me.Controls.Add(Me.lblBasedeDados)
        Me.Controls.Add(Me.txtSenha)
        Me.Controls.Add(Me.lblSenha)
        Me.Controls.Add(Me.txtUtilizador)
        Me.Controls.Add(Me.lblUtilizador)
        Me.Controls.Add(Me.txtServidor)
        Me.Controls.Add(Me.lblServidor)
        Me.Name = "frmConfigDB"
        Me.Text = "frmConfigDB"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtServidor As TextBox
    Friend WithEvents lblServidor As Label
    Friend WithEvents lblUtilizador As Label
    Friend WithEvents txtUtilizador As TextBox
    Friend WithEvents txtSenha As TextBox
    Friend WithEvents lblSenha As Label
    Friend WithEvents lblBasedeDados As Label
    Friend WithEvents cbBaseDeDados As ComboBox
    Friend WithEvents btnTestarLigacao As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnCancelar As Button
End Class
