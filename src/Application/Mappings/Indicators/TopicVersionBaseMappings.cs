namespace IAVH.BioTablero.CM.Application.Mappings.Indicators;

using IAVH.BioTablero.CM.Application.DTOs.Indicators;
using IAVH.BioTablero.CM.Application.Interfaces.General.Mapper;
using IAVH.BioTablero.CM.Application.Mappings.General;
using IAVH.BioTablero.CM.Application.Utils;
using IAVH.BioTablero.CM.Core.Domain.Entities.Indicators;

/// <summary>
/// Topic Version Base mappings.
/// </summary>
public class TopicVersionBaseMappings() : MapperRead<TopicVersion, TopicVersionBaseDto>, IMapperReadAndUpdate<TopicVersion, TopicVersionBaseDto>
{
    /// <inheritdoc/>
    public override TopicVersionBaseDto Map(TopicVersion? entity)
        => IndicatorUtils.TopicVersion.Map(entity);

    /// <inheritdoc/>
    public void Update(TopicVersion entity, TopicVersionBaseDto dto)
        => IndicatorUtils.TopicVersion.Update(entity, dto);
}
