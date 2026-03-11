using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.IO;
using System.Data.SqlClient;
using Models;


namespace Database
{
    public class DatabaseRepository
    {

        private readonly string ConnectionString = null;

        public DatabaseRepository() {

             ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
           
        }

        public List<Person> HolePersonen()
        {
            List<Person> persons = new List<Person>();

    using (SqlConnection connection = new SqlConnection(ConnectionString))
    {
        connection.Open();

        using (SqlCommand command = new SqlCommand(
            "SELECT p.id, p.name, p.vorname, p.geburtsdatum, p.email, p.telefonnummer, p.hausnummer, p.strasse, p.plz, p.ort, " +
            "ISNULL(p.umsatzsteuerId, '') AS umsatzsteuerId, " +
            "ISNULL(t.titel, '') AS titel, " +
            "ISNULL(j.juristischeForm, '') AS juristischeform, " +
            "ISNULL(p.handelsregisternr, 0) AS handelsregisternr, " +
            "p.IstJurPerson AS IstJurPerson " +
            "FROM Personen p " +
            "LEFT JOIN Titel t ON t.Pk = p.TitelFk " +
            "LEFT JOIN JuristischeForm j ON j.Pk = p.JuristischeFormFk",
            connection))
        {
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Person person = new Person();
                    person.id = reader.GetInt32(0);
                    person.name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1); //Firmenname oder Nachname
                    person.nachname = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                    person.geburtsdatum = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3); 
                    person.email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4); 
                    person.telefonnummer = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                    person.hausnummer = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);
                    person.strasse = reader.IsDBNull(7) ? string.Empty : reader.GetString(7);
                    person.plz = reader.IsDBNull(8) ? string.Empty : reader.GetString(8);
                    person.ort = reader.IsDBNull(9) ? string.Empty : reader.GetString(9);
                    person.umsatzsteuerId = reader.IsDBNull(10) ? string.Empty : reader.GetString(10);
                    person.titel = reader.IsDBNull(11) ? string.Empty : reader.GetString(11);
                    person.juristischeform = reader.IsDBNull(12) ? string.Empty : reader.GetString(12);
                    person.handelsregisternr = reader.IsDBNull(13) ? string.Empty : reader.GetString(13);
                    person.IstJurPerson = reader.GetBoolean(14); // 0 oder 1

                    persons.Add(person);
                }
            }
        }
    }

    return persons;
        }

        
                



            




        }
}