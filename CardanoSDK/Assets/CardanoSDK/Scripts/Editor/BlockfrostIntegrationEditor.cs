using UnityEditor;
using UnityEngine;

namespace Prodiga.CardanoSDK.EditorTools
{
    /// <summary>
    /// Inspector for BlockfrostIntegration: masks the API key (so it doesn't end up in screenshots or
    /// screen recordings), hides the Custom-only fields unless Provider is Custom, and shows the
    /// endpoint the component will actually call, plus a warning while the key is still missing.
    /// </summary>
    [CustomEditor(typeof(BlockfrostIntegration)), CanEditMultipleObjects]
    public class BlockfrostIntegrationEditor : Editor
    {
        private static bool _revealKey = false;

        public override void OnInspectorGUI()
        {
            var integration = (BlockfrostIntegration)target;
            DrawStatus(integration);

            serializedObject.Update();
            bool isCustom = integration.Provider == BlockfrostApiProvider.Custom;

            SerializedProperty prop = serializedObject.GetIterator();
            bool enterChildren = true;
            while (prop.NextVisible(enterChildren))
            {
                enterChildren = false;
                switch (prop.propertyPath)
                {
                    case "m_Script":
                        using (new EditorGUI.DisabledScope(true)) EditorGUILayout.PropertyField(prop);
                        break;
                    case nameof(BlockfrostIntegration.ApiKey):
                        DrawSecretField(prop);
                        break;
                    case nameof(BlockfrostIntegration.CustomBaseUrl):
                    case nameof(BlockfrostIntegration.CustomAuthHeader):
                        if (isCustom) EditorGUILayout.PropertyField(prop, true);
                        break;
                    default:
                        EditorGUILayout.PropertyField(prop, true);
                        break;
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        // Masked text field with a Show toggle; also used for KoiosIntegration's Api Token.
        internal static void DrawSecretField(SerializedProperty prop)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUI.showMixedValue = prop.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            var label = new GUIContent(prop.displayName, prop.tooltip);
            string value = _revealKey
                ? EditorGUILayout.TextField(label, prop.stringValue)
                : EditorGUILayout.PasswordField(label, prop.stringValue);
            if (EditorGUI.EndChangeCheck()) prop.stringValue = value.Trim();
            EditorGUI.showMixedValue = false;
            _revealKey = GUILayout.Toggle(_revealKey, "Show", GUILayout.Width(50));
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawStatus(BlockfrostIntegration integration)
        {
            string header = integration.AuthHeaderName;
            EditorGUILayout.HelpBox(
                $"Endpoint: {(string.IsNullOrEmpty(integration.BaseUrl) ? "(not set)" : integration.BaseUrl)}\n" +
                $"Key header: {(string.IsNullOrEmpty(header) ? "none (key in URL)" : header)}    Network: {integration.NetworkName}",
                MessageType.None);

            if (!integration.IsConfigured)
            {
                EditorGUILayout.HelpBox(integration.Provider == BlockfrostApiProvider.Custom
                    ? "Set Custom Base Url (and Api Key if Custom Auth Header is set)."
                    : "Api Key is empty. Paste your Demeter API key below (create one at https://demeter.run for the network above). " +
                      "Keep it local: don't commit or publish a project with the key in it. See Documentation section 5.2.",
                    MessageType.Warning);
            }
            else if (integration.Provider == BlockfrostApiProvider.Demeter && BlockfrostIntegration.LooksLikeBlockfrostProjectId(integration.ApiKey))
            {
                EditorGUILayout.HelpBox("This key looks like a Blockfrost project ID, which Demeter won't accept. Use a Demeter API key, " +
                    "or set Provider to Blockfrost Legacy until Blockfrost closes your network.", MessageType.Warning);
            }

            if (integration.Provider == BlockfrostApiProvider.BlockfrostLegacy)
            {
                EditorGUILayout.HelpBox("Blockfrost's hosted API is shutting down: Preview 2026-12-15, Preprod 2026-12-30, Mainnet 2027-01-31. " +
                    "Switch Provider to Demeter before then.", MessageType.Warning);
            }
        }
    }
}
