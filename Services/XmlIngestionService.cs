using System.Xml;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Validators;
namespace OrbitNet_NetCore.Services;
using System.Globalization;

public class XmlIngestionService : IXmlIngestionService
{
    private readonly OrbitNetMemoryStore memoryStore;

    public XmlIngestionService(OrbitNetMemoryStore memoryStore)
    {
        this.memoryStore = memoryStore;
    }

    // Metodo para leer el XML (obligado por la interfaz)
    public XmlLoadResult ProcessXml(string xmlContent)
    {
        XmlLoadResult result = new XmlLoadResult();
        result.Success = true;

        try
        {
            XmlDocument doc = new XmlDocument();

            // Seguridad recomendada
            doc.XmlResolver = null;

            // Cargar XML desde string
            doc.LoadXml(xmlContent);

            XmlNode? root = doc.DocumentElement;

            // Verificar que tenga la raiz esperada
            if (root == null)
            {
                result.Success = false;
                result.Message = "El XML no tiene nodo raíz.";
                memoryStore.LogAudit.WriteEvent(
                    "ERROR",
                    "Error al procesar XML: El XML no tiene nodo raíz."
                );
                return result;
            }

            if (root.Name != "orbitnet")
            {
                result.Success = false;
                result.Message = "El nodo raíz debe ser <orbitnet>.";
                memoryStore.LogAudit.WriteEvent(
                    "ERROR",
                    "Error al procesar XML: El nodo raíz debe ser <orbitnet>."
                );
                return result;
            }

            OrbitNetRegexValidator validator = new OrbitNetRegexValidator();

            // Validar estructura polar
            var polarStructureValidation = validator.ValidarEstructuraPolar(doc);

            if (!polarStructureValidation.EsValido)
            {
                result.Success = false;
                result.Message = polarStructureValidation.MensajeError;
                memoryStore.LogAudit.WriteEvent(
                    "ERROR",
                    $"Error al procesar XML: {polarStructureValidation.MensajeError}"
                );
                return result;
            }

            // Buscar satélites ecuatoriales
            XmlNodeList? equatorialSatellites =
                doc.SelectNodes("//orbitas_ecuatoriales/satelite | //constelaciones_ecuatoriales/satelite");

            // Buscar satélites polares
            XmlNodeList? polarSatellites =
                doc.SelectNodes("//orbitas_polares/polar/satelite | //constelaciones_polares/polar/satelite");

            // Buscar antenas
            XmlNodeList? antennas =
                doc.SelectNodes("//antenas_terrestres/antena");

            // Contar elementos encontrados
            int equatorialCount = equatorialSatellites?.Count ?? 0;
            int polarCount = polarSatellites?.Count ?? 0;
            int antennaCount = antennas?.Count ?? 0;

            // ------------- PRIMER RECORRIDO: VALIDAR TODO EL XML -------------
            // Si un solo dato falla, se cancela toda la carga.

            // Validar satélites ecuatoriales
            if (equatorialSatellites != null)
            {
                foreach (XmlNode node in equatorialSatellites)
                {
                    string id = node.Attributes?["id"]?.Value ?? "";

                    var validation = validator.ValidarSateliteEcuatorialXml(node);


                    if (!validation.EsValido)
                    {
                        result.Success = false;
                        result.Message = validation.MensajeError;
                        memoryStore.LogAudit.WriteEvent(
                            "ERROR",
                            $"Error al procesar XML: {validation.MensajeError}"
                        );
                        return result;
                    }

                }
            }

            // Validar satélites polares
            if (polarSatellites != null)
            {
                foreach (XmlNode node in polarSatellites)
                {
                    var validation = validator.ValidarSatelitePolarXml(node);

                    if (!validation.EsValido)
                    {
                        result.Success = false;
                        result.Message = validation.MensajeError;
                        memoryStore.LogAudit.WriteEvent(
                            "ERROR",
                            $"Error al procesar XML: {validation.MensajeError}"
                        );
                        return result;
                    }
                }
            }

            // Validar antenas
            if (antennas != null)
            {
                foreach (XmlNode node in antennas)
                {
                    string id = node.Attributes?["id"]?.Value ?? "";

                    var validation = validator.ValidarAntenaXml(node);

                    if (!validation.EsValido)
                    {
                        result.Success = false;
                        result.Message = validation.MensajeError;
                        memoryStore.LogAudit.WriteEvent(
                            "ERROR",
                            $"Error al procesar XML: {validation.MensajeError}"
                        );
                        return result;
                    }

                    string coordinates = node.SelectSingleNode("coordenadas")?.InnerText.Trim() ?? "";

                    var rangeValidation = validator.ValidarRangoCoordenadas(coordinates);

                    if (!rangeValidation.EsValido)
                    {
                        result.Success = false;
                        result.Message = rangeValidation.MensajeError;
                        memoryStore.LogAudit.WriteEvent(
                            "ERROR",
                            $"Error al procesar XML: {rangeValidation.MensajeError}"
                        );
                        return result;
                    }

                }

                // Validar coordenadas repetidas dentro del documento
                var repeatedCoordinatesInDocumentValidation = validator.ValidarCoordenadasRepetidasEnDocumento(doc);

                if (!repeatedCoordinatesInDocumentValidation.EsValido)
                {
                    result.Success = false;
                    result.Message = repeatedCoordinatesInDocumentValidation.MensajeError;

                    memoryStore.LogAudit.WriteEvent(
                        "ERROR",
                        $"Error al procesar XML: {repeatedCoordinatesInDocumentValidation.MensajeError}"
                    );

                    return result;
                }

                var repeatedCoordinatesInSystemValidation = validator.ValidarCoordenadasRepetidasEnSistema(doc, memoryStore);

                if (!repeatedCoordinatesInSystemValidation.EsValido)
                {
                    result.Success = false;
                    result.Message = repeatedCoordinatesInSystemValidation.MensajeError;

                    memoryStore.LogAudit.WriteEvent(
                        "ERROR",
                        $"Error al procesar XML: {repeatedCoordinatesInSystemValidation.MensajeError}"
                    );

                    return result;
                }

            }

            // Validar IDs repetidos dentro del documento
            var repeatedInDocumentValidation = validator.ValidarIdsRepetidosEnDocumento(doc);

            if (!repeatedInDocumentValidation.EsValido)
            {
                result.Success = false;
                result.Message = repeatedInDocumentValidation.MensajeError;

                memoryStore.LogAudit.WriteEvent(
                    "ERROR",
                    $"Error al procesar XML: {repeatedInDocumentValidation.MensajeError}"
                );

                return result;
            }

            // Validar IDs repetidos dentro del sistema
            var repeatedInSystemValidation = validator.ValidarIdsRepetidosEnSistema(doc, memoryStore);

            if (!repeatedInSystemValidation.EsValido)
            {
                result.Success = false;
                result.Message = repeatedInSystemValidation.MensajeError;

                memoryStore.LogAudit.WriteEvent(
                    "ERROR",
                    $"Error al procesar XML: {repeatedInSystemValidation.MensajeError}"
                );

                return result;
            }

            // ------------- SEGUNDO RECORRIDO: CREAR OBJETOS E INSERTAR -------------
            // Solo se llega aquí si TODO el XML fue validado correctamente.

            // Ecuatoriales
            if (equatorialSatellites != null)
            {
                foreach (XmlNode node in equatorialSatellites)
                {
                    // XML a objeto Satellite C#
                    Satellite satellite = new Satellite(
                        node.Attributes?["id"]?.Value ?? "",
                        node.SelectSingleNode("nombre")?.InnerText ?? "",
                        node.SelectSingleNode("enlace_ip")?.InnerText ?? "",
                        null
                    );

                    // Insertar satélite en AVL.
                    memoryStore.SatellitesAvl.Insert(satellite);

                    // Insertar satélite en BST.
                    memoryStore.SatellitesBst.Insert(satellite.Id, satellite);
                    // Insertar satélite en la matriz.
                    memoryStore.Matrix.Insert(
                        1,
                        memoryStore.NextEquatorialColumn,
                        satellite.Id,
                        satellite.Name,
                        "SATELLITE",
                        satellite.IpAddress ?? "",
                        ""
                    );
                    memoryStore.NextEquatorialColumn++;
                }
            }

            // Polares
            if (polarSatellites != null)
            {
                foreach (XmlNode node in polarSatellites)
                {
                    Satellite satellite = new Satellite(
                        node.Attributes?["id"]?.Value ?? "",
                        node.SelectSingleNode("nombre")?.InnerText ?? "",
                        null,
                        node.SelectSingleNode("frecuencia")?.InnerText ?? ""
                    );

                    // Insertar satélite en AVL.
                    memoryStore.SatellitesAvl.Insert(satellite);

                    // Insertar satélite en BST.
                    memoryStore.SatellitesBst.Insert(satellite.Id, satellite);
                    // Insertar satélite en la matriz.
                    memoryStore.Matrix.Insert(
                        2,
                        memoryStore.NextPolarColumn,
                        satellite.Id,
                        satellite.Name,
                        "SATELLITE",
                        "",
                        satellite.Frequency ?? ""
                    );
                    memoryStore.NextPolarColumn++;
                }
            }

            // Antenas
            if (antennas != null)
            {
                foreach (XmlNode node in antennas)
                {
                    Antenna antenna = new Antenna(
                        node.Attributes?["id"]?.Value ?? "",
                        node.SelectSingleNode("nombre")?.InnerText ?? "",
                        node.SelectSingleNode("coordenadas")?.InnerText ?? "",
                        node.SelectSingleNode("ip_nodo")?.InnerText ?? ""
                    );

                    string[] partes = antenna.Coordinates.Split(',');

                    double latitud = double.Parse(partes[0], CultureInfo.InvariantCulture);
                    double longitud = double.Parse(partes[1], CultureInfo.InvariantCulture);

                    int row = (int)latitud;
                    int col = (int)longitud;

                    // Insertar antena en la matriz usando coordenadas reales.
                    memoryStore.Matrix.Insert(
                        row,
                        col,
                        antenna.Id,
                        antenna.Name,
                        "ANTENNA",
                        antenna.IpAddress,
                        ""
                    );
                }
            }

            if (result.Success != false)
            {
                result.Success = true;
                result.Message =
                $"XML válido. " +
                $"Satélites ecuatoriales: {equatorialCount}, " +
                $"Satélites polares: {polarCount}, " +
                $"Antenas: {antennaCount}";

                memoryStore.LogAudit.WriteEvent(
                    "INFO",
                    "Carga XML realizada correctamente."
                );

            }
            else
            {
                return result;
            }

        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Error al procesar XML: {ex.Message}"
            );
        }

        return result;
    }
}