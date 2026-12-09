using System.ComponentModel;
using System.Reflection;

namespace OrganizePages
{
    /// <summary>
    /// View model of the Organize Pages sample. It supplies the document shown in the PDF viewer.
    /// </summary>
    internal class OrganizePagesViewModel : INotifyPropertyChanged
    {
        private Stream? _documentStream;
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets or sets the PDF document as a stream.
        /// </summary>
        public Stream? DocumentStream
        {
            get => _documentStream;
            set
            {
                _documentStream = value;
                OnPropertyChanged(nameof(DocumentStream));
            }
        }

        public OrganizePagesViewModel()
        {
            //Accessing the PDF document that is added as embedded resource as stream.
            DocumentStream = typeof(App).GetTypeInfo().Assembly.GetManifestResourceStream("OrganizePages.Assets.PDF_Succinctly.pdf");
        }

        public void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
