using System.Collections.Generic;

public class CommandInvoker //обработчик команд
{
    //static Stack<ICommand> undoStack = new Stack<ICommand>(); //стэк команд
    static List<ICommand> undoList = new List<ICommand>(); //List для удобного удаления самых старых элементов
    static List<ICommand> redoList = new List<ICommand>();
    static int maxHistory = 10; //лимит

    public static void ExeqteCommand(ICommand command) // метод выполнения команды 
    {
        command.Execute();
        undoList.Add(command);
        redoList.Clear();

        if (undoList.Count > maxHistory)
        {
            undoList.RemoveAt(0);
        }
    }

    public static void undoCommand() //метод отмены выполнения последней команды
    {
        if (undoList.Count > 0) //если список команд не пуст
        {
            int lastIndex = undoList.Count - 1; //индекс последней команды
            ICommand lastCommand = undoList[lastIndex]; //получить последнюю команду

            lastCommand.Undo(); //отменить ее
            undoList.RemoveAt(lastIndex); //удаление отмененной команды из истории

            redoList.Add(lastCommand);
        }
    }

    public static void redoCommand()
    {
        if (redoList.Count > 0)
        {
            int lastIndex = redoList.Count - 1;
            ICommand lastCommand = redoList[lastIndex];

            lastCommand.Execute();
            redoList.RemoveAt(lastIndex);

            undoList.Add(lastCommand);
        }
    }

    public static void ClearStack() //очистка стека отмены команд
    {
        undoList.Clear();
        redoList.Clear();
    }
}