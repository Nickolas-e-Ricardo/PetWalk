using System.Globalization;
using PetWalk.Data;
namespace PetWalk.Pages;
public class UpcomingPage : ContentPage
{
 public UpcomingPage() { Title = "Agendados"; }
 protected override void OnAppearing() { base.OnAppearing(); Render(); }
 void Render()
 {
  var body = Ui.Body(this, "Próximas aventuras", "Todos os passeios do seu pet, em um só lugar.");
  body.Add(Ui.Action("+ Agendar passeio", () => Shell.Current.GoToAsync("agendar")));
  var walks = WalkStore.All.Where(w => !w.Completed).OrderBy(w => w.Date).ToList();
  if(walks.Count == 0) body.Add(Ui.Card(Ui.Text("A agenda está livre", "Section"), Ui.Text("Que tal planejar um passeio para o Thor ou a Luna?", "Caption")));
  foreach(var walk in walks)
   body.Add(Ui.Card(Ui.Text(walk.Pet + " · " + walk.Minutes + " min", "Section"), Ui.Text(walk.Date.ToString("dd 'de' MMMM · HH:mm", CultureInfo.GetCultureInfo("pt-BR"))), Ui.Text("Com " + walk.Caregiver, "Caption"),
    Ui.Action("Concluir demonstração", async () => { WalkStore.Complete(walk.Id); Render(); await DisplayAlertAsync("Concluído", "O passeio foi movido para o Histórico.", "OK"); }),
    Ui.Action("Cancelar passeio", async () => { if(await DisplayAlertAsync("Cancelar passeio?", "O agendamento será removido deste dispositivo.", "Sim, cancelar", "Manter")) { WalkStore.Remove(walk.Id); Render(); } })));
 }
}
public class HistoryPage : ContentPage
{
 public HistoryPage() { Title = "Histórico"; }
 protected override void OnAppearing()
 {
  base.OnAppearing(); var body = Ui.Body(this, "Boas lembranças", "Passeios concluídos e momentos de cuidado.");
  var walks = WalkStore.All.Where(w => w.Completed).OrderByDescending(w => w.Date).ToList();
  if(walks.Count == 0) body.Add(Ui.Card(Ui.Text("Uma história para começar", "Section"), Ui.Text("Ao concluir uma demonstração na aba Agendados, o passeio aparecerá aqui.", "Caption")));
  foreach(var w in walks) body.Add(Ui.Card(Ui.Text(w.Pet + " · Passeio concluído", "Section"), Ui.Text(w.Date.ToString("dd/MM/yyyy · HH:mm") + " · " + w.Minutes + " min"), Ui.Text("Cuidador: " + w.Caregiver, "Caption")));
 }
}
