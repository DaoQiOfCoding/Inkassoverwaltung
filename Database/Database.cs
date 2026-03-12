using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.IO;
using System.Data.SqlClient;
using Models;
using Inkassoverwaltung.Models;
using System.Security.Cryptography;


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

            using (SqlConnection connection = new SqlConnection(ConnectionString)) {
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
                    person.vorname = reader.IsDBNull(1) ? string.Empty : reader.GetString(1); //Firmenname oder Nachname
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
                connection.Close();
            }

    return persons;
        }




        public List<Titel> HoleTitel()
        {
            List<Titel> titels = new List<Titel>();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT Pk, titel FROM Titel", connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Titel titel = new Titel();
                            titel.id = reader.GetInt32(0);
                            titel.titel = reader.GetString(1);
                            titels.Add(titel);
                        }
                    }
                }
                connection.Close();
            }
            return titels;

        }


        public List<JuristischeForm> HoleJuristischeFormen()
        {
            List<JuristischeForm> juristischeFormen = new List<JuristischeForm>();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT Pk, juristischeForm FROM JuristischeForm", connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            JuristischeForm juristischeForm = new JuristischeForm();
                            juristischeForm.id = reader.GetInt32(0);
                            juristischeForm.juristischeForm = reader.GetString(1);
                            juristischeFormen.Add(juristischeForm);
                        }
                    }
                }
                connection.Close();
            }
            return juristischeFormen;

        }
        public void UpdatePerson(Person person)
        {

            //command.Parameters.Add("@Parameter", Wert);
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                //id, vorname, nachname, geburtsdatum, email, telefonnummer, hausnummer, strasse, plz, ort, umsatzsteuerId, titel, juristischeform, handelsregisternr, IstJurPerson
                using (SqlCommand command = new SqlCommand(
                    "UPDATE Personen " +
                    "SET vorname = @vorname, " +
                    "    name = @nachname, " +
                    "    geburtsdatum = @geburtsdatum, " +
                    "    email = @email, " +
                    "    telefonnummer = @telefonnummer, " +
                    "    hausnummer = @hausnummer, " +
                    "    strasse = @strasse, " +
                    "    plz = @plz, " +
                    "    ort = @ort, " +
                    "    umsatzsteuerId = @umsatzsteuerId, " +
                    "    handelsregisternr = @handelsregisternr, " +
                    "    IstJurPerson = @IstJurPerson " +
                    "WHERE id = @id", connection))
                {
                    command.Parameters.AddWithValue("@vorname", (object)person.vorname ?? DBNull.Value);
                    command.Parameters.AddWithValue("@nachname", (object)person.nachname ?? DBNull.Value);
                    command.Parameters.AddWithValue("@geburtsdatum",(object)person.geburtsdatum.Value ?? DBNull.Value);
                    command.Parameters.AddWithValue("@email", (object)person.email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@telefonnummer", (object)person.telefonnummer ?? DBNull.Value);
                    command.Parameters.AddWithValue("@hausnummer", (object)person.hausnummer ?? DBNull.Value);
                    command.Parameters.AddWithValue("@strasse", (object)person.strasse ?? DBNull.Value);
                    command.Parameters.AddWithValue("@plz", (object)person.plz ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ort", (object)person.ort ?? DBNull.Value);
                    command.Parameters.AddWithValue("@umsatzsteuerId", string.IsNullOrWhiteSpace(person.umsatzsteuerId) ? (object)DBNull.Value : person.umsatzsteuerId);
                    command.Parameters.AddWithValue("@handelsregisternr", string.IsNullOrWhiteSpace(person.handelsregisternr) ? (object)DBNull.Value : person.handelsregisternr);
                    command.Parameters.AddWithValue("@IstJurPerson", person.IstJurPerson);
                    command.Parameters.AddWithValue("@id", person.id);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePersonFirma(Person person, int firmaFK) 
        {



        }

        public void UpdatePersonTitel(Person person, int titelFK)
        {



        }



        public void UpdatePerson(Person person, int titelFK, int firmaFK)
        { 
            using(SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using(SqlCommand command = new SqlCommand())
                {


                }


                connection.Close();

            }

          


        }






        }
}