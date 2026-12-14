namespace IAVH.BioTablero.CM.Application.DTOs.Indicators;

using System.Collections.Generic;

/// <summary>
/// Topic Version dto.
/// </summary>
public class TopicVersionDto : TopicVersionBaseDto
{
    /// <summary>
    /// Topic Group relationship.
    /// </summary>
    public IEnumerable<TopicGroupDto>? Groups { get; init; }
}
