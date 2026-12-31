using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyCoverter.Forms
{
    
    
     

    
        public abstract class BaseForm : Form
        {
            protected BaseForm()
            {
                this.RightToLeft = RightToLeft.Yes;
                this.RightToLeftLayout = true;
                this.StartPosition = FormStartPosition.CenterScreen;
            }

            public abstract void ConfigureScreen();
        }
    

}


