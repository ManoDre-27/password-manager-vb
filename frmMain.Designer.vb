<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.SistemaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DefinicoesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SairToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CopiarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ColarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GesPassToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GestãoDeSenhasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NovoClienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabelasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClassificaçõesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SubClassificaçõesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AnalisesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RelatóriosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EstatísticasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabelDataHora = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabelUtilizador = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabelEstadoConexao = New System.Windows.Forms.ToolStripStatusLabel()
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SistemaToolStripMenuItem, Me.EditarToolStripMenuItem, Me.GesPassToolStripMenuItem, Me.TabelasToolStripMenuItem, Me.AnalisesToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 3
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'SistemaToolStripMenuItem
        '
        Me.SistemaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DefinicoesToolStripMenuItem, Me.SairToolStripMenuItem1})
        Me.SistemaToolStripMenuItem.Name = "SistemaToolStripMenuItem"
        Me.SistemaToolStripMenuItem.Size = New System.Drawing.Size(60, 20)
        Me.SistemaToolStripMenuItem.Text = "Sistema"
        '
        'DefinicoesToolStripMenuItem
        '
        Me.DefinicoesToolStripMenuItem.Name = "DefinicoesToolStripMenuItem"
        Me.DefinicoesToolStripMenuItem.Size = New System.Drawing.Size(129, 22)
        Me.DefinicoesToolStripMenuItem.Text = "Definições"
        '
        'SairToolStripMenuItem1
        '
        Me.SairToolStripMenuItem1.Name = "SairToolStripMenuItem1"
        Me.SairToolStripMenuItem1.Size = New System.Drawing.Size(129, 22)
        Me.SairToolStripMenuItem1.Text = "Sair"
        '
        'EditarToolStripMenuItem
        '
        Me.EditarToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CopiarToolStripMenuItem, Me.ColarToolStripMenuItem})
        Me.EditarToolStripMenuItem.Name = "EditarToolStripMenuItem"
        Me.EditarToolStripMenuItem.Size = New System.Drawing.Size(49, 20)
        Me.EditarToolStripMenuItem.Text = "Editar"
        '
        'CopiarToolStripMenuItem
        '
        Me.CopiarToolStripMenuItem.Name = "CopiarToolStripMenuItem"
        Me.CopiarToolStripMenuItem.Size = New System.Drawing.Size(109, 22)
        Me.CopiarToolStripMenuItem.Text = "Copiar"
        '
        'ColarToolStripMenuItem
        '
        Me.ColarToolStripMenuItem.Name = "ColarToolStripMenuItem"
        Me.ColarToolStripMenuItem.Size = New System.Drawing.Size(109, 22)
        Me.ColarToolStripMenuItem.Text = "Colar"
        '
        'GesPassToolStripMenuItem
        '
        Me.GesPassToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.GestãoDeSenhasToolStripMenuItem, Me.NovoClienteToolStripMenuItem})
        Me.GesPassToolStripMenuItem.Name = "GesPassToolStripMenuItem"
        Me.GesPassToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.GesPassToolStripMenuItem.Text = "GesPass"
        '
        'GestãoDeSenhasToolStripMenuItem
        '
        Me.GestãoDeSenhasToolStripMenuItem.Name = "GestãoDeSenhasToolStripMenuItem"
        Me.GestãoDeSenhasToolStripMenuItem.Size = New System.Drawing.Size(166, 22)
        Me.GestãoDeSenhasToolStripMenuItem.Text = "Gestão de Senhas"
        '
        'NovoClienteToolStripMenuItem
        '
        Me.NovoClienteToolStripMenuItem.Name = "NovoClienteToolStripMenuItem"
        Me.NovoClienteToolStripMenuItem.Size = New System.Drawing.Size(166, 22)
        Me.NovoClienteToolStripMenuItem.Text = "Novo Cliente"
        '
        'TabelasToolStripMenuItem
        '
        Me.TabelasToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClassificaçõesToolStripMenuItem, Me.SubClassificaçõesToolStripMenuItem})
        Me.TabelasToolStripMenuItem.Name = "TabelasToolStripMenuItem"
        Me.TabelasToolStripMenuItem.Size = New System.Drawing.Size(57, 20)
        Me.TabelasToolStripMenuItem.Text = "Tabelas"
        '
        'ClassificaçõesToolStripMenuItem
        '
        Me.ClassificaçõesToolStripMenuItem.Name = "ClassificaçõesToolStripMenuItem"
        Me.ClassificaçõesToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.ClassificaçõesToolStripMenuItem.Text = "Classificações"
        '
        'SubClassificaçõesToolStripMenuItem
        '
        Me.SubClassificaçõesToolStripMenuItem.Name = "SubClassificaçõesToolStripMenuItem"
        Me.SubClassificaçõesToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.SubClassificaçõesToolStripMenuItem.Text = "Sub-Classificações"
        '
        'AnalisesToolStripMenuItem
        '
        Me.AnalisesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RelatóriosToolStripMenuItem, Me.EstatísticasToolStripMenuItem})
        Me.AnalisesToolStripMenuItem.Name = "AnalisesToolStripMenuItem"
        Me.AnalisesToolStripMenuItem.Size = New System.Drawing.Size(62, 20)
        Me.AnalisesToolStripMenuItem.Text = "Analises"
        '
        'RelatóriosToolStripMenuItem
        '
        Me.RelatóriosToolStripMenuItem.Name = "RelatóriosToolStripMenuItem"
        Me.RelatóriosToolStripMenuItem.Size = New System.Drawing.Size(131, 22)
        Me.RelatóriosToolStripMenuItem.Text = "Relatórios"
        '
        'EstatísticasToolStripMenuItem
        '
        Me.EstatísticasToolStripMenuItem.Name = "EstatísticasToolStripMenuItem"
        Me.EstatísticasToolStripMenuItem.Size = New System.Drawing.Size(131, 22)
        Me.EstatísticasToolStripMenuItem.Text = "Estatísticas"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.StatusStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabelDataHora, Me.ToolStripStatusLabelUtilizador, Me.ToolStripStatusLabelEstadoConexao})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 435)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(374, 22)
        Me.StatusStrip1.TabIndex = 6
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabelDataHora
        '
        Me.ToolStripStatusLabelDataHora.Name = "ToolStripStatusLabelDataHora"
        Me.ToolStripStatusLabelDataHora.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabelDataHora.Text = "ToolStripStatusLabel1"
        '
        'ToolStripStatusLabelUtilizador
        '
        Me.ToolStripStatusLabelUtilizador.Name = "ToolStripStatusLabelUtilizador"
        Me.ToolStripStatusLabelUtilizador.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabelUtilizador.Text = "ToolStripStatusLabel2"
        '
        'ToolStripStatusLabelEstadoConexao
        '
        Me.ToolStripStatusLabelEstadoConexao.Name = "ToolStripStatusLabelEstadoConexao"
        Me.ToolStripStatusLabelEstadoConexao.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabelEstadoConexao.Text = "ToolStripStatusLabel3"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 462)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmMain"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents SistemaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GesPassToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TabelasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnalisesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DefinicoesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SairToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents CopiarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ColarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Timer1 As Timer
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabelDataHora As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabelUtilizador As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabelEstadoConexao As ToolStripStatusLabel
    Friend WithEvents GestãoDeSenhasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NovoClienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClassificaçõesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SubClassificaçõesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelatóriosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EstatísticasToolStripMenuItem As ToolStripMenuItem
End Class
