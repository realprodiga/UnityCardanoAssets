using UnityEditor.PackageManager;

namespace Prodiga.CardanoSDK.EditorTools
{
    /// <summary>
    /// Where the SDK's own files are: "Assets/CardanoSDK" when it was imported from a .unitypackage,
    /// or "Packages/com.prodiga.cardano-sdk" when it was added through Package Manager.
    /// </summary>
    public static class CardanoSDKPaths
    {
        private static readonly PackageInfo Package = PackageInfo.FindForAssembly(typeof(CardanoSDKPaths).Assembly);

        /// <summary>True when Package Manager installed the SDK. Its files are read-only then.</summary>
        public static bool IsPackage => Package != null;

        public static string Root => IsPackage ? Package.assetPath : "Assets/CardanoSDK";
        public static string CopyIcon => Root + "/Icons/copy-icon.png";
        public static string CheckmarkIcon => Root + "/Icons/checkmark-icon.png";
        public static string WebGLTemplates => Root + "/WebGLTemplates";
    }
}
