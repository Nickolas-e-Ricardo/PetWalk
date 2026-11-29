namespace PetWalk;
public partial class MainPage : ContentPage
{
 public MainPage() => InitializeComponent();
 async void OnBook(object? s, EventArgs e) => await Shell.Current.GoToAsync("agendar");
 async void OnWalks(object? s, TappedEventArgs e) => await Shell.Current.GoToAsync("//app/passeios/agendados");
 async void OnPets(object? s, TappedEventArgs e) => await Shell.Current.GoToAsync("//app/pets/lista");
 async void OnCaregivers(object? s, TappedEventArgs e) => await Shell.Current.GoToAsync("//app/cuidadores/lista");
 async void OnCare(object? s, TappedEventArgs e) => await Shell.Current.GoToAsync("cuidados");
}
