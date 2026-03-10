using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Models
{
    public class JuristischeForm
    {
        public JuristischeForm(int id, string juristischeForm)
        {
            this.id = id;
            this.juristischeForm = juristischeForm;
        }

        public int id { get; set; }

       public string juristischeForm { get; set; }


    }
}