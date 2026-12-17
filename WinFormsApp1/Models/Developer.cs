using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Models
{
    public class Developer : BaseEntity
    {
        private string _nama, _status;
        private int _idProyek, _fitur, _bug;

        public string Nama
        {
            get { return _nama; }
            set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nama Tidak Valid"); _nama = value; }
        }

        public int Id_Proyek
        {
            get { return _idProyek; }
            set { if (value < 0) throw new ArgumentException("Id Proyek Tidak Valid"); _idProyek = value; }
        }

        public string Status
        {
            get { return _status; }
            set { if (value != "Freelance" && value != "Fulltime") throw new ArgumentException("Status Tidak Valid"); _status = value; }
        }

        public int Fitur
        {
            get { return _fitur; }
            set { if (value < 0) throw new ArgumentException("Fitur Tidak Valid"); _fitur = value; }
        }

        public int Bug
        {
            get { return _bug; }
            set { if (value < 0) throw new ArgumentException("Bug Tidak Valid"); _bug = value; }
        }

        public virtual int HitungSkor()
        {
            return (Fitur * 10) - (Bug * 5);
        }

        public virtual int Gaji()
        {
            return 5000000 + (HitungSkor() * 20000);
        }

        public override string GetInfo()
        {
            return $"Id: {Id}, Nama: {Nama}, Id Proyek: {Id_Proyek}, Status: {Status}, Fitur: {Fitur}, Bug: {Bug}, Skor: {HitungSkor()}, Gaji: {Gaji()}";
        }
    }
    public class Freelance : Developer
    {
        public override int HitungSkor()
        {
            return 100 - (1 - (2 * Bug) / (3 * Fitur));
        }
        public override int Gaji()
        {
            if (HitungSkor() > 80)
            {
                return 500000 * Fitur;
            }
            else if (HitungSkor() >= 50 && HitungSkor() < 80)
            {
                return 400000 * Fitur;
            }
            else
            {
                return 250000 * Fitur;
            }
        }
    }
}
