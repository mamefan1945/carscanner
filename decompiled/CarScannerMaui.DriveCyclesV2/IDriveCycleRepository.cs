using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarScannerMaui.DriveCyclesV2;

public interface IDriveCycleRepository
{
	Task<long> AddTripAsync(DriveCycleV2 trip);

	Task UpdateTripAsync(long id, DriveCycleV2 trip);

	Task DeleteTripAsync(long id);

	Task<TripDto?> GetTripByIdAsync(long id);

	Task<IReadOnlyList<TripDto>> GetTripsAsync(TripFilter filter, TripSort sort, PagingOptions paging);

	Task<int> CountTripsAsync(TripFilter filter);

	Task<TripAggregates> GetAggregatesAsync(TripFilter filter);
}
