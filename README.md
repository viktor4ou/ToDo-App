# ToDo App — Kanban Task Board

A WinForms desktop application built with .NET 10 following the MVVM pattern. Tasks are organized across three Kanban columns (To Do, In Progress, Done) with full CRUD, drag-and-drop, undo/redo, and rich text editing.

## Prerequisites

- .NET 10 SDK
- PostgreSQL server running on `localhost:5432`
- Database credentials configured in `Program.cs` (default: `postgres`/`postgres`)

## Getting Started

```bash
# Restore packages
dotnet restore

# Apply database migration
dotnet ef database update --project ToDo-App

# Run the application
dotnet run --project ToDo-App
```

The database (`TodoAppDb`) is also auto-created on first launch via `EnsureCreated()`.

## Project Structure

```
ToDo-App/
├── Models/
│   ├── TodoStatus.cs              Enum: Todo, InProgress, Done
│   └── TodoItem.cs                Entity: Id, Title, Description (RTF), Status, timestamps
├── Data/
│   ├── TodoDbContext.cs            EF Core context with PostgreSQL (Npgsql)
│   └── DesignTimeDbContextFactory  Factory for EF Core migrations
├── ViewModels/
│   ├── IUndoableCommand.cs        Interface for undo/redo commands
│   └── TodoViewModel.cs           MVVM ViewModel with CRUD + undo/redo
├── Views/
│   ├── MainForm.cs                Main Kanban board with 3 columns
│   ├── TodoCardControl.cs         Draggable card representing a single task
│   └── TodoEditForm.cs            Create/edit dialog with RichTextBox
├── Migrations/                    EF Core migration files
└── Program.cs                     Entry point — configures DB and launches MainForm
```

## Program Flow

### 1. Application Startup (`Program.cs`)

The application starts in `Program.Main()`. It initializes the WinForms configuration, creates a `TodoViewModel` with the PostgreSQL connection string, and passes it to `MainForm`. The form is then launched via `Application.Run()`.

### 2. ViewModel Initialization (`TodoViewModel`)

`TodoViewModel` implements `INotifyPropertyChanged` and acts as the central coordinator between the data layer and the UI. It holds:
- A `BindingList<TodoItem>` of all tasks
- Two `Stack<IUndoableCommand>` collections — one for undo, one for redo
- A `DataChanged` event that triggers UI refreshes

### 3. Database Setup (`TodoDbContext`)

On first load, `TodoViewModel.LoadItems()` calls `EnsureCreated()` which creates the `TodoAppDb` database and `TodoItems` table if they don't exist. EF Core with Npgsql handles all database operations. The `TodoItem` entity maps to a PostgreSQL table with an index on `Status` for efficient column queries.

### 4. Main Board Rendering (`MainForm`)

`MainForm` is a Kanban-style board with:
- **Toolbar** at the top — "New Task" button, Undo/Redo buttons, app title
- **Three columns** — each is a `FlowLayoutPanel` with a colored header (amber for To Do, blue for In Progress, green for Done)
- **Status bar** at the bottom — shows task counts per column

When `DataChanged` fires, `RefreshBoard()` clears and repopulates each column's `FlowLayoutPanel` with `TodoCardControl` instances filtered by status.

### 5. Task Cards (`TodoCardControl`)

Each card is a `UserControl` that displays:
- Task title with ellipsis for overflow
- Status badge (colored label)
- Last updated timestamp
- Edit and Delete buttons
- A left accent bar colored by status

Cards support drag-and-drop: `MouseDown` records the start point, and `MouseMove` initiates `DoDragDrop()` when the threshold is exceeded.

### 6. Creating / Editing Tasks (`TodoEditForm`)

The edit dialog contains:
- A `TextBox` for the title
- A `RichTextBox` for the description with a formatting toolbar (Bold, Italic, Underline, Color). The description is stored as RTF in the database.
- A `ComboBox` for selecting the status
- Save and Cancel buttons

On save, the form validates the title, packages the data into a `TodoItem`, and returns `DialogResult.OK`.

### 7. CRUD Operations

All CRUD operations flow through `TodoViewModel`:

- **Create**: `AddItem()` wraps the operation in an `AddItemCommand`, persists to the database, and reloads the list.
- **Read**: `LoadItems()` queries all tasks ordered by `CreatedAt`. `GetItemsByStatus()` filters them for each column.
- **Update**: `UpdateItem()` wraps the change in an `UpdateItemCommand` that stores both old and new snapshots.
- **Delete**: `DeleteItem()` wraps the removal in a `DeleteItemCommand`, with confirmation dialog shown by the card.

### 8. Undo / Redo (Command Pattern)

Every mutating operation is wrapped in an `IUndoableCommand` with `Execute()` and `Undo()` methods:

- `AddItemCommand` — Execute inserts the item; Undo removes it by ID.
- `UpdateItemCommand` — Stores old and new `TodoItem` snapshots. Execute applies the new state; Undo applies the old state.
- `DeleteItemCommand` — Execute removes the item; Undo re-inserts it with the original data.

`ExecuteCommand()` pushes the command onto the undo stack and clears the redo stack. `Undo()` pops from undo, calls `Undo()`, and pushes to redo. `Redo()` does the reverse.

Keyboard shortcuts: **Ctrl+Z** (Undo), **Ctrl+Y** (Redo).

### 9. Drag-and-Drop

Each column panel has `AllowDrop = true` with three event handlers:
- `DragEnter` — Checks if the dragged data is a `TodoItem` and sets `DragDropEffects.Move`.
- `DragOver` — Continues to show the move cursor.
- `DragDrop` — Determines the target column's status via `GetStatusForPanel()` and calls `MoveItem()` on the ViewModel, which creates an `UpdateItemCommand` (so the move is undoable).

### 10. Rich Text Component (`RichTextBox`)

The `TodoEditForm` uses a `RichTextBox` with a `ToolStrip` for text formatting:
- **Bold / Italic / Underline** — Toggle `FontStyle` on the current selection via `SelectionFont`.
- **Color** — Opens a `ColorDialog` and applies it via `SelectionColor`.

The formatted content is saved as RTF (`RichTextBox.Rtf`) in the `Description` field. When loading, the form checks if the stored text starts with `{\rtf` to decide whether to load as RTF or plain text.

## Keyboard Shortcuts

| Shortcut | Action          |
|----------|-----------------|
| Ctrl+N   | New task        |
| Ctrl+Z   | Undo            |
| Ctrl+Y   | Redo            |
| Ctrl+B   | Bold (in editor)|
| Ctrl+I   | Italic (in editor)|
| Ctrl+U   | Underline (in editor)|

## Tech Stack

- **.NET 10** — Windows Forms
- **Entity Framework Core 9** — ORM with code-first migrations
- **Npgsql** — PostgreSQL provider for EF Core
- **MVVM Pattern** — Separation of Model, ViewModel, and View layers
- **Command Pattern** — Undo/Redo implementation in the ViewModel layer
