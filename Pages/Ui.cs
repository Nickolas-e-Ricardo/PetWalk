using Microsoft.Maui.Controls.Shapes;
namespace PetWalk.Pages;
public static class Ui
{
 public static Label Text(string text, string? style = null) { var l = new Label { Text = text }; if(style != null) l.SetDynamicResource(VisualElement.StyleProperty, style); return l; }
 public static VerticalStackLayout Stack(params View[] views) { var v = new VerticalStackLayout { Spacing = 10 }; foreach(var child in views) v.Add(child); return v; }
 public static Border Card(params View[] views) { var b = new Border { Content = Stack(views) }; b.SetDynamicResource(VisualElement.StyleProperty, "Card"); return b; }
 public static Button Action(string title, Func<Task> action) { var b = new Button { Text = title }; b.Clicked += async (_, _) => { b.IsEnabled = false; try { await action(); } finally { b.IsEnabled = true; } }; return b; }
 public static VerticalStackLayout Body(ContentPage page, string title, string subtitle)
 {
  var stack = new VerticalStackLayout { Padding = new Thickness(24, 18, 24, 28), Spacing = 18 };
  stack.Add(Text(title, "Heading")); stack.Add(Text(subtitle, "Caption")); page.Content = new ScrollView { Content = stack }; return stack;
 }
}
