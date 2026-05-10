namespace WebApplication14.DTOs;

public record ComponentResponse(
    string Code,
    string Name,
    string Description,
    ComponentManufacturerResponse Manufacturer,
    ComponentTypeResponse Type
);