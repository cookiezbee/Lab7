public interface ICommand //интерфейс "команда"
{
    public void Execute(); //выполнение команды
    public void Undo(); //отмена команды
}