using PetsRegistry.Api.Endpoints;

namespace PetsRegistry.Api;

public static class EndpointRegistration
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapListAnimals();
        app.MapGetAnimalById();
        app.MapCreateDog();
        app.MapCreateCat();
        app.MapCreateBird();
        app.MapUpdateDog();
        app.MapUpdateCat();
        app.MapUpdateBird();
        app.MapUpdateMicrochip();
        app.MapChangeStatus();
        app.MapAddSponsor();
        app.MapEndSponsorship();
        app.MapSimulateAdoptionFailure();
    }
}
