using Packer.Clients;
using Packer.DTOs;

namespace Packer.Services;

public class LocationSearchService(GeoapifyClient client)
{
    public Task<List<TripLocationSearchResult>> SearchAsync(string address, CancellationToken cancellationToken)
    {
        return client.GetLocationsAsync(address, cancellationToken);
    }
}
