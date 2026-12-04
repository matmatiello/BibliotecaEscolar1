# Passo a passo da entrega

1. Instale o .NET 10 SDK e o Git.
2. Nesta pasta, rode: dotnet test tests/Biblioteca.Tests  e depois  dotnet run --project src/Biblioteca
3. Crie um repositório PÚBLICO e vazio no GitHub.
4. Um integrante envia o projeto:
       git init
       git add .
       git commit -m "Versao inicial do sistema"
       git branch -M main
       git remote add origin URL_DO_REPOSITORIO
       git push -u origin main
   Se a pasta .github não aparecer no GitHub, o workflow não vai rodar.
5. O dono adiciona os colegas em Settings > Collaborators.
6. CADA integrante clona, faz uma contribuição real com a própria conta (ex.: novo teste, nova regra,
   melhoria de mensagem, revisão do documento no repositório), depois commit e push.
7. Confira na aba Actions se o build ficou verde e baixe o artefato para testar.
8. Abra o .docx, troque os campos entre colchetes, ajuste ao modelo da escola e exporte o PDF de novo.
   Confira os números do sumário.

Antes de apresentar, todos devem saber explicar o MVC, o SOLID e o relacionamento n:n.
