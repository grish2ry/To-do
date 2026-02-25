

namespace ConsoleApp1.UI
{

    public class ConsoleUserInterface : IUserInterface
    {
        public void DisplayMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Добавить задачу");
            Console.WriteLine("2. Просмотреть задачи");
            Console.WriteLine("3. Удалить задачу");
            Console.WriteLine("4. Отметить задачу как выполненную");
            Console.WriteLine("0. Выход");
            Console.WriteLine();
        }

        public string GetUserInput()
        {
            Console.Write("Ваш выбор: ");
            return Console.ReadLine();
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }



}
