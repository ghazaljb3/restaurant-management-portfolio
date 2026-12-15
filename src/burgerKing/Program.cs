using System;
using System.Data;
using System.Windows.Forms;

namespace burgerKing
{
    static class Program
    {
        public static Manager currentManager;
        public static Worker currentWorker;
        public static customer currentCustomer;
        public static deliveryMen currentDeliveryMan;

        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, args) => ShowError(args.Exception);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SessionSecurity.Clear();
            Application.Run(new RestaurantContext());
        }

        internal static void ShowError(Exception error)
        {
            string message = error is ArgumentException || error is DataException || error is InvalidOperationException
                ? error.Message : "The operation could not be completed. Please check your demonstration input and try again.";
            MessageBox.Show(message, "Restaurant capstone", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Navigation opens a destination then closes the source. Exit when the final form closes.
        internal sealed class RestaurantContext : ApplicationContext
        {
            public RestaurantContext()
            {
                Application.Idle += OnIdle;
                new MainPagee().Show();
            }
            private void OnIdle(object sender, EventArgs args)
            {
                if (Application.OpenForms.Count == 0) ExitThread();
            }
            protected override void ExitThreadCore()
            {
                Application.Idle -= OnIdle;
                SessionSecurity.Clear();
                base.ExitThreadCore();
            }
        }
    }
}
