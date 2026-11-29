# Validação da atividade

Ambiente: .NET SDK 10.0.403, MAUI 10.0.110, emulador Pixel 7 com Android API 36.

- Compilação Android: sem erros e sem avisos.
- Instalação direta do APK com bibliotecas .NET incorporadas.
- Home sem login, com paleta, estilos compartilhados e quatro cards navegáveis.
- Flyout lateral e rodapé nativos do Shell, ambos com ícones.
- Página Passeios com duas ContentPages: Agendados e Histórico.
- Agendamento fictício salvo com pet, cuidador, data, horário e duração.
- Persistência conferida após encerrar e reabrir o processo do aplicativo.
- Conclusão de demonstração move o passeio para Histórico.
- Cancelamento conferido tanto com a opção de manter quanto com a de remover o agendamento.
- Navegação dos cards Meus pets, Cuidadores e Bem-estar conferida.
- Tela Sobre identifica Nickolas de Souza Silva e Giulia Souza.
- Após confirmar um agendamento pela Home, a aba Início retorna à Home, com o formulário fechado.

Os testes foram feitos com dados de demonstração. Os prints são capturas do aplicativo em execução, sem montagem da interface.
