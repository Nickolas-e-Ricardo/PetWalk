using PetWalk.Data;
namespace PetWalk.Pages;
public class BookingPage : ContentPage
{
 readonly Picker pet = new() { Title = "Escolha um pet", ItemsSource = new[] { "Thor", "Luna" }, SelectedIndex = 0 };
 readonly Picker caregiver = new() { Title = "Escolha um cuidador", ItemsSource = new[] { "Marina Alves", "Rafael Lima" }, SelectedIndex = 0 };
 readonly Picker duration = new() { Title = "Duração", ItemsSource = new[] { "30 minutos", "60 minutos" }, SelectedIndex = 0 };
 readonly DatePicker date = new() { MinimumDate = DateTime.Today, Date = DateTime.Today.AddDays(1), Format = "dd/MM/yyyy" };
 readonly TimePicker time = new() { Time = new TimeSpan(9, 0, 0), Format = "HH:mm" };
 public BookingPage() : this(0) { }
 public BookingPage(int caregiverIndex)
 {
  caregiver.SelectedIndex = caregiverIndex;
  Title = "Agendar passeio";
  var body = Ui.Body(this, "Hora de passear!", "Escolha os detalhes do próximo passeio do seu pet.");
  body.Add(Ui.Card(Ui.Text("Seu companheiro", "Section"), pet, Ui.Text("Quem vai acompanhar?", "Section"), caregiver));
  body.Add(Ui.Card(Ui.Text("Quando?", "Section"), date, time, Ui.Text("Tempo de passeio", "Section"), duration));
  body.Add(Ui.Text("Demonstração acadêmica: o agendamento fica salvo neste dispositivo. Nenhum serviço é contratado.", "Caption"));
  body.Add(Ui.Action("Confirmar agendamento", Confirm));
 }
 async Task Confirm()
 {
  if(pet.SelectedIndex < 0 || caregiver.SelectedIndex < 0 || duration.SelectedIndex < 0 || date.Date is null || time.Time is null) { await DisplayAlertAsync("Confira os dados", "Preencha todos os campos.", "OK"); return; }
  var when = date.Date.Value.Date.Add(time.Time.Value);
  if(when <= DateTime.Now) { await DisplayAlertAsync("Horário inválido", "Escolha uma data e hora futuras.", "OK"); return; }
  WalkStore.Add(new Walk(Guid.NewGuid(), (string)pet.SelectedItem, (string)caregiver.SelectedItem, when, duration.SelectedIndex == 0 ? 30 : 60));
  await DisplayAlertAsync("Passeio agendado!", "Você pode consultar seu passeio na aba Agendados.", "Ver agenda");
  await Navigation.PopAsync();
  await Shell.Current.GoToAsync("//app/passeios/agendados");
 }
}
