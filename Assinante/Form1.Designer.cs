namespace Assinante;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtBroker;
    private System.Windows.Forms.TextBox txtPorta;
    private System.Windows.Forms.TextBox txtTopico;
    private System.Windows.Forms.Button btnConectar;
    private System.Windows.Forms.Button btnDesconectar;
    private System.Windows.Forms.Label lblContador;
    private System.Windows.Forms.Label lblTemperatura;
    private System.Windows.Forms.Label lblNovoSinal;
    private System.Windows.Forms.ListBox listBoxHistorico;
    private System.Windows.Forms.Button btnLimparHistorico;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // ── Instâncias ──────────────────────────────────────────────────────────
        txtBroker          = new System.Windows.Forms.TextBox();
        txtPorta           = new System.Windows.Forms.TextBox();
        txtTopico          = new System.Windows.Forms.TextBox();
        btnConectar        = new System.Windows.Forms.Button();
        btnDesconectar     = new System.Windows.Forms.Button();
        lblContador        = new System.Windows.Forms.Label();
        lblTemperatura     = new System.Windows.Forms.Label();
        lblNovoSinal       = new System.Windows.Forms.Label();
        listBoxHistorico   = new System.Windows.Forms.ListBox();
        btnLimparHistorico = new System.Windows.Forms.Button();

        // ── GroupBox: Configurações MQTT ────────────────────────────────────────
        var grpConfig = new System.Windows.Forms.GroupBox
        {
            Text = "Configurações MQTT",
            Location = new System.Drawing.Point(12, 12),
            Size = new System.Drawing.Size(560, 80)
        };

        var lblBrokerTitle = new System.Windows.Forms.Label { Text = "Brocker", Location = new System.Drawing.Point(12, 22), AutoSize = true };
        txtBroker.Location  = new System.Drawing.Point(12, 42);
        txtBroker.Size      = new System.Drawing.Size(180, 23);
        txtBroker.Text      = "broker.hivemq.com";

        var lblPortaTitle = new System.Windows.Forms.Label { Text = "Porta", Location = new System.Drawing.Point(210, 22), AutoSize = true };
        txtPorta.Location   = new System.Drawing.Point(210, 42);
        txtPorta.Size       = new System.Drawing.Size(80, 23);
        txtPorta.Text       = "1883";

        var lblTopicoTitle = new System.Windows.Forms.Label { Text = "Tópico", Location = new System.Drawing.Point(310, 22), AutoSize = true };
        txtTopico.Location  = new System.Drawing.Point(310, 42);
        txtTopico.Size      = new System.Drawing.Size(120, 23);
        txtTopico.Text      = "aula/mqtt";

        btnConectar.Text     = "Conectar";
        btnConectar.Location = new System.Drawing.Point(450, 20);
        btnConectar.Size     = new System.Drawing.Size(95, 26);
        btnConectar.Click   += BtnConectar_Click;

        btnDesconectar.Text     = "Desconectar";
        btnDesconectar.Location = new System.Drawing.Point(450, 50);
        btnDesconectar.Size     = new System.Drawing.Size(95, 26);
        btnDesconectar.Click   += BtnDesconectar_Click;

        grpConfig.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            lblBrokerTitle, txtBroker,
            lblPortaTitle,  txtPorta,
            lblTopicoTitle, txtTopico,
            btnConectar,    btnDesconectar
        });

        // ── GroupBox: Dados Recebidos ───────────────────────────────────────────
        var grpDados = new System.Windows.Forms.GroupBox
        {
            Text = "Dados Recebidos",
            Location = new System.Drawing.Point(12, 102),
            Size = new System.Drawing.Size(560, 100)
        };

        var lblContadorTitle = new System.Windows.Forms.Label
            { Text = "Contador", Location = new System.Drawing.Point(30, 18), AutoSize = true };
        lblContador.Text     = "0";
        lblContador.Location = new System.Drawing.Point(30, 42);
        lblContador.Size     = new System.Drawing.Size(80, 36);
        lblContador.Font     = new System.Drawing.Font("Microsoft Sans Serif", 24f, System.Drawing.FontStyle.Bold);
        lblContador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        var lblTemperaturaTitle = new System.Windows.Forms.Label
            { Text = "Temperatura", Location = new System.Drawing.Point(160, 18), AutoSize = true };
        lblTemperatura.Text      = "0";
        lblTemperatura.Location  = new System.Drawing.Point(160, 42);
        lblTemperatura.Size      = new System.Drawing.Size(80, 36);
        lblTemperatura.Font      = new System.Drawing.Font("Microsoft Sans Serif", 24f, System.Drawing.FontStyle.Bold);
        lblTemperatura.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        var lblNovoSinalTitle = new System.Windows.Forms.Label
            { Text = "Novo Sinal", Location = new System.Drawing.Point(310, 18), AutoSize = true };
        lblNovoSinal.Text      = "0";
        lblNovoSinal.Location  = new System.Drawing.Point(310, 42);
        lblNovoSinal.Size      = new System.Drawing.Size(80, 36);
        lblNovoSinal.Font      = new System.Drawing.Font("Microsoft Sans Serif", 24f, System.Drawing.FontStyle.Bold);
        lblNovoSinal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        grpDados.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            lblContadorTitle,    lblContador,
            lblTemperaturaTitle, lblTemperatura,
            lblNovoSinalTitle,   lblNovoSinal
        });

        // ── GroupBox: Histórico de Leituras ────────────────────────────────────
        var grpHistorico = new System.Windows.Forms.GroupBox
        {
            Text = "Histórico de Leituras",
            Location = new System.Drawing.Point(12, 212),
            Size = new System.Drawing.Size(560, 280)
        };

        listBoxHistorico.Location           = new System.Drawing.Point(10, 22);
        listBoxHistorico.Size               = new System.Drawing.Size(538, 210);
        listBoxHistorico.ScrollAlwaysVisible = true;
        listBoxHistorico.Font               = new System.Drawing.Font("Consolas", 9f);

        btnLimparHistorico.Text     = "Limpar Histórico";
        btnLimparHistorico.Location = new System.Drawing.Point(10, 240);
        btnLimparHistorico.Size     = new System.Drawing.Size(130, 28);
        btnLimparHistorico.Click   += BtnLimparHistorico_Click;

        grpHistorico.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            listBoxHistorico,
            btnLimparHistorico
        });

        // ── Painel azul com título (igual ao slide) ────────────────────────────
        var pnlTitulo = new System.Windows.Forms.Panel
        {
            BackColor = System.Drawing.Color.SteelBlue,
            Location  = new System.Drawing.Point(0, 0),
            Size      = new System.Drawing.Size(600, 40),
            Dock      = System.Windows.Forms.DockStyle.None
        };
        var lblTitulo = new System.Windows.Forms.Label
        {
            Text      = "Cliente MQTT",
            ForeColor = System.Drawing.Color.White,
            Font      = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Bold),
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Dock      = System.Windows.Forms.DockStyle.Fill
        };
        pnlTitulo.Controls.Add(lblTitulo);

        // Empurra os grupos para baixo do painel
        grpConfig.Location    = new System.Drawing.Point(12, 52);
        grpDados.Location     = new System.Drawing.Point(12, 142);
        grpHistorico.Location = new System.Drawing.Point(12, 252);

        // ── Form ────────────────────────────────────────────────────────────────
        Text            = "Cliente MQTT";
        Size            = new System.Drawing.Size(600, 580);
        StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        MaximizeBox     = false;

        Controls.AddRange(new System.Windows.Forms.Control[] { pnlTitulo, grpConfig, grpDados, grpHistorico });
    }
}
