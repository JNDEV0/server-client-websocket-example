using System.Net.WebSockets;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static async Task Main(String[] args)
    {
        // Cria uma nova instância de HttpClient para fazer requisições HTTP inicial.
        var httpClient = new HttpClient();

        // Faz uma requisição GET para a URL especificada e obtém o conteúdo HTTP como string. No web browser mostra uma lista de arquivos.
        var response = await httpClient.GetStringAsync("http://localhost:5006/");

        // Define uma expressão regular para encontrar nomes de arquivos dentro de tags <a>, capturando o nome de cada arquivo.
        var regex = new Regex(@">([^<]+)</a>");
        var matches = regex.Matches(response);

        foreach (Match match in matches)
        {
            // Extrai o nome do arquivo do grupo de captura da expressão regular.
            var fileName = match.Groups[1].Value;

            // Cria e usa uma nova instância de ClientWebSocket.
            using (var ws = new ClientWebSocket())
            {
                // Conecta-se a rota WebSocket do servidor na URL especificada.
                await ws.ConnectAsync(new Uri("ws://localhost:5006/ws"), CancellationToken.None);

                // Converte o nome do arquivo selecionado para um array de bytes.
                var buffer = Encoding.UTF8.GetBytes(fileName);

                // Envia o nome do arquivo ao servidor via WebSocket.
                await ws.SendAsync(new ArraySegment<byte>(buffer), WebSocketMessageType.Text, true, CancellationToken.None);

                // Cria um MemoryStream para armazenar os dados recebidos do arquivo.
                var memoryStream = new MemoryStream();
                
                // Loop para receber partes do arquivo até que a mensagem seja completa.
                while (true)
                {
                    var receiveBuffer = new byte[1024 * 4];
                    
                    // Espera Receber os dados.
                    var result = await ws.ReceiveAsync(new ArraySegment<byte>(receiveBuffer), CancellationToken.None);
                    
                    // Escreve os dados recebidos no MemoryStream.
                    memoryStream.Write(receiveBuffer, 0, result.Count);
                    // Se o final da mensagem for atingido, sai do loop, o arquivo foi completamente recebido.
                    if (result.EndOfMessage)
                    {
                        break;
                    }
                }

                // Salva todos os bytes do MemoryStream em um arquivo local.
                File.WriteAllBytes(Path.Combine("C:\\Users\\User\\Desktop\\ExemploEnvioObjetos\\m4RedesDeComputadoresClient", fileName), memoryStream.ToArray());
                Console.WriteLine($"{fileName} recebido e salvo.");

                // Fecha a conexão WebSocket com o status de fechamento normal.
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
            }
        }
    }
}
