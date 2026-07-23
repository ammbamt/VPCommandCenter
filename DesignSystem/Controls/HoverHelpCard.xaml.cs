using System.Windows;
using System.Windows.Controls;

namespace VisualPinball.CommandCenter.DesignSystem.Controls;

public partial class HoverHelpCard : UserControl
{
    public HoverHelpCard() => InitializeComponent();

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(HoverHelpCard), new PropertyMetadata(string.Empty));
    public static readonly DependencyProperty DescriptionProperty =
        DependencyProperty.Register(nameof(Description), typeof(string), typeof(HoverHelpCard), new PropertyMetadata(string.Empty));
    public static readonly DependencyProperty GuidanceProperty =
        DependencyProperty.Register(nameof(Guidance), typeof(string), typeof(HoverHelpCard), new PropertyMetadata(string.Empty));
    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(string), typeof(HoverHelpCard), new PropertyMetadata("CONNECTED"));
    public static readonly DependencyProperty FooterProperty =
        DependencyProperty.Register(nameof(Footer), typeof(string), typeof(HoverHelpCard), new PropertyMetadata("Click for details."));

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
    public string Guidance { get => (string)GetValue(GuidanceProperty); set => SetValue(GuidanceProperty, value); }
    public string Status { get => (string)GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
    public string Footer { get => (string)GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
}
