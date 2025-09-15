# TechStore: Plataforma de E-commerce com .NET e Angular

Este repositório contém o código-fonte do TechStore, uma solução completa de e-commerce desenvolvida com uma arquitetura desacoplada, composta por uma API RESTful em .NET 6 e uma aplicação single-page (SPA) em Angular.

## Arquitetura e Tecnologias

O projeto é dividido em dois componentes principais, permitindo desenvolvimento e deploy independentes:

* **Backend (.NET 6 Web API):** Uma API RESTful responsável por toda a lógica de negócio, acesso a dados e autenticação.
* **Frontend (Angular):** Uma aplicação cliente rica e reativa que consome a API para fornecer a interface do usuário.

---

### **Backend - Especificações Técnicas**

* **Framework:** .NET 6.0
* **Linguagem:** C#
* **Acesso a Dados:** Entity Framework Core 6
* **Banco de Dados:** SQL Server
* **Autenticação:** JWT (JSON Web Tokens) com implementação de Refresh Tokens para gerenciamento de sessão.
* **Documentação da API:** Geração automática via Swagger (OpenAPI).
* **Estrutura:** Organizada para escalabilidade e manutenção.

### **Frontend - Especificações Técnicas**

* **Framework:** Angular
* **Linguagem:** TypeScript
* **Gerenciamento de Pacotes:** npm
* **Comunicação com API:** Requisições HTTP assíncronas via services do Angular, com interceptor para tratamento de tokens JWT.
* **Estado e Reatividade:** Component-based com services para gerenciamento de estado.

---

## Funcionalidades Implementadas

* **Módulo de Autenticação e Autorização:**
    * Registro de usuários com criptografia de senhas.
    * Login com geração de `accessToken` e `refreshToken`.
    * Mecanismo de renovação automática de `accessToken` usando o `refreshToken`.
    * Endpoint para redefinição de senha.
    * Proteção de rotas e endpoints baseada em roles (funções) de usuário.

* **Gerenciamento de Entidades (CRUD):**
    * **Usuários:** Operações CRUD para administração de contas de usuário.
    * **Clientes:** Cadastro completo de clientes com informações detalhadas.
    * **Produtos:** Gerenciamento de catálogo de produtos, incluindo descrições, preços e outras propriedades.
    * **Pedidos:**
        * Criação de pedidos associados a um cliente e contendo múltiplos itens.
        * Atualização de status do pedido (ex: "Pago", "Enviado", "Cancelado").

* **Gerenciamento de Perfil de Usuário:**
    * Permite que usuários logados visualizem e atualizem suas próprias informações.
    * Funcionalidade para alteração de senha pessoal.

---

## Execução do Ambiente de Desenvolvimento

Para executar o projeto localmente, siga os passos abaixo.

### Pré-requisitos

* **.NET SDK 6.0** ou superior
* **Node.js e npm** (versão LTS recomendada)
* **SQL Server** (qualquer edição, como Express ou Developer)

### 1. Backend (.NET API)

1.  **Navegue até o diretório do backend:**
    ```bash
    cd Backend
    ```

2.  **Configurar String de Conexão:**
    No arquivo `TechStore.API/appsettings.Development.json`, atualize a `DefaultConnection` com as credenciais do seu SQL Server:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=SEU_SERVIDOR;Database=TechStore;User Id=SEU_USUARIO;Password=SUA_SENHA;TrustServerCertificate=true"
    }
    ```

3.  **Configurar Chave JWT:**
    No mesmo arquivo, defina uma chave secreta para a assinatura dos tokens JWT:
    ```json
    "Jwt": {
      "Key": "SUA_CHAVE_SECRETA_LONGA_E_SEGURA",
      "Issuer": "TechStore.API",
      "Audience": "TechStore.Client"
    }
    ```
    **Aviso:** Para produção, utilize uma chave gerada de forma segura e armazene-a fora do controle de versão (ex: User Secrets, Azure Key Vault).

4.  **Criar o Banco de Dados:**
    Execute o script `Create_Database.sql`, localizado em `TechStore.SQL/dbo/`, no seu ambiente SQL Server para gerar todas as tabelas e estruturas necessárias.

5.  **Iniciar a API:**
    Execute o projeto a partir do diretório `Backend`:
    ```bash
    dotnet run --project TechStore.API/TechStore.API.csproj
    ```
    Por padrão, a API estará disponível em `https://localhost:7147`. A documentação do Swagger pode ser acessada em `https://localhost:7147/swagger`.

### 2. Frontend (Angular)

1.  **Navegue até o diretório do frontend:**
    ```bash
    cd Frontend/techstore.client
    ```

2.  **Instalar Dependências:**
    ```bash
    npm install
    ```

3.  **Configurar URL da API:**
    No arquivo `src/environments/environment.ts`, verifique se o `apiUrl` corresponde ao endereço do seu backend:
    ```typescript
    export const environment = {
        production: false,
        apiUrl: 'https://localhost:7147/api'
    };
    ```

4.  **Iniciar a Aplicação:**
    ```bash
    ng serve
    ```
    A aplicação estará acessível em `http://localhost:4200`.

---

## Fluxo de Autenticação com JWT

1.  **Login:** O usuário envia credenciais. Se válidas, a API retorna um `accessToken` (curta duração) e um `refreshToken` (longa duração).
2.  **Armazenamento:** Os tokens são armazenados de forma segura no cliente (em cookies `HttpOnly` para maior segurança).
3.  **Requisições Autenticadas:** O `accessToken` é enviado no cabeçalho `Authorization: Bearer <token>` em cada requisição para endpoints protegidos.
4.  **Expiração do Token:** Se o `accessToken` expirar, o `AuthInterceptor` do Angular intercepta a resposta de erro (401 Unauthorized).
5.  **Renovação Automática:** O interceptor utiliza o `refreshToken` para fazer uma chamada a um endpoint específico de renovação, obtendo um novo `accessToken` sem exigir que o usuário faça login novamente. A requisição original é então reenviada com o novo token.