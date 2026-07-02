using System.Diagnostics;

namespace OrbitNet_NetCore.Services;

public static class GraphvizCompilador
{
    /// Compila código DOT y retorna el SVG generado por Graphviz.
    public static string CompilarDotASvg(string dotSourceCode)
    {
        try
        {
            using Process process = new Process();

            process.StartInfo.FileName = ObtenerRutaDot();
            process.StartInfo.Arguments = "-Tsvg";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            // Escribe el código DOT al proceso de Graphviz.
            using (StreamWriter writer = process.StandardInput)
            {
                writer.Write(dotSourceCode);
                writer.Flush();
            }

            // Lee la salida y los posibles errores.
            string svgOutput = process.StandardOutput.ReadToEnd();
            string errorOutput = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                throw new Exception(
                    $"Graphviz finalizó con error ({process.ExitCode}). {errorOutput}");
            }

            // Devuelve únicamente el contenido SVG.
            int svgStart = svgOutput.IndexOf("<svg");

            if (svgStart >= 0)
            {
                return svgOutput.Substring(svgStart);
            }

            return svgOutput;
        }
        catch (Exception ex)
        {
            // Devuelve un SVG con el error para mostrarlo en la vista.
            return $@"
<svg xmlns=""http://www.w3.org/2000/svg"" width=""700"" height=""90"">
    <rect width=""100%"" height=""100%"" fill=""#FADBD8"" rx=""8""/>
    <text x=""20"" y=""45""
          font-family=""Consolas""
          font-size=""14""
          fill=""#922B21"">
        Error Graphviz: {System.Security.SecurityElement.Escape(ex.Message)}
    </text>
</svg>";
        }
    }

    /// Busca automáticamente la ubicación de dot.exe.
    private static string ObtenerRutaDot()
    {
        string ruta1 = @"C:\Program Files\Graphviz\bin\dot.exe";

        if (File.Exists(ruta1))
        {
            return ruta1;
        }

        string ruta2 = @"C:\Program Files (x86)\Graphviz\bin\dot.exe";

        if (File.Exists(ruta2))
        {
            return ruta2;
        }

        // Si Graphviz está agregado al PATH.
        return "dot";
    }
}