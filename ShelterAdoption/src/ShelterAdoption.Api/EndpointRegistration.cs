using ShelterAdoption.Api.Endpoints;

namespace ShelterAdoption.Api;

public static class EndpointRegistration
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGetAdoptableAnimals();
        app.MapCompleteAdoption();
    }
}
