namespace Part_1_PROG
{
    internal class Program
    {
        static void Main(string[] args)
        {
           greetingAudio greetingAudio = new greetingAudio();

            greetingAudio.playOnce("botGreeting.wav");

            Console.WriteLine(ASCIILogo.Logo);

            // 3. Start the chatbot interaction     
            chatBot bot = new chatBot();
            bot.StartBot();

        }
    }
}
