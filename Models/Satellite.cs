namespace OrbitNet_NetCore.Models;

public class Satellite
{
    private string id;
    private string name = string.Empty;
    private string? ipAddress;
    private string? frequency;

    public Satellite(string id, string name, string? ipAddress = null, string? frequency = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("El ID del satélite no puede estar vacío.");
        }

        this.id = id;
        Name = name;
        IpAddress = ipAddress;
        Frequency = frequency;
    }

    public string Id
    {
        get { return id; }
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del satélite no puede estar vacío.");
            }

            name = value;
        }
    }

    public string? IpAddress
    {
        get { return ipAddress; }
        set
        {
            if (value is null)
            {
                ipAddress = null;
                return;
            }

            if (!System.Net.IPAddress.TryParse(value, out _))
            {
                throw new ArgumentException("La dirección IP del satélite no es válida.");
            }

            ipAddress = value;
        }
    }

    public string? Frequency
    {
        get { return frequency; }
        set
        {
            if (value is null)
            {
                frequency = null;
                return;
            }

            if (!double.TryParse(value, out double freq))
            {
                throw new ArgumentException("La frecuencia del satélite no es válida.");
            }

            if (freq <= 0)
            {
                throw new ArgumentException("La frecuencia debe ser mayor que cero.");
            }

            frequency = value;
        }
    }

    public string GetSatelliteInfo()
    {
        return $"ID: {Id}, Name: {Name}, IP Address: {IpAddress ?? "N/A"}, Frequency: {Frequency ?? "N/A"}";
    }
}