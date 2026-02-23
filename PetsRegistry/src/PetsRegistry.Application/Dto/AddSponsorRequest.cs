namespace PetsRegistry.Application.Dto;

public record AddSponsorRequest(Guid SponsorId, DateTime? StartedAt = null);
