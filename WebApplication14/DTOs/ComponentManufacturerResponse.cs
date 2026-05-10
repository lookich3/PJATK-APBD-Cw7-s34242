namespace WebApplication14.DTOs;

public record ComponentManufacturerResponse(
    int Id,
    string Abbreviation,
    string FullName,
    DateOnly FoundationDate
);