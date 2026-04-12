using System;
using System.Media;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Neochi
{
    internal class SoundManager : IAlertService
    {
        SoundPlayer player;
        public SoundManager()
        {
            player = new SoundPlayer("alarm1.wav");
        }
        public void Alert(){} //継承用

        public void AlertStart()
        {
            try
            {
                player.PlayLooping();
            }
            catch (Exception ex) {
                MessageBox.Show("サウンドファイルが見つかりません", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void AlertStop()
        {
            try
            {
                player.Stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("サウンドファイルが見つかりません", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
