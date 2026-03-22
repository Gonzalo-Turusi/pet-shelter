namespace Identity.Api;

public static class EndpointRegistration
{
    public static void MapEndpoints(this IEndpointRouteBuilder routes)
    {
        Endpoints.RegisterPerson.MapRegisterPerson(routes);
        Endpoints.GetPerson.MapGetPerson(routes);
    }
}
