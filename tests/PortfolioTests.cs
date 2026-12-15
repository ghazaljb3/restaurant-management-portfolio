using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using burgerKing;

internal static class PortfolioTests
{
    private static int passed;
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("FAIL: " + name);
        passed++;
        Console.WriteLine("PASS: " + name);
    }
    private static void Throws<T>(Action action, string name) where T : Exception
    {
        try { action(); } catch (T) { Check(true, name); return; }
        throw new Exception("FAIL: " + name + " (expected " + typeof(T).Name + ")");
    }
    private static T Field<T>(object instance, string name)
    {
        return (T)instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(instance);
    }
    private static void Call(object instance, string name)
    {
        instance.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(instance, new object[] { null, null });
    }

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            UnitChecks();
            if (Array.IndexOf(args, "--unit-only") < 0)
            {
                // This executable must run against a throwaway copy, never the tracked seed.
                string seed = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../..", "src/burgerKing/BurgerKing.mdb"));
                string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BurgerKing.mdb");
                if (string.Equals(seed, local, StringComparison.OrdinalIgnoreCase)) throw new Exception("Refusing to test the tracked database.");
                File.Copy(seed, local, true);
                DatabaseChecks();
                FormChecks();
                int capture = Array.IndexOf(args, "--screenshots");
                if (capture >= 0 && capture + 1 < args.Length) Screenshots(Path.GetFullPath(args[capture + 1]));
                // Exiting the real message loop posts WM_QUIT, so render first.
                LifecycleChecks();
            }
            Console.WriteLine("RESULT: " + passed + " checks passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
        finally { SessionSecurity.Clear(); }
    }

    private static void UnitChecks()
    {
        string first = PasswordSecurity.Hash("ExampleDemo!2022");
        string second = PasswordSecurity.Hash("ExampleDemo!2022");
        Check(first != second, "different password salts");
        Check(PasswordSecurity.Verify("ExampleDemo!2022", first), "password verification");
        Check(!PasswordSecurity.Verify("wrong", first), "wrong password rejected");
        Check(!PasswordSecurity.Verify("ExampleDemo!2022", "ExampleDemo!2022"), "plaintext legacy password rejected");
        Check(!PasswordSecurity.Verify("x", "PBKDF2-SHA256$210000$!$!"), "malformed hash rejected");
        Check(!PasswordSecurity.Verify("x", "PBKDF2-SHA256$999999999$a$b"), "unexpected iteration count rejected");
        Throws<ArgumentException>(() => PasswordSecurity.Hash("short"), "short password rejected");
        Throws<ArgumentException>(() => InputValidation.Number("2147483648"), "integer overflow input rejected");
        Throws<ArgumentException>(() => InputValidation.Number("-1"), "negative input rejected");
        Throws<ArgumentException>(() => InputValidation.Number("1.2"), "fractional input rejected");
        Throws<ArgumentException>(() => InputValidation.Id("x' OR '1'='1"), "invalid account ID rejected");
        Throws<ArgumentException>(() => InputValidation.UnchangedId("a", "b"), "account ID changes rejected");
        Throws<ArgumentException>(() => InputValidation.Account("Demo", "demo", 1, "ExampleDemo!2022", DateTime.Today.AddDays(1)), "future birth date rejected");
        Throws<ArgumentException>(() => InputValidation.Account(" ", "demo", 1, "ExampleDemo!2022", new DateTime(2000, 1, 1)), "blank name rejected");
        SessionSecurity.Clear();
        Throws<InvalidOperationException>(() => ProductDB.Delete("demo"), "anonymous catalog mutation rejected");
        Throws<InvalidOperationException>(() => orderDB.ForCustomer("customer-demo"), "anonymous order access rejected");
    }

    private static void DatabaseChecks()
    {
        var database = new Connector();
        Check(customerDB.Select("x' OR '1'='1") == null, "SQL injection lookup returns no account");
        Check(ProductDB.Select("burger-demo' OR '1'='1") == null, "SQL injection product lookup returns no product");
        Check(PasswordSecurity.Verify("ManagerDemo!2022", ManagerDB.Select("manager-demo").Password), "manager demo login");
        Check(PasswordSecurity.Verify("WorkerDemo!2022", WorkerDB.Select("worker-demo").Password), "worker demo login");
        Check(PasswordSecurity.Verify("CourierDemo!2022", deliveryManDB.Select("courier-demo").Password), "courier demo login");
        Check(PasswordSecurity.Verify("CustomerDemo!2022", customerDB.Select("customer-demo").Password), "customer demo login");
        Check(branchesDB.SelectAllBranches().Count == 1, "previously missing branches table available");

        var account = new customer("Demo O'Example", "test-customer", 4003, "TestDemo!2022", new DateTime(2001, 2, 3));
        Check(customerDB.Add(account), "customer registration with apostrophe");
        Check(customerDB.Select(account.Id).Name == account.Name, "apostrophe round trip");
        Check(account.Password.StartsWith("PBKDF2-SHA256$"), "registration stores hash in model");
        Throws<DataException>(() => customerDB.Add(new customer("Duplicate", account.Id, 4003, "TestDemo!2022", account.BirthDate)), "duplicate ID produces handled failure");
        Check(customerDB.SelectAllCustomers().Count == 3, "database usable after failed command");

        Program.currentCustomer = customerDB.Select("customer-demo");
        Check(orderDB.ForCustomer(Program.currentCustomer.Id).Count == 1, "history scoped to customer");
        Check(orderDB.Select("2") == null, "other customer's order cannot be read");
        Check(!orderDB.Delete("2"), "other customer's order cannot be deleted");
        Throws<InvalidOperationException>(() => orderDB.ForCustomer("guest-demo"), "other customer's list rejected");
        Throws<InvalidOperationException>(() => orderDB.SelectAllOrders(), "customer cannot list all orders");
        Throws<InvalidOperationException>(() => customerDB.Update(account, new customer("Change", account.Id, 4003, "TestDemo!2022", account.BirthDate)), "cross-account update rejected");

        int before = Count(database, "orders");
        var purchase = new order(0, "worker-demo", "customer-demo", "courier-demo", 82);
        Check(orderDB.Place(purchase, new[] { "burger-demo", "burger-demo", "fries-demo" }), "atomic checkout succeeds");
        Check(Count(database, "orders") == before + 1, "one header per checkout");
        Check(Convert.ToInt32(database.Query("SELECT COUNT(*) FROM [median (orders - products)] WHERE [id of order]=?", purchase.Id).Rows[0][0]) == 3, "duplicate product quantities preserved");
        Check(orderDB.Select(purchase.Id.ToString()).Price == 82, "checkout total persisted");
        Throws<ArgumentException>(() => orderDB.Place(purchase, new string[0]), "empty cart rejected");
        Throws<InvalidOperationException>(() => orderDB.Place(new order(0, "worker-demo", "customer-demo", "courier-demo", 1), new[] { "burger-demo" }), "tampered or stale total rejected");
        Throws<InvalidOperationException>(() => orderDB.Place(new order(0, "worker-demo", "customer-demo", "courier-demo", 0), new[] { "missing-demo" }), "missing cart product rejected");
        Throws<DataException>(() => orderDB.Place(new order(0, "missing-worker", "customer-demo", "courier-demo", 35), new[] { "burger-demo" }), "foreign-key failure handled");
        Check(Count(database, "orders") == before + 1, "failed checkout leaves no header");

        Check(orderDB.Delete(purchase.Id.ToString()), "owned order deletion succeeds");
        Check(Convert.ToInt32(database.Query("SELECT COUNT(*) FROM [median (orders - products)] WHERE [id of order]=?", purchase.Id).Rows[0][0]) == 0, "order deletion removes child lines");
        // Force a failure after the header and first line have been inserted.
        database.Execute("CREATE UNIQUE INDEX [TestOneProduct] ON [median (orders - products)] ([id of order], [id of product])");
        try
        {
            int headers = Count(database, "orders");
            int lines = Count(database, "median (orders - products)");
            Throws<DataException>(() => orderDB.Place(new order(0, "worker-demo", "customer-demo", "courier-demo", 70), new[] { "burger-demo", "burger-demo" }), "second line failure handled");
            Check(Count(database, "orders") == headers && Count(database, "median (orders - products)") == lines, "header and first line roll back together");
        }
        finally { database.Execute("DROP INDEX [TestOneProduct] ON [median (orders - products)]"); }

        Program.currentCustomer = account;
        var updated = new customer("Demo Updated O'Example", account.Id, 4004, "ChangedDemo!2022", new DateTime(2001, 2, 3));
        var culture = System.Threading.Thread.CurrentThread.CurrentCulture;
        try
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("fr-FR");
            Check(customerDB.Update(account, updated), "typed profile update under French date culture");
        }
        finally { System.Threading.Thread.CurrentThread.CurrentCulture = culture; }
        Check(customerDB.Select(account.Id).BirthDate == updated.BirthDate, "birth date round trip without locale conversion");
        Check(PasswordSecurity.Verify("ChangedDemo!2022", customerDB.Select(account.Id).Password), "updated password stored as hash");
        Program.currentManager = ManagerDB.Select("manager-demo");
        Throws<DataException>(() => WorkerDB.Delete("worker-demo"), "staff used by an order cannot be deleted");
        Throws<DataException>(() => ProductDB.Delete("burger-demo"), "product used by an order cannot be deleted");
        Check(ProductDB.Add(new Pproduct("Demo Chef's Special", "test-product", "250", 18)), "manager adds apostrophe product");
        Check(ProductDB.Delete("test-product"), "manager deletes exact product ID");
        var worker = new Worker("Demo Temp Worker", "test-worker", 2002, 20, "TempDemo!2022", new DateTime(2000, 1, 1));
        Check(WorkerDB.Add(worker), "manager adds worker");
        Program.currentWorker = worker;
        Throws<InvalidOperationException>(() => WorkerDB.Update(worker, new Worker(worker.Name, worker.Id, worker.PhoneNumber, 99, "TempDemo!2022", worker.BirthDate)), "worker pay escalation rejected");
        Check(WorkerDB.Update(worker, new Worker("Demo Worker Updated", worker.Id, 2003, 20, "TempDemo!2022", worker.BirthDate)), "worker own profile update");
        Check(WorkerDB.Delete(worker.Id), "manager deletes unreferenced worker");
        var courier = new deliveryMen("Demo Temp Courier", "test-courier", 3002, 20, "TempDemo!2022", new DateTime(2000, 1, 1));
        Check(deliveryManDB.Add(courier), "manager adds courier");
        Program.currentDeliveryMan = courier;
        Check(deliveryManDB.Update(courier, new deliveryMen("Demo Courier Updated", courier.Id, 3003, 20, "TempDemo!2022", courier.BirthDate)), "courier own profile update");
        Check(deliveryManDB.Delete(courier.Id), "manager deletes unreferenced courier");
        var manager = new Manager("Demo Temp Manager", "test-manager", 1002, 30, "TempDemo!2022", new DateTime(2000, 1, 1));
        Check(ManagerDB.Add(manager), "manager insert uses correct birth-date and password columns");
        Check(ManagerDB.Update(manager, new Manager("Demo Manager Updated", manager.Id, 1003, 30, "TempDemo!2022", manager.BirthDate)), "manager profile update");
        Check(ManagerDB.Delete(manager.Id), "manager deletes unreferenced manager");
        Check(customerDB.Delete(account.Id), "manager deletes unreferenced customer");
        Check(Count(database, "Customers") == 2 && Count(database, "orders") == 2, "fixture counts restored");
    }

    private static int Count(Connector database, string table)
    {
        // Test-owned, fixed table names only.
        return Convert.ToInt32(database.Query("SELECT COUNT(*) FROM [" + table + "]").Rows[0][0]);
    }

    private static void FormChecks()
    {
        using (var form = new LogInPageCustomer()) Check(Field<TextBox>(form, "textBoxPassword").UseSystemPasswordChar, "customer login masked by default");
        using (var form = new LogInPageWorker()) Check(Field<TextBox>(form, "textBoxPassword").UseSystemPasswordChar, "worker login masked by default");
        using (var form = new LogInPageDeliveryMancs()) Check(Field<TextBox>(form, "textBoxPassword").UseSystemPasswordChar, "courier login masked by default");
        using (var form = new LogInPageManager()) Check(Field<TextBox>(form, "textBox1").UseSystemPasswordChar, "manager login masked by default");
        Program.currentCustomer = customerDB.Select("customer-demo");
        using (var cart = new pprroodduuccttss())
        {
            Call(cart, "pprroodduuccttss_Load");
            var grid = Field<DataGridView>(cart, "dataGridView1");
            Check(!grid.AllowUserToAddRows && grid.ReadOnly, "cart cannot accept manual prices or blank rows");
            Call(cart, "button1_Click_1");
            Check(Field<int>(cart, "totalPricce") == 35, "add to cart total");
            Call(cart, "buttonClear_Click");
            Check(Field<int>(cart, "totalPricce") == 0 && !Field<Button>(cart, "buttonOrder").Enabled, "clear resets total and checkout state");
        }
        using (var profile = new currentCustomerDetails())
        {
            Call(profile, "currentCustomerDetails_Load");
            Check(Field<Label>(profile, "labelPassword").Text == "Password: hidden", "profile does not disclose password hash");
            Check(Field<TextBox>(profile, "textBoxID").ReadOnly, "profile ID is immutable");
        }
        using (var history = new olderOrders())
        {
            history.LoadOlderOrders();
            Check(Field<List<order>>(history, "lst").TrueForAll(o => o.IdOfCustomer == "customer-demo"), "history form only binds owned orders");
        }
        Program.currentWorker = WorkerDB.Select("worker-demo");
        using (var profile = new currentWorkerDetailsPage())
        {
            Call(profile, "currentWorkerDetailsPage_Load");
            Check(Field<TextBox>(profile, "textBoxHourlyPension").ReadOnly, "employee pay is not self-editable");
        }
    }

    private static void Render(Form form, string path, Action<Form> prepare = null)
    {
        using (form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-20000, -20000);
            form.Show();
            prepare?.Invoke(form);
            form.PerformLayout();
            form.Refresh();
            Application.DoEvents();
            using (var bitmap = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
                bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }

    private static void LifecycleChecks()
    {
        // Exercise the real application context and event handlers with a message loop.
        // This is an in-process integration test, not OS-level input automation.
        Exception failure = null;
        int stage = 0;
        using (var timer = new Timer { Interval = 100 })
        using (var context = new Program.RestaurantContext())
        {
            timer.Tick += (sender, args) =>
            {
                try
                {
                    Form current = Application.OpenForms[0];
                    Check(Application.OpenForms.Count == 1, "navigation keeps one open form, stage " + stage);
                    if (stage == 0) Call(current, "linkLabel3_LinkClicked");
                    else if (stage == 1)
                    {
                        Field<TextBox>(current, "textBoxID").Text = "customer-demo";
                        Field<TextBox>(current, "textBoxPassword").Text = "CustomerDemo!2022";
                        Call(current, "button1_Click");
                        Check(Program.currentCustomer != null && Application.OpenForms[0] is currentCustomerPage, "customer login handler opens customer page");
                    }
                    else if (stage == 2) { Call(current, "linkLabel2_LinkClicked"); Check(Program.currentCustomer == null, "customer logout clears session"); }
                    else if (stage == 3) Call(current, "button2_Click");
                    else if (stage == 4) Call(current, "linkLabel2_LinkClicked");
                    else if (stage == 5)
                    {
                        Field<TextBox>(current, "textBoxID").Text = "worker-demo";
                        Field<TextBox>(current, "textBoxPassword").Text = "WorkerDemo!2022";
                        Call(current, "button1_Click");
                        Check(Program.currentWorker != null && Application.OpenForms[0] is currentWorkerPage, "worker login handler opens worker page");
                    }
                    else if (stage == 6) { Call(current, "button2_Click_1"); Call(current, "linkLabel2_LinkClicked"); }
                    else if (stage == 7) Call(current, "button2_Click");
                    else if (stage == 8) Call(current, "linkLabel5_LinkClicked_2");
                    else if (stage == 9)
                    {
                        Field<TextBox>(current, "textBoxID").Text = "courier-demo";
                        Field<TextBox>(current, "textBoxPassword").Text = "CourierDemo!2022";
                        Call(current, "button1_Click");
                        Check(Program.currentDeliveryMan != null && Application.OpenForms[0] is currentDeliveryPage, "courier login handler opens delivery page");
                    }
                    else if (stage == 10) Call(current, "linkLabel2_LinkClicked");
                    else if (stage == 11) Call(current, "button2_Click");
                    else if (stage == 12) Call(current, "linkLabel1_LinkClicked");
                    else if (stage == 13)
                    {
                        Field<TextBox>(current, "textBox2").Text = "manager-demo";
                        Field<TextBox>(current, "textBox1").Text = "ManagerDemo!2022";
                        Call(current, "button4_Click");
                        Check(Program.currentManager != null && Application.OpenForms[0] is currentManagerPage, "manager login handler opens manager page");
                    }
                    else
                    {
                        timer.Stop();
                        current.Close();
                    }
                    stage++;
                }
                catch (Exception error) { failure = error; timer.Stop(); context.ExitThread(); }
            };
            timer.Start();
            Application.Run(context);
        }
        foreach (Form form in new List<Form>(GetForms())) form.Dispose();
        if (failure != null) throw new Exception("Application lifecycle test failed.", failure);
        Check(stage == 15 && Application.OpenForms.Count == 0, "closing final form exits application loop");
        Check(Program.currentManager == null && Program.currentWorker == null && Program.currentCustomer == null && Program.currentDeliveryMan == null, "shutdown clears all role sessions");
    }

    private static IEnumerable<Form> GetForms()
    {
        foreach (Form form in Application.OpenForms) yield return form;
    }
    private static void Screenshots(string destination)
    {
        Directory.CreateDirectory(destination);
        Render(new MainPagee(), Path.Combine(destination, "welcome-screen.png"));
        Render(new LogInPageCustomer(), Path.Combine(destination, "login-screen.png"));
        Program.currentManager = ManagerDB.Select("manager-demo");
        Render(new currentManagerPage(), Path.Combine(destination, "product-management.png"), form => Call(form, "button4_Click"));
        Program.currentCustomer = customerDB.Select("customer-demo");
        Render(new currentCustomerPage(), Path.Combine(destination, "customer-cart.png"), form =>
        {
            var cart = (pprroodduuccttss)Field<Panel>(form, "panel7").Controls[0];
            Call(cart, "button1_Click_1");
            Call(cart, "button1_Click_1");
        });
        Render(new currentCustomerPage(), Path.Combine(destination, "order-history.png"), form => Call(form, "button3_Click"));
    }
}
