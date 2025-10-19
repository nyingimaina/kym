using System.Diagnostics;

namespace KYM
{
    /// <summary>
    /// A static class responsible for installing Playwright browser dependencies.
    /// This is typically called from the NSIS installer during setup.
    /// </summary>
    public static class PlaywrightDependanciesInstaller
    {
        /// <summary>
        /// Asynchronously installs Playwright's browser dependencies by executing
        /// the `playwright.ps1` or `playwright.cmd` script.
        /// </summary>
        /// <param name="args">The command-line arguments passed to the application.</param>
        /// <returns>
        /// A Task resolving to true if the installation was successful, or false if it failed.
        /// It also returns false if the '--playwright-install' argument is not present.
        /// </returns>
        public static async Task<bool> InstallAsync(string[] args)
        {
            if (args.Contains("--playwright-install") == false)
            {
                return false;
            }
            
            Console.WriteLine("Starting Playwright browser dependency installation...");

            string fileName;
            string arguments;

            // Determine the correct executable and arguments to run.
            if (File.Exists("playwright.cmd"))
            {
                fileName = "playwright.cmd";
                arguments = "install";
            }
            else if (File.Exists("playwright.ps1"))
            {
                fileName = "powershell.exe";
                // `-ExecutionPolicy Bypass` is added to allow the script to run without user confirmation,
                // which is important for an automated installer.
                // `-File` specifies the script to execute.
                arguments = $"-ExecutionPolicy Bypass -File playwright.ps1 install";
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Could not find 'playwright.cmd' or 'playwright.ps1' in the application directory.");
                Console.ResetColor();
                return false; // Return false on error
            }

            // Set up the process to run the Playwright installation.
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            // Event handlers to capture and log the output.
            process.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Console.WriteLine(e.Data);
                }
            };
            process.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"[ERROR]: {e.Data}");
                    Console.ResetColor();
                }
            };

            try
            {
                // Start the process
                process.Start();

                // Begin asynchronous read operations on the redirected streams.
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                // Wait for the process to exit.
                await process.WaitForExitAsync();

                // Check the exit code to determine success or failure.
                if (process.ExitCode == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Playwright browser dependencies installed successfully.");
                    Console.ResetColor();
                    return true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Playwright installation failed with exit code: {process.ExitCode}");
                    Console.ResetColor();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred during Playwright installation: {ex.Message}");
                Console.ResetColor();
                return false;
            }
        }
    }
}