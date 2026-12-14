using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class ReorderRequest
{
    public MetadataListModel[] MetadataList { get; set; } = [];
}

public class ReorderRequestValidator : AbstractValidator<ReorderRequest>
{
    public ReorderRequestValidator()
    {
        RuleFor(x => x.MetadataList).NotEmpty();
        RuleForEach(x => x.MetadataList).ChildRules(item =>
        {
            item.RuleFor(x => x.Id).GreaterThan(0);
        });
        RuleFor(x => x.MetadataList.Select(item => item.Id).ToList())
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Metadata ids must be unique.");
        RuleFor(x => x.MetadataList)
            .Must(items => items.Select(item => item.Type).Distinct().Count() <= 1)
            .WithMessage("Reorder is allowed within a single metadata type.");
    }
}

public class ReorderHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IValidationRunner validation)
{
    public async Task Handle(ReorderRequest request, CancellationToken cancellationToken)
    {
        await validation.ValidateAsync(request, cancellationToken);

        var priorities = BuildPriorities(request.MetadataList);
        var ids = priorities.Keys.ToList();

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        var entities = await db.Set<MetadataEntity>()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (entities.Count != ids.Count)
            throw new BadRequestException("Some metadata items were not found.");

        foreach (var entity in entities)
            entity.Priority = priorities[entity.Id];

        await db.CommitOrConflictAsync(typeof(MetadataEntity).Name, cancellationToken);
    }

    private static Dictionary<int, int> BuildPriorities(MetadataListModel[] metadataList)
    {
        var priorities = new Dictionary<int, int>();
        var priority = 0;

        foreach (var item in metadataList)
        {
            item.Priority = ++priority;
            priorities[item.Id] = priority;
        }

        return priorities;
    }
}

[Authorize]
public class ReorderController(ReorderHandler handler) : SharedController
{
    [HttpPut("Metadata/Reorder")]
    [OpenApiOperation(
        operationId: "Metadata.Reorder",
        summary: "Reorder Metadata",
        description: "Bulk update metadata priorities by id within a single type")]
    [OpenApiTags("Metadata")]
    public async Task Reorder([FromBody] ReorderRequest request, CancellationToken cancellationToken = default)
        => await handler.Handle(request, cancellationToken);
}
