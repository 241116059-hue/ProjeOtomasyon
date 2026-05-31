using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ProjeOtomasyon.Modul_Stok
{
    public partial class frmStokGruplari : DevExpress.XtraEditors.XtraForm
    {
        internal bool Secim;
        Fonksiyon.Database DB = new Fonksiyon.Database();
        Fonksiyon.Mesajlar Mesajlar = new Fonksiyon.Mesajlar();

        public frmStokGruplari()
        {
            InitializeComponent();
        }

        private void frmStokGruplari_Load(object sender, EventArgs e)
        {
            Listele();
        }

        void Listele()
        {
            var lst = from s in DB.TBL_STOKGRUPLARI
                      select s;

            Liste.DataSource = lst.ToList();
        }

    }
}