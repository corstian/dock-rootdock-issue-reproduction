using System.Collections.ObjectModel;

namespace workspace;

public class MainWindowViewModel
{
    public ObservableCollection<FileDocument> Documents { get; } = new()
    {
        new FileDocument { Title = "Document 1", Content = "Content of document 1" },
        new FileDocument { Title = "Document 2", Content = "Content of document 2" }
    };
}