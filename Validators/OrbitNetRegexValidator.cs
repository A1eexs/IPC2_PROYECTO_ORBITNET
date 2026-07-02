using System.Xml;
using System.Text.RegularExpressions;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Data;
using System.Globalization;

namespace OrbitNet_NetCore.Validators;

public class OrbitNetRegexValidator
{
    // Valida el ID de un satélite ecuatorial.
    public bool EsIdEcuatorialValido(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        Regex patron = new Regex(@"^SAT-ECU-\d{4}$");
        return patron.IsMatch(id);
    }

    // Valida el ID de un satélite polar.
    public bool EsIdPolarValido(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        Regex patron = new Regex(@"^SAT-POL-[A-Z0-9]{4}$");
        return patron.IsMatch(id);
    }

    // Valida el ID de una antena.
    public bool EsIdAntenaValido(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        Regex patron = new Regex(@"^ANT-[A-Z]{3}-\d{4}$");
        return patron.IsMatch(id);
    }

    // Valida una dirección IP.
    public bool EsIpValida(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            return false;
        }

        Regex patron = new Regex(
            @"^((25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(25[0-5]|2[0-4]\d|[01]?\d\d?)$"
        );

        return patron.IsMatch(ip);
    }

    // Valida las coordenadas.
    public bool EsCoordenadaValida(string coordenada)
    {
        if (string.IsNullOrWhiteSpace(coordenada))
        {
            return false;
        }

        Regex patron = new Regex(@"^-?\d+(\.\d+)?,-?\d+(\.\d+)?$");

        return patron.IsMatch(coordenada);
    }

    // Valida la frecuencia.
    public bool EsFrecuenciaValida(string frecuencia)
    {
        if (string.IsNullOrWhiteSpace(frecuencia))
        {
            return false;
        }

        Regex patron = new Regex(@"^\d+(\.\d+)?$");

        return patron.IsMatch(frecuencia);
    }

    // Valida todos los datos de un elemento del XML.
    public (bool EsValido, string MensajeError) ValidarDatos(
        string id,
        string nombre,
        string ip,
        string frecuencia,
        string coordenadas,
        string tipo)
    {
        // Valida campos obligatorios.
        if (string.IsNullOrWhiteSpace(id))
        {
            return (false, "El ID no puede estar vacío.");
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            return (false, "El nombre no puede estar vacío.");
        }

        switch (tipo.ToLower())
        {
            case "ecuatorial":

                if (!EsIdEcuatorialValido(id))
                {
                    return (false, $"El ID '{id}' no corresponde a un satélite ecuatorial.");
                }

                if (!EsIpValida(ip))
                {
                    return (false, $"La dirección IP '{ip}' no es válida.");
                }

                // Un satélite ecuatorial no debe tener frecuencia.
                if (!string.IsNullOrWhiteSpace(frecuencia))
                {
                    return (false, "Un satélite ecuatorial no debe tener frecuencia.");
                }

                break;

            case "polar":

                if (!EsIdPolarValido(id))
                {
                    return (false, $"El ID '{id}' no corresponde a un satélite polar.");
                }

                if (!EsFrecuenciaValida(frecuencia))
                {
                    return (false, $"La frecuencia '{frecuencia}' no es válida.");
                }

                // Un satélite polar no debe tener IP.
                if (!string.IsNullOrWhiteSpace(ip))
                {
                    return (false, "Un satélite polar no debe tener dirección IP.");
                }

                break;

            case "antena":

                if (!EsIdAntenaValido(id))
                {
                    return (false, $"El ID '{id}' no corresponde a una antena.");
                }

                if (!EsIpValida(ip))
                {
                    return (false, $"La dirección IP '{ip}' no es válida.");
                }

                if (!EsCoordenadaValida(coordenadas))
                {
                    return (false, $"Las coordenadas '{coordenadas}' no son válidas.");
                }

                break;

            default:

                return (false, "Tipo de elemento desconocido.");
        }

        return (true, "Datos válidos.");
    }

    // Validar etiquetas permitidas en el XML.
    public (bool EsValido, string MensajeError) ValidarEtiquetasPermitidas(
        XmlNode node,
        string tipoElemento,
        string id,
        string[] etiquetasPermitidas)
    {
        foreach (XmlNode child in node.ChildNodes)
        {
            if (child.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            bool etiquetaPermitida = false;

            foreach (string etiqueta in etiquetasPermitidas)
            {
                if (child.Name == etiqueta)
                {
                    etiquetaPermitida = true;
                    break;
                }
            }

            if (!etiquetaPermitida)
            {
                return (
                    false,
                    $"Error en {tipoElemento} {id}: La etiqueta <{child.Name}> no está permitida."
                );
            }
        }

        return (true, "");
    }

    // Validar un nodo de satélite ecuatorial.
    public (bool EsValido, string MensajeError) ValidarSateliteEcuatorialXml(XmlNode node)
    {
        string id = node.Attributes?["id"]?.Value ?? "";
        string name = node.SelectSingleNode("nombre")?.InnerText ?? "";
        string ip = node.SelectSingleNode("enlace_ip")?.InnerText ?? "";

        var etiquetasValidation = ValidarEtiquetasPermitidas(
            node,
            "satélite ecuatorial",
            id,
            new string[] { "nombre", "enlace_ip" }
        );

        if (!etiquetasValidation.EsValido)
        {
            return etiquetasValidation;
        }

        return ValidarDatos(
            id,
            name,
            ip,
            "",
            "",
            "ecuatorial"
        );
    }

    // Validar un nodo de satélite polar.
    public (bool EsValido, string MensajeError) ValidarSatelitePolarXml(XmlNode node)
    {
        string id = node.Attributes?["id"]?.Value ?? "";
        string name = node.SelectSingleNode("nombre")?.InnerText ?? "";
        string frequency = node.SelectSingleNode("frecuencia")?.InnerText ?? "";

        var etiquetasValidation = ValidarEtiquetasPermitidas(
            node,
            "satélite polar",
            id,
            new string[] { "nombre", "frecuencia" }
        );

        if (!etiquetasValidation.EsValido)
        {
            return etiquetasValidation;
        }

        return ValidarDatos(
            id,
            name,
            "",
            frequency,
            "",
            "polar"
        );
    }

    // Validar un nodo de antena terrestre.
    public (bool EsValido, string MensajeError) ValidarAntenaXml(XmlNode node)
    {
        string id = node.Attributes?["id"]?.Value ?? "";
        string name = node.SelectSingleNode("nombre")?.InnerText ?? "";
        string coordinates = node.SelectSingleNode("coordenadas")?.InnerText ?? "";
        string ip = node.SelectSingleNode("ip_nodo")?.InnerText ?? "";

        var etiquetasValidation = ValidarEtiquetasPermitidas(
            node,
            "antena",
            id,
            new string[] { "nombre", "coordenadas", "ip_nodo" }
        );

        if (!etiquetasValidation.EsValido)
        {
            return etiquetasValidation;
        }

        return ValidarDatos(
            id,
            name,
            ip,
            "",
            coordinates,
            "antena"
        );
    }

    // Valida que dentro de orbitas_polares/constelaciones_polares
    // solo existan etiquetas <polar>.
    public (bool EsValido, string MensajeError) ValidarEstructuraPolar(XmlDocument doc)
    {
        XmlNodeList? orbitasPolares =
            doc.SelectNodes("//orbitas_polares | //constelaciones_polares");

        if (orbitasPolares == null)
        {
            return (true, "");
        }

        foreach (XmlNode orbitaPolar in orbitasPolares)
        {
            foreach (XmlNode polarNode in orbitaPolar.ChildNodes)
            {
                if (polarNode.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                if (polarNode.Name != "polar")
                {
                    return (
                        false,
                        $"Error: Dentro de <{orbitaPolar.Name}> solo se permite la etiqueta <polar>. Se encontró <{polarNode.Name}>."
                    );
                }

                foreach (XmlNode sateliteNode in polarNode.ChildNodes)
                {
                    if (sateliteNode.NodeType != XmlNodeType.Element)
                    {
                        continue;
                    }

                    if (sateliteNode.Name != "satelite")
                    {
                        string polarId = polarNode.Attributes?["id"]?.Value ?? "sin id";

                        return (
                            false,
                            $"Error: Dentro de <polar id=\"{polarId}\"> solo se permite la etiqueta <satelite>. Se encontró <{sateliteNode.Name}>."
                        );
                    }

                    string sateliteId = sateliteNode.Attributes?["id"]?.Value ?? "sin id";

                    foreach (XmlNode datoNode in sateliteNode.ChildNodes)
                    {
                        if (datoNode.NodeType != XmlNodeType.Element)
                        {
                            continue;
                        }

                        if (datoNode.Name != "nombre" && datoNode.Name != "frecuencia")
                        {
                            return (
                                false,
                                $"Error en satélite polar {sateliteId}: Dentro de <satelite> solo se permite <nombre> y <frecuencia>. Se encontró <{datoNode.Name}>."
                            );
                        }
                    }
                }
            }
        }

        return (true, "");
    }

    public (bool EsValido, string MensajeError) ValidarIdsRepetidosEnDocumento(XmlDocument doc)
    {
        XmlNodeList? nodes = doc.SelectNodes("//satelite[@id] | //antena[@id]");

        if (nodes == null)
        {
            return (true, "");
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            XmlNode actual = nodes[i]!;
            string idActual = actual.Attributes?["id"]?.Value ?? "";

            for (int j = i + 1; j < nodes.Count; j++)
            {
                XmlNode comparado = nodes[j]!;
                string idComparado = comparado.Attributes?["id"]?.Value ?? "";

                if (!string.IsNullOrWhiteSpace(idActual) && idActual == idComparado)
                {
                    return (
                        false,
                        $"Error: El ID '{idActual}' está repetido dentro del archivo XML."
                    );
                }
            }
        }

        return (true, "");
    }

    public (bool EsValido, string MensajeError) ValidarIdsRepetidosEnSistema(
    XmlDocument doc,
    OrbitNetMemoryStore memoryStore)
    {
        XmlNodeList? satellites = doc.SelectNodes("//satelite[@id]");

        if (satellites == null)
        {
            return (true, "");
        }

        foreach (XmlNode node in satellites)
        {
            string id = node.Attributes?["id"]?.Value ?? "";

            if (string.IsNullOrWhiteSpace(id))
            {
                continue;
            }

            Satellite? existingSatellite = memoryStore.SatellitesAvl.Search(id);

            if (existingSatellite != null)
            {
                return (
                    false,
                    $"Error: El satélite con ID '{id}' ya existe en el sistema."
                );
            }
        }

        return (true, "");
    }

    private (int Row, int Col) ConvertirCoordenadasAPosicion(string coordinates)
    {
        string[] parts = coordinates.Split(',');

        double latitud = double.Parse(parts[0], CultureInfo.InvariantCulture);
        double longitud = double.Parse(parts[1], CultureInfo.InvariantCulture);

        int row = (int)latitud;
        int col = (int)longitud;

        return (row, col);
    }

    public (bool EsValido, string MensajeError) ValidarRangoCoordenadas(string coordinates)
    {
        string[] parts = coordinates.Split(',');

        if (parts.Length != 2)
        {
            return (false, $"Las coordenadas '{coordinates}' no tienen el formato latitud,longitud.");
        }

        if (!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double latitud) ||
            !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double longitud))
        {
            return (false, $"Las coordenadas '{coordinates}' no son valores numéricos válidos.");
        }

        if (latitud < -90 || latitud > 90)
        {
            return (false, $"La latitud '{latitud}' está fuera del rango permitido (-90 a 90).");
        }

        if (longitud < -180 || longitud > 180)
        {
            return (false, $"La longitud '{longitud}' está fuera del rango permitido (-180 a 180).");
        }

        return (true, "");
    }

    public (bool EsValido, string MensajeError) ValidarCoordenadasRepetidasEnDocumento(XmlDocument doc)
    {
        XmlNodeList antenas = doc.SelectNodes("//antenas_terrestres/antena")!;

        for (int i = 0; i < antenas.Count; i++)
        {
            string coordA = antenas[i]?.SelectSingleNode("coordenadas")?.InnerText.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(coordA))
            {
                continue;
            }

            var posA = ConvertirCoordenadasAPosicion(coordA);

            for (int j = i + 1; j < antenas.Count; j++)
            {
                string coordB = antenas[j]?.SelectSingleNode("coordenadas")?.InnerText.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(coordB))
                {
                    continue;
                }

                var posB = ConvertirCoordenadasAPosicion(coordB);

                if (posA.Row == posB.Row && posA.Col == posB.Col)
                {
                    return (
                        false,
                        $"Coordenadas repetidas en el XML. Las antenas generan la misma posición ({posA.Row}, {posA.Col})."
                    );
                }
            }
        }

        return (true, "");
    }

    public (bool EsValido, string MensajeError) ValidarCoordenadasRepetidasEnSistema(
        XmlDocument doc,
        OrbitNetMemoryStore memoryStore)
    {
        XmlNodeList antenas = doc.SelectNodes("//antenas_terrestres/antena")!;

        for (int i = 0; i < antenas.Count; i++)
        {
            string coordinates = antenas[i]?.SelectSingleNode("coordenadas")?.InnerText.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(coordinates))
            {
                continue;
            }

            var pos = ConvertirCoordenadasAPosicion(coordinates);

            var existingNode = memoryStore.Matrix.Search(pos.Row, pos.Col);

            if (existingNode != null)
            {
                return (
                    false,
                    $"Ya existe una coordenada registrada en el sistema para la posición ({pos.Row}, {pos.Col})."
                );
            }
        }

        return (true, "");
    }
}