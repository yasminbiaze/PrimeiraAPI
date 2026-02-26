using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add os serviços básicos para aplicação, como controladores e OpenAPI (Swagger)

builder.Services.AddControllers();

// Add openAPI é necessário para documentação da API, e para que seja possível testar os endpoints usando a interface do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Build the app, ou seja, criar a aplicação a partir da configuração feita acima
var app = builder.Build();

// Configura o pipeline de requisições da aplicação, ou seja, define como as requisições serão processadas pela aplicação HTTP/HTTPS
if (app.Environment.IsDevelopment())
{
    //Endpoint API
    app.MapOpenApi();

    //Interface do scalar para o API
    app.MapScalarApiReference(options =>
        {
            options.Title = "Primeira API";
            options.Theme = ScalarTheme.Default;
            options.ShowSidebar = true;
        });

    // Abrir a interface do Scalar automaticamente

    // Redireciona a pagina raiz "/" para "/scalar"
    app.MapGet("/", () => Results.Redirect("/scalar"));

}
// Redireciona todas as requisições HTTP para HTTPS, garantindo que a comunicação seja segura
app.UseHttpsRedirection();

//Middleware de autorização, que verifica se o usuário tem permissão para acessar os recursos protegidos da API. Ele deve ser colocado após a
//configuração de autenticação (se houver) e antes do mapeamento dos controladores.
app.UseAuthorization();

//Mapeia os controladores para as rotas da API
app.MapControllers();

// Inicia a aplicação, ou seja, começa a escutar as requisições HTTP/HTTPS e processá-las de acordo com as configurações definidas acima
app.Run();
