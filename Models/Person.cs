using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Models
{
    public class Person
    {
        public int id { get; set; }

        public string vorname { get; set; }

        public string nachname { get; set; }

        public DateTime? geburtsdatum { get; set; } //Gruendungsdatum oder Geburtsdatum

        public string email { get; set; }   //UQ

        public string telefonnummer { get; set; }

        public string hausnummer { get; set; }

        public string strasse { get; set; }

        public string plz { get; set; }

        public string ort { get; set; }

        public string umsatzsteuerId { get; set; }

        public string titel { get; set; }  // z.B Dr. Dr., Prof., etc.

        public string juristischeform { get; set; }  // z.B. GmbH, AG, e.V., etc.
        public string handelsregisternr { get; set; }
        public bool IstJurPerson { get; set; }

        // public string registergericht { get; set; }

        // public string registriernummer { get; set; }
    }
}