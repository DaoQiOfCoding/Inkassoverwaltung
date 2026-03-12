using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Pdf;
using Database;
using Models;
using Inkassoverwaltung.Models;


namespace Inkassoverwaltung
{
    public partial class _default : System.Web.UI.Page

    {
        private readonly DatabaseRepository database;
        private List<Titel> titelList;
        private List<JuristischeForm> juristischeFormList;


        public _default()
        { 
            database = new DatabaseRepository();
            
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            updateTitelList();
            updateJuristischeFormList();
        }

        protected void RadGridPersonen_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            RadGridPersonen.DataSource = database.HolePersonen();
        }

        protected List<Person> updatePersonenList() {
            return database.HolePersonen();
        }

        protected void updateTitelList()
        {
            titelList = database.HoleTitel();
        }

        protected void updateJuristischeFormList()
        {
            juristischeFormList = database.HoleJuristischeFormen();
        }

        protected void RadGridPersonen_OnUpdateCommand(object Sender, GridCommandEventArgs e)
        {
            if(!(e.Item is GridEditableItem editableItem) || !(editableItem.DataItem is Person person))
            {
                return;
            }

            Hashtable values = new Hashtable();
            editableItem.ExtractValues(values); // Juristische Form und Titel muss auf Id gemappt werden, damit die Datenbank die Werte zuordnen kann
            person.vorname = values["vorname"]?.ToString(); //name, vorname, titel, juristischeform, handelsregisternr, umsatzsteuerId, IstJurPerson
            person.nachname = values["nachname"]?.ToString();
            person.geburtsdatum = Convert.ToDateTime(values["geburtsdatum"]);//strasse, hausnummer, plz, ort, telefonnummer und email, 
            person.titel = values["titel"]?.ToString();  //Titel muss auf Id gemappt werden, damit die Datenbank die Werte zuordnen kann
            person.telefonnummer = values["telefonnummer"]?.ToString();
            person.email = values["email"]?.ToString();
            person.strasse = values["strasse"]?.ToString();
            person.hausnummer = values["hausnummer"]?.ToString();
            person.plz = values["plz"]?.ToString();
            person.ort = values["ort"]?.ToString();
            person.umsatzsteuerId = values["umsatzsteuerId"]?.ToString();
            person.juristischeform = values["juristischeform"]?.ToString();  //Juristische Form muss auf Id gemappt werden, damit die Datenbank die Werte zuordnen kann
            person.handelsregisternr = values["handelsregisternr"]?.ToString();
            person.IstJurPerson = values["IstJurPerson"] != null && Convert.ToBoolean(values["IstJurPerson"]);
            int titelId;
            int juristischeFormId;
            if (person.titel != null && person.juristischeform != null)
            {
                titelId = titelList.FirstOrDefault(t => string.Equals(t.titel, person.titel, StringComparison.Ordinal)).id;
                juristischeFormId = juristischeFormList.FirstOrDefault(j => string.Equals(j.juristischeForm, person.juristischeform, StringComparison.Ordinal)).id;
                database.UpdatePerson(person, titelId, juristischeFormId);
            }
            else if (person.juristischeform != null && person.titel == null)
            {
                juristischeFormId = juristischeFormList.FirstOrDefault(j => string.Equals(j.juristischeForm, person.juristischeform, StringComparison.Ordinal)).id;
                database.UpdatePersonFirma(person, juristischeFormId);
            }
            else if (person.titel != null && person.juristischeform == null)
            {
                titelId = titelList.FirstOrDefault(t => string.Equals(t.titel, person.titel, StringComparison.Ordinal)).id;
                database.UpdatePersonTitel(person, titelId);
            }
            else // beide Werte sind null
            {
                database.UpdatePerson(person);
            }
        }

        //Wert Spalte "titel" und "juristischeform" aus der Datenbank holen und in DropDownListColumnEditor binden
        protected void RadGridPersonen_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (!(e.Item is GridEditableItem editedItem) || !editedItem.IsInEditMode || !(e.Item.DataItem is Person person))
            {
                return;
            }

            var editManager = editedItem.EditManager;
            var titelEditor = editManager.GetColumnEditor("titel") as GridDropDownListColumnEditor;
            var juristischeFormEditor = editManager.GetColumnEditor("juristischeform") as GridDropDownListColumnEditor;

            if (titelEditor == null || juristischeFormEditor == null)
            {
                return;
            }

            if (titelList == null)
            {
                updateTitelList();
            }

            if (juristischeFormList == null)
            {
                updateJuristischeFormList();
            }

            var titelListe = titelList;
            var juristischeFormen = juristischeFormList;

            titelEditor.DataSource = titelListe;
            titelEditor.DataBind();

            juristischeFormEditor.DataSource = juristischeFormen;
            juristischeFormEditor.DataBind();

            int titelIndex = titelListe.FindIndex(x => string.Equals(x.titel, person.titel, StringComparison.Ordinal));
            int juristischeFormIndex = juristischeFormen.FindIndex(x => string.Equals(x.juristischeForm, person.juristischeform, StringComparison.Ordinal));

            if (titelIndex >= 0)
            {
                titelEditor.DropDownListControl.SelectedIndex = titelIndex;
            }

            if (juristischeFormIndex >= 0)
            {
                juristischeFormEditor.DropDownListControl.SelectedIndex = juristischeFormIndex;
            }
        }
    }
}