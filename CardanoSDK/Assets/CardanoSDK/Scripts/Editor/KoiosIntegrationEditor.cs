using UnityEditor;

namespace Prodiga.CardanoSDK.EditorTools
{
    /// <summary>
    /// Inspector for KoiosIntegration: masks the API token and explains when a WebGL build needs one
    /// (Koios's public tier only answers cross-origin browser requests from koios.rest itself).
    /// </summary>
    [CustomEditor(typeof(KoiosIntegration)), CanEditMultipleObjects]
    public class KoiosIntegrationEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var koios = (KoiosIntegration)target;
            if (string.IsNullOrWhiteSpace(koios.ApiToken) && EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL)
            {
                EditorGUILayout.HelpBox("No Api Token: Koios works in the Editor, but browsers block its public tier on any site other than koios.rest. " +
                    "For WebGL builds, register the free tier (connect a wallet at koios.rest > Profile) and paste the token below. " +
                    "Keep it local: don't commit or publish it. See Documentation section 6.2.", MessageType.Info);
            }

            serializedObject.Update();
            SerializedProperty prop = serializedObject.GetIterator();
            bool enterChildren = true;
            while (prop.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (prop.propertyPath == "m_Script")
                {
                    using (new EditorGUI.DisabledScope(true)) EditorGUILayout.PropertyField(prop);
                }
                else if (prop.propertyPath == nameof(KoiosIntegration.ApiToken))
                {
                    BlockfrostIntegrationEditor.DrawSecretField(prop);
                }
                else
                {
                    EditorGUILayout.PropertyField(prop, true);
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
