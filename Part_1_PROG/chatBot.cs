using System;
using System.Collections.Generic;
using System.Text;

namespace Part_1_PROG
{
    public  class chatBot
    {
        private string name;
        private bool howAreYouFirst = true;
        private bool phishingFirst = true;
        private bool malwareFirst = true;
        private bool socialEngineeringFirst = true;
        private bool manInTheMiddleFirst = true;
        private bool ransomwareFirst = true;

        private string[] phishingInfo = { "phishing", "It is a type of cyber attack where a criminal sends a deceptive message designed to trick you into revealing sensitive information, such as passwords, credit card numbers, or bank details",
                                          "These messages are crafted to look like they come from a trusted source—such as your bank, a popular streaming service like Netflix, or even a colleague—to create a false sense of legitimacy." };

        private string[] malwareInfo   = {"malware", "", ""};

        private string[] socialEngineeringInfo = { "socialEngineering", "", ""};

        private string[] manInTheMiddleInfo = { "", "", "" };

        private string[] ransomwareInfo = { "ransomware", "", ""};

        private string[] howAreYouInfo= {"how are you", "", ""};

        public  void StartBot()
        
        
        {
            bool validName = false;
            while (!validName)

            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("--------------------------------------------------");
                Console.Write("[SYSTEM]: Please enter your Name : ");
                Console.ResetColor();

                name = Console.ReadLine()?.Trim();

                // Validation rules: Not empty, and contains only letters
                if (string.IsNullOrWhiteSpace(name))
                {
                    BotSpeak("Access Denied. Name cannot be empty.", ConsoleColor.Red);
                }
                else if (!name.All(char.IsLetter))
                {
                    BotSpeak("Access Denied. Please use letters only (no numbers/symbols).", ConsoleColor.Red);
                }
                else
                {
                    validName = true; // Break the loop
                }
            }


            // 2. WELCOME INTERACTION
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("**************************************************");
            Console.WriteLine($"   WELCOME, {name.ToUpper()} | SECURITY LEVEL: ALPHA  ");
            Console.WriteLine("**************************************************");

            BotSpeak($"Identity confirmed. Protocol initialized for {name}.", ConsoleColor.Green);
            BotSpeak("Type 'Phishing', 'Malware', or 'Exit' to finish.", ConsoleColor.Gray);


            // 3. CHAT LOOP
            bool active = true;
            while (active)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\n[{name.ToUpper()}] > ");
                string input = Console.ReadLine()?.ToLower().Trim();

                if (string.IsNullOrEmpty(input)) continue;

                if (input.Contains("exit") || input.Contains("quit"))
                {
                    BotSpeak($"Stay safe, {name}. Connection closed.", ConsoleColor.Yellow);
                    active = false;
                }
                else if (input.Contains("how are you"))
                {
                    string response = howAreYouFirst ? howAreYouInfo[1] : howAreYouInfo[2];
                    BotSpeak($"{name}, " + response, ConsoleColor.Cyan);
                    howAreYouFirst = !howAreYouFirst;
                }
                else if (input.Contains("phishing"))
                {
                    string response = phishingFirst ? phishingInfo[1] : phishingInfo[2];
                    BotSpeak($"{name}, " + response, ConsoleColor.Cyan);
                    phishingFirst = !phishingFirst;
                }
                else if (input.Contains("malware"))
                {
                    string response = malwareFirst ? malwareInfo[1] : malwareInfo[2];
                    BotSpeak($"{name}, " + response, ConsoleColor.Cyan);
                    malwareFirst = !malwareFirst;
                }
                else if (input.Contains("socialEngineering"))
                {
                    string response = socialEngineeringFirst ? socialEngineeringInfo[1] : socialEngineeringInfo[2];
                    BotSpeak($"{name}, " + response, ConsoleColor.Cyan);
                    socialEngineeringFirst = !socialEngineeringFirst;
                }
                else if (input.Contains("manInTheMiddle"))
                {
                    string response = manInTheMiddleFirst ? manInTheMiddleInfo[1] : manInTheMiddleInfo[2];
                    BotSpeak($"{name}, " + response, ConsoleColor.Cyan);
                    manInTheMiddleFirst = !manInTheMiddleFirst;
                }

                else if (input.Contains("ransomware"))
                {
                    string response = ransomwareFirst ? ransomwareInfo[1] : ransomwareInfo[2];
                    BotSpeak($"{name}, " + response, ConsoleColor.Cyan);
                    ransomwareFirst = !ransomwareFirst;
                }
                else
                {
                    BotSpeak($"I'm sorry {name}, I do not have that type of information in my database.", ConsoleColor.Red);
                }
            }
        }

        private void BotSpeak(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write("\n[BOT]: ");
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(15);
            }
            Console.WriteLine();
            Console.ResetColor();
        }
    }





    }

