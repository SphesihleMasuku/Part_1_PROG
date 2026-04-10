namespace Part_1_PROG
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            //object for the greething for the audio 
           greetingAudio greetingAudio = new greetingAudio();

            //audio being called 
            greetingAudio.playOnce("botGreeting.wav");

            Console.WriteLine(ASCIILogo.Logo);

            // 3. Start the chatbot interaction     
            chatBot bot = new chatBot();
            bot.StartBot();

        }
    }
}
