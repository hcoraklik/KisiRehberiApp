using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bogus;
using KisiRehberiApp.Models;

namespace KisiRehberiApp
{
        public class FakeDataGenerator
        {
            public static List<Kisi> Uret(int adet = 100)
            {
                var userFaker = new Faker<Kisi>()

                    .RuleFor(u => u.Ad, f => f.Name.FirstName())
                    .RuleFor(u => u.Soyad, f => f.Name.LastName())
                    .RuleFor(u => u.Email, f => f.Internet.Email().Replace("com", "net"))
                    .RuleFor(u => u.Telefon, f => "0" + f.Phone.PhoneNumberFormat().Replace("-", ""))
                    .RuleFor(u => u.SilindiMi, f => false);

                return userFaker.Generate(adet);
            }
        }
    }
