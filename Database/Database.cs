using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.IO;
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
            




        }

        public List<Person> HoleJuristischePersonen()
        {
            List<Person> juristischePersonen = new List<Person>();




            





        }





        }
}