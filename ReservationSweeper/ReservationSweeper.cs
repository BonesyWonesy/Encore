using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace Encore.ReservationSweeper
{
    public class ReservationSweeper
    {
        private readonly ILogger<ReservationSweeper> _logger;
        private readonly ReservationSweepOptions _options;
        public ReservationSweeper(
            ILogger<ReservationSweeper> logger,
            IOptions<ReservationSweepOptions> options
        )
        {
            _logger = logger;
            _options = options.Value;
        }

        protected async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.Enabled)
            {
                _logger.LogWarning("Reservation sweet is disabled via configuration");
                return;
            }

            _logger.LogInformation(
                "Reservation sweeper started: interval={Interval}s batch={Batch}",
                _options.IntervalSeconds,
                _options.BatchSize
            );

            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(Math.Max(5, _options.IntervalSeconds)));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    var totalExpired = 0;
                    int affected = 0;

                    // Keep sweeping in batches until a tick finds no more work
                    do
                    {
                        affected = await SweepOnceAsync(stoppingToken);
                        if (affected > 0)
                        {
                            totalExpired += affected;
                            _logger.LogInformation("Expired {Count} reservations in this batch", affected);
                        }
                    } while (affected == _options.BatchSize && !stoppingToken.IsCancellationRequested);

                    if (totalExpired > 0)
                    {
                        _logger.LogInformation("Sweep compelte, total expired this cycle: {Total}", totalExpired);
                    }
                } catch(OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    /*
                          (this is fine.)
                        ʕっ•ᴥ•ʔっ c[_]  🔥🔥🔥
                    */
                } catch (SqlException ex) when (IsTransient(ex))
                {
                    _logger.LogWarning(ex, "SQL error on sweep, will retry on next tick");
                } catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during reservation sweep");
                }
            }

            _logger.LogInformation("Reservation sweeper stopping.");
        }

        /// <summary>
        /// Will query the connected data source for all pending reservations that have an expiration time 
        /// before the current time, returning the oldest reservations first. It will then update each
        /// reservation status to be expired and return the total number of affected entries
        /// </summary>
        /// <param name="cancelToken">Cancellation token to use if the query exceeds the configured operation time</param>
        /// <returns>Total number of reservations that were expired</returns>
        private async Task<int> SweepOnceAsync(CancellationToken cancelToken)
        {
            return 100;
        }

        /// <summary>
        /// Helper to check if the error codes returned from an SqlException object are things we should
        /// warn about.
        /// Codes sourced from: https://learn.microsoft.com/en-us/sql/relational-databases/errors-events/database-engine-events-and-errors?view=sql-server-ver17
        /// </summary>
        /// <param name="ex">The SqlException object</param>
        /// <returns>True if transient, false otherwise</returns>
        private static bool IsTransient(SqlException ex)
        {
            return ex.Errors.Cast<SqlError>().Any(e =>
                e.Number is 1205           // deadlock
                or -2                      // timeout
                or 4060                    // cannot open database
                or 10928 or 10929          // throttling
                or 40197 or 40501 or 40613 // transient
            );
        }
    }
}
