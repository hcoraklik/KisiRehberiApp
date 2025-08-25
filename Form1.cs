using KisiRehberiApp.Data;
using KisiRehberiApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KisiRehberiApp
{
    public partial class Form1 : Form
    {
        private int sayfaNumarasi = 1;
        private int sayfaBoyutu = 10;
        private int toplamSayfa = 1;
        private AppDbContext _context;
        private int seciliKisiId = -1;

        public Form1()
        {

            InitializeComponent();
            _context = new AppDbContext();
        }

       private void Form1_Load(object sender, EventArgs e)
        {
            sayfaNumarasi = 1;
            KisileriListele();
            RaporlariGuncelle();
        }

        private void KisileriListele()
        {
            var toplamKayit = _context.Kisiler.Count(k => !k.SilindiMi);
            toplamSayfa = (int)Math.Ceiling(toplamKayit / (double)sayfaBoyutu);

            var kisiler = _context.Kisiler
                .Where(k => !k.SilindiMi)
                .OrderBy(k => k.Id)
                .Skip((sayfaNumarasi - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToList();

            var son20kisi = _context.Kisiler
                .Where(k => !k.SilindiMi)
                .OrderByDescending(k => k.Id)
                .Take(sayfaBoyutu)
                .ToList();

            dgvKisiler.DataSource = kisiler;

            this.Text = $"Sayfa {sayfaNumarasi} / {toplamSayfa}";
            lblSayfa.Text = $"Sayfa {sayfaNumarasi} / {toplamSayfa}";
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.ToLower();

            var filtreliListe = _context.Kisiler
                .Where(k => !k.SilindiMi &&
                    (k.Ad.ToLower().Contains(aranan) ||
                     k.Soyad.ToLower().Contains(aranan) ||
                     k.Telefon.Contains(aranan)))
                .Select(k => new
                {
                    k.Id,
                    k.Ad,
                    k.Soyad,
                    k.Telefon,
                    k.Email,
                    k.EklenmeTarihi
                })
                .ToList();

            dgvKisiler.DataSource = filtreliListe;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad boş bırakılamaz.");
                return;
            }

            
            var yeniKisi = new Kisi
            {
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            
            _context.Kisiler.Add(yeniKisi);
            _context.SaveChanges();

            KisileriListele();
            RaporlariGuncelle();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();

            MessageBox.Show("Kişi başarıyla kaydedildi.");
        }

      private void dgvKisiler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKisiler.Rows[e.RowIndex];

                seciliKisiId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtAd.Text = satir.Cells["Ad"].Value.ToString();
                txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
                txtEmail.Text = satir.Cells["Email"].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKisiId == -1)
            {
                MessageBox.Show("Lütfen güncellenecek kişiyi seçin.");
                return;
            }

            var kisi = _context.Kisiler.FirstOrDefault(k => k.Id == seciliKisiId && !k.SilindiMi);

            if (kisi != null)
            {
                kisi.Ad = txtAd.Text.Trim();
                kisi.Soyad = txtSoyad.Text.Trim();
                kisi.Telefon = txtTelefon.Text.Trim();
                kisi.Email = txtEmail.Text.Trim();

                _context.SaveChanges();

                KisileriListele();
                RaporlariGuncelle();
                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtEmail.Clear();
                seciliKisiId = -1;

                MessageBox.Show("Kişi bilgileri güncellendi.");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKisiId == -1)
            {
                MessageBox.Show("Lütfen Silinecek kişiyi seçin.");
                return;
            }
            var kisi = _context.Kisiler.FirstOrDefault(k => k.Id == seciliKisiId && !k.SilindiMi);
            if (kisi != null)
            {
                kisi.SilindiMi = true;
               
                _context.SaveChanges();
               
                KisileriListele();
                RaporlariGuncelle();
                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtEmail.Clear();
                seciliKisiId = -1;
                MessageBox.Show("Kişi Başarıyla Silindi.");

            }
            }

        private void btnFakeData_Click(object sender, EventArgs e)
        {
            using (var _context = new AppDbContext())
            {
                var sahteKisiler = FakeDataGenerator.Uret(5);

                foreach (var item in sahteKisiler)
                {
                    _context.Kisiler.Add(item);
                    _context.SaveChanges();
                }
               _context.Kisiler.AddRange(sahteKisiler);
                
                _context.SaveChanges();

                KisileriListele();
                RaporlariGuncelle();
                MessageBox.Show("100 sahte kişi başarıyla eklendi.");
            }

        }

        private void btnIleri_Click(object sender, EventArgs e)
        {
            if (sayfaNumarasi < toplamSayfa)
            {
                sayfaNumarasi++;
                KisileriListele();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (sayfaNumarasi > 1)
            {
                sayfaNumarasi--;
                KisileriListele();
            }
        }
        private void RaporlariGuncelle()
        {
            var toplam = _context.Kisiler.Count();
            var aktif = _context.Kisiler.Count(k => !k.SilindiMi);
            var sonKisi = _context.Kisiler
                            .Where(k => !k.SilindiMi)
                            .OrderByDescending(k => k.Id)
                            .FirstOrDefault();

            lblToplamKayit.Text = $"Toplam Kayıt: {toplam}";
            lblAktifKayıt.Text = $"Aktif Kayıt: {aktif}";

            if (sonKisi != null)
                lblSonEklenen.Text = $"Son Eklenen: {sonKisi.Ad} {sonKisi.Soyad}";
            else
                lblSonEklenen.Text = "Son Eklenen: -";
        }


    }
    }
