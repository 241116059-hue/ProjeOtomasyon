using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeOtomasyon.Fonksiyon
{
    class Mesajlar
    {
        public void YeniKayit(string Mesaj)
        {
            MessageBox.Show(Mesaj, "Yeni Kayıt Girişi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public DialogResult Guncelle()
        {
            return MessageBox.Show("Seçili kalıcı olarak güncelleneciktir\nGüncelleme işlemini onaylıyor musunuz?", "Güncelleme işlemi", MessageBoxButtons.YesNo);
        }
        public DialogResult Sil()
        {
            return MessageBox.Show("Seçili kalıcı olarak silinecektir\nSilme işlemini onaylıyor musunuz?", "Silme işlemi", MessageBoxButtons.YesNo);
        }
        
        public void Guncelleme()
        {
            MessageBox.Show("Kayıt güncellenmiştir.", "Kayıt Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
