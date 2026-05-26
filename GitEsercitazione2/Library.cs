using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitEsercitazione2
{
    public class Library
    {
        public string Name { get; set; }
        public string Adress { get; set; }
        public string OpeningHour { get; set; }
        public string ClosingHour { get; set; }

        private List<Book> Books;

        public Library(string name, string adress, string openinghour, string closinghour)
        {
            Name = name;
            Adress = adress;
            OpeningHour = openinghour;
            ClosingHour = closinghour;
            Books = new List<Book>();
        }

    }

}
