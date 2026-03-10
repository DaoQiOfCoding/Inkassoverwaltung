using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Inkassoverwaltung.Models
{
    public class Titel
    {
        public Titel(int id, string titel)
        {
            this.id = id;
            this.titel = titel;
        }

       public int id { get; set; }

       public string titel { get; set; }

       

    }
}