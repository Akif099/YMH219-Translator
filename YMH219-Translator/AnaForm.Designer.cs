namespace YMH219Translator;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _konusmaci.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        txtKaynak = new TextBox();
        txtSonuc = new TextBox();
        lblKarakter = new Label();
        btnCevir = new Button();
        btnKopyala = new Button();
        btnSesli = new Button();
        btnTemizle = new Button();
        grpGecmis = new GroupBox();
        lstGecmis = new ListBox();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        durumCubugu = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgYukleniyor = new ToolStripProgressBar();
        ipucu = new ToolTip(components);
        grpGecmis.SuspendLayout();
        durumCubugu.SuspendLayout();
        SuspendLayout();
        //
        // lblKaynak
        //
        lblKaynak.AutoSize = true;
        lblKaynak.Location = new Point(12, 15);
        lblKaynak.Text = "Kaynak dil:";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Location = new Point(12, 35);
        cmbKaynak.Size = new Size(250, 23);
        cmbKaynak.TabIndex = 0;
        //
        // btnDegistir
        //
        btnDegistir.Location = new Point(270, 33);
        btnDegistir.Size = new Size(40, 27);
        btnDegistir.Text = "⇄";
        btnDegistir.TabIndex = 1;
        ipucu.SetToolTip(btnDegistir, "Dilleri yer değiştir");
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.AutoSize = true;
        lblHedef.Location = new Point(318, 15);
        lblHedef.Text = "Hedef dil:";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Location = new Point(318, 35);
        cmbHedef.Size = new Size(250, 23);
        cmbHedef.TabIndex = 2;
        //
        // txtKaynak
        //
        txtKaynak.Location = new Point(12, 70);
        txtKaynak.Multiline = true;
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Size = new Size(275, 230);
        txtKaynak.Font = new Font("Segoe UI", 11F);
        txtKaynak.PlaceholderText = "Çevrilecek metni yazın... (Ctrl+Enter ile çevir)";
        txtKaynak.TabIndex = 3;
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        txtKaynak.KeyDown += txtKaynak_KeyDown;
        //
        // txtSonuc
        //
        txtSonuc.Location = new Point(293, 70);
        txtSonuc.Multiline = true;
        txtSonuc.ReadOnly = true;
        txtSonuc.BackColor = SystemColors.Window;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(275, 230);
        txtSonuc.Font = new Font("Segoe UI", 11F);
        txtSonuc.PlaceholderText = "Çeviri burada görünecek";
        txtSonuc.TabIndex = 9;
        //
        // lblKarakter
        //
        lblKarakter.AutoSize = true;
        lblKarakter.ForeColor = Color.Gray;
        lblKarakter.Location = new Point(12, 305);
        lblKarakter.Text = "0 / 500 bayt";
        //
        // btnCevir
        //
        btnCevir.Location = new Point(12, 330);
        btnCevir.Size = new Size(140, 36);
        btnCevir.Text = "Çevir";
        btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCevir.TabIndex = 4;
        btnCevir.Click += btnCevir_Click;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(158, 330);
        btnTemizle.Size = new Size(100, 36);
        btnTemizle.Text = "Temizle";
        btnTemizle.TabIndex = 5;
        btnTemizle.Click += btnTemizle_Click;
        //
        // btnKopyala
        //
        btnKopyala.Location = new Point(362, 330);
        btnKopyala.Size = new Size(100, 36);
        btnKopyala.Text = "Kopyala";
        btnKopyala.TabIndex = 6;
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnSesli
        //
        btnSesli.Location = new Point(468, 330);
        btnSesli.Size = new Size(100, 36);
        btnSesli.Text = "Sesli Oku";
        btnSesli.TabIndex = 7;
        ipucu.SetToolTip(btnSesli, "Çevrilen metni sesli okut");
        btnSesli.Click += btnSesli_Click;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(lstGecmis);
        grpGecmis.Controls.Add(btnGecmisKaydet);
        grpGecmis.Controls.Add(btnGecmisTemizle);
        grpGecmis.Location = new Point(585, 12);
        grpGecmis.Size = new Size(290, 354);
        grpGecmis.Text = "Çeviri Geçmişi";
        //
        // lstGecmis
        //
        lstGecmis.Location = new Point(10, 22);
        lstGecmis.Size = new Size(270, 274);
        lstGecmis.IntegralHeight = false;
        lstGecmis.HorizontalScrollbar = true;
        lstGecmis.TabIndex = 10;
        ipucu.SetToolTip(lstGecmis, "Bir kayda çift tıklayarak tekrar açın");
        lstGecmis.DoubleClick += lstGecmis_DoubleClick;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Location = new Point(10, 304);
        btnGecmisKaydet.Size = new Size(130, 36);
        btnGecmisKaydet.Text = "Dosyaya Kaydet";
        btnGecmisKaydet.TabIndex = 11;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Location = new Point(150, 304);
        btnGecmisTemizle.Size = new Size(130, 36);
        btnGecmisTemizle.Text = "Geçmişi Sil";
        btnGecmisTemizle.TabIndex = 12;
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, prgYukleniyor });
        //
        // lblDurum
        //
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Hazır";
        //
        // prgYukleniyor
        //
        prgYukleniyor.Style = ProgressBarStyle.Marquee;
        prgYukleniyor.Size = new Size(120, 16);
        prgYukleniyor.Visible = false;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(887, 402);
        Controls.Add(lblKaynak);
        Controls.Add(cmbKaynak);
        Controls.Add(btnDegistir);
        Controls.Add(lblHedef);
        Controls.Add(cmbHedef);
        Controls.Add(txtKaynak);
        Controls.Add(txtSonuc);
        Controls.Add(lblKarakter);
        Controls.Add(btnCevir);
        Controls.Add(btnTemizle);
        Controls.Add(btnKopyala);
        Controls.Add(btnSesli);
        Controls.Add(grpGecmis);
        Controls.Add(durumCubugu);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Çok Dilli Sözlük & Çeviri";
        Load += AnaForm_Load;
        FormClosing += AnaForm_FormClosing;
        grpGecmis.ResumeLayout(false);
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblKaynak;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedef;
    private ComboBox cmbHedef;
    private TextBox txtKaynak;
    private TextBox txtSonuc;
    private Label lblKarakter;
    private Button btnCevir;
    private Button btnKopyala;
    private Button btnSesli;
    private Button btnTemizle;
    private GroupBox grpGecmis;
    private ListBox lstGecmis;
    private Button btnGecmisKaydet;
    private Button btnGecmisTemizle;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgYukleniyor;
    private ToolTip ipucu;
}
