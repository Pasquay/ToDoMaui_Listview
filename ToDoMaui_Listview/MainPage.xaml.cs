using System.Collections.ObjectModel;

namespace ToDoMaui_Listview;

public partial class MainPage : ContentPage
{
    // The ObservableCollection automatically updates the UI when items change
    ObservableCollection<ToDoClass> Todos = new ObservableCollection<ToDoClass>();

    int currentId = 1;
    ToDoClass selectedTodo = null;

    public MainPage()
    {
        InitializeComponent();

        // Bind the ListView to our ObservableCollection
        todoLV.ItemsSource = Todos;
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        // Don't add blank tasks
        if (string.IsNullOrWhiteSpace(titleEntry.Text) || string.IsNullOrWhiteSpace(detailsEditor.Text))
            return;

        Todos.Add(new ToDoClass
        {
            id = currentId++,
            title = titleEntry.Text,
            detail = detailsEditor.Text
        });

        ClearInputs();
    }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedTodo == null) return;

        // Update the properties of the selected item
        selectedTodo.title = titleEntry.Text;
        selectedTodo.detail = detailsEditor.Text;

        ClearInputs();
        ToggleEditMode(false);
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        ClearInputs();
        ToggleEditMode(false);
    }

    private void DeleteToDoItem(object sender, EventArgs e)
    {
        // Get the ID from the ClassId of the button that was clicked
        var button = sender as Button;
        if (int.TryParse(button?.ClassId, out int idToRemove))
        {
            var itemToRemove = Todos.FirstOrDefault(t => t.id == idToRemove);
            if (itemToRemove != null)
            {
                Todos.Remove(itemToRemove);
            }
        }
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is ToDoClass tappedItem)
        {
            selectedTodo = tappedItem;

            // Populate the entry fields with the tapped item's data
            titleEntry.Text = tappedItem.title;
            detailsEditor.Text = tappedItem.detail;

            ToggleEditMode(true);
        }

        // Deselect the item so it doesn't stay highlighted gray
        ((ListView)sender).SelectedItem = null;
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        // We handle the selection logic in ItemTapped instead, 
        // but this method must exist because it's referenced in your XAML!
    }

    // Helper method to reset the text boxes
    private void ClearInputs()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;
        selectedTodo = null;
    }

    // Helper method to swap the Add/Edit/Cancel buttons
    private void ToggleEditMode(bool isEditing)
    {
        addBtn.IsVisible = !isEditing;
        editBtn.IsVisible = isEditing;
        cancelBtn.IsVisible = isEditing;
    }
}