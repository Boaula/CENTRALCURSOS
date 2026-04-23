# Central Cursos - Sistema Acadêmico

Este é um projeto ASP.NET Core com Entity Framework e MySQL.

## Como rodar o projeto localmente:

1. **Clonar o repositório**
2. **Configurar o Banco de Dados:**
   - Abra o arquivo `appsettings.json`.
   - Ajuste a `ConnectionString` com as credenciais do seu MySQL local.
3. **Restaurar Dependências:**
   - No terminal, execute: `dotnet restore`
4. **Criar o Banco e Tabelas:**
   - Execute: `dotnet ef database update`
   - *Isso criará as tabelas de Alunos, Professores e as tabelas de segurança do Identity.*
5. **Executar:**
   - Rode o comando: `dotnet watch run`