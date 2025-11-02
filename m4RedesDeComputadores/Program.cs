using System.Net.WebSockets;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();

// Habilita o suporte a WebSockets na aplicação.
app.UseWebSockets();

// Mapeia o endpoint "/ws" para lidar com conexões WebSocket.
app.Map("/ws", async context =>
{
    // Verifica se a requisição é uma requisição WebSocket.
    if (context.WebSockets.IsWebSocketRequest)
    {
        // Aceita a conexão WebSocket.
        using var ws = await context.WebSockets.AcceptWebSocketAsync();
        // Loop infinito para manter a conexão aberta e receber mensagens.
        while (true)
        {   
            // Cria um buffer para receber os dados do cliente.
            var buffer = new byte[1024 * 4];
            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            
            if (result.MessageType == WebSocketMessageType.Text)
            {
                // Converte os bytes recebidos para uma string (nome do arquivo).
                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                // Combina o diretório "wwwroot" com o nome do arquivo para obter o caminho completo.
                var filePath = Path.Combine("wwwroot", message);
                
                // Verifica se o arquivo existe no caminho especificado.
                if (File.Exists(filePath))
                {
                    // Lê todos os bytes do arquivo de forma assíncrona.
                    var fileBytes = await File.ReadAllBytesAsync(filePath);
                    
                    // Envia os bytes do arquivo para o cliente.
                    await ws.SendAsync(new ArraySegment<byte>(fileBytes), WebSocketMessageType.Binary, true, CancellationToken.None);
                }
            }
            // Verifica se o cliente solicitou o fechamento da conexão.
            else if (result.MessageType == WebSocketMessageType.Close)
            {
                // Fecha a conexão WebSocket do lado do servidor.
                await ws.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);
                break;
            }
        }
    }
    else
    {
        // Se não for uma requisição WebSocket, retorna um status de Bad Request.
        context.Response.StatusCode = 400;
    }
});

// Mapeia a rota padrão para os controladores, com Home/Index como padrão.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await app.RunAsync();