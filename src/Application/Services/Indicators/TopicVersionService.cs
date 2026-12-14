namespace IAVH.BioTablero.CM.Application.Services.Indicators;

using System.Threading;
using System.Threading.Tasks;

using FluentValidation;

using IAVH.BioTablero.CM.Application.Domain;
using IAVH.BioTablero.CM.Application.DTOs.Indicators;
using IAVH.BioTablero.CM.Application.Interfaces.General;
using IAVH.BioTablero.CM.Application.Interfaces.General.Mapper;
using IAVH.BioTablero.CM.Application.Interfaces.Services.Indicators;
using IAVH.BioTablero.CM.Application.Services.General;
using IAVH.BioTablero.CM.Application.Utils;
using IAVH.BioTablero.CM.Core.Domain.Entities.Indicators;
using IAVH.BioTablero.CM.Core.Domain.Models.Validations;
using IAVH.BioTablero.CM.Core.Interfaces.Repositories.Indicators;

using Serilog;

using static IAVH.BioTablero.CM.Core.Domain.Utils.Enums.LogEnums;

/// <summary>
/// Topic Version service.
/// </summary>
public class TopicVersionService : ServiceRead<TopicVersion, TopicVersionDto, int>, ITopicVersionService
{
    private readonly ILogger logger;
    private readonly IMapperReadAndUpdate<TopicVersion, TopicVersionBaseDto> mapperBasic;
    private readonly IValidator<TopicVersionDto> entityValidator;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="entityRepository">Entity repository.</param>
    /// <param name="entityValidator">Entity validator.</param>
    /// <param name="logger">System logger.</param>
    /// <param name="mapper">Entity mapper.</param>
    /// <param name="mapperBasic">Entity mapper for basic data.</param>
    /// <param name="errorTranslator">Error translator.</param>
    public TopicVersionService(
        ITopicVersionRepository entityRepository,
        IValidator<TopicVersionDto> entityValidator,
        ILogger logger,
        IMapperReadAndUpdate<TopicVersion, TopicVersionDto> mapper,
        IMapperReadAndUpdate<TopicVersion, TopicVersionBaseDto> mapperBasic,
        IValidationErrorTranslator errorTranslator)
    : base(entityRepository, mapper, errorTranslator)
    {
        this.entityValidator = entityValidator;
        this.logger = logger;
        this.mapperBasic = mapperBasic;
    }

    /// <inheritdoc/>
    public async Task<CustomWebResponse> UpdateAsync(int id, TopicVersionDto entityData, CancellationToken ct = default)
    {
        // Validate data
        var validationResult = await entityValidator.ValidateAsync(entityData, ct);

        if (!validationResult.IsValid)
        {
            return new(true)
            {
                ResponseBody = errorTranslator.Translate(validationResult.Errors),
            };
        }

        // Validate entity
        var entity = await entityRepository.GetByIdAsync(id, ct);

        if (entity == null)
        {
            return new(true)
            {
                ResponseBody = errorTranslator.Translate(ValidationErrorCodes.General.ElementNotFound),
            };
        }

        // Update entity data
        mapperBasic.Update(entity, entityData);

        await entityRepository.UpdateAsync(entity, ct);

        entityData = (TopicVersionDto)mapperBasic.Map(entity);

        logger.AddLog(LogType.Update, "Updated topic version", "{@EntityData}", entityData);

        return new()
        {
            ResponseBody = entityData,
        };
    }
}
