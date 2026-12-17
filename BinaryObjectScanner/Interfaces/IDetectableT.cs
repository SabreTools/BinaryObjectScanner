using SabreTools.Wrappers;

namespace BinaryObjectScanner.Interfaces
{
    /// <summary>
    /// Mark a file type as being able to be detected
    /// </summary>
    public interface IDetectable<TWrapper> : IDetectable where TWrapper : IWrapper { }
}
