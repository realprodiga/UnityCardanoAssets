using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;

namespace Prodiga.CardanoSDK
{
    // Who serves the Blockfrost-style REST API. Blockfrost's own hosted service is shutting down
    // (Preview 2026-12-15, Preprod 2026-12-30, Mainnet 2027-01-31); Demeter (TxPipe) serves the same
    // /api/v0 paths and response shapes, so everything below works unchanged against it.
    public enum BlockfrostApiProvider { Demeter, BlockfrostLegacy, Custom }

    public enum CardanoNetwork { Mainnet, Preprod, Preview }

    public class BlockfrostIntegration : MonoBehaviour
    {
        [Header("API Provider (Blockfrost-compatible)")]
        [Tooltip("Demeter: Demeter's Blockfrost-compatible API (default). Blockfrost Legacy: blockfrost.io, which closes Preview 2026-12-15, Preprod 2026-12-30, Mainnet 2027-01-31. Custom: any other Blockfrost-compatible endpoint, e.g. a self-hosted one.")]
        public BlockfrostApiProvider Provider = BlockfrostApiProvider.Demeter;
        [Tooltip("Must match the player's wallet and any wallet secrets. Blockfrost Legacy ignores this and uses the project ID's prefix instead.")]
        public CardanoNetwork Network = CardanoNetwork.Preprod;
        [Tooltip("Demeter API key (or a Blockfrost project ID for Blockfrost Legacy). Paste it locally and never commit or publish it. Anything in a WebGL build is visible to players, so use a key for this game only.")]
        [FormerlySerializedAs("ProjectId")]
        public string ApiKey;
        [Tooltip("Custom only: base URL including any path prefix, e.g. https://my-host.example/api/v0")]
        public string CustomBaseUrl;
        [Tooltip("Custom only: the header that carries Api Key (project_id, dmtr-api-key, ...). Leave empty if the key is already part of Custom Base Url.")]
        public string CustomAuthHeader = "project_id";
        public string StakeAddressToFetch;
        public string AddressToFetch;
        public string AssetIdToFetch;
        public string TxHashToFetch;
        // [FRAMEWORK STEP 1: Add public Data Class here]
        //[System.Serializable] public class Blockfrost____Data { public string ____;}
        [System.Serializable] public class BlockfrostAccountData { public string StakeAddress; public bool Active; public string ControlledAmount; }
        [System.Serializable] public class BlockfrostAddressData { public string Address; public string Type; public List<BlockfrostAssetAmount> Assets; }
        [System.Serializable] public class BlockfrostAssetDetails { public string AssetNameAscii; public string AssetNameHex; public string AssetId; public string Quantity; }
        [System.Serializable] public class BlockfrostTxData { public string Hash; public string Fees; public int BlockHeight; }
        // A single entry from an address's "amount" array -- either lovelace or a native token/NFT,
        // identified by Blockfrost's "unit" (policy ID + asset name hex, concatenated).
        [System.Serializable] public class BlockfrostAssetAmount { public string unit; public string quantity; }
        // [FRAMEWORK STEP 2: Add JSON Mapper here]
        //[System.Serializable] class Blockfrost____Raw { public string ____;}
        [System.Serializable] class BlockfrostAccountRaw { public string stake_address; public bool active; public string controlled_amount; }
        [System.Serializable] class BlockfrostAddressRaw { public string address; public string type; public List<BlockfrostAssetAmount> amount; }
        [System.Serializable] class BlockfrostAssetRaw { public string asset; public string asset_name; public string quantity; }
        [System.Serializable] class BlockfrostTxRaw { public string hash; public string fees; public int block_height; }
        [Header("--- LOADED DATA ---")]
        // [FRAMEWORK STEP 3: Add new public variables here]
        //public Blockfrost____Data Current____;
        public BlockfrostAccountData CurrentAccount;
        public BlockfrostAddressData CurrentAddress;
        public BlockfrostAssetDetails CurrentAssetDetails;
        public BlockfrostTxData CurrentTransaction;

        // Raised whenever CurrentAddress finishes refreshing (including being cleared on
        // disconnect), so listeners like GatedAccessController can react immediately instead of
        // waiting for their own next poll.
        public event System.Action OnDataUpdated;

        /// <summary>Old name of <see cref="ApiKey"/>, kept so v1.0.0 code still compiles.</summary>
        [System.Obsolete("Renamed to ApiKey in v1.0.1 (the key is now usually a Demeter API key).")]
        public string ProjectId { get => ApiKey; set => ApiKey = value; }

        // Blockfrost project IDs carry their network as a prefix ("preprod" + 32 characters).
        private static readonly Regex BlockfrostProjectIdPattern = new Regex("^(mainnet|preprod|preview)[A-Za-z0-9]{32}$");
        public static bool LooksLikeBlockfrostProjectId(string key) => !string.IsNullOrEmpty(key) && BlockfrostProjectIdPattern.IsMatch(key.Trim());

        /// <summary>"mainnet", "preprod" or "preview": the network this component queries.</summary>
        public string NetworkName
        {
            get
            {
                if (Provider == BlockfrostApiProvider.BlockfrostLegacy && LooksLikeBlockfrostProjectId(ApiKey))
                    return ApiKey.Trim().Substring(0, 7);
                return Network.ToString().ToLowerInvariant();
            }
        }

        /// <summary>API root without a trailing slash; endpoint paths such as "/addresses/{addr}" are appended to it.</summary>
        public string BaseUrl
        {
            get
            {
                switch (Provider)
                {
                    case BlockfrostApiProvider.BlockfrostLegacy: return $"https://cardano-{NetworkName}.blockfrost.io/api/v0";
                    case BlockfrostApiProvider.Custom: return (CustomBaseUrl ?? "").Trim().TrimEnd('/');
                    default: return $"https://cardano-{NetworkName}.blockfrost-m1.dmtr.host/api/v0";
                }
            }
        }

        /// <summary>Request header that carries ApiKey; empty when the key travels inside the URL (Custom only).</summary>
        public string AuthHeaderName
        {
            get
            {
                switch (Provider)
                {
                    case BlockfrostApiProvider.BlockfrostLegacy: return "project_id";
                    case BlockfrostApiProvider.Custom: return (CustomAuthHeader ?? "").Trim();
                    default: return "dmtr-api-key";
                }
            }
        }

        /// <summary>True once there is enough configuration to send requests.</summary>
        public bool IsConfigured =>
            Provider == BlockfrostApiProvider.Custom
                ? !string.IsNullOrWhiteSpace(CustomBaseUrl) && (string.IsNullOrEmpty(AuthHeaderName) || !string.IsNullOrWhiteSpace(ApiKey))
                : !string.IsNullOrWhiteSpace(ApiKey);

        private UnityWebRequest CreateRequest(string url)
        {
            UnityWebRequest request = UnityWebRequest.Get(url);
            string header = AuthHeaderName;
            if (!string.IsNullOrEmpty(header) && !string.IsNullOrWhiteSpace(ApiKey)) request.SetRequestHeader(header, ApiKey.Trim());
            return request;
        }

        // One console warning per problem per component, so a misconfigured key doesn't fail silently
        // (every fetch below just leaves its data empty on failure) and doesn't flood the console either.
        private readonly HashSet<string> _warned = new HashSet<string>();
        private void WarnOnce(string id, string message)
        {
            if (_warned.Add(id)) Debug.LogWarning($"[Cardano SDK] {name}: {message}");
        }
        private void WarnOnRequestError(UnityWebRequest request)
        {
            switch (request.responseCode)
            {
                case 401:
                case 403:
                    WarnOnce("auth", $"{BaseUrl} rejected the API key (HTTP {request.responseCode}). Check Api Key, Provider and Network: a key only works for the network it was created for.");
                    break;
                case 402:
                case 429:
                    WarnOnce("limit", $"{BaseUrl} answered HTTP {request.responseCode}: request or daily limit reached for this key.");
                    break;
            }
        }
        private bool CheckConfiguration()
        {
            if (!IsConfigured)
            {
                WarnOnce("config", Provider == BlockfrostApiProvider.Custom
                    ? "Custom provider needs Custom Base Url (and Api Key when Custom Auth Header is set). Nothing is fetched until then."
                    : "No Api Key set, so nothing is fetched. Paste your Demeter API key into Api Key (CardanoManager prefab > BlockfrostManager). See Documentation section 5.2.");
                return false;
            }
            if (Provider == BlockfrostApiProvider.Demeter && LooksLikeBlockfrostProjectId(ApiKey))
                WarnOnce("legacy-key", "Api Key looks like a Blockfrost project ID, but Provider is Demeter. Use a Demeter API key, or set Provider to Blockfrost Legacy until Blockfrost closes your network.");
            if (Provider == BlockfrostApiProvider.BlockfrostLegacy)
                WarnOnce("legacy", "Provider is Blockfrost Legacy. Blockfrost closes Preview 2026-12-15, Preprod 2026-12-30 and Mainnet 2027-01-31; switch to Demeter before then.");
            return true;
        }
        private string HexToAscii(string hexString)
        {
            if (string.IsNullOrEmpty(hexString)) return "";
            try
            {
                byte[] bytes = new byte[hexString.Length / 2];
                for (int i = 0; i < bytes.Length; i++)
                    bytes[i] = System.Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                return Encoding.UTF8.GetString(bytes);
            }
            catch { return "Invalid Hex"; }
        }
        // [FRAMEWORK STEP 4: Implement new Coroutines here]
        /*
        private IEnumerator Fetch____()
        {
            if (string.IsNullOrEmpty(____ToFetch)) yield break;
            string url = $"{BaseUrl}/____";
            UnityWebRequest request = CreateRequest(url);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                var info = JsonUtility.FromJson<Blockfrost____Raw>(request.downloadHandler.text);
                Current____.____ = info.address;
                Current____.Type = info.type;
            }
        }
        */
        private IEnumerator FetchAccount()
        {
            if (string.IsNullOrEmpty(StakeAddressToFetch)) yield break;
            string url = $"{BaseUrl}/accounts/{StakeAddressToFetch}";
            UnityWebRequest request = CreateRequest(url);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                var info = JsonUtility.FromJson<BlockfrostAccountRaw>(request.downloadHandler.text);
                CurrentAccount.StakeAddress = info.stake_address;
                CurrentAccount.Active = info.active;
                CurrentAccount.ControlledAmount = info.controlled_amount;
            }
            else WarnOnRequestError(request);
        }
        private IEnumerator FetchAddress()
        {
            if (string.IsNullOrEmpty(AddressToFetch)) yield break;
            string url = $"{BaseUrl}/addresses/{AddressToFetch}";
            UnityWebRequest request = CreateRequest(url);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                var info = JsonUtility.FromJson<BlockfrostAddressRaw>(request.downloadHandler.text);
                CurrentAddress.Address = info.address;
                CurrentAddress.Type = info.type;
                // Capture the full asset list so HasAsset() can check it.
                CurrentAddress.Assets = info.amount != null ? info.amount : new List<BlockfrostAssetAmount>();
                OnDataUpdated?.Invoke();
            }
            else WarnOnRequestError(request);
        }
        private IEnumerator FetchAssetDetails()
        {
            if (string.IsNullOrEmpty(AssetIdToFetch)) yield break;
            string url = $"{BaseUrl}/assets/{AssetIdToFetch}";
            UnityWebRequest request = CreateRequest(url);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                var info = JsonUtility.FromJson<BlockfrostAssetRaw>(request.downloadHandler.text);
                CurrentAssetDetails.AssetId = info.asset;
                CurrentAssetDetails.AssetNameHex = info.asset_name;
                CurrentAssetDetails.AssetNameAscii = HexToAscii(info.asset_name);
                CurrentAssetDetails.Quantity = info.quantity;
            }
            else WarnOnRequestError(request);
        }
        private IEnumerator FetchTransaction()
        {
            if (string.IsNullOrEmpty(TxHashToFetch)) yield break;
            string url = $"{BaseUrl}/txs/{TxHashToFetch}";
            UnityWebRequest request = CreateRequest(url);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                var info = JsonUtility.FromJson<BlockfrostTxRaw>(request.downloadHandler.text);
                CurrentTransaction.Hash = info.hash;
                CurrentTransaction.Fees = info.fees;
                CurrentTransaction.BlockHeight = info.block_height;
            }
            else WarnOnRequestError(request);
        }
        private void OnEnable()
        {
            // [FRAMEWORK STEP 5: Initialize new data classes here]
            //Current____ = new Blockfrost____Data();
            CurrentAccount = new BlockfrostAccountData();
            CurrentAddress = new BlockfrostAddressData();
            CurrentAssetDetails = new BlockfrostAssetDetails();
            CurrentTransaction = new BlockfrostTxData();

            RefreshData();
        }
        public void RefreshData()
        {
            if (!CheckConfiguration()) return;

            StopAllCoroutines();

            // [FRAMEWORK STEP 6: Start new Coroutines here]
            //StartCoroutine(Fetch____())
            StartCoroutine(FetchAccount());
            StartCoroutine(FetchAddress());
            StartCoroutine(FetchAssetDetails());
            StartCoroutine(FetchTransaction());
        }
        public void ClearData()
        {
            StopAllCoroutines();
            CurrentAccount = new BlockfrostAccountData();
            CurrentAddress = new BlockfrostAddressData();
            CurrentAssetDetails = new BlockfrostAssetDetails();
            CurrentTransaction = new BlockfrostTxData();

            StakeAddressToFetch = "";
            AddressToFetch = "";
            AssetIdToFetch = "";
            TxHashToFetch = "";

            OnDataUpdated?.Invoke();
        }

        // Returns true if the connected address currently holds at least `minQuantity` of the given asset.
        // `assetId` must be in Blockfrost's "unit" format: the 56-character policy ID hex followed
        // directly by the asset name hex, with no separator (e.g. policyId + assetNameHex).
        public bool HasAsset(string assetId, long minQuantity = 1)
        {
            if (CurrentAddress == null || CurrentAddress.Assets == null || string.IsNullOrEmpty(assetId)) return false;

            foreach (var asset in CurrentAddress.Assets)
            {
                if (asset.unit == assetId)
                {
                    return long.TryParse(asset.quantity, out long qty) && qty >= minQuantity;
                }
            }
            return false;
        }

        // Returns true if the address holds ANY asset under the given policy, regardless of asset name/quantity > 0.
        public bool HasAnyAssetUnderPolicy(string policyId)
        {
            if (CurrentAddress == null || CurrentAddress.Assets == null || string.IsNullOrEmpty(policyId) || policyId.Length != 56) return false;

            foreach (var asset in CurrentAddress.Assets)
            {
                if (asset.unit != null && asset.unit.Length >= 56 && asset.unit.Substring(0, 56) == policyId)
                {
                    if (long.TryParse(asset.quantity, out long qty) && qty > 0) return true;
                }
            }
            return false;
        }

        // Returns the held quantity for a specific asset (assetNameHex provided), or the summed
        // quantity across every asset under the policy if assetNameHex is left empty.
        public long GetAssetQuantity(string policyId, string assetNameHex)
        {
            if (CurrentAddress == null || CurrentAddress.Assets == null || string.IsNullOrEmpty(policyId) || policyId.Length != 56) return 0;

            long total = 0;
            foreach (var asset in CurrentAddress.Assets)
            {
                if (asset.unit == null || asset.unit.Length < 56 || asset.unit.Substring(0, 56) != policyId) continue;
                string nameHex = asset.unit.Substring(56);
                if (!string.IsNullOrEmpty(assetNameHex) && nameHex != assetNameHex) continue;
                if (long.TryParse(asset.quantity, out long qty)) total += qty;
            }
            return total;
        }

        // Fetches the full asset JSON (including "onchain_metadata") for a specific asset and hands the
        // raw response text back via onComplete (null on failure). The metadata's shape is arbitrary and
        // collection-defined, so it's intentionally NOT parsed with JsonUtility here -- see AssetCondition/
        // GatedAccessController, which use Newtonsoft Json.Net to read it with a dot-path lookup.
        // `assetId` must be in Blockfrost's "unit" format: policyId + assetNameHex concatenated.
        public IEnumerator FetchAssetMetadataRaw(string assetId, System.Action<string> onComplete)
        {
            if (string.IsNullOrEmpty(assetId))
            {
                onComplete?.Invoke(null);
                yield break;
            }

            string url = $"{BaseUrl}/assets/{assetId}";
            UnityWebRequest request = CreateRequest(url);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                onComplete?.Invoke(request.downloadHandler.text);
            }
            else
            {
                Debug.LogWarning($"[Cardano SDK] Failed to fetch metadata for asset '{assetId}': {request.error}");
                WarnOnRequestError(request);
                onComplete?.Invoke(null);
            }
        }
    }
}
