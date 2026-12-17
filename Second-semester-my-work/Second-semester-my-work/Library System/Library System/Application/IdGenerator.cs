using System.Threading;

namespace LibrarySystem.Application
{
    internal static class IdGenerator
    {
        private static int _item;
        private static int _member;
        private static int _employee;
        private static int _loan;

        /// <summary>
        /// Generates the next unique library item ID (e.g., ITM001, ITM002, ...).
        /// </summary>
        /// <returns>A unique item identifier in the format ITM###.</returns>
        public static string NextItemId()    => $"ITM{Interlocked.Increment(ref _item):D3}";
        
        /// <summary>
        /// Generates the next unique member ID (e.g., M001, M002, ...).
        /// </summary>
        /// <returns>A unique member identifier in the format M###.</returns>
        public static string NextMemberId()  => $"M{Interlocked.Increment(ref _member):D3}";
        
        /// <summary>
        /// Generates the next unique employee ID (e.g., E001, E002, ...).
        /// </summary>
        /// <returns>A unique employee identifier in the format E###.</returns>
        public static string NextEmployeeId()=> $"E{Interlocked.Increment(ref _employee):D3}";
        
        /// <summary>
        /// Generates the next unique loan ID (e.g., L001, L002, ...).
        /// </summary>
        /// <returns>A unique loan identifier in the format L###.</returns>
        public static string NextLoanId()    => $"L{Interlocked.Increment(ref _loan):D3}";
    }
}