namespace NotepadApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new System.Windows.Forms.MenuStrip();
            mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            mnuYenidenYukle = new System.Windows.Forms.ToolStripMenuItem();
            mnuAyrac1 = new System.Windows.Forms.ToolStripSeparator();
            mnuIceAktar = new System.Windows.Forms.ToolStripMenuItem();
            mnuDisaAktarJson = new System.Windows.Forms.ToolStripMenuItem();
            mnuDisaAktarTxt = new System.Windows.Forms.ToolStripMenuItem();
            mnuAyrac2 = new System.Windows.Forms.ToolStripSeparator();
            mnuOtomatikKaydet = new System.Windows.Forms.ToolStripMenuItem();
            mnuKlasoruAc = new System.Windows.Forms.ToolStripMenuItem();
            mnuAyrac3 = new System.Windows.Forms.ToolStripSeparator();
            mnuCikis = new System.Windows.Forms.ToolStripMenuItem();
            mnuNot = new System.Windows.Forms.ToolStripMenuItem();
            mnuYeniNot = new System.Windows.Forms.ToolStripMenuItem();
            mnuNotuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            mnuVazgec = new System.Windows.Forms.ToolStripMenuItem();
            mnuNotuSil = new System.Windows.Forms.ToolStripMenuItem();
            pnlHeader = new System.Windows.Forms.Panel();
            lblDurum = new System.Windows.Forms.Label();
            lblAltBaslik = new System.Windows.Forms.Label();
            lblBaslik = new System.Windows.Forms.Label();
            txtAra = new System.Windows.Forms.TextBox();
            cmbKategoriFiltre = new System.Windows.Forms.ComboBox();
            tsBicim = new System.Windows.Forms.ToolStrip();
            tsbKalin = new System.Windows.Forms.ToolStripButton();
            tsbItalik = new System.Windows.Forms.ToolStripButton();
            tsbAltiCizili = new System.Windows.Forms.ToolStripButton();
            tsbUstuCizili = new System.Windows.Forms.ToolStripButton();
            tsAyrac1 = new System.Windows.Forms.ToolStripSeparator();
            tsbMadde = new System.Windows.Forms.ToolStripButton();
            tsAyrac2 = new System.Windows.Forms.ToolStripSeparator();
            tsdRenk = new System.Windows.Forms.ToolStripDropDownButton();
            tsAyrac3 = new System.Windows.Forms.ToolStripSeparator();
            tsbBicimTemizle = new System.Windows.Forms.ToolStripButton();
            lstNotlar = new System.Windows.Forms.ListBox();
            btnYeni = new System.Windows.Forms.Button();
            btnSil = new System.Windows.Forms.Button();
            lblNotBaslik = new System.Windows.Forms.Label();
            txtBaslik = new System.Windows.Forms.TextBox();
            lblKategori = new System.Windows.Forms.Label();
            cmbKategori = new System.Windows.Forms.ComboBox();
            lblTarihler = new System.Windows.Forms.Label();
            rtbIcerik = new System.Windows.Forms.RichTextBox();
            btnKaydet = new System.Windows.Forms.Button();
            btnVazgec = new System.Windows.Forms.Button();
            btnTxt = new System.Windows.Forms.Button();
            lblDuzenleyiciDurum = new System.Windows.Forms.Label();
            statusStrip = new System.Windows.Forms.StatusStrip();
            tsslDurum = new System.Windows.Forms.ToolStripStatusLabel();
            tsslNotSayisi = new System.Windows.Forms.ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            pnlHeader.SuspendLayout();
            tsBicim.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip
            //
            menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuDosya, mnuNot });
            menuStrip.Location = new System.Drawing.Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new System.Drawing.Size(1100, 24);
            menuStrip.TabIndex = 0;
            //
            // mnuDosya
            //
            mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuKaydet, mnuYenidenYukle, mnuAyrac1, mnuIceAktar, mnuDisaAktarJson, mnuDisaAktarTxt, mnuAyrac2, mnuOtomatikKaydet, mnuKlasoruAc, mnuAyrac3, mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Text = "&Dosya";
            //
            // mnuKaydet
            //
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            mnuKaydet.Text = "Kaydet";
            mnuKaydet.Click += MnuKaydet_Click;
            //
            // mnuYenidenYukle
            //
            mnuYenidenYukle.Name = "mnuYenidenYukle";
            mnuYenidenYukle.ShortcutKeys = System.Windows.Forms.Keys.F5;
            mnuYenidenYukle.Text = "Diskten Yeniden Yükle";
            mnuYenidenYukle.Click += MnuYenidenYukle_Click;
            //
            // mnuIceAktar
            //
            mnuIceAktar.Name = "mnuIceAktar";
            mnuIceAktar.Text = "Notları İçe Aktar (JSON)…";
            mnuIceAktar.Click += MnuIceAktar_Click;
            //
            // mnuDisaAktarJson
            //
            mnuDisaAktarJson.Name = "mnuDisaAktarJson";
            mnuDisaAktarJson.Text = "Tüm Notları Dışa Aktar (JSON)…";
            mnuDisaAktarJson.Click += MnuDisaAktarJson_Click;
            //
            // mnuDisaAktarTxt
            //
            mnuDisaAktarTxt.Name = "mnuDisaAktarTxt";
            mnuDisaAktarTxt.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E;
            mnuDisaAktarTxt.Text = "Seçili Notu .txt Olarak Dışa Aktar…";
            mnuDisaAktarTxt.Click += BtnTxt_Click;
            //
            // mnuOtomatikKaydet
            //
            mnuOtomatikKaydet.Checked = true;
            mnuOtomatikKaydet.CheckOnClick = true;
            mnuOtomatikKaydet.CheckState = System.Windows.Forms.CheckState.Checked;
            mnuOtomatikKaydet.Name = "mnuOtomatikKaydet";
            mnuOtomatikKaydet.Text = "Her İşlemden Sonra Otomatik Kaydet";
            mnuOtomatikKaydet.CheckedChanged += MnuOtomatikKaydet_CheckedChanged;
            //
            // mnuKlasoruAc
            //
            mnuKlasoruAc.Name = "mnuKlasoruAc";
            mnuKlasoruAc.Text = "Not Dosyasının Klasörünü Aç";
            mnuKlasoruAc.Click += MnuKlasoruAc_Click;
            //
            // mnuCikis
            //
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Text = "Çıkış";
            mnuCikis.Click += MnuCikis_Click;
            //
            // mnuNot
            //
            mnuNot.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuYeniNot, mnuNotuKaydet, mnuVazgec, mnuNotuSil });
            mnuNot.Name = "mnuNot";
            mnuNot.Text = "&Not";
            //
            // mnuYeniNot
            //
            mnuYeniNot.Name = "mnuYeniNot";
            mnuYeniNot.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            mnuYeniNot.Text = "Yeni Not";
            mnuYeniNot.Click += BtnYeni_Click;
            //
            // mnuNotuKaydet
            //
            mnuNotuKaydet.Name = "mnuNotuKaydet";
            mnuNotuKaydet.ShortcutKeyDisplayString = "Ctrl+S";
            mnuNotuKaydet.Text = "Notu Kaydet";
            mnuNotuKaydet.Click += BtnKaydet_Click;
            //
            // mnuVazgec
            //
            mnuVazgec.Name = "mnuVazgec";
            mnuVazgec.Text = "Değişikliklerden Vazgeç";
            mnuVazgec.Click += BtnVazgec_Click;
            //
            // mnuNotuSil
            //
            mnuNotuSil.Name = "mnuNotuSil";
            mnuNotuSil.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete;
            mnuNotuSil.Text = "Notu Sil";
            mnuNotuSil.Click += BtnSil_Click;
            //
            // pnlHeader
            //
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblDurum);
            pnlHeader.Controls.Add(lblAltBaslik);
            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 24);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1100, 60);
            pnlHeader.TabIndex = 1;
            //
            // lblDurum
            //
            lblDurum.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblDurum.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblDurum.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblDurum.ForeColor = System.Drawing.Color.White;
            lblDurum.Location = new System.Drawing.Point(808, 12);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new System.Drawing.Size(280, 36);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "●  YÜKLENİYOR…";
            lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAltBaslik
            //
            lblAltBaslik.AutoEllipsis = true;
            lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblAltBaslik.Location = new System.Drawing.Point(14, 36);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new System.Drawing.Size(780, 18);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Notlar JSON dosyasında saklanır.";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            lblBaslik.ForeColor = System.Drawing.Color.White;
            lblBaslik.Location = new System.Drawing.Point(12, 6);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(120, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Not Defteri";
            //
            // lstNotlar
            //
            lstNotlar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lstNotlar.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            lstNotlar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lstNotlar.IntegralHeight = false;
            lstNotlar.ItemHeight = 50;
            lstNotlar.Location = new System.Drawing.Point(12, 158);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new System.Drawing.Size(330, 454);
            lstNotlar.TabIndex = 2;
            lstNotlar.DrawItem += LstNotlar_DrawItem;
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            lstNotlar.KeyDown += LstNotlar_KeyDown;
            //
            // txtAra
            //
            txtAra.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtAra.Location = new System.Drawing.Point(12, 96);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Başlıkta veya içerikte ara…";
            txtAra.Size = new System.Drawing.Size(330, 26);
            txtAra.TabIndex = 16;
            txtAra.TextChanged += TxtAra_TextChanged;
            //
            // cmbKategoriFiltre
            //
            cmbKategoriFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbKategoriFiltre.Location = new System.Drawing.Point(12, 128);
            cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            cmbKategoriFiltre.Size = new System.Drawing.Size(330, 23);
            cmbKategoriFiltre.TabIndex = 17;
            cmbKategoriFiltre.SelectedIndexChanged += CmbKategoriFiltre_SelectedIndexChanged;
            //
            // tsBicim
            //
            tsBicim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tsBicim.AutoSize = false;
            tsBicim.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            tsBicim.Dock = System.Windows.Forms.DockStyle.None;
            tsBicim.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            tsBicim.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsbKalin, tsbItalik, tsbAltiCizili, tsbUstuCizili, tsAyrac1, tsbMadde, tsAyrac2, tsdRenk, tsAyrac3, tsbBicimTemizle });
            tsBicim.Location = new System.Drawing.Point(356, 168);
            tsBicim.Name = "tsBicim";
            tsBicim.Size = new System.Drawing.Size(732, 28);
            tsBicim.TabIndex = 18;
            //
            // tsbKalin
            //
            tsbKalin.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbKalin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            tsbKalin.Name = "tsbKalin";
            tsbKalin.Text = "K";
            tsbKalin.ToolTipText = "Kalın (Ctrl+B)";
            tsbKalin.Click += TsbKalin_Click;
            //
            // tsbItalik
            //
            tsbItalik.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbItalik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            tsbItalik.Name = "tsbItalik";
            tsbItalik.Text = "T";
            tsbItalik.ToolTipText = "İtalik (Ctrl+I)";
            tsbItalik.Click += TsbItalik_Click;
            //
            // tsbAltiCizili
            //
            tsbAltiCizili.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbAltiCizili.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Underline);
            tsbAltiCizili.Name = "tsbAltiCizili";
            tsbAltiCizili.Text = "A";
            tsbAltiCizili.ToolTipText = "Altı çizili (Ctrl+U)";
            tsbAltiCizili.Click += TsbAltiCizili_Click;
            //
            // tsbUstuCizili
            //
            tsbUstuCizili.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbUstuCizili.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Strikeout);
            tsbUstuCizili.Name = "tsbUstuCizili";
            tsbUstuCizili.Text = "abc";
            tsbUstuCizili.ToolTipText = "Üstü çizili";
            tsbUstuCizili.Click += TsbUstuCizili_Click;
            //
            // tsbMadde
            //
            tsbMadde.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbMadde.Name = "tsbMadde";
            tsbMadde.Text = "•  Madde";
            tsbMadde.ToolTipText = "Madde işaretli liste";
            tsbMadde.Click += TsbMadde_Click;
            //
            // tsdRenk
            //
            tsdRenk.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsdRenk.Name = "tsdRenk";
            tsdRenk.Text = "Yazı rengi";
            tsdRenk.ToolTipText = "Seçili metnin rengi";
            //
            // tsbBicimTemizle
            //
            tsbBicimTemizle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbBicimTemizle.Name = "tsbBicimTemizle";
            tsbBicimTemizle.Text = "Biçimi temizle";
            tsbBicimTemizle.ToolTipText = "Seçili metnin biçimini kaldır";
            tsbBicimTemizle.Click += TsbBicimTemizle_Click;
            //
            // btnYeni
            //
            btnYeni.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnYeni.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnYeni.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnYeni.ForeColor = System.Drawing.Color.White;
            btnYeni.Location = new System.Drawing.Point(12, 620);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(160, 36);
            btnYeni.TabIndex = 3;
            btnYeni.Text = "+  Yeni Not";
            btnYeni.UseVisualStyleBackColor = false;
            btnYeni.Click += BtnYeni_Click;
            //
            // btnSil
            //
            btnSil.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSil.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnSil.Location = new System.Drawing.Point(182, 620);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(160, 36);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += BtnSil_Click;
            //
            // lblNotBaslik
            //
            lblNotBaslik.AutoSize = true;
            lblNotBaslik.Location = new System.Drawing.Point(356, 94);
            lblNotBaslik.Name = "lblNotBaslik";
            lblNotBaslik.Size = new System.Drawing.Size(38, 15);
            lblNotBaslik.TabIndex = 5;
            lblNotBaslik.Text = "Başlık";
            //
            // txtBaslik
            //
            txtBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            txtBaslik.Location = new System.Drawing.Point(356, 112);
            txtBaslik.MaxLength = 100;
            txtBaslik.Name = "txtBaslik";
            txtBaslik.PlaceholderText = "Not başlığı";
            txtBaslik.Size = new System.Drawing.Size(480, 29);
            txtBaslik.TabIndex = 6;
            txtBaslik.TextChanged += Duzenleyici_Degisti;
            //
            // lblKategori
            //
            lblKategori.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblKategori.AutoSize = true;
            lblKategori.Location = new System.Drawing.Point(848, 94);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new System.Drawing.Size(51, 15);
            lblKategori.TabIndex = 7;
            lblKategori.Text = "Kategori";
            //
            // cmbKategori
            //
            cmbKategori.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            cmbKategori.Font = new System.Drawing.Font("Segoe UI", 12F);
            cmbKategori.Location = new System.Drawing.Point(848, 112);
            cmbKategori.MaxLength = 40;
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new System.Drawing.Size(240, 29);
            cmbKategori.TabIndex = 8;
            cmbKategori.TextChanged += Duzenleyici_Degisti;
            //
            // lblTarihler
            //
            lblTarihler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblTarihler.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblTarihler.Location = new System.Drawing.Point(356, 146);
            lblTarihler.Name = "lblTarihler";
            lblTarihler.Size = new System.Drawing.Size(732, 18);
            lblTarihler.TabIndex = 9;
            lblTarihler.Text = "";
            //
            // rtbIcerik
            //
            rtbIcerik.AcceptsTab = true;
            rtbIcerik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbIcerik.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            rtbIcerik.Location = new System.Drawing.Point(356, 198);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new System.Drawing.Size(732, 414);
            rtbIcerik.TabIndex = 10;
            rtbIcerik.Text = "";
            rtbIcerik.TextChanged += Duzenleyici_Degisti;
            rtbIcerik.SelectionChanged += RtbIcerik_SelectionChanged;
            rtbIcerik.KeyDown += RtbIcerik_KeyDown;
            //
            // btnKaydet
            //
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnKaydet.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnKaydet.ForeColor = System.Drawing.Color.White;
            btnKaydet.Location = new System.Drawing.Point(356, 620);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(170, 36);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "Kaydet (Ctrl+S)";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += BtnKaydet_Click;
            //
            // btnVazgec
            //
            btnVazgec.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnVazgec.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnVazgec.Location = new System.Drawing.Point(534, 620);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(120, 36);
            btnVazgec.TabIndex = 12;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = true;
            btnVazgec.Click += BtnVazgec_Click;
            //
            // btnTxt
            //
            btnTxt.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnTxt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnTxt.Location = new System.Drawing.Point(662, 620);
            btnTxt.Name = "btnTxt";
            btnTxt.Size = new System.Drawing.Size(200, 36);
            btnTxt.TabIndex = 13;
            btnTxt.Text = ".txt Olarak Dışa Aktar…";
            btnTxt.UseVisualStyleBackColor = true;
            btnTxt.Click += BtnTxt_Click;
            //
            // lblDuzenleyiciDurum
            //
            lblDuzenleyiciDurum.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblDuzenleyiciDurum.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            lblDuzenleyiciDurum.Location = new System.Drawing.Point(868, 629);
            lblDuzenleyiciDurum.Name = "lblDuzenleyiciDurum";
            lblDuzenleyiciDurum.Size = new System.Drawing.Size(220, 18);
            lblDuzenleyiciDurum.TabIndex = 14;
            lblDuzenleyiciDurum.Text = "";
            lblDuzenleyiciDurum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsslDurum, tsslNotSayisi });
            statusStrip.Location = new System.Drawing.Point(0, 678);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1100, 22);
            statusStrip.TabIndex = 15;
            //
            // tsslDurum
            //
            tsslDurum.Name = "tsslDurum";
            tsslDurum.Size = new System.Drawing.Size(1000, 17);
            tsslDurum.Spring = true;
            tsslDurum.Text = "Hazır";
            tsslDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tsslNotSayisi
            //
            tsslNotSayisi.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            tsslNotSayisi.Name = "tsslNotSayisi";
            tsslNotSayisi.Size = new System.Drawing.Size(60, 17);
            tsslNotSayisi.Text = "0 not";
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1100, 700);
            Controls.Add(tsBicim);
            Controls.Add(cmbKategoriFiltre);
            Controls.Add(txtAra);
            Controls.Add(lblDuzenleyiciDurum);
            Controls.Add(btnTxt);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            Controls.Add(rtbIcerik);
            Controls.Add(lblTarihler);
            Controls.Add(cmbKategori);
            Controls.Add(lblKategori);
            Controls.Add(txtBaslik);
            Controls.Add(lblNotBaslik);
            Controls.Add(btnSil);
            Controls.Add(btnYeni);
            Controls.Add(lstNotlar);
            Controls.Add(statusStrip);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MainMenuStrip = menuStrip;
            MinimumSize = new System.Drawing.Size(980, 600);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            FormClosing += MainForm_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tsBicim.ResumeLayout(false);
            tsBicim.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuYenidenYukle;
        private System.Windows.Forms.ToolStripSeparator mnuAyrac1;
        private System.Windows.Forms.ToolStripMenuItem mnuIceAktar;
        private System.Windows.Forms.ToolStripMenuItem mnuDisaAktarJson;
        private System.Windows.Forms.ToolStripMenuItem mnuDisaAktarTxt;
        private System.Windows.Forms.ToolStripSeparator mnuAyrac2;
        private System.Windows.Forms.ToolStripMenuItem mnuOtomatikKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuKlasoruAc;
        private System.Windows.Forms.ToolStripSeparator mnuAyrac3;
        private System.Windows.Forms.ToolStripMenuItem mnuCikis;
        private System.Windows.Forms.ToolStripMenuItem mnuNot;
        private System.Windows.Forms.ToolStripMenuItem mnuYeniNot;
        private System.Windows.Forms.ToolStripMenuItem mnuNotuKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuVazgec;
        private System.Windows.Forms.ToolStripMenuItem mnuNotuSil;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.ComboBox cmbKategoriFiltre;
        private System.Windows.Forms.ToolStrip tsBicim;
        private System.Windows.Forms.ToolStripButton tsbKalin;
        private System.Windows.Forms.ToolStripButton tsbItalik;
        private System.Windows.Forms.ToolStripButton tsbAltiCizili;
        private System.Windows.Forms.ToolStripButton tsbUstuCizili;
        private System.Windows.Forms.ToolStripSeparator tsAyrac1;
        private System.Windows.Forms.ToolStripButton tsbMadde;
        private System.Windows.Forms.ToolStripSeparator tsAyrac2;
        private System.Windows.Forms.ToolStripDropDownButton tsdRenk;
        private System.Windows.Forms.ToolStripSeparator tsAyrac3;
        private System.Windows.Forms.ToolStripButton tsbBicimTemizle;
        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblNotBaslik;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblTarihler;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnVazgec;
        private System.Windows.Forms.Button btnTxt;
        private System.Windows.Forms.Label lblDuzenleyiciDurum;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslDurum;
        private System.Windows.Forms.ToolStripStatusLabel tsslNotSayisi;
    }
}
