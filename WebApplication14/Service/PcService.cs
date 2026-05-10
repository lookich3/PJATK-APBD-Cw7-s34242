using Microsoft.EntityFrameworkCore;
using WebApplication14.DTOs;
using WebApplication14.Exceptions;
using WebApplication14.Infrastructure;
using WebApplication14.Models;

namespace WebApplication14.Service;

public class PcService : IPcService
{
    private readonly DatabaseContext ctx;

    public PcService(DatabaseContext ctx)
    {
        this.ctx = ctx;
    }

    public async Task<IEnumerable<PcResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.Pcs
            .AsNoTracking()
            .Select(e => new PcResponse(
                e.Id,
                e.Name,
                e.Weight,
                e.Warranty,
                e.CreatedAt,
                e.Stock
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<PcDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await ctx.Pcs
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new PcDetailsResponse(
                e.Id,
                e.Name,
                e.Weight,
                e.Warranty,
                e.CreatedAt,
                e.Stock,
                e.PcComponents.Select(pcComponent => new PcComponentResponse(
                    pcComponent.Amount,
                    new ComponentResponse(
                        pcComponent.Component.Code,
                        pcComponent.Component.Name,
                        pcComponent.Component.Description,
                        new ComponentManufacturerResponse(
                            pcComponent.Component.ComponentManufacturer.Id,
                            pcComponent.Component.ComponentManufacturer.Abbreviation,
                            pcComponent.Component.ComponentManufacturer.FullName,
                            pcComponent.Component.ComponentManufacturer.FoundationDate
                        ),
                        new ComponentTypeResponse(
                            pcComponent.Component.ComponentType.Id,
                            pcComponent.Component.ComponentType.Abbreviation,
                            pcComponent.Component.ComponentType.Name
                        )
                    )
                ))
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (pc is null)
        {
            throw new NotFoundException($"PC with id {id} was not found");
        }

        return pc;
    }

    public async Task<PcResponse> AddAsync(CreatePcRequest request, CancellationToken cancellationToken)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        await ctx.Pcs.AddAsync(pc, cancellationToken);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PcResponse(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock
        );
    }

    public async Task<PcResponse> UpdateAsync(int id, UpdatePcRequest request, CancellationToken cancellationToken)
    {
        var affectedRows = await ctx.Pcs
            .Where(e => e.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.Name, request.Name)
                .SetProperty(e => e.Weight, request.Weight)
                .SetProperty(e => e.Warranty, request.Warranty)
                .SetProperty(e => e.CreatedAt, request.CreatedAt)
                .SetProperty(e => e.Stock, request.Stock),
                cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} was not found");
        }

        return new PcResponse(
            id,
            request.Name,
            request.Weight,
            request.Warranty,
            request.CreatedAt,
            request.Stock
        );
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var affectedRows = await ctx.Pcs
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} was not found");
        }
    }
}