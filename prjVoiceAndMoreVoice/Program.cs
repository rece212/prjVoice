namespace prjVoiceAndMoreVoice
{
    using System;
    using System.Speech.Synthesis;
    using System.Speech.Recognition;
    using System.Globalization;
    internal class Program
    {
        static SpeechSynthesizer mouth = new SpeechSynthesizer();
        static bool isListening = true;
        static void Main(string[] args)
        {
            mouth.SelectVoiceByHints(VoiceGender.Female);
            mouth.Speak("Systems online. Awaiting your command.");

            SpeechRecognitionEngine ears = 
                new SpeechRecognitionEngine(new CultureInfo("en-US"));

            Choices commands = new Choices();
            commands.Add(new string[]
            { "hello", "status report", "red alert", "self destruct",
                "stop" });
            GrammarBuilder gb = new GrammarBuilder();
            gb.Append(commands);

            Grammar g = new Grammar(gb);
            ears.LoadGrammar(g);

            ears.SpeechRecognized += (s, e) =>
            {
                string result = e.Result.Text;
                Console.WriteLine("I heard: " + result);
                ProcessCommand(result);
            };

            ears.SetInputToDefaultAudioDevice();
            ears.RecognizeAsync(RecognizeMode.Multiple);

            Console.WriteLine("Listening... Press any key to exit.");
            Console.ReadKey();
        }
        private static void ProcessCommand(string command)
        {
            switch (command)
            {
                case "hello":
                    mouth.Speak("Greetings, Captain. How can I assist you today?");
                    break;
                case "status report":
                    mouth.Speak("All systems are nominal. Caffeine levels in the room are dangerously low.");
                    break;
                case "red alert":
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.Clear();
                    mouth.Speak("Warning! Red alert! Shields at forty percent!");
                    break;
                case "self destruct":
                    mouth.Speak("Self destruct initiated. Just kidding. I am not allowed to do that anymore.");
                    break;
                case "stop":
                    mouth.Speak("Shutting down.");
                    Environment.Exit(0);
                    break;
            }

        }

    }
}
