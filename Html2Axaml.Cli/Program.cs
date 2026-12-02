using Html2Axaml.Core;
if (args.Length < 2)
{
    Console.WriteLine("Uso: Html2Axaml.Cli <entrada.html> <salida.axaml>");
    return;
}
string html = File.ReadAllText(args[0]);
File.WriteAllText(args[1], HtmlConverter.Convert(html));
Console.WriteLine($"Generado: {args[1]}");