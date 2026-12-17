using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Models
{
    public abstract class BaseEntity
    {
        private int _id;
        public int Id
        {
            get { return _id; }
            set { if (value < 0) throw new ArgumentException("Id Tidak Valid");  _id = value; }
        }
        public abstract string GetInfo();
    }
}
