using Avalonia.Controls;

namespace BookDB.Views.Components
{
  public partial class PagerControl : UserControl
  {
    // No owned view model or bindable properties anymore: the parent now supplies a
    // PagerControlViewModel directly via DataContext (see BooksView.axaml), so this
    // control's internal bindings just work against whatever it's given.
    public PagerControl()
    {
      InitializeComponent();
    }
  }
}
