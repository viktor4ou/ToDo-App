namespace ToDo_App.Models.Interfaces
{
    public interface IUndoableCommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }
}
