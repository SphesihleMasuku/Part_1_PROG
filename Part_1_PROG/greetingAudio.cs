using System;
using System.Collections.Generic;
using System.Text;
using System.Media;

namespace Part_1_PROG
{
    public class greetingAudio
    {

        private SoundPlayer greeting;

        public void playOnce(string filename)
        {
            if (OperatingSystem.IsWindows())
            {

                try
                {
                    greeting = new SoundPlayer(filename);
                    greeting.Load();
                    greeting.Play();

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error playing sound: {ex.Message}");
                }
            }


        }
    }

}