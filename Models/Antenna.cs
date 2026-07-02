namespace OrbitNet_NetCore.Models;

public class Antenna
{
    private string id;
    private string name="";
    private string coordinates="";
    private string ipAddress="";

    public Antenna(string id, string name, string coordinates, string ipAddress)
    {
        this.id = id;
        Name = name;
        Coordinates = coordinates;
        IpAddress = ipAddress;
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
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("El nombre de la antena no puede estar vacío.");
                }
                name = value;
            }
    }

    public string Coordinates
    {
        get { return coordinates; }
        set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Las coordenadas de la antena no pueden estar vacías.");
                }
                coordinates = value;
            }
    }

    public string IpAddress
    {
        get { return ipAddress; }
        set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("La dirección IP de la antena no puede estar vacía.");
                }

                if (!System.Net.IPAddress.TryParse(value, out _))
                {
                    throw new ArgumentException("La dirección IP de la antena no es válida.");
                }
                ipAddress = value;
            }
    }

    public string GetAntennaInfo()
    {
        return $"ID: {id}, Name: {name}, Coordinates: {coordinates}, IP Address: {ipAddress}";
    }

}