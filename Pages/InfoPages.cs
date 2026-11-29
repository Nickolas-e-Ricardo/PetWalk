namespace PetWalk.Pages;
public class PetsPage : ContentPage
{
 public PetsPage()
 {
  Title = "Meus pets"; var body = Ui.Body(this, "Seus melhores amigos", "Cada pet tem seu jeito. Cuidar começa por conhecer.");
  body.Add(Ui.Card(new Image { Source = "dog.svg", HeightRequest = 90, HorizontalOptions = LayoutOptions.Start }, Ui.Text("Thor", "Section"), Ui.Text("Cão · 3 anos · Porte médio", "Caption"), Ui.Text("Cheio de energia e apaixonado por passeios. Prefere lugares tranquilos e brincadeiras com bolinha."), Ui.Text("Atenção: levar água e usar a guia durante todo o passeio.")));
  body.Add(Ui.Card(Ui.Text("Luna", "Section"), Ui.Text("Gata · 2 anos · Porte pequeno", "Caption"), Ui.Text("Curiosa, carinhosa e fã de brincadeiras em casa. Precisa de tempo para se acostumar com novas pessoas.")));
  body.Add(Ui.Text("Perfis fictícios para apresentação do projeto.", "Caption"));
 }
}
public class CaregiversPage : ContentPage
{
 public CaregiversPage()
 {
  Title = "Cuidadores"; var body = Ui.Body(this, "Uma boa companhia", "Conheça os perfis de demonstração do Pet-Walk.");
  body.Add(Ui.Card(Ui.Text("MA", "Heading"), Ui.Text("Marina Alves", "Section"), Ui.Text("Passeios e companhia", "Caption"), Ui.Text("Gosta de caminhadas ao ar livre e de respeitar o ritmo de cada pet."), Ui.Action("Agendar com Marina", async () => await Navigation.PushAsync(new BookingPage()))));
  body.Add(Ui.Card(Ui.Text("RL", "Heading"), Ui.Text("Rafael Lima", "Section"), Ui.Text("Passeios e recreação", "Caption"), Ui.Text("Uma rotina de brincadeiras, atenção e carinho para o seu companheiro."), Ui.Action("Agendar com Rafael", async () => await Navigation.PushAsync(new BookingPage(1)))));
  body.Add(Ui.Text("Pessoas e disponibilidades fictícias. Sem contratação ou pagamento real.", "Caption"));
 }
}
public class CarePage : ContentPage
{
 public CarePage()
 {
  Title = "Bem-estar"; var body = Ui.Body(this, "Cuidar todos os dias", "Pequenos hábitos ajudam a construir uma boa rotina.");
  body.Add(Ui.Card(Ui.Text("01 · Antes de sair", "Section"), Ui.Text("Separe água, saquinhos para recolher resíduos e uma guia adequada. Observe como seu pet está se sentindo.")));
  body.Add(Ui.Card(Ui.Text("02 · No ritmo do pet", "Section"), Ui.Text("Prefira horários frescos, faça pausas e respeite os sinais de cansaço. Evite asfalto quente.")));
  body.Add(Ui.Card(Ui.Text("03 · Depois do passeio", "Section"), Ui.Text("Ofereça água e descanso. Mantenha as informações do pet atualizadas e compartilhe necessidades específicas com o cuidador.")));
 }
}
public class AboutPage : ContentPage
{
 public AboutPage()
 {
  Title = "Sobre o projeto"; var body = Ui.Body(this, "Pet-Walk", "Cuidado que acompanha.");
  body.Add(Ui.Card(Ui.Text("Do TCC para o mobile", "Section"), Ui.Text("O Pet-Walk propõe conectar tutores a passeadores e cuidadores, facilitando a organização dos cuidados com os animais."), Ui.Text("Esta versão foi criada para a atividade final de Programação de Aplicativos Mobile, com .NET MAUI.")));
  body.Add(Ui.Card(Ui.Text("Dupla", "Section"), Ui.Text("Nickolas de Souza Silva"), Ui.Text("Giulia Souza")));
  body.Add(Ui.Text("Protótipo acadêmico com dados fictícios e agenda local. Sem login, servidor, pagamentos ou rastreamento em tempo real.", "Caption"));
 }
}
