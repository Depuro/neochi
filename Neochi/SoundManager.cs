using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Neochi
{
    internal class SoundManager : IAlertService
    {
        SoundPlayer player;
        public SoundManager(string fileName)
        {
            player = new SoundPlayer(fileName);
        }

        public void AlertStart()
        {
            try
            {
                player.PlayLooping();
            }
            catch (Exception ex)
            {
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
