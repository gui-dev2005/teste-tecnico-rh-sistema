# Sistema de Gestão de RH (Full Stack)

Sistema corporativo para gerenciamento de departamentos e colaboradores, desenvolvido como projeto prático baseado nos conceitos de arquitetura moderna, SPA e APIs RESTful. O projeto demonstra uma arquitetura desacoplada e escalável, utilizando **.NET 8** no back-end e **Angular 17+** no front-end.

## 🎯 Funcionalidades Implementadas (Requisitos)

O sistema atende ao mapeamento relacional (1:N) onde um departamento possui vários funcionários, mas um funcionário pertence a um único departamento:

* **Gestão de Departamentos:**
    * Listagem, Cadastro, Edição e Exclusão.
    * Propriedades estruturais: `Id`, `Nome` e `Sigla`.
* **Gestão de Funcionários:**
    * Navegação aninhada (Listagem de funcionários vinculada ao ID do Departamento selecionado).
    * Cadastro com **Upload de Foto** (armazenamento local via API).
    * Validação de Regra de Negócio: Bloqueio de cadastro/edição com `RG` ou `Nome` duplicado.
    * Edição de dados (mantendo ou atualizando a foto existente) e Exclusão.
    * Propriedades estruturais: `Id`, `Nome`, `Foto`, `RG` e `DepartamentoId`.

---

## 🚀 Tecnologias Utilizadas

### Back-end (API RESTful)
* **.NET 8 (C#):** Framework robusto e de alta performance.
* **Entity Framework Core:** ORM para manipulação de dados e mapeamento das entidades.
* **MySQL:** Banco de dados relacional.
* **Swagger:** Documentação automática e interativa da API.
* **Injeção de Dependência:** Nativa do .NET para desacoplamento de serviços.

### Front-end (SPA)
* **Angular 17+:** Framework para Single Page Applications (SPA), garantindo fluidez sem recarregamento da página.
* **Tailwind CSS:** Estilização utilitária, responsiva e moderna.
* **TypeScript:** Tipagem estática para maior segurança do código.
* **RxJS (Observables):** Tratamento assíncrono das requisições HTTP.

---

## 🏛️ Decisões Arquiteturais e Padrões (Por que fiz assim?)

### 1. Padrão Repository/Service no Back-end
Para evitar "Regras de Negócio" soltas nos Controllers, adotei uma camada de **Services**.
* **Controller:** Apenas recebe requisições HTTP, gerencia rotas e devolve Status Codes corretos (200, 201, 400, 404).
* **Service:** Contém a lógica pesada (ex: validação de RG duplicado, regras de cadastro e upload de arquivos).
* **Benefício:** Facilita testes unitários, manutenção futura e isola a responsabilidade.

### 2. Nomenclatura REST e HTTP Status
A API foi construída respeitando rigorosamente os padrões RESTful:
* Utilização correta dos verbos semânticos: `GET`, `POST`, `PUT` e `DELETE`.
* Retornos apropriados para cada ação, melhorando a previsibilidade para quem consome a API.

### 3. DTOs (Data Transfer Objects)
Não expus as Entidades de Banco (Models) diretamente para a API nas rotas de criação. Criei DTOs (ex: `FuncionarioCriacaoDto`) para filtrar o que entra e sai.
* **Segurança:** Impede que usuários mal-intencionados alterem IDs ou dados sensíveis (Mass Assignment).

### 4. SPA e Gerenciamento de Rotas
No Front-end, toda a navegação é feita via Angular Router, caracterizando uma verdadeira Single Page Application (SPA). A transição entre os Departamentos e seus respectivos Funcionários ocorre de forma fluida e parametrizada pela URL (`/departamentos/:idDepartamento/funcionarios`).

---

## ⚙️ Como Rodar o Projeto

### Pré-requisitos
* [.NET 8 SDK](https://dotnet.microsoft.com/download)
* [Node.js](https://nodejs.org/) (LTS)
* [Angular CLI](https://angular.io/cli) (`npm install -g @angular/cli`)
* MySQL Server rodando localmente.

### Passo 1: Configurar e Rodar o Back-end
1.  Certifique-se de que o seu servidor MySQL está rodando.
2.  No arquivo `appsettings.json` do Back-end, ajuste a **DefaultConnection** com o seu usuário e senha do MySQL.
3.  Abra um terminal na pasta do projeto Back-end e execute as migrations para criar as tabelas:
    ```bash
    dotnet ef database update
    ```
4.  Inicie a API:
    ```bash
    dotnet watch run
    ```
    *A API estará rodando e o Swagger abrirá automaticamente no navegador (geralmente em `http://localhost:5030`).*

### Passo 2: Rodar o Front-end
1.  Abra um novo terminal na pasta do projeto Angular.
2.  Instale as dependências do projeto:
    ```bash
    npm install
    ```
3.  Inicie o servidor de desenvolvimento:
    ```bash
    ng serve
    ```
4.  Acesse a aplicação no seu navegador através de: `http://localhost:4200`

---

## 🧪 Testes com Postman
A API foi estruturada para ser facilmente testada através do Postman, validando os retornos JSON independentemente do Front-end, garantindo a integridade dos dados e o comportamento dos verbos HTTP.