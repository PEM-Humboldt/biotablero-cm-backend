namespace IAVH.BioTablero.CM.Application.Utils;

using System;

using IAVH.BioTablero.CM.Application.DTOs.Indicators;

using TopicVersionEntity = IAVH.BioTablero.CM.Core.Domain.Entities.Indicators.TopicVersion;

/// <summary>
/// Indicators and topics utils.
/// </summary>
public static class IndicatorUtils
{
    /// <summary>
    /// TopicVersion utils.
    /// </summary>
    public static class TopicVersion
    {
        /// <summary>
        /// Map from TopicVersion entity to TopicVersionBaseDto.
        /// </summary>
        /// <param name="entity">TopicVersion entity.</param>
        /// <returns>TopicVersionBaseDto object.</returns>
        public static TopicVersionBaseDto Map(TopicVersionEntity? entity)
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

        /// <summary>
        /// Map from TopicVersionBaseDto to TopicVersionDto.
        /// </summary>
        /// <param name="dto">TopicVersionBaseDto object.</param>
        /// <returns>TopicVersionDto object.</returns>
        public static TopicVersionDto Map(TopicVersionBaseDto? dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            return new()
            {
                Id = dto.Id,
                TopicId = dto.TopicId,
                CreationDate = dto.CreationDate,
                Version = dto.Version,
                Description = dto.Description,
                Considerations = dto.Considerations,
                Interpretation = dto.Interpretation,
                Methodology = dto.Methodology,
                Authorship = dto.Authorship,
            };
        }

        /// <summary>
        /// Map update data from TopicVersion entity to TopicVersionBaseDto.
        /// </summary>
        /// <param name="entity">TopicVersion entity.</param>
        /// <param name="dto">TopicVersionBaseDto object.</param>
        public static void Update(TopicVersionEntity entity, TopicVersionBaseDto dto)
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
}
