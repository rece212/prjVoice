namespace prjVoice
{
    using System.Speech.Synthesis;// dont forget this is a nuget import
    internal class Program
    {
        static void Main(string[] args)
        {
            SpeechSynthesizer mouth = new SpeechSynthesizer();
            Console.WriteLine("Installed Voices:");
            foreach (var voice in mouth.GetInstalledVoices())
            {
                var info = voice.VoiceInfo;
                Console.WriteLine($"- Name: {info.Name} | Culture: {info.Culture} |" +
                    $" Gender: {info.Gender}");
            }
            //mouth.SelectVoice("Microsoft Zira");
            mouth.Volume = 70;
            //mouth.Rate = 5;
            //mouth.Speak("I will give you all ice tonight :)");

            mouth.SelectVoiceByHints(VoiceGender.Female, VoiceAge.Senior);
            mouth.Speak("Back in my day, we didn't have fancy voice synthesis.");

            mouth.SelectVoiceByHints(VoiceGender.Neutral);
            mouth.Speak("I am a robotic entity");


        }
    }
}
