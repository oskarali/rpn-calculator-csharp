using System;
using System.IO;
using Calculator.Model;
using Calculator.View;

namespace Calculator.Controller
{
    /// <summsary>
    /// Makes the app able to read inputs, run the calculator and show outputs.
    /// </summary>
    public class CalculatorController
    {
        //counter with rpn calcs
        private RpnCalculator calculator;
        private ConsoleView consoleView;

        /// <summary>
        /// Constructs a controller with a calculator and console view.
        /// </summary>
        public CalculatorController()
        {
            calculator = new RpnCalculator();
            consoleView = new ConsoleView();
        }

        public void Run()
        {
            while (true)
            {
                consoleView.ShowMenu();
                string choice = consoleView.GetMenuChoice();

                switch (choice)
                {
                    case "1":
                        RunConsoleMode();
                        break;

                    case "2":
                        RunFileMode();
                        break;

                    case "3":
                        consoleView.ShowExitMessage();
                        return;

                    default:
                        consoleView.ShowInvalidChoice();
                        break;
                }
            }
        }

        /// <summary>
        /// Console mode - keeps asking for input until quit.
        /// </summary>
        private void RunConsoleMode()
        {
            while(true)
            {
                //ask for rpn expression
                string input = consoleView.GetInput();

                // if enter is pressed without typing 
                if(string.IsNullOrEmpty(input))
                {
                    consoleView.ShowExitMessage();
                    break;
                }
                //try calculate
                try
                {
                    double result = calculator.Calculate(input);
                    consoleView.ShowResult(result);
                }
                catch(Exception ex)
                {
                    consoleView.ShowError(ex);
                }
            }
        }

        private void RunFileMode()
        {
            // Find project root by looking for .csproj file
            string projectDirectory = FindProjectRoot();
            if (projectDirectory == null)
            {
                consoleView.ShowError(new Exception("Could not find project directory"));
                return;
            }

            string inputFilePath = Path.Combine(projectDirectory, "input.txt");
            string outputFilePath = Path.Combine(projectDirectory, "output.txt");

            if (!File.Exists(inputFilePath))
            {
                consoleView.ShowError(new Exception($"Input file not found: {inputFilePath}"));
                return;
            }

            FileView fileView = new FileView(inputFilePath, outputFilePath);

            try
            {
                File.WriteAllText(outputFilePath, string.Empty);

                string[] expressions = fileView.GetAllInputs();
                foreach(string expression in expressions)
                {
                    try
                    {
                        double result = calculator.Calculate(expression);
                        fileView.WriteResult(result);
                    }
                    catch(Exception ex)
                    {
                        fileView.WriteError(ex);
                    }
                }
                consoleView.ShowFileModeComplete();
            }
            catch(Exception ex)
            {
                consoleView.ShowError(ex);
            }
        }

        /// <summary>
        /// Finds the project root directory by searching for .csproj file.
        /// </summary>
        /// <returns>The project root directory path, or null if not found.</returns>
        private string FindProjectRoot()
        {
            string currentDir = AppContext.BaseDirectory;

            // Go up directories until we find a .csproj file
            while (currentDir != null)
            {
                if (Directory.GetFiles(currentDir, "*.csproj").Length > 0)
                {
                    return currentDir;
                }

                DirectoryInfo parent = Directory.GetParent(currentDir);
                if (parent == null) break;
                currentDir = parent.FullName;
            }

            return null;
        }
    }
}