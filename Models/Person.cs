using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Models
{
    public class Person
    {
       
        public Person(int id, string name, string vorname, DateTime geburtsdatum, string email, string telefonnummer, string hausnummer, string strasse, string plz, string ort, string umsatzsteuerId, string titel, string juristischeform, int handelsregisternr)
        {
            this.id = id;
            this.name = name;
            this.vorname = vorname;
            this.geburtsdatum = geburtsdatum;
            this.email = email;
            this.telefonnummer = telefonnummer;
            this.hausnummer = hausnummer;
            this.strasse = strasse;
            this.plz = plz;
            this.ort = ort;
            this.umsatzsteuerId = umsatzsteuerId;
            this.titel = titel;   // muss durch SQL und Joins aufgelöst werden, da es sich um einen Fremdschlüssel handelt
            this.juristischeform = juristischeform;   // muss durch SQL und Joins aufgelöst werden, da es sich um einen Fremdschlüssel handelt
            this.handelsregisternr = handelsregisternr;
        }

       public int id { get; set; }

       public string name { get; set; }

       public string vorname { get; set; }

       public DateTime geburtsdatum { get; set; }

       public string email { get; set; }   //UQ

       public string telefonnummer { get; set; } 

       public string hausnummer { get; set; }

       public string strasse { get; set; }

       public string plz { get; set; }

       public string ort { get; set; }

       public string umsatzsteuerId { get; set; }

       public string titel { get; set; }

       public string juristischeform { get; set; }

       public int handelsregisternr { get; set; }

        // public string registergericht { get; set; }

        // public string registriernummer { get; set; }
       
       






    }
}