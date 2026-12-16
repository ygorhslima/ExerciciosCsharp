# ExerciciosBackend

Este repositório reune exercícios práticos voltado a integração fullstack utilizando C# (.NET) no back-end e HTML,CSS e JavaScript puro no front-end, a escolha pelo Vanilla JS foi intencional para manter o repositório leve, e focar em comunicação HTTP direta entre o cliente e o servidor, também é uma questão de reforçar os fundamentos da web sem a abstração de frameworks, além de deixar este repositório sólido independente do framework do mercado.


## Estrutura do backend

Estou seguindo a *arquitetura MVC* onde:

- *Model*: são as entidades que serão criados dentro do banco de dados
- *View*: é a parte do frontend, a interface que se comunicará com a API
- *Controller*: é a parte que defini as rotas da aplicação, coordena regras de negócio, e retorna respostas do servidor para o cliente

E outras pastas importantes dentro da aplicação C#

- *Services*: é o que defini as regras de negócio que serão aplicadas dentro dos controllers, é uma forma de deixar as classes dos controllers enxuta e mais clara o entendimento da API
- *Data*: é onde defini a conexão com o banco de dados (MySQL, PostgreSQL, SQlServer...), as entidades que terá no banco e os relacionamentos dessas entidades
- *Dtos*: são tipos de objeto de retorno, que vão filtrar dados quando um controller retornar uma resposta da API, normalmente utilizo para esconder atributos que não são necessários visualizar ou atributos que o próprio sistema vai mexer
- *Interfaces*: são contratos que os services vão seguir, aqui vou definir os métodos que serão implementados em cada service
- *Migrations*: é uma pasta gerada pelo EntityFrameworkCore, onde é registrado a criação de uma nova migração no banco, migrando as entidades definidas na aplicação e passadas para o banco

## pastas utilitários
- *web*: é uma pasta onde registro os endpoints da aplicação e realizo também requisições HTTP utilizando HTTP Client do vscode
- *sql*: é uma pasta onde guardo arquivos sql, caso eu perca meu banco de dados eu ter um backup de todos os dados que registrei


## Estrutura do frontend (View)

- *css*: defino a estilização do site
    - *base*: crio definições padrões de estilização (reset, variáveis :root, tipografia)
    - *components*: criação de modal, tabela, botão...
    - *pages*: estilos específicos de uma tela
- *js*: foco em interatividade, autenticação, uso de DOM, requisições dos dados da API via fetch e criação de componentes reutilizáveis
    - *core*: defino a parte de obtenção das rotas, autenticação
    - *components*: componentes reutilizáveis criados no javascript em DOM
- *pages*: criação das páginas HTML, estruturando formulários, tabelas, paginas e outras estruturas HTML.