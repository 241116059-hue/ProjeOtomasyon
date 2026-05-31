namespace ProjeOtomasyon
{
    partial class AnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnStokKarti = new DevExpress.XtraBars.BarButtonItem();
            this.btnStokListesi = new DevExpress.XtraBars.BarButtonItem();
            this.btnStokGrup = new DevExpress.XtraBars.BarButtonItem();
            this.btnStokHareketleri = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.xtraTabbedMdiManager1 = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.btnStokKarti,
            this.btnStokListesi,
            this.btnStokGrup,
            this.btnStokHareketleri});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 5;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbon.Size = new System.Drawing.Size(473, 193);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            // 
            // btnStokKarti
            // 
            this.btnStokKarti.Caption = "Stok Kartı";
            this.btnStokKarti.Id = 1;
            this.btnStokKarti.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnStokKarti.ImageOptions.Image")));
            this.btnStokKarti.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnStokKarti.ImageOptions.LargeImage")));
            this.btnStokKarti.Name = "btnStokKarti";
            this.btnStokKarti.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnStokKarti_ItemClick);
            // 
            // btnStokListesi
            // 
            this.btnStokListesi.Caption = "Stok Listesi";
            this.btnStokListesi.Id = 2;
            this.btnStokListesi.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnStokListesi.ImageOptions.Image")));
            this.btnStokListesi.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnStokListesi.ImageOptions.LargeImage")));
            this.btnStokListesi.Name = "btnStokListesi";
            this.btnStokListesi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnStokListesi_ItemClick);
            // 
            // btnStokGrup
            // 
            this.btnStokGrup.Caption = "Stok Grupları";
            this.btnStokGrup.Id = 3;
            this.btnStokGrup.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnStokGrup.ImageOptions.Image")));
            this.btnStokGrup.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnStokGrup.ImageOptions.LargeImage")));
            this.btnStokGrup.Name = "btnStokGrup";
            this.btnStokGrup.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnStokGrup_ItemClick);
            // 
            // btnStokHareketleri
            // 
            this.btnStokHareketleri.Caption = "Stok Hareketleri";
            this.btnStokHareketleri.Id = 4;
            this.btnStokHareketleri.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnStokHareketleri.ImageOptions.Image")));
            this.btnStokHareketleri.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnStokHareketleri.ImageOptions.LargeImage")));
            this.btnStokHareketleri.Name = "btnStokHareketleri";
            this.btnStokHareketleri.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnStokHareketleri_ItemClick);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "Stok";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.btnStokKarti);
            this.ribbonPageGroup1.ItemLinks.Add(this.btnStokListesi);
            this.ribbonPageGroup1.ItemLinks.Add(this.btnStokGrup);
            this.ribbonPageGroup1.ItemLinks.Add(this.btnStokHareketleri);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "Stok İşlemlari";
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 612);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(473, 30);
            // 
            // xtraTabbedMdiManager1
            // 
            this.xtraTabbedMdiManager1.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders;
            this.xtraTabbedMdiManager1.MdiParent = this;
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 642);
            this.Controls.Add(this.ribbon);
            this.Controls.Add(this.ribbonStatusBar);
            this.IsMdiContainer = true;
            this.Name = "AnaForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "AnaForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem btnStokKarti;
        private DevExpress.XtraBars.BarButtonItem btnStokListesi;
        private DevExpress.XtraBars.BarButtonItem btnStokGrup;
        private DevExpress.XtraBars.BarButtonItem btnStokHareketleri;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager xtraTabbedMdiManager1;
    }
}