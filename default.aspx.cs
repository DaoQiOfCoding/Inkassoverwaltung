using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Pdf;
using Database;
using Models;


namespace Inkassoverwaltung
{
    public partial class _default : System.Web.UI.Page

    {
        private DatabaseRepository database;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = new DatabaseRepository();



        }



        protected void RadGridNatuerlichePersonen_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            List<Person> Person = database.HolePersonen();
            RadGridNatuerlichePersonen.DataSource = Person;
        }

        protected void RadGridJuristischePersonen_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            List<Person> juristischePerson = database.HoleJuristischePersonen();
            RadGridJuristischePersonen.DataSource = juristischePerson;
        }

        





    }
}