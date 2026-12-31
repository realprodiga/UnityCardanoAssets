# Cardano Game Development SDK for Unity — Documentation

Version 1.0.2 · Unity 2022.3 LTS or newer · WebGL
Source, issues and releases: https://github.com/realprodiga/UnityCardanoAssets
Funded by Cardano Project Catalyst, Fund 12.

---

## Contents

1. Overview
2. Requirements and external services
3. Installation
4. Project setup
5. Networks, API keys and test wallets
6. Components reference
7. Demo scenes
8. Editor tools
9. Building and testing WebGL
10. Security model
11. Adding your own API endpoints
12. Troubleshooting
13. Third-party components and licensing

---

## 1. Overview

A lightweight, dependency-light toolkit for adding Cardano to Unity WebGL games:

| Feature | What it does |
| --- | --- |
| **Blockfrost-compatible API and Koios integration** | Read account, address, asset and transaction data with plain `UnityWebRequest`, from Demeter's Blockfrost-compatible API (default) or any other Blockfrost-compatible host, or from Koios. Results show in the Inspector under `--- LOADED DATA ---`. |
| **Wallet connection (CIP-30)** | Connect a browser wallet (Eternl, Lace, Typhon, Yoroi, Vespr, ...) from a WebGL build and read its balance and assets. |
| **WebGL templates** | `CardanoBasic` (fixed-size page with a Connect Wallet panel) and `CardanoResponsive` (mobile-first, full-window). |
| **Gated Access** | Open or close in-game barriers depending on NFTs/tokens the player holds, with AND/OR/NOT rules, quantity ranges and metadata matching. |
| **Minting Tokens** | Mint a CIP-25 NFT or fungible token to the player from a game event, with optional fee sponsorship. |
| **Awarding Tokens** | Send existing tokens from a treasury wallet to the player from a game event, with optional fee sponsorship. |
| **Editor tools** | Project-settings checker, wallet-secret setup window, one-click demo scene builders and UI repair tools. |

All code lives in the `Prodiga.CardanoSDK` namespace (demo code in `Prodiga.CardanoSDK.Demo`, editor tools in `Prodiga.CardanoSDK.EditorTools`).

---

## 2. Requirements and external services

**Unity**
- Unity 2022.3 LTS or newer, with the **WebGL Build Support** module.
- Packages (installed automatically as dependencies; otherwise add them in Package Manager):
  - `com.unity.textmeshpro` (TextMeshPro, plus TMP Essential Resources)
  - `com.unity.ugui`
  - `com.unity.nuget.newtonsoft-json` (used by Gated Access metadata rules, Minting and Awarding)

**External services (please read)**
- **Demeter** (https://demeter.run, by TxPipe) is a third-party API service that serves the Blockfrost API. It requires an account and an API key. The free tier is limited to 5 requests per second; paid tiers are offered by Demeter, not by this asset. Demeter's own terms apply. `BlockfrostIntegration` uses it by default from v1.0.1.
- **Blockfrost** (https://blockfrost.io) is shutting down its hosted API: Preview closes on 2026-12-15, Preprod on 2026-12-30 and Mainnet on 2027-01-31, and it no longer accepts new accounts. Existing project IDs keep working with **Provider: Blockfrost Legacy** until their network closes (see 5.3).
- **Koios** (https://koios.rest) is a free, community-run public API. No key is needed in the Editor. Browsers only get answers from Koios's public tier on koios.rest itself, so **WebGL builds need a free Koios token** (see 6.2). Koios's terms and rate limits apply.
- **Mesh SDK bundle**: the Minting and Awarding features use `cardano-mint-sdk.bundle.js` (an unmodified build of the open-source MeshJS library). It is included in both WebGL templates. If you leave it out, the templates load a pinned, integrity-checked copy from the jsDelivr CDN instead (see 9.4).
- A **CIP-30 browser wallet** extension (or a mobile wallet's dApp browser) is needed to connect a player wallet.

Read-only features (Blockfrost-compatible/Koios integration, wallet display, Gated Access) do not use the Mesh bundle.

---

## 3. Installation

Choose **one** of these. Don't install both in the same project.

**With Package Manager (v1.0.2 or newer):** [Git](https://git-scm.com) must be installed on your computer. Open *Window > Package Manager*, click **+**, choose *Add package from git URL...* and paste:

```
https://github.com/realprodiga/UnityCardanoAssets.git?path=/CardanoSDK/Assets/CardanoSDK#v1.0.2
```

- `#v1.0.2` is the version. To update, add the package again with a newer version.
- The SDK appears under **Packages > Cardano Game Development SDK**, and its files are read-only. Where this document says `Assets/CardanoSDK/`, look there instead.
- Change settings such as the API key on the prefabs in **your scene**, not on the prefab files.
- To use the demo scenes, select the SDK in Package Manager and import **Demo Scenes** under *Samples*.

**From a file:** download the latest `CardanoSDK_v1.0.x.unitypackage` from https://github.com/realprodiga/UnityCardanoAssets/releases, then use *Assets > Import Package > Custom Package...*. Everything is imported under `Assets/CardanoSDK/`, where you can edit it.

**Switching to Package Manager from an earlier version:** close your scenes, delete the `Assets/CardanoSDK` folder, then add the package. Your scenes stay connected, but changes you made inside that folder are lost. Keep `Assets/_CardanoSDK_LocalSecrets` and `Assets/WebGLTemplates`.

The folder contains:

```
Assets/CardanoSDK/
  Demo/Scenes/        five demo scenes (see section 7)
  Demo/Scripts/       PlayerController (demo only)
  Documentation/      this file
  Icons/              copy / checkmark UI icons
  Materials/          the CheckpointZone pad's material
  Plugins/            .jslib browser bridges (wallet, minting, treasury, clipboard)
  Prefabs/            CardanoManager, Minter, Treasury, GatedGate, CheckpointZone, status panels
  Scripts/Core/       Blockfrost-compatible/Koios integration, wallet manager, shared types
  Scripts/GatedAccess/
  Scripts/Minting/
  Scripts/Awarding/
  Scripts/Editor/     editor tools (not included in builds)
  WebGLTemplates/     source copies of the two WebGL templates
  Third-Party Notices.txt
```

---

## 4. Project setup

On first import, the SDK checks your project once per Editor session and offers to fix anything missing. You can run the check at any time from **Tools > Cardano SDK > Check Project Settings**. It handles:

1. **TMP Essentials**: imports them if missing.
2. **WebGL compression**: sets *Player Settings > WebGL > Publishing Settings > Compression Format* to **Disabled**. This is required for some mobile wallets and iOS Safari, and for simple local servers.
3. **WebGL templates**: copies `CardanoBasic` and `CardanoResponsive` from the SDK's `WebGLTemplates` folder into `Assets/WebGLTemplates`. Unity only finds templates in that folder.
4. **Active template**: selects `CardanoResponsive`. You can change it under *Player Settings > WebGL > Resolution and Presentation*.

Also switch the build target to **WebGL** (*File > Build Settings > WebGL > Switch Platform*). Wallet connection, minting and awarding only run in WebGL builds. In the Editor, the Blockfrost-compatible (Demeter) and Koios fetches still work.

---

## 5. Networks, API keys and test wallets

### 5.1 Pick a network
Use the **preprod** testnet while developing. Test ADA is free and nothing on testnet has real value.

| Network | `BlockfrostIntegration` > Network | Demeter endpoint (Provider: Demeter) | Koios `BaseUrl` | Explorer |
| --- | --- | --- | --- | --- |
| Mainnet | `Mainnet` | `https://cardano-mainnet.blockfrost-m1.dmtr.host/api/v0` | `https://api.koios.rest/api/v1` | cardanoscan.io |
| Preprod | `Preprod` (default) | `https://cardano-preprod.blockfrost-m1.dmtr.host/api/v0` | `https://preprod.koios.rest/api/v1` | preprod.cardanoscan.io |
| Preview | `Preview` | `https://cardano-preview.blockfrost-m1.dmtr.host/api/v0` | `https://preview.koios.rest/api/v1` | preview.cardanoscan.io |

`BlockfrostIntegration` builds the endpoint from **Provider** and **Network**; its Inspector shows the endpoint it will call. Your player wallet, API key, `BlockfrostIntegration` > Network, Koios `BaseUrl` and wallet secrets must all use the **same** network. The `CardanoManager` prefab is set to **preprod** throughout.

### 5.2 Demeter API key
1. Create an account at https://demeter.run and add Blockfrost-compatible API access for the network you chose. Demeter's console calls this a "port". Copy its **API key**. If you had a Blockfrost account, the Blockfrost dashboard also links to Demeter's migration path.
2. Open the `CardanoManager` prefab (`Assets/CardanoSDK/Prefabs/CardanoManager.prefab`), select its **BlockfrostManager** child, and paste the key into **Api Key**. If you installed the SDK with Package Manager, do this on the `CardanoManager` in your scene instead, because the prefab file is read-only. The field is masked in the Inspector (tick *Show* to check it), and it starts out empty with a warning until you fill it in. Every demo scene uses this prefab.
3. Check **Network** (default `Preprod`) and leave **Provider** on `Demeter`. The help box at the top of the Inspector shows the resulting endpoint.
4. Do **not** commit or publish a project that contains your real key. Paste it locally, and clear it again before committing.

The key travels in the `dmtr-api-key` request header. Demeter allows browser requests from any origin, so WebGL builds can call it directly.

**Other Blockfrost-compatible hosts.** Set **Provider** to `Custom`, then enter **Custom Base Url** (including any `/api/v0` prefix) and **Custom Auth Header** (`project_id`, `dmtr-api-key`, ...). Leave the header empty if the key is already part of the URL.

### 5.3 Upgrading from v1.0.0 (Blockfrost)
- **Your settings carry over.** The old **Project Id** value moves into **Api Key** automatically. Scripts that read or write `BlockfrostIntegration.ProjectId` still compile; they get an obsolete warning pointing to `ApiKey`.
- **Provider now defaults to Demeter.** A Blockfrost project ID won't work there (the Inspector warns about this). Either paste a Demeter key, or set **Provider** to `Blockfrost Legacy` until Blockfrost closes your network (Preprod 2026-12-30, Mainnet 2027-01-31). With Blockfrost Legacy the network still comes from the project ID's prefix.
- **Network is now explicit.** Demeter keys don't say which network they belong to, so set **Network** to match your wallets (default `Preprod`).
- **Koios can take a token.** `KoiosIntegration` has a new optional **Api Token** field. Without it, Koios still works in the Editor but not in WebGL builds (6.2).
- **The prefab now defaults to preprod everywhere.** The `CardanoManager` prefab's Koios `BaseUrl` changed from mainnet to `https://preprod.koios.rest/api/v1`. If your game runs on mainnet, set both providers back to mainnet.
- **The minting/treasury bridges take the endpoint from C#.** `InitMintingWallet` and `InitTreasuryWallet` in the `.jslib` files now take the provider's base URL, header name and key instead of a Blockfrost project ID. This only matters if you call them yourself or replaced the bridges.
- The Mesh SDK bundle is unchanged.

### 5.4 Minting and treasury wallets (only for Minting / Awarding)
Minting and Awarding sign transactions with a game-owned wallet. Its 24-word recovery phrase is stored in a `MintingWalletSecret` asset.

1. Open **Tools > Cardano SDK > Wallet Setup**.
2. Pick the **Minting Wallet** or **Treasury Wallet** tab, enter the 24 words of a wallet you created **only for this purpose** (for example a new wallet in Eternl or Lace set to preprod), and set **Network** (`preprod` by default).
3. Click save. The asset is written to `Assets/_CardanoSDK_LocalSecrets/`, outside the SDK folder, so it is never exported with the SDK. Add that folder to your `.gitignore`.
4. Fund the wallet's address with test ADA from the Cardano faucet: https://docs.cardano.org/cardano-testnets/tools/faucet
5. For Awarding: send the tokens you want to give out to the treasury wallet.

The SDK does **not** ship with any wallet or key. Read section 10 before using a wallet that holds real value.

---

## 6. Components reference

### 6.1 BlockfrostIntegration
Fetches data from a Blockfrost-compatible API (Demeter by default) when enabled, and again whenever a wallet connects.

| Field | Description |
| --- | --- |
| Provider | `Demeter` (default), `Blockfrost Legacy` (blockfrost.io, shutting down) or `Custom`. |
| Network | `Mainnet`, `Preprod` (default) or `Preview`. Ignored by Blockfrost Legacy, which uses the project ID's prefix. |
| Api Key | Your Demeter API key (or Blockfrost project ID for Blockfrost Legacy). Masked in the Inspector. Never commit it. |
| Custom Base Url / Custom Auth Header | Only shown and used when Provider is `Custom` (5.2). |
| Stake Address To Fetch | `stake1...` / `stake_test1...` address for account info. Filled in by `CardanoWalletManager` when a wallet connects. |
| Address To Fetch | Payment address. Its ADA and assets appear in *Current Address*. |
| Asset Id To Fetch | Policy ID + asset name hex. |
| Tx Hash To Fetch | Transaction hash. |
| `--- LOADED DATA ---` | Results: `CurrentAccount`, `CurrentAddress` (with asset list), `CurrentAssetDetails`, `CurrentTransaction`. |

Event: `OnDataUpdated` is raised whenever `CurrentAddress` refreshes or clears.

Read-only properties for your own scripts: `BaseUrl` (endpoint root, no trailing slash), `AuthHeaderName`, `NetworkName` (`"preprod"` etc.) and `IsConfigured`. If the key is missing or rejected (HTTP 401/403), or a rate limit is hit (402/429), the component logs one clear console warning instead of failing silently.

### 6.2 KoiosIntegration
Same purpose and layout as `BlockfrostIntegration`. Set **Base Url** for your network (see 5.1).

| Field | Description |
| --- | --- |
| Base Url | Koios endpoint for your network (5.1). |
| Api Token | Optional in the Editor, **required in WebGL builds**. Koios's public tier only answers cross-origin browser requests from koios.rest itself; registered tiers are "not CORS restricted". Register the free tier by connecting a Cardano wallet at https://koios.rest (Profile page), generate a token, and paste it here. It is sent as `Authorization: Bearer <token>`, is masked in the Inspector, and is visible to players in a WebGL build, like any key. Never commit it. |

If a WebGL build has no token, the component logs one console warning when the browser blocks Koios. An invalid token gets HTTP 403, so leave the field empty rather than putting a placeholder in it.

### 6.3 CardanoWalletManager
Bridges the WebGL page and your wallet. Lives on the `CardanoManager` prefab. **The GameObject must be named `CardanoManager`**, because the template's Connect button calls `SendMessage("CardanoManager", "RequestConnection")`.

| Field / method | Description |
| --- | --- |
| Blockfrost Provider / Koios Provider | Providers that get the connected wallet's address and stake address. |
| Status Text | Optional TMP text for connection status. |
| `RequestConnection()` | Opens the wallet picker / connection prompt, or disconnects if already connected. |
| `Disconnect()` | Clears the connection and the providers' loaded data. |

### 6.4 WalletDisplay
Shows the connected wallet's ADA balance on a TMP text. Uses `BlockfrostIntegration` first and Koios as a fallback.

### 6.5 GatedAccessController and AccessCheckpoint (Gated Access)
Put `GatedAccessController` on a gate object (see `GatedGate.prefab`).

| Field | Description |
| --- | --- |
| Blockfrost Manager / Koios Manager | Data source for the player's holdings. |
| Advanced Mode | Off: check a single NFT/policy. On: use **Groups**. |
| Required Policy Id / Required Asset Name Hex | Simple rule. Leave the asset name empty to accept any asset under the policy. |
| Groups | Advanced rule: conditions inside a group are AND-ed, and the gate opens if ANY group passes (OR). Each condition can be **Invert**ed (NOT). |
| Barrier | Disabled while access is granted (wall, door, collider). |
| Locked / Unlocked Indicator | Optional objects shown in each state. |
| Requirement Description / Requirement Text | Optional text explaining what is needed, shown while locked. |
| Require Checkpoint Trigger | If on, the gate only updates when `PerformCheck()` is called, for example by an `AccessCheckpoint`. |

**Condition types** (`AssetCondition`): `AssetPresent` (leave `AssetNameHex` empty to match any asset under the policy), `QuantityThreshold` (min/max range), `MetadataMatch` (dot-path into the asset's on-chain metadata, e.g. `attributes.Hat`, exact match; needs a specific `AssetNameHex`).

**AccessCheckpoint**: put it on a trigger collider in front of the gate (see `CheckpointZone.prefab`). When the player enters or exits, or the wallet changes while the player is inside, it calls `Gate.PerformCheck()` and invokes `OnCheckPerformed`. The player is any collider tagged **Player** (the demo `PlayerController` tags itself).

### 6.6 MintingController (Minting Tokens)
Put it on a "minter" object (see `Minter.prefab`) and call `TriggerMint()` from a button or any UnityEvent.

| Field | Description |
| --- | --- |
| Blockfrost Manager | Required. Its provider settings and Api Key are also used by the minting wallet. |
| Wallet Secret | `MintingWalletSecret` asset (section 5.4). Its Network must match the Blockfrost Manager's Network; a mismatch is logged as a warning. |
| Token | `TokenType` (NFT/Fungible), `AssetName` (ASCII, at most 32 bytes), `EnforceUniqueness` (appends a number per mint), `Quantity`, CIP-25 metadata (`DisplayName`, `ImageUri` such as `ipfs://...`, `ImageMediaType`, `Description`, `Attributes`). |
| Policy | Minting policy settings. The policy is a single-signature native script owned by the minting wallet. (`ExpirySlot` is reserved and not used yet.) |
| Sponsorship | `AllowSponsorship`: the minting wallet pays the fee instead of the player if it would keep at least `MinimumRemainingLovelace` and the player's wallet passes `Conditions` (same rule engine as Gated Access). |
| Status Text / Tx Hash Field / Tx Hash Row | Optional UI. |
| On Mint Succeeded / On Mint Failed | Events carrying the tx hash or error message. |
| `OpenTransactionOnExplorer()` | Opens the last tx on Cardanoscan for the configured network. |

**Who pays:** by default the player pays the network fee (two signatures: the player's wallet and the minting wallet). With sponsorship the minting wallet signs and pays alone.

### 6.7 AwardingController (Awarding Tokens)
Sends **existing** tokens from a treasury wallet to the player. Put it on a "treasury" object (see `Treasury.prefab`) and call `TriggerAward()`.

| Field | Description |
| --- | --- |
| Treasury Wallet Secret | `MintingWalletSecret` asset of the treasury wallet. It can be the same asset as the minting wallet. |
| Token | `PolicyId`, `AssetNameHex`, `QuantityPerAward`, optional `DisplayName`. |
| Sponsorship, UI, events, explorer | Same as MintingController (`OnAwardSucceeded`, `OnAwardFailed`). |

### 6.8 CopyToClipboardButton
Copies a TMP text (for example a tx hash) to the real browser clipboard in WebGL, and flashes a checkmark icon.

---

## 7. Demo scenes

Open from `Assets/CardanoSDK/Demo/Scenes/`, or from `Assets/Samples/` if you imported them with Package Manager. Before running any of them, paste your Demeter API key into `CardanoManager` > BlockfrostManager > Api Key (5.2).

| Scene | Shows | Extra setup |
| --- | --- | --- |
| **IntegrationScriptDemo** | Blockfrost-compatible and Koios scripts. Enter addresses/hashes, press Play, and inspect `--- LOADED DATA ---`. Works in the Editor. | Its sample data is on **mainnet**, so its BlockfrostManager is set to `Mainnet`: use a mainnet Demeter key there, or switch Network and the sample data to preprod |
| **CardanoWebGL** | Wallet connection and balance display in a WebGL build. | Build for WebGL (section 9) |
| **GatedAccess** | Walk (WASD/arrows, Shift to run, Space to jump, mouse buttons to orbit/steer the camera) up to gates that open only if your wallet holds the configured NFT/policy. | Set each gate's Required Policy Id to an asset you hold on your network |
| **MintingTokens** | Press Mint to mint an NFT to your wallet, then copy or open the tx hash. | Minting wallet (5.4), funded |
| **AwardingTokens** | Press Award to receive tokens from the treasury. | Treasury wallet (5.4), funded and holding the token; set `Token.PolicyId` / `AssetNameHex` |

The Gated Access, Minting and Awarding scenes can be regenerated from scratch with the scene builders (section 8).

---

## 8. Editor tools

All are under **Tools > Cardano SDK**:

| Menu item | Purpose |
| --- | --- |
| Check Project Settings | Run the setup check in section 4. |
| Wallet Setup | Create or edit minting/treasury wallet secrets (5.4). It also checks that each wallet's network matches its BlockfrostManager's Network. |
| Build Gated Access / Minting / Awarding Demo Scene | Regenerate a demo scene with all objects wired up. |
| Extract Demo Prefabs | Re-create the prefabs in `Prefabs/` from the demo scenes. Not available when Package Manager installed the SDK. |
| Repair > Rebuild Wallet / Mint / Award Status Panel | Rebuild a status-panel UI if its layout gets broken. |

---

## 9. Building and testing WebGL

### 9.1 Build
*File > Build Settings > WebGL > Build*, then choose an output folder.

### 9.2 Serve locally
WebGL builds do not run from `file://`. Serve the build folder over HTTP, for example:
```
cd <build folder>
python -m http.server 8000
```
Open `http://localhost:8000` and click **Connect Wallet**.

### 9.3 Mobile wallets (HTTPS)
Mobile dApp browsers need HTTPS. Use a tunnel such as `ngrok http 8000` and open the `https://` URL inside your mobile wallet's dApp browser.

### 9.4 Mesh SDK bundle: CDN vs. local file
The templates first try `cardano-mint-sdk.bundle.js` next to `index.html`. If it is not there, they load a pinned copy from jsDelivr with Subresource Integrity, so the browser refuses any modified file. To host it yourself or work offline, download `cardano-mint-sdk.bundle.js` and `cardano-mint-sdk.bundle.LICENSES.txt` from the GitHub release into `Assets/WebGLTemplates/<template>/`.

---

## 10. Security model (please read)

- **Anything in a WebGL build is public.** The minting/treasury wallet's recovery phrase is compiled into the build and can be extracted by anyone using browser dev tools. Only use **dedicated wallets holding small, expendable amounts**, ideally on testnet. Never use your personal wallet.
- For production games with real value, move signing to a server you control. The signing step is isolated in the `.jslib` bridges (`InitMintingWallet` / `MintToken`, `InitTreasuryWallet` / `AwardToken`), so a server-relay signer can replace them without changing the controllers' public API.
- Keep `Assets/_CardanoSDK_LocalSecrets/` and your API key out of source control and published packages.
- An API key in a WebGL build is also visible to players. Use a separate key for each game, keep it on a plan whose limits you are comfortable with (the free tier caps requests instead of billing for them), watch its usage, and rotate it if it is abused.
- The player's own wallet is only accessed through the standard CIP-30 API. The player approves every signature in their wallet, and the SDK never sees their keys.

---

## 11. Adding your own API endpoints

`BlockfrostIntegration.cs` and `KoiosIntegration.cs` contain a commented **6-step framework** (`[FRAMEWORK STEP 1]` to `[FRAMEWORK STEP 6]`): data class, JSON mapper, Inspector variable, fetch coroutine, initialization and start call. A full walkthrough that adds "Latest Epoch" is in the GitHub README: https://github.com/realprodiga/UnityCardanoAssets#-how-to-extend-the-framework

---

## 12. Troubleshooting

| Symptom | Fix |
| --- | --- |
| Templates do not appear in Player Settings | Run *Tools > Cardano SDK > Check Project Settings* so they are copied to `Assets/WebGLTemplates`. |
| Connect Wallet does nothing / no wallet prompt | Install a CIP-30 wallet extension, or open the page in a mobile wallet's dApp browser. |
| Console: "BlockfrostManager: No Api Key set" | Paste your Demeter API key into the BlockfrostManager's Api Key (5.2). |
| HTTP 401 (Demeter) / 403 (Blockfrost) or "rejected the API key" | Wrong key, or a key for another network. Check Api Key, Provider and Network. Each Demeter key only works for the network it was created for. |
| Mint/award: "Provider rejected the API key (HTTP 401)" | Same cause. The minting/treasury wallet uses the BlockfrostManager's provider settings. |
| HTTP 402 / 429 | Request or daily limit reached on your plan (Demeter free tier: 5 requests per second). Wait, or upgrade the plan. |
| Blockfrost stopped responding | Blockfrost's hosted API has closed for that network (Preview 2026-12-15, Preprod 2026-12-30, Mainnet 2027-01-31). Switch Provider to Demeter (5.2, 5.3). |
| Koios works in the Editor but not in the WebGL build | Koios's public tier is CORS-restricted to koios.rest. Set KoiosIntegration's **Api Token** (free Koios tier, 6.2). |
| Koios HTTP 403 | The Api Token is invalid or expired. Generate a new one on the Koios Profile page, or clear the field. |
| Mint/award: "insufficient funds" | Fund the minting/treasury wallet (faucet on testnet), or turn sponsorship off so the player pays. |
| Mint/award: `CardanoMintSDK is undefined` | The Mesh bundle did not load. Check your network/CDN access, or put the bundle next to `index.html` (9.4). |
| Copy button does nothing in the Editor | Expected. It uses the browser clipboard in WebGL and `GUIUtility.systemCopyBuffer` elsewhere. |
| Build fails to load on a server | Make sure WebGL compression is **Disabled**, or configure your server for Brotli/Gzip. |

Support: open an issue at https://github.com/realprodiga/UnityCardanoAssets/issues

---

## 13. Third-party components and licensing

- The SDK's C# code, `.jslib` bridges, templates, prefabs and scenes are original work by the publisher.
- Unity packages used: TextMeshPro, uGUI, Newtonsoft Json (`com.unity.nuget.newtonsoft-json`).
- The Mesh SDK bundle in the WebGL templates contains open-source packages under Apache-2.0, MIT, ISC, BSD and MPL-2.0 licenses. See `Third-Party Notices.txt` and the full `cardano-mint-sdk.bundle.LICENSES.txt` published with it on GitHub.
- The SDK is open source (MIT License).
