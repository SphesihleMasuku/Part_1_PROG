namespace Part_1_PROG
{
    internal class Program
    {
        static void Main(string[] args)
        {
           greetingAudio greetingAudio = new greetingAudio();

            greetingAudio.playOnce("botGreeting.wav");

            Console.WriteLine(ASCIILogo.Logo);


        }
    }
}
