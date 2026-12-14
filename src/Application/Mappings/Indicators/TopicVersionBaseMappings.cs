namespace IAVH.BioTablero.CM.Application.Mappings.Indicators;

using System;

using IAVH.BioTablero.CM.Application.DTOs.Indicators;
using IAVH.BioTablero.CM.Application.Interfaces.General.Mapper;
using IAVH.BioTablero.CM.Application.Mappings.General;
using IAVH.BioTablero.CM.Core.Domain.Entities.Indicators;

/// <summary>
/// Topic Version Base mappings.
/// </summary>
public class TopicVersionBaseMappings() : MapperRead<TopicVersion, TopicVersionBaseDto>, IMapperReadAndUpdate<TopicVersion, TopicVersionBaseDto>
{
    /// <inheritdoc/>
    public override TopicVersionBaseDto Map(TopicVersion? entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new()
        {
            Id = entity.Id,
            TopicId = entity.TopicId,
            CreationDate = entity.CreationDate,
            Version = entity.Version,
            Description = entity.Description,
            Considerations = entity.Considerations,
            Interpretation = entity.Interpretation,
            Methodology = entity.Methodology,
            Authorship = entity.Authorship,
        };
    }

    /// <inheritdoc/>
    public void Update(TopicVersion entity, TopicVersionBaseDto dto)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(dto);

        entity.Description = dto.Description;
        entity.Methodology = dto.Methodology;
        entity.Interpretation = dto.Interpretation;
        entity.Considerations = dto.Considerations;
        entity.Authorship = dto.Authorship;
    }
}
