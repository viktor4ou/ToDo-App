using System.ComponentModel;
using ToDo_App.Data;
using ToDo_App.Models;
using ToDo_App.Models.Interfaces;

namespace ToDo_App.ViewModels
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        private readonly string _connectionString;
        private BindingList<TodoItem> _todoItems = new();
        private readonly Stack<IUndoableCommand> _undoStack = new();
        private readonly Stack<IUndoableCommand> _redoStack = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        public BindingList<TodoItem> TodoItems
        {
            get => _todoItems;
            private set
            {
                _todoItems = value;
                OnPropertyChanged(nameof(TodoItems));
            }
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public event Action? DataChanged;

        public TodoViewModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        private TodoDbContext CreateContext() => new TodoDbContext(_connectionString);

        public void LoadItems()
        {
            using var context = CreateContext();
            context.Database.EnsureCreated();
            var items = context.TodoItems.OrderBy(t => t.CreatedAt).ToList();
            TodoItems = new BindingList<TodoItem>(items);
            DataChanged?.Invoke();
        }

        public List<TodoItem> GetItemsByStatus(TodoStatus status)
        {
            return TodoItems.Where(t => t.Status == status).ToList();
        }

        public void AddItem(TodoItem item)
        {
            var command = new AddItemCommand(this, item);
            ExecuteCommand(command);
        }

        public void UpdateItem(TodoItem item, TodoItem oldSnapshot)
        {
            var command = new UpdateItemCommand(this, oldSnapshot, item.Clone());
            ExecuteCommand(command);
        }

        public void DeleteItem(TodoItem item)
        {
            var command = new DeleteItemCommand(this, item.Clone());
            ExecuteCommand(command);
        }

        public void MoveItem(TodoItem item, TodoStatus newStatus)
        {
            if (item.Status == newStatus) return;
            var oldSnapshot = item.Clone();
            item.Status = newStatus;
            item.UpdatedAt = DateTime.UtcNow;
            var command = new UpdateItemCommand(this, oldSnapshot, item.Clone());
            ExecuteCommand(command);
        }

        private void ExecuteCommand(IUndoableCommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanRedo));
        }

        public void Undo()
        {
            if (!CanUndo) return;
            var command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanRedo));
            DataChanged?.Invoke();
        }

        public void Redo()
        {
            if (!CanRedo) return;
            var command = _redoStack.Pop();
            command.Execute();
            _undoStack.Push(command);
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanRedo));
            DataChanged?.Invoke();
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // --- Command Pattern implementations ---

        private class AddItemCommand : IUndoableCommand
        {
            private readonly TodoViewModel _vm;
            private readonly TodoItem _item;
            public string Description => $"Add: {_item.Title}";

            public AddItemCommand(TodoViewModel vm, TodoItem item)
            {
                _vm = vm;
                _item = item;
            }

            public void Execute()
            {
                using var context = _vm.CreateContext();
                context.TodoItems.Add(_item);
                context.SaveChanges();
                _vm.LoadItems();
            }

            public void Undo()
            {
                using var context = _vm.CreateContext();
                var entity = context.TodoItems.Find(_item.Id);
                if (entity != null)
                {
                    context.TodoItems.Remove(entity);
                    context.SaveChanges();
                }
                _vm.LoadItems();
            }
        }

        private class UpdateItemCommand : IUndoableCommand
        {
            private readonly TodoViewModel _vm;
            private readonly TodoItem _oldState;
            private readonly TodoItem _newState;
            public string Description => $"Update: {_newState.Title}";

            public UpdateItemCommand(TodoViewModel vm, TodoItem oldState, TodoItem newState)
            {
                _vm = vm;
                _oldState = oldState;
                _newState = newState;
            }

            public void Execute()
            {
                ApplyState(_newState);
            }

            public void Undo()
            {
                ApplyState(_oldState);
            }

            private void ApplyState(TodoItem state)
            {
                using var context = _vm.CreateContext();
                var entity = context.TodoItems.Find(state.Id);
                if (entity != null)
                {
                    entity.Title = state.Title;
                    entity.Description = state.Description;
                    entity.Status = state.Status;
                    entity.UpdatedAt = DateTime.UtcNow;
                    context.SaveChanges();
                }
                _vm.LoadItems();
            }
        }

        private class DeleteItemCommand : IUndoableCommand
        {
            private readonly TodoViewModel _vm;
            private readonly TodoItem _snapshot;
            public string Description => $"Delete: {_snapshot.Title}";

            public DeleteItemCommand(TodoViewModel vm, TodoItem snapshot)
            {
                _vm = vm;
                _snapshot = snapshot;
            }

            public void Execute()
            {
                using var context = _vm.CreateContext();
                var entity = context.TodoItems.Find(_snapshot.Id);
                if (entity != null)
                {
                    context.TodoItems.Remove(entity);
                    context.SaveChanges();
                }
                _vm.LoadItems();
            }

            public void Undo()
            {
                using var context = _vm.CreateContext();
                var restored = new TodoItem
                {
                    Title = _snapshot.Title,
                    Description = _snapshot.Description,
                    Status = _snapshot.Status,
                    CreatedAt = _snapshot.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                };
                context.TodoItems.Add(restored);
                context.SaveChanges();
                _snapshot.Id = restored.Id;
                _vm.LoadItems();
            }
        }
    }
}
