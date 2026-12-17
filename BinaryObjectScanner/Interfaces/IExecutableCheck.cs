using SabreTools.Wrappers;

namespace BinaryObjectScanner.Interfaces
{
    /// <summary>
    /// Check an executable for protection
    /// </summary>
    public interface IExecutableCheck<TWrapper> where TWrapper : WrapperBase
    {
        /// <summary>
        /// Check a path for protections based on file contents
        /// </summary>
        /// <param name="file">File to check for protection indicators</param>
        /// <param name="exe">Executable representing the read-in file</param>
        /// <param name="includeDebug">True to include debug data, false otherwise</param>
        /// <returns>String containing any protections found in the file</returns>
        public string? CheckExecutable(string file, TWrapper exe, bool includeDebug);
    }
}
