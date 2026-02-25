using System.Runtime.InteropServices;

namespace ConsoleApp1.UI
{
    public class FileUserInterface : IUserInterface

    {   
        string _pathInput;
        string _pathOutput;

        private bool isShown;

        private int countCommands;

        public FileUserInterface(string pathInput = "input.txt", string pathOutput  = "output.txt")
        {
            _pathInput = pathInput;
            _pathOutput = pathOutput;
            isShown = false;
            countCommands = 1;
        }

        public void DisplayMenu()
        {
            if (isShown)
            {
                return;
            }
            using(var writer = new StreamWriter(_pathOutput, true))
            {
                writer.WriteLine();
                writer.WriteLine("Выберите действие:");
                writer.WriteLine("1. Добавить задачу");
                writer.WriteLine("2. Просмотреть задачи");
                writer.WriteLine("3. Удалить задачу");
                writer.WriteLine("4. Отметить задачу как выполненную");
                writer.WriteLine("0. Выход");


            }
            isShown = true;
        }

        public string GetUserInput()
        {
            int currCount = 1;
            using(var reader = new StreamReader(_pathInput))
            {
                string line = "";
                while(currCount++ <= countCommands)
                {
                    line = reader.ReadLine();
                }
                if (!reader.EndOfStream)
                {
                    countCommands++;
                    return line;
                }
                else
                {
                    ShowMessage($"Конец {countCommands}");
                    return "0";
                }
            }
        }

        public void ShowMessage(string message)
        {
            using(StreamWriter writer = new StreamWriter(_pathOutput, true))
            {
                writer.WriteLine(message);
            }
        
            
        }
        
    }
}