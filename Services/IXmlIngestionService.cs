using OrbitNet_NetCore.Models;

namespace OrbitNet_NetCore.Services;

public interface IXmlIngestionService
{
    XmlLoadResult ProcessXml(string xmlContent); // Define el contrato que debe cumplir cualquier servicio encargado de procesar archivos XML.
}