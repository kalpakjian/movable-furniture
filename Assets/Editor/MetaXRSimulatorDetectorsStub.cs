#if UNITY_EDITOR
namespace Meta.XR.Simulator.Editor
{
    // 如果編譯抱怨「IXRSimInstallationDetector already exists」
    // 就把這個 interface 區塊整個刪掉，只留下面兩個 class 即可。
    internal interface IXRSimInstallationDetector
    {
        bool IsInstalled();
        string GetOpenXRRuntimeDirectory();
    }

    internal class WindowsXRSimInstallationDetector : IXRSimInstallationDetector
    {
        public bool IsInstalled()
        {
            // 先一律當作沒有安裝 Meta XR Simulator
            return false;
        }

        public string GetOpenXRRuntimeDirectory()
        {
            // 不提供路徑，讓上層邏輯自己處理 null
            return null;
        }
    }

    internal class MacOSXRSimInstallationDetector : IXRSimInstallationDetector
    {
        public bool IsInstalled()
        {
            return false;
        }

        public string GetOpenXRRuntimeDirectory()
        {
            return null;
        }
    }
}
#endif
