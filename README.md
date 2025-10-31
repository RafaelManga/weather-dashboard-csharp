# Weather Dashboard (C#)

Um painel de clima feito com ASP.NET Core (Razor Pages) que consome a API pública do OpenWeatherMap para exibir o clima atual e a previsão de 5 dias. Interface em HTML + CSS e renderização no servidor.

## Funcionalidades
- Busca por cidade
- Exibição do clima atual (temperatura, sensação térmica, umidade, vento e ícone)
- Previsão de 5 dias (mínima, máxima, descrição e ícone)
- Layout responsivo

## Dependências
- .NET 8 SDK
- HttpClient (nativo do .NET)
- Newtonsoft.Json (via NuGet)

## Como configurar a chave da API
1. Crie uma conta no OpenWeatherMap e gere sua chave de API (API key).
2. Defina a chave no `appsettings.json`:

```json
{
  "WeatherApi": {
    "BaseUrl": "https://api.openweathermap.org/data/2.5",
    "ApiKey": "SUA_CHAVE_AQUI",
    "Units": "metric",
    "Lang": "pt_br"
  }
}
```

**Importante:** Copie o arquivo `appsettings.example.json` para `appsettings.json` e substitua `SUA_CHAVE_AQUI` pela sua chave real.

Opcionalmente, você pode definir via variável de ambiente para evitar commitar a chave:
- Nome: `WeatherApi__ApiKey`
- Valor: `SUA_CHAVE_AQUI`

O ASP.NET Core sobrepõe valores de `appsettings.json` com variáveis de ambiente automaticamente.

## Como executar localmente
1. Requisitos: .NET 8 SDK instalado.
2. No terminal, na pasta do projeto:

```bash
dotnet restore
dotnet run
```

3. Acesse no navegador: `https://localhost:5001` ou `http://localhost:5000` (o terminal mostrará a URL).

## Estrutura do projeto
```
weather-dashboard-csharp/
├── Program.cs
├── WeatherDashboard.csproj
├── appsettings.example.json
├── Services/
│   └── WeatherService.cs
├── Pages/
│   ├── Index.cshtml
│   ├── Index.cshtml.cs
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   └── Shared/
│       └── _Layout.cshtml
└── wwwroot/
    └── css/
        └── site.css
```

### Detalhes
- **Program.cs**: configuração do ASP.NET Core e serviços (Razor Pages, HttpClient, WeatherService).
- **appsettings.json**: configurações do OpenWeatherMap (URL base, chave, unidades e idioma). ⚠️ Não commitar este arquivo!
- **appsettings.example.json**: template de configuração sem a chave real.
- **Services/WeatherService.cs**: faz chamadas HTTP para clima atual e previsão, processa as respostas.
- **Pages/Index.cshtml(.cs)**: página principal com formulário de busca e renderização dos dados.
- **Pages/Shared/_Layout.cshtml**: layout base, inclui o CSS.
- **wwwroot/css/site.css**: estilos do painel com tema escuro.

## Observações
- API: OpenWeatherMap (`https://openweathermap.org/api`).
- Unidades: métricas (°C) e idioma pt_br já configurados.
- Caso a cidade não seja encontrada ou a API retorne erro, uma mensagem será exibida na interface.

## Licença
MIT
