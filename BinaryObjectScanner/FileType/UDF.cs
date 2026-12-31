using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BinaryObjectScanner.Data;
using SabreTools.Data.Models.UDF;
using SabreTools.Numerics.Extensions;
using SabreTools.Text.Extensions;

#pragma warning disable IDE0290 // Use primary constructor
namespace BinaryObjectScanner.FileType
{
    /// <summary>
    /// UDF
    /// </summary>
    public class UDF : DiskImage<SabreTools.Wrappers.UDF>
    {
        /// <inheritdoc/>
        public UDF(SabreTools.Wrappers.UDF wrapper) : base(wrapper) { }

        /// <inheritdoc/>
        public override string? Detect(Stream stream, string file, bool includeDebug)
        {
            // Create the output dictionary
            var protections = new ProtectionDictionary();

            // Standard checks
            var subProtections
                = RunDiskImageChecks(file, StaticChecks.UDFCheckClasses, includeDebug);
            protections.Append(file, subProtections.Values);

            // If there are no protections
            if (protections.Count == 0)
                return null;

            // Create the internal list
            var protectionList = new List<string>();
            foreach (string key in protections.Keys)
            {
                protectionList.AddRange(protections[key]);
            }

            return string.Join(";", [.. protectionList]);
        }

        /* TODO: is there any way I can cache this? */

        /// <summary>
        /// Gets bytes relevant to protection from the ISO9660 Application Use area
        /// </summary>
        public static bool GetIsoInfo(SabreTools.Wrappers.UDF diskImage, out byte[] applicationUse, out byte[] reserved,
            out byte[] applicationIdentifier, out byte[] copyrightFileIdentifier, out byte[] dataPreparerIdentifier,
            out uint volumeSpaceSize)
        {
            // TODO: can this ever be null or crash? Returning a boolean in case I have to if == null this later

            // Gets all bytes following the first 7 in where the ISO9660 PVD sector would be
            var pvd = diskImage.VolumeRecognitionSequence[0].StructureData;

            // Start of volume space size
            int offset = 73;
            var volumeSpaceSizeBoth = pvd.ReadUInt32BothEndian(ref offset);
            volumeSpaceSize = (uint)volumeSpaceSizeBoth;

            // Start of the Data Preparer Identifier
            offset = 439;

            // Read app and copyright identifier area
            dataPreparerIdentifier = pvd.ReadBytes(ref offset, 128);
            applicationIdentifier = pvd.ReadBytes(ref offset, 128);
            copyrightFileIdentifier = pvd.ReadBytes(ref offset, 37);

            // Start of the Application Use area
            offset = 876;

            // Read app use area and reserved bytes, which immediately follow the app use area.
            applicationUse = pvd.ReadBytes(ref offset, 512);
            reserved = pvd.ReadBytes(ref offset, 653);
            return true;
        }
    }
}
