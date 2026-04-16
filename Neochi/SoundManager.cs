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
        bool onPlay;
        public SoundManager(string fileName)
        {
            player = new SoundPlayer(fileName);
            onPlay = false;
        }

        public void AlertStart()
        {
            if (!onPlay)
            {
                try
                {
                    onPlay = true;
                    player.PlayLooping();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("サウンドファイルが見つかりません", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void AlertStop()
        {
            try
            {
                player.Stop();
                onPlay = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("サウンドファイルが見つかりません", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
