using System.Text;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Contador Assíncrono de Linhas e Palavras ===\n");

        // 1. Solicitar diretório
        Console.Write("Informe o diretório com arquivos .txt: ");
        var dir = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
        {
            Console.WriteLine(" Diretório inválido.");
            return;
        }

        // 2. Buscar arquivos .txt
        var arquivos = Directory.GetFiles(dir, "*.txt", SearchOption.TopDirectoryOnly);
        if (arquivos.Length == 0)
        {
            Console.WriteLine("Nenhum arquivo .txt encontrado.");
            return;
        }

        Console.WriteLine("\nArquivos localizados:");
        foreach (var arq in arquivos)
            Console.WriteLine(" - " + Path.GetFileName(arq));

        Console.WriteLine("\nIniciando processamento...\n");

        // 3. Processamento paralelo com async/await
        var tasks = arquivos.Select(async arq =>
        {
            Console.WriteLine($"Processando arquivo {Path.GetFileName(arq)}...");

            var linhas = 0;
            var palavras = 0;

            using var reader = new StreamReader(arq, Encoding.UTF8);
            while (await reader.ReadLineAsync() is string line)
            {
                linhas++;
                palavras += line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            }

            return ($"{Path.GetFileName(arq)} - {linhas} linhas - {palavras} palavras");
        });

        var resultados = await Task.WhenAll(tasks);

        // 4. Gravar relatório
        var exportDir = Path.Combine(AppContext.BaseDirectory, "export");
        Directory.CreateDirectory(exportDir);
        var relatorioPath = Path.Combine(exportDir, "relatorio.txt");

        await File.WriteAllLinesAsync(relatorioPath, resultados, Encoding.UTF8);

        Console.WriteLine("\nProcessamento concluído!");
        Console.WriteLine($"Relatório salvo em: {relatorioPath}");
        Console.WriteLine("\n--- Relatório ---");
        foreach (var linha in resultados)
        {
            Console.WriteLine(linha);
        }
        Console.WriteLine("--- Fim do Relatório ---\n");

    }
}
