using System;
using System.Collections.Generic;
using System.Reflection;
using BinaryObjectScanner.Interfaces;
using SabreTools.Wrappers;

namespace BinaryObjectScanner.Data
{
    internal static class StaticChecks
    {
        #region Public Collections

        /// <summary>
        /// Cache for all IContentCheck types
        /// </summary>
        public static IContentCheck[] ContentCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IContentCheck>();
                return field;
            }
        }

        /// <summary>
        /// Cache for all IDiskImageCheck<ISO9660> types
        /// </summary>
        public static IDiskImageCheck<ISO9660>[] ISO9660CheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IDiskImageCheck<ISO9660>>();
                return field;
            }
        }

        /// <summary>
        /// Cache for all IExecutableCheck<LinearExecutable> types
        /// </summary>
        public static IExecutableCheck<LinearExecutable>[] LinearExecutableCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IExecutableCheck<LinearExecutable>>();
                return field;
            }
        }

        /// <summary>
        /// Cache for all IExecutableCheck<MSDOS> types
        /// </summary>
        public static IExecutableCheck<MSDOS>[] MSDOSExecutableCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IExecutableCheck<MSDOS>>();
                return field;
            }
        }

        /// <summary>
        /// Cache for all IExecutableCheck<NewExecutable> types
        /// </summary>
        public static IExecutableCheck<NewExecutable>[] NewExecutableCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IExecutableCheck<NewExecutable>>();
                return field;
            }
        }

        /// <summary>
        /// Cache for all IPathCheck types
        /// </summary>
        public static IPathCheck[] PathCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IPathCheck>();
                return field;
            }
        }

        /// <summary>
        /// Cache for all IExecutableCheck<PortableExecutable> types
        /// </summary>
        public static IExecutableCheck<PortableExecutable>[] PortableExecutableCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IExecutableCheck<PortableExecutable>>();
                return field;
            }

            private set;
        }

        /// <summary>
        /// Cache for all IDiskImageCheck<UDF> types
        /// </summary>
        public static IDiskImageCheck<UDF>[] UDFCheckClasses
        {
            get
            {
                field ??= InitCheckClasses<IDiskImageCheck<UDF>>();
                return field;
            }
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Initialize all implementations of a type
        /// </summary>
        private static TInterface[] InitCheckClasses<TInterface>()
            => InitCheckClasses<TInterface>(Assembly.GetExecutingAssembly());

        /// <summary>
        /// Initialize all implementations of a type
        /// </summary>
        private static TInterface[] InitCheckClasses<TInterface>(Assembly assembly)
        {
            // Get information from the type param
            string? interfaceName = typeof(TInterface).FullName;
            if (interfaceName is null)
                return [];

            // If not all types can be loaded, use the ones that could be
            Type?[] assemblyTypes;
            try
            {
                assemblyTypes = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException rtle)
            {
                assemblyTypes = rtle.Types ?? [];
            }

            // If no assembly types are found
            if (assemblyTypes.Length == 0)
                return [];

            // Loop through all types
            List<TInterface> classTypes = [];
            foreach (Type? type in assemblyTypes)
            {
                // Skip invalid types
                if (type is null)
                    continue;

                // If the type isn't a class
                if (!type.IsClass)
                    continue;

                // If the type isn't a class or doesn't implement the interface
                var interfaces = Array.ConvertAll(type.GetInterfaces(), i => i.FullName);
                if (!Array.Exists(interfaces, i => i == interfaceName))
                    continue;

                // Try to create a concrete instance of the type
                var instance = (TInterface?)Activator.CreateInstance(type);
                if (instance is not null)
                    classTypes.Add(instance);
            }

            return [.. classTypes];
        }

        #endregion
    }
}
