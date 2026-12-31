using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using BinaryObjectScanner.Data;
using BinaryObjectScanner.Interfaces;
using SabreTools.Collections.Extensions;
using SabreTools.Text.Extensions;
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

        /// <summary>
        /// Checks whether the sequence of bytes is pure data (as in, not empty,
        /// not text, just high-entropy data)
        /// </summary>
        public static bool IsPureData(byte[] bytes)
        {
            // Check if there are three 0x00s in a row. Two seems like pushing it
            int index = 0;
            for (int i = 0; i < bytes.Length; ++i)
            {
                if (bytes[i] == 0x00)
                {
                    if (++index >= 3)
                        return false;
                }
                else
                {
                    index = 0;
                }
            }

            // Checks if there are strings in the data
            // TODO: is this too dangerous, or too faulty?
            // Currently-found worst cases:
            // "Y:1BY:1BC" in Redump ID 23339
            var strings = bytes.ReadStringsWithEncoding(charLimit: 7, Encoding.ASCII);
            // " -'" w/o escape had been checking ascii values between space and single quote, which I probably intended, but
            // this causes some unfortunate false negatives, so I'm currently going with individual space, dash, single quote for now
            var rgx = new Regex(@"[^a-zA-Z0-9 !\-'!,.]", RegexOptions.Compiled);
            foreach (string str in strings)
            {
                if (rgx.Replace(str, "").Length > 7)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Checks whether the Application Use data is "noteworthy" enough to be worth checking for protection.
        /// </summary>
        /// TODO: can these 2 "noteworthy" functions be cached?
        public static bool NoteworthyApplicationUse(byte[] applicationUse)
        {
            if (Array.TrueForAll(applicationUse, b => b == 0x00))
                return false;

            int offset = 0;
            string? potentialAppUseString = applicationUse.ReadNullTerminatedAnsiString(ref offset);
            if (potentialAppUseString is not null && potentialAppUseString.Length > 0) // Some image authoring programs add a starting string to AU data
            {
                if (potentialAppUseString.StartsWith("ImgBurn"))
                    return false;
                else if (potentialAppUseString.StartsWith("ULTRAISO"))
                    return false;
                else if (potentialAppUseString.StartsWith("Rimage"))
                    return false;
                else if (Array.TrueForAll(Encoding.ASCII.GetBytes(potentialAppUseString), b => b == 0x20))
                    return false;

                // TODO: Unhandled "norb" mastering that puts stuff everywhere, inconsistently. See RID 103641
                // More things will have to go here as more disc authoring softwares are found that do this.
                // Redump ID 24478 has a bunch of 0x20 with norb in the middle, some discs have 0x20 that ends in a "/"
                // character. If these are found to be causing issues they can be added.
            }

            // Seems to come from "FERGUS_MCNEILL - ISOCD 1.00 by Pantaray, Inc. USA -"
            offset = 1;
            potentialAppUseString = applicationUse.ReadNullTerminatedAnsiString(ref offset);
            if (potentialAppUseString == "FS")
                return false;

            offset = 141;
            potentialAppUseString = applicationUse.ReadNullTerminatedAnsiString(ref offset);
            if (potentialAppUseString == "CD-XA001")
                return false;

            return true;
        }

        /// <summary>
        /// Checks whether the Reserved 653 Bytes are "noteworthy" enough to be worth checking for protection.
        /// </summary>
        public static bool NoteworthyReserved653Bytes(byte[] reserved653Bytes)
        {
            bool noteworthyReserved653Bytes = !Array.TrueForAll(reserved653Bytes, b => b == 0x00);

            // Unsure if more will be needed
            return noteworthyReserved653Bytes;
        }
    }
}
