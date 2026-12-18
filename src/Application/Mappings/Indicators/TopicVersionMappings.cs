namespace IAVH.BioTablero.CM.Application.Mappings.Indicators;

using System;
using System.Linq;

using IAVH.BioTablero.CM.Application.DTOs.Indicators;
using IAVH.BioTablero.CM.Application.Interfaces.General.Mapper;
using IAVH.BioTablero.CM.Application.Mappings.General;
using IAVH.BioTablero.CM.Application.Utils;
using IAVH.BioTablero.CM.Core.Domain.Entities.Indicators;

/// <summary>
/// Topic Version mappings.
/// </summary>
public class TopicVersionMappings(
    IMapperRead<Category, CategoryDto> categoryMappings,
    IMapperRead<IndicatorValue, IndicatorValueDto> indicatorValueMappings) : MapperRead<TopicVersion, TopicVersionDto>, IMapperReadAndUpdate<TopicVersion, TopicVersionDto>
{
    /// <inheritdoc/>
    public override TopicVersionDto Map(TopicVersion? entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var dto = IndicatorUtils.TopicVersion.Map(entity);
        var dtoComplete = IndicatorUtils.TopicVersion.Map(dto);
        dtoComplete!.Groups = entity.Groups?.Select(e => new TopicGroupDto()
        {
            Id = e.Id,
            Category = categoryMappings.Map(e.Category),
            Values = e.Values?.Select(indicatorValueMappings.Map),
        });

        return dtoComplete;
    }

    /// <inheritdoc/>
    public void Update(TopicVersion entity, TopicVersionDto dto)
        => IndicatorUtils.TopicVersion.Update(entity, dto);
}
