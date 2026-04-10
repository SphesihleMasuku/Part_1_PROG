using System;
using System.Collections.Generic;
using System.Text;
using System.Media;

namespace Part_1_PROG
{
    public class greetingAudio
    {

        private SoundPlayer greeting;
        // The method below will get the audio using its file name , load it and play the audio grreting 
        // a try catch is included in the case that the audio file is not found the user will be notified 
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