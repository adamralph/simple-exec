using System.Diagnostics;
using System.Text;

namespace SimpleExec.Internal;

internal static class ProcessStartInfoExtensions
{
    extension(ProcessStartInfo)
    {
        internal static ProcessStartInfo Create(
            string name,
            string args,
            IEnumerable<string> argList,
            string workingDirectory,
            Action<IDictionary<string, string?>> configureEnvironment,
            Encoding? encoding,
            bool createNoWindow,
            bool redirectStandardStreams)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = name,
                Arguments = args,
                WorkingDirectory = workingDirectory,
                StandardErrorEncoding = encoding,
                StandardInputEncoding = encoding,
                StandardOutputEncoding = encoding,
                CreateNoWindow = createNoWindow,
                RedirectStandardError = redirectStandardStreams,
                RedirectStandardInput = redirectStandardStreams,
                RedirectStandardOutput = redirectStandardStreams,
                UseShellExecute = false,
            };

            foreach (var arg in argList)
            {
                startInfo.ArgumentList.Add(arg);
            }

            configureEnvironment(startInfo.Environment);

            return startInfo;
        }
    }
}
