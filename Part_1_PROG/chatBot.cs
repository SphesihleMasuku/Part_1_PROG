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

        // Blow is the arrays that will store the information that will be used to answer the user , in a way it is almost like a database but within the code 
        // Each of the arrays have 2 sets of information that will interchange if if the user wants more information regarding a spercific topic  
        private string[] phishingInfo = { "phishing", "It is a type of cyber attack where a criminal sends a deceptive message designed to trick you into revealing sensitive information, such as passwords, credit card numbers, or bank details",
                                          "These messages are crafted to look like they come from a trusted source—such as your bank, a popular streaming service like Netflix, or even a colleague—to create a false sense of legitimacy." };

        private string[] malwareInfo   = {"malware", "Think of it as a digital weapon or burglar  that works against your interests, usually without you realizing it is there.",
                                          " Drive-by Downloads: Simply visiting a compromised website that automatically triggers a download in the background."};

        private string[] socialEngineeringInfo = { "socialEngineering", "Social engineering is the psychological manipulation of people into performing actions or divulging confidential information. In the world of cybersecurity, it is often called human hacking because it focuses on exploitng human nature rather than technical flaws in software.",
                                                    "This is a favor for a favor. An attacker might call random numbers at a company pretending to be technical support. Eventually, they find someone who actually has a technical problem. They fix the problem, and in exchange, the grateful employee gives them their login credentials or disables a security setting."};

        private string[] manInTheMiddleInfo = { "man in the middle", "what is man in the attack is like a digital version of an eavesdropper sitting between two people having a private conversation.",
                                                "Instead of you connecting directly to a website or a friend, the attacker inserts themselves in the middle. They intercept the data coming from you, read it (or even change it), and then pass it along to the destination so that neither of you realizes anything is wrong." };

        private string[] ransomwareInfo = { "ransomware", "Ransomware is a specific, high-pressure type of malware designed to lock you out of your own files or your entire computer system until you pay a sum of money to the attacker.",
                                             "Think of it like a digital kidnapping: the attacker doesn't necessarily steal your data to sell it; they take it \"hostage\" because they know it is valuable to you."};

        private string[] howAreYouInfo= {"how are you", "I am good thanks for asking , and I am exited in helping you ", 
                                         " I am splended , hope i will be of great assistance to you"};

        // The method StartBot() will be used to in the main class to run the bot  
        public  void StartBot()
        
        
        {
            bool validName = false;// Will be used for the error handling 
            while (!validName)

            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("**************************************************");
                Console.Write(" WELCOME: Please enter your Name : ");
                Console.WriteLine("                                                  ");
                Console.WriteLine("**************************************************");
                


                Console.ResetColor();

                name = Console.ReadLine()?.Trim();

                // the if statement validates if the name enterd is not empty, should not have numbers and symboles 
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


            // This is the texted based welcome and greeting where the user will enter his/her name 
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("**************************************************");
            Console.WriteLine($"   WELCOME, {name.ToUpper()} | SECURITY LEVEL: ALPHA  ");
            Console.WriteLine("**************************************************");

            BotSpeak($"Identity confirmed. Protocol initialized for {name}.", ConsoleColor.Green);
            BotSpeak("What question would you like ask to better your undersatnding in Cyber Security Awarness e.g What is Ransomware  .", ConsoleColor.Cyan);


            //  This is the logic that will be used to check if the user wants to continue or exit the program
            // The if statements check for key words that match with the information within the arrays 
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
                    // This is the error message that is displayed if the information requested by the user is not available 
                    BotSpeak($"I'm sorry {name}, I do not have that type of information in my database.", ConsoleColor.Red);
                }
            }
        }
        // bot speak sets the color of the test while adding the delay of words when being displayed which simulates the feel of a chatbot responding 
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

