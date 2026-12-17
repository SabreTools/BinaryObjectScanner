using BinaryObjectScanner.Interfaces;
using SabreTools.Wrappers;

#pragma warning disable IDE0290 // Use primary constructor
namespace BinaryObjectScanner.FileType
{
    /// <summary>
    /// Base class for all standard detectable types with a wrapper
    /// </summary>
    public abstract class DetectableBase<TWrapper> : DetectableBase, IDetectable<TWrapper> where TWrapper : IWrapper
    {
        #region Protected Instance Variables

        /// <summary>
        /// Wrapper representing the detectable
        /// </summary>
        protected readonly TWrapper _wrapper;

        #endregion

        #region Constructors

        public DetectableBase(TWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        #endregion
    }
}
