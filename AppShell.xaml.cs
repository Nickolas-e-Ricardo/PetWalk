namespace PetWalk;
public partial class AppShell : Shell
{
 public AppShell()
 {
  InitializeComponent();
  Routing.RegisterRoute("agendar", typeof(Pages.BookingPage));
  Routing.RegisterRoute("cuidados", typeof(Pages.CarePage));
 }
}
