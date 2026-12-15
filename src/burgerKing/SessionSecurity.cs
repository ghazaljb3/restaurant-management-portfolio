using System;

namespace burgerKing
{
    internal static class SessionSecurity
    {
        public static void Clear()
        {
            Program.currentManager = null;
            Program.currentWorker = null;
            Program.currentCustomer = null;
            Program.currentDeliveryMan = null;
        }

        public static void Manager()
        {
            if (Program.currentManager == null) throw new InvalidOperationException("Log in as a manager to change these records.");
        }

        public static void Own(string signedInId, string recordId)
        {
            if (signedInId == null || signedInId != recordId)
                throw new InvalidOperationException("Log in to access your own account or orders.");
        }
    }
}
