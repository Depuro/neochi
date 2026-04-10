using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neochi
{
    internal class SoundPlayer : IAlertService
    {
        public void Alert()
        {
            Console.Beep(500, 1000);
        }

        public void Alert_Click(object sender, EventArgs e)
        {
            Alert();
            RadioButton clickedButton = sender as RadioButton;
            clickedButton.Checked = false;
        }
    }
}
