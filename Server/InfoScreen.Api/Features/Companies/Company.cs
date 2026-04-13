namespace InfoScreen.Api.Features.Companies;

public class Company
{
    public Guid Id { get; init; }
    public string Name { get; set; }
    public string Logo { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Floor { get; set; }
    public string Info { get; set; }
    public string Map { get; set; }
}
