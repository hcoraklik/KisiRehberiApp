using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisiRehberiApp.Models
{
    [Table("Kisiler")]
    public class Kisi
    {
        
        public int Id { get; set; }

        [MaxLength(50)]
        public string Ad { get; set; }

        [MaxLength(50)]
        public string Soyad { get; set; }

        [MaxLength(11)]
        public string Telefon { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public bool SilindiMi { get; set; } = false;

        public DateTime EklenmeTarihi { get; set; } = DateTime.Now; 
    }
}
