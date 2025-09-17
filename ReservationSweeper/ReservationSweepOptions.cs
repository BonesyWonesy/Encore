using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Encore.ReservationSweeper
{
    /**
     * Customization options provided to the ReservationSweeper
     */
    public sealed class ReservationSweepOptions
    {
        /// <summary>
        /// Whether or not the sweeper is actively enabled
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// How often should the sweeper run to check for expired reservations
        /// </summary>
        public int IntervalSeconds { get; set; } = 30;

        /// <summary>
        /// The max amount of reservations to query at any given time.
        /// </summary>
        public int BatchSize { get; set; } = 100;

        /// <summary>
        /// How long the sweep process should run before timing out.
        /// </summary>
        public int CommandTimeoutSeconds { get; set; }
    }
}
