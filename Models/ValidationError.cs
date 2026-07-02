namespace OrbitNet_NetCore.Models;

public class ValidationError
{
    public string field = string.Empty;
    public string value = string.Empty;
    public string message = string.Empty;

    public ValidationError(string field, string value, string message)
    {
        this.field = field;
        this.value = value;
        this.message = message;
    }

}