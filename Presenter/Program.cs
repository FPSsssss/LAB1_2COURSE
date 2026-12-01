using BusinessLogical;
using ConsoleApp1;
using Ninject;
using Shared;
using System;
using System.Linq;
using WindowsFormsApp1;

namespace Presenter
{
    /// <summary>
    /// Точка входа приложения.
    /// Настраивает IoC-контейнер, создаёт модель, представление и презентер.
    /// По умолчанию используется WinForms-представление,
    /// с ключом <c>--console</c> - консольное.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new DapperConfigModule());
            IModel model = kernel.Get<IModel>();

            bool consoleMode = args.Any(
                arg => string.Equals(arg, "--console", StringComparison.OrdinalIgnoreCase));

            if (consoleMode)
            {
                ConsoleView view = ConsoleViewStarter.CreateView();
                new WaterBottlePresenter(view, model);
                ConsoleViewStarter.Start(view);
            }
            else
            {
                Form1 view = WinFormsStarter.CreateForm();
                new WaterBottlePresenter(view, model);
                WinFormsStarter.StartForm(view);
            }
        }
    }
}
