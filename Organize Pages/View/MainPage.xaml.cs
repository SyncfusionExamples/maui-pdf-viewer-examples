namespace OrganizePages;

/// <summary>
/// Demonstrates how to extend the built-in Page Organizer toolbars with Extract Pages,
/// Import Document and Save As actions by using the public PageOrganizer APIs.
/// </summary>
public partial class MainPage : ContentPage
{
    readonly OrganizePagesToolbarCustomizer toolbarCustomizer;

    public MainPage()
    {
        InitializeComponent();
        toolbarCustomizer = new OrganizePagesToolbarCustomizer(PdfViewer);
        toolbarCustomizer.Attach();
    }

    /// <summary>
    /// Handles when leaving the current page.
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        toolbarCustomizer.Detach();
        PdfViewer?.UnloadDocument();
        PdfViewer?.Handler?.DisconnectHandler();
    }
}
