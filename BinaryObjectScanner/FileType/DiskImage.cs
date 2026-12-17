using System.Collections.Generic;
using BinaryObjectScanner.Data;
using BinaryObjectScanner.Interfaces;
using SabreTools.Collections.Extensions;
using SabreTools.Wrappers;

#pragma warning disable IDE0290 // Use primary constructor
namespace BinaryObjectScanner.FileType
{
    /// <summary>
    /// Disk image file
    /// </summary>
    public abstract class DiskImage<TWrapper> : DetectableBase<TWrapper>
        where TWrapper : WrapperBase
    {
        /// <inheritdoc/>
        public DiskImage(TWrapper wrapper) : base(wrapper) { }

        #region Check Runners

        /// <summary>
        /// Handle a single file based on all disk image check implementations
        /// </summary>
        /// <param name="file">Name of the source file of the disk image, for tracking</param>
        /// <param name="checks">Set of checks to use</param>
        /// <param name="includeDebug">True to include debug data, false otherwise</param>
        /// <returns>Set of protections in file, empty on error</returns>
        protected IDictionary<U, string> RunDiskImageChecks<U>(string file, U[] checks, bool includeDebug)
            where U : IDiskImageCheck<TWrapper>
        {
            // Create the output dictionary
            var protections = new CheckDictionary<U>();

            // Iterate through all checks
            checks.IterateWithAction(checkClass =>
            {
                // Get the protection for the class, if possible
                var protection = checkClass.CheckDiskImage(file, _wrapper, includeDebug);
                if (string.IsNullOrEmpty(protection))
                    return;

                protections.Append(checkClass, protection);
            });

            return protections;
        }

        #endregion
    }
}
