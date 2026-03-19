namespace prjMenuVoice
{
    using System;
    using System.Speech.Synthesis;
    internal class Program
    {
        static SpeechSynthesizer mouth = new SpeechSynthesizer();
        static void Main(string[] args)
        {
            Console.Title = "Merlin Command Terminal";
            Console.ForegroundColor = ConsoleColor.Cyan;
            mouth.SelectVoiceByHints(VoiceGender.Male);
            Console.WriteLine(">> Merlin System Initialized!!");
            mouth.Speak("System online. Please enter your authorization command.");
            Console.ResetColor();
            //SpeakAndWrite("Test 1...2..3..4");

            bool running = true;

            while (running)
            {
                Console.Write("\nCMD> ");
                string input = Console.ReadLine().ToLower().Trim();
                if (string.IsNullOrEmpty(input)) continue;

                switch (input)
                {
                    case "hello":
                    case "hi":
                        SpeakAndWrite("Greetings, Captain. Systems are at one hundred percent.");
                        break;
                    case "status":
                        SpeakAndWrite("All decks report normal operations. No anomalies detected.");
                        break;
                    case "shield status":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        SpeakAndWrite("Shields are holding at maximum capacity.");
                        Console.ResetColor();
                        break;
                    case "analyze":
                        SpeakAndWrite("Scanning local space. I found three asteroids and " +
                            "one suspicious looking coffee mug.");
                        break;
                    case "exit":
                    case "quit":
                        SpeakAndWrite("Acknowledged. Powering down command terminal.");
                        running = false;
                        Environment.Exit(0);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        SpeakAndWrite("Command not recognized. Please consult the manual.");
                        Console.ResetColor();
                        break;
                }
            }
        }
        private static void SpeakAndWrite(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Merlin: "+message);
            mouth.Speak(message);
            Console.ResetColor();
        }
    }
}
