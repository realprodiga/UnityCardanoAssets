# Milestone Tracking

**Project:** Cardano Game Development SDK for Unity (Project Catalyst Fund 12)
**Repository:** [UnityCardanoAssets](https://github.com/realprodiga/UnityCardanoAssets)
**Last updated:** 2026-12-10

| Milestone | Status |
| :--- | :---: |
| 1. Cardano Integration Scripts | ✅ **COMPLETE** (approved) |
| 2. Unity WebGL Templates | ✅ **COMPLETE** (approved) |
| 3. Unity Sample dApps | ✅ **COMPLETE** (approved, signed off 2026-11-05) |
| 4. Asset Store Publication | ✅ **COMPLETE** (approved under the GitHub contingency, signed off 2026-12-10). Unity didn't approve the Asset Store package (2026-11-24; Web3 content is limited to Verified Solutions) |
| Final: Closeout | 🟡 Submitted 2026-10-31, under review |

---

## 🏁 Milestone 1: Cardano Integration Scripts
**Status:** **COMPLETE**

| Component / Criteria | Status | Evidence |
| :--- | :---: | :--- |
| **📦 BLOCKFROST INTEGRATION SCRIPT** | **PASS** | |
| **1. Script Files** | **PASS** | [📄 BlockfrostIntegration.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Core/BlockfrostIntegration.cs) |
| &nbsp;&nbsp; 🔹 *API Method: Accounts* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Blockfrost_Account.png) |
| &nbsp;&nbsp; 🔹 *API Method: Addresses* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Blockfrost_Address.png) |
| &nbsp;&nbsp; 🔹 *API Method: Assets* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Blockfrost_Asset.png) |
| &nbsp;&nbsp; 🔹 *API Method: Transactions* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Blockfrost_Tx.png) |
| &nbsp;&nbsp; 🔧 *Framework for new endpoints* | ✅ | [🎬 Video (TimeStamp 1:25)](http://youtube.com/watch?v=xjHhKLWU6Zo&t=85) |
| **2. Trackable Spreadsheet** | **PASS** | [📊 Link to this Document](MILESTONE_TRACKING.md) |
| **3. Demonstration Video** | **PASS** | [🎬 Video (TimeStamp 0:00)](https://www.youtube.com/watch?v=xjHhKLWU6Zo) |
| | | |
| **📦 KOIOS INTEGRATION SCRIPT** | **PASS** | |
| **1. Script Files** | **PASS** | [📄 KoiosIntegration.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Core/KoiosIntegration.cs) |
| &nbsp;&nbsp; 🔹 *API Method: Stake Account* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Koios_Account.png) |
| &nbsp;&nbsp; 🔹 *API Method: Address* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Koios_Address.png) |
| &nbsp;&nbsp; 🔹 *API Method: Asset* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Koios_Asset.png) |
| &nbsp;&nbsp; 🔹 *API Method: Transactions* | ✅ | [🖼️ Screenshot](Documentation/Images/M1_Koios_Tx.png) |
| &nbsp;&nbsp; 🔧 *Framework for new endpoints* | ✅ | [🎬 Video (TimeStamp 3:00)](http://youtube.com/watch?v=xjHhKLWU6Zo&t=180) |
| **2. Trackable Spreadsheet** | **PASS** | [📊 Link to this Document](MILESTONE_TRACKING.md) |
| **3. Demonstration Video** | **PASS** | [🎬 Video (TimeStamp 1:40)](https://www.youtube.com/watch?v=xjHhKLWU6Zo&t=160) |

---

## 🏁 Milestone 2: Unity WebGL Templates
**Status:** **COMPLETE** (approved)

| Component / Criteria | Status | Evidence |
| :--- | :---: | :--- |
| **📦 "CARDANO BASIC" TEMPLATE** | **PASS** | |
| **1. WebGL Template Files** | **PASS** | [📁 CardanoBasic](CardanoSDK/Assets/CardanoSDK/WebGLTemplates/CardanoBasic) |
| &nbsp;&nbsp; 🔹 HTML page with Unity Player | ✅ | [📄 index.html](CardanoSDK/Assets/CardanoSDK/WebGLTemplates/CardanoBasic/index.html) · [🖼️ Screenshot](Documentation/Images/M2_CardanoBasic_Disconnected.png) |
| &nbsp;&nbsp; 🔹 Wallet Connect Button | ✅ | [📄 CardanoWebGLInterop.jslib](CardanoSDK/Assets/CardanoSDK/Plugins/CardanoWebGLInterop.jslib) · [🖼️ Screenshot](Documentation/Images/M2_CardanoBasic_WalletPopup.png) |
| &nbsp;&nbsp; 🔹 Displays Wallet Balance | ✅ | [📄 WalletDisplay.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Core/WalletDisplay.cs) · [🖼️ Screenshot](Documentation/Images/M2_CardanoBasic_Connected.png) |
| &nbsp;&nbsp; 🔗 Live Demo | ✅ | [🌐 realprodiga.github.io/.../CardanoBasic](https://realprodiga.github.io/UnityCardanoAssets/CardanoBasic/) |
| | | |
| **📦 "CARDANO RESPONSIVE" TEMPLATE** | **PASS** | |
| **1. WebGL Template Files** | **PASS** | [📁 CardanoResponsive](CardanoSDK/Assets/CardanoSDK/WebGLTemplates/CardanoResponsive) |
| &nbsp;&nbsp; 🔹 Mobile-first HTML/CSS/JS | ✅ | [📄 style.css](CardanoSDK/Assets/CardanoSDK/WebGLTemplates/CardanoResponsive/style.css) · [🖼️ Screenshot](Documentation/Images/M2_CardanoResponsive_Mobile.png) |
| &nbsp;&nbsp; 🔹 Adapts to screen sizes | ✅ | [📄 script.js](CardanoSDK/Assets/CardanoSDK/WebGLTemplates/CardanoResponsive/script.js) · [🖼️ Desktop](Documentation/Images/M2_CardanoResponsive_Desktop.png) · [Tablet](Documentation/Images/M2_CardanoResponsive_Tablet.png) · [Mobile](Documentation/Images/M2_CardanoResponsive_Mobile.png) |
| &nbsp;&nbsp; 🔹 Displays Wallet Balance | ✅ | [📄 WalletDisplay.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Core/WalletDisplay.cs) · [🖼️ Screenshot](Documentation/Images/M2_CardanoResponsive_Connected.png) |
| &nbsp;&nbsp; 🔗 Live Demo | ✅ | [🌐 realprodiga.github.io/.../CardanoResponsive](https://realprodiga.github.io/UnityCardanoAssets/CardanoResponsive/) |

---

## 🏁 Milestone 3: Unity Sample dApps
**Status:** **COMPLETE** (approved, signed off 2026-11-05). Demonstration + tutorial video: [https://youtu.be/HfDrD3IEzA0](https://youtu.be/HfDrD3IEzA0). Playable preprod builds are live on the linked pages (2026-11-01).

| Component / Criteria | Status | Evidence |
| :--- | :---: | :--- |
| **📦 "GATED ACCESS" DAPP** | **PASS** | |
| **1. Unity Scene & Prefabs** | ✅ | [🎬 GatedAccess.unity](CardanoSDK/Assets/CardanoSDK/Demo/Scenes/GatedAccess.unity) · [GatedGate.prefab](CardanoSDK/Assets/CardanoSDK/Prefabs/GatedGate.prefab) · [CheckpointZone.prefab](CardanoSDK/Assets/CardanoSDK/Prefabs/CheckpointZone.prefab) |
| &nbsp;&nbsp; 🔹 Virtual barriers check for NFT | ✅ | [📄 GatedAccessController.cs](CardanoSDK/Assets/CardanoSDK/Scripts/GatedAccess/GatedAccessController.cs) · [📄 AccessCheckpoint.cs](CardanoSDK/Assets/CardanoSDK/Scripts/GatedAccess/AccessCheckpoint.cs) |
| &nbsp;&nbsp; 🔹 Tutorial included | ✅ | [📘 Documentation §6.5, §7](CardanoSDK/Assets/CardanoSDK/Documentation/CardanoSDK_Documentation.md) · [🎬 Tutorial video](https://youtu.be/HfDrD3IEzA0?t=170) |
| &nbsp;&nbsp; 🔹 Video: dApp functionality | ✅ | [🎬 Demo video](https://youtu.be/HfDrD3IEzA0?t=20) (recorded on mainnet) |
| &nbsp;&nbsp; 🔹 Playable version | ✅ | [🎮 GatedAccess](https://realprodiga.github.io/UnityCardanoAssets/GatedAccess/) (preprod testnet: CIP-30 wallet on Preprod + free tADA; live 2026-11-01) |
| | | |
| **📦 "AWARDING TOKENS" DAPP** | **PASS** | |
| **1. Unity Scene & Prefabs** | ✅ | [🎬 AwardingTokens.unity](CardanoSDK/Assets/CardanoSDK/Demo/Scenes/AwardingTokens.unity) · [Treasury.prefab](CardanoSDK/Assets/CardanoSDK/Prefabs/Treasury.prefab) · [AwardStatusPanel.prefab](CardanoSDK/Assets/CardanoSDK/Prefabs/AwardStatusPanel.prefab) |
| &nbsp;&nbsp; 🔹 Trigger event receives tokens | ✅ | [📄 AwardingController.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Awarding/AwardingController.cs) |
| &nbsp;&nbsp; 🔹 Tutorial included | ✅ | [📘 Documentation §6.7, §7](CardanoSDK/Assets/CardanoSDK/Documentation/CardanoSDK_Documentation.md) · [🎬 Tutorial video](https://youtu.be/HfDrD3IEzA0?t=290) |
| &nbsp;&nbsp; 🔹 Video: dApp functionality | ✅ | [🎬 Demo video](https://youtu.be/HfDrD3IEzA0?t=50) (recorded on mainnet) |
| &nbsp;&nbsp; 🔹 Playable version | ✅ | [🎮 AwardingTokens](https://realprodiga.github.io/UnityCardanoAssets/AwardingTokens/) (preprod testnet: CIP-30 wallet on Preprod + free tADA; live 2026-11-01) |
| | | |
| **📦 "MINTING TOKENS" DAPP** | **PASS** | |
| **1. Unity Scene & Prefabs** | ✅ | [🎬 MintingTokens.unity](CardanoSDK/Assets/CardanoSDK/Demo/Scenes/MintingTokens.unity) · [Minter.prefab](CardanoSDK/Assets/CardanoSDK/Prefabs/Minter.prefab) · [MintStatusPanel.prefab](CardanoSDK/Assets/CardanoSDK/Prefabs/MintStatusPanel.prefab) |
| &nbsp;&nbsp; 🔹 Option to mint NFT/Token | ✅ | [📄 MintingController.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Minting/MintingController.cs) · [📄 MintConfigTypes.cs](CardanoSDK/Assets/CardanoSDK/Scripts/Minting/MintConfigTypes.cs) |
| &nbsp;&nbsp; 🔹 Tutorial included | ✅ | [📘 Documentation §6.6, §7](CardanoSDK/Assets/CardanoSDK/Documentation/CardanoSDK_Documentation.md) · [🎬 Tutorial video](https://youtu.be/HfDrD3IEzA0?t=340) |
| &nbsp;&nbsp; 🔹 Video: dApp functionality | ✅ | [🎬 Demo video](https://youtu.be/HfDrD3IEzA0?t=80) (recorded on mainnet) |
| &nbsp;&nbsp; 🔹 Playable version | ✅ | [🎮 MintingTokens](https://realprodiga.github.io/UnityCardanoAssets/MintingTokens/) (preprod testnet: CIP-30 wallet on Preprod + free tADA; live 2026-11-01) |

---

## 🏁 Milestone 4: Asset Store Publication
**Status:** **COMPLETE** (PoA resubmitted 2026-12-01; approved by both Milestone Reviewers under the SoM contingency; signed off 2026-12-10). Unity didn't approve the Asset Store submission on 2026-11-24 ("Contains decentralized solution", Restricted Content, Submission Guidelines §1.5.d). Unity says all decentralization solutions on the Asset Store are Verified Solutions. On 2026-11-30 the Catalyst Team confirmed that, with the Asset Store route closed for now, M4 rests on the SoM's contingency: the asset bundle and documentation hosted on GitHub with [Release v1.0.0](https://github.com/realprodiga/UnityCardanoAssets/releases/tag/v1.0.0). I've also contacted Unity's Verified Solutions team; if a listing becomes possible later, its link will be added here. The Asset Store's Decentralization category page currently reads "The Decentralization/Web3 category has been discontinued on the Asset Store".

**Acceptance criteria (from the Statement of Milestones):** asset bundle and documentation pass the Unity Asset Store submission process under the current [Submission Guidelines](https://assetstore.unity.com/publishing/submission-guidelines); **contingency plan: host asset bundle and documentation on GitHub.**

> **Note on review status:** Unity's decision was reported on the Catalyst support ticket on 2026-11-26. On 2026-11-30 the Catalyst Team asked for the M4 PoA to be resubmitted with Unity's result and the rejection screenshot, pointing M4's output to the GitHub contingency (Release v1.0.0). The PoA was resubmitted on 2026-12-01, approved by both Milestone Reviewers (2026-12-03, 2026-12-09) and signed off on 2026-12-10. Release v1.0.0 is kept unchanged.

| Component / Criteria | Status | Evidence |
| :--- | :---: | :--- |
| **📦 ASSET BUNDLE & DOCUMENTATION** | **PASS** | |
| **1. Contingency: hosted on GitHub** | ✅ | [📦 Release v1.0.0](https://github.com/realprodiga/UnityCardanoAssets/releases/tag/v1.0.0) (`CardanoSDK_v1.0.0.unitypackage` + documentation + MeshJS bundle and licenses), published 2026-10-27 |
| &nbsp;&nbsp; 🔹 Same package as submitted to Unity | ✅ | Both packages were exported from the same v1.0.0 build on 2026-10-27. The Asset Store package (51 files, SHA-256 `81e2e1f2…761f926`) is identical, file for file, to the release package (55 files, SHA-256 `39eac4df…4786865b`). The release adds only the MeshJS bundle and its licenses (`cardano-mint-sdk.bundle.js` and `.LICENSES.txt` in the two WebGL templates), which were left out of the Asset Store upload |
| **2. Assets bundled & documented** | ✅ | [📘 CardanoSDK_Documentation.md](CardanoSDK/Assets/CardanoSDK/Documentation/CardanoSDK_Documentation.md) · [📄 Third-Party Notices.txt](CardanoSDK/Assets/CardanoSDK/Third-Party%20Notices.txt) |
| &nbsp;&nbsp; 🔹 Built to the Submission Guidelines (namespaces, single root folder, no keys/secrets, `Tools/` menus, third-party notices) | ✅ | This repository, v1.0.0; passed Unity's Asset Store validator |
| &nbsp;&nbsp; 🔹 Submitted to the Unity Asset Store (free) | ✅ | Submitted 2026-10-27 as *Cardano Game Development SDK for Unity*: [🖼️ Submitted](Documentation/Images/M4_AssetStore_Submitted.png) · [🖼️ Pending, #1784 in curation queue](Documentation/Images/M4_AssetStore_Pending_Queue1784.png) · [🖼️ Unity confirmation email](Documentation/Images/M4_AssetStore_ConfirmationEmail.png) · [🖼️ Resubmitted under the final name](Documentation/Images/M4_AssetStore_Resubmitted_NewName.png) · [🖼️ Listing preview](Documentation/Images/M4_AssetStore_ListingPreview.png) |
| &nbsp;&nbsp; 🔹 Unity's review result | ❌ | Not approved 2026-11-24, 13:44 UTC: "Contains decentralized solution", Restricted Content (§1.5.d; decentralization solutions are Verified Solutions): [🖼️ Rejection](Documentation/Images/M4_AssetStore_Rejected_Decentralization.png) |
| &nbsp;&nbsp; 🔹 Verified Solutions team contacted | ⏳ | Emailed vs-support@unity3d.com on 2026-11-26, as the rejection advised; no reply as of 2026-12-10 (not required for M4, per the Catalyst Team). Any future Asset Store path depends on that team; if a listing becomes possible, its link will be added here |
| &nbsp;&nbsp; 🔹 Decentralization category page | ℹ️ | Currently reads "The Decentralization/Web3 category has been discontinued on the Asset Store": [🖼️ Category page](Documentation/Images/M4_AssetStore_DecentralizationCategory_Discontinued.png) · [🖼️ No results](Documentation/Images/M4_AssetStore_DecentralizationCategory_NoResults_Mobile.png) |
| **3. Demonstration video** | ✅ | [🎬 M4 video](https://youtu.be/p1_6gx1SeKo) · [🎬 M3 sample dApps demo + tutorial](https://youtu.be/HfDrD3IEzA0) · [▶️ All project videos (playlist)](https://www.youtube.com/playlist?list=PLOo6w61IkGqs) |
| &nbsp;&nbsp; 🔹 Published to YouTube | ✅ | [https://youtu.be/p1_6gx1SeKo](https://youtu.be/p1_6gx1SeKo) · [playlist](https://www.youtube.com/playlist?list=PLOo6w61IkGqs) |
| &nbsp;&nbsp; 🔹 Shared on Cardano Forum | ✅ | [Cardano Forum post](https://forum.cardano.org/t/cardano-game-development-sdk-for-unity/157648) |
| &nbsp;&nbsp; 🔹 Shared on social media | ✅ | [X post](https://x.com/realprodiga/status/2116671287443825015) |

**Remaining Asset Store items:**

| Item | Status | Notes |
| :--- | :---: | :--- |
| Unity Asset Store listing live | ❌ | Not approved 2026-11-24 after the curation queue (#1784 on 2026-10-27 → #1032 on 2026-11-10). M4 rests on the GitHub contingency; a listing link will be added if one becomes possible later |
| Demo video added to the Asset Store listing | ➖ | Depends on a listing; the video is on [YouTube](https://youtu.be/p1_6gx1SeKo), the Cardano Forum and X |
| Catalyst Team and Milestone Reviewers notified | ✅ | Catalyst support ticket (2026-11-26, reply 2026-11-30); M4 PoA resubmitted with Unity's result and the rejection screenshot (2026-12-01); approved and signed off 2026-12-10 |

---

## 🟡 Final Milestone: Closeout
**Status:** Submitted 2026-10-31, under review.

| Component / Criteria | Status | Evidence |
| :--- | :---: | :--- |
| **📦 PROJECT CLOSEOUT** | **SUBMITTED** | |
| **1. Final Report & Video** | ✅ | |
| &nbsp;&nbsp; 🔹 Final Closeout Report | ✅ | [📄 Project Completion Report (PDF)](Project_Completion_Report_1200055.pdf) · [📄 CLOSEOUT_REPORT.md](CLOSEOUT_REPORT.md) |
| &nbsp;&nbsp; 🔹 Final Closeout Video | ✅ | [🎬 Close-out video](https://youtu.be/hTamqiFrlSA) |
