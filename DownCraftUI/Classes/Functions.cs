using System;
using System.Drawing;
using System.Media;

namespace DownCraftUI.Classes
{
    public class Functions
    {
        public static int x;
        public static int y;

        public static Color getTheme;
        public int RED = 65;
        public int GREEN = 87;
        public int BLUE = 208;

        // Statut Discord : non utilisé.
        public void SetDiscordRPC(string ID, string details, string state, string LargeImageText)
        {
        }

        public void ClickSound()
        {
            SoundPlayer audio = new SoundPlayer(DownCraftUI.Properties.Resources.click);
            audio.Play();
        }
    }
}
