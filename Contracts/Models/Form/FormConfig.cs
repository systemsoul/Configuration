namespace Intek_BackofficeConfig.Contracts.Models.Form;

public class FormConfig
{
    public string Type { get; set; } = "group"; // simple | group

    public List<FormElement> Elements { get; init; } = new List<FormElement>();
}