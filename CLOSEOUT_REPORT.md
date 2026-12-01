# Project Completion Report: Cardano Game Development SDK for Unity

> 📄 **PDF version:** [Project_Completion_Report_1200055.pdf](Project_Completion_Report_1200055.pdf)

| | |
|---|---|
| **Project Name** | Cardano Game Development SDK for Unity |
| **Project Number** | 1200055 (Fund 12, Cardano Open: Developers) |
| **Project Manager** | John Moreland (prodiga) |
| **Project Start Date** | 12 August 2024 (timeline change request approved December 2025; scope unchanged) |
| **Project Completion Date** | 31 October 2026 |
| **Funding** | 84,000 ADA |
| **All outputs (single URL)** | https://github.com/realprodiga/UnityCardanoAssets |
| **Project Completion Video** | https://youtu.be/hTamqiFrlSA |

## 1. Deliverables

An open-source Unity SDK, v1.0.0, that lets Unity developers connect a player's Cardano wallet, read on-chain data, gate content behind NFTs, mint tokens and award tokens. Everything ships as one free `.unitypackage` with documentation, sample scenes and editor tools.

**What was built**
- **Cardano integration scripts (M1):** `BlockfrostIntegration.cs` and `KoiosIntegration.cs` for accounts, addresses, assets and transactions, with a pattern for adding endpoints. Two providers reduce dependency on any one service.
- **WebGL templates (M2):** CardanoBasic and CardanoResponsive (mobile-first), with CIP-30 wallet connection and balance display.
- **Sample dApps (M3):** three scenes, each with drop-in prefabs and a tutorial:
  - *Gated Access:* barriers open only for wallets that hold a given NFT or token, with an AND/OR/NOT rule engine for quantity and metadata conditions.
  - *Minting Tokens:* the player mints a CIP-25 NFT or a fungible token.
  - *Awarding Tokens:* the player receives tokens from a treasury wallet, with optional fee sponsorship.
- **Packaging (M4):** v1.0.0 with documentation, built to the Unity Asset Store Submission Guidelines. It passed Unity's validator, but Unity did not approve it on 24 Nov 2026 because the Asset Store accepts decentralization solutions only as Verified Solutions. As the Statement of Milestones provides, the package is hosted on GitHub as release v1.0.0.
- **Editor tooling:** a project settings checker, a wallet setup window that keeps secrets out of the package and git, and one-click demo scene builders.

**Evidence**
- **On-chain:**
  - Mainnet transactions from the M3 demo video (31 Oct 2026):
    - Awarding Tokens, 100 SNEK from a treasury wallet to the player: https://cardanoscan.io/transaction/45188f8067237d6fd79d7f82c0c737c3febf08cfa00966b4b755faa0480a02e4
    - Minting Tokens, NFT (AchievementBadge, quantity 1, CIP-25 metadata): https://cardanoscan.io/transaction/7d9dfdfec307c47bba141d91fc7d32669d4f97a620f005cb1c8529b01f0b6b9e
    - Minting Tokens, fungible token (GameCoin, quantity 1,000): https://cardanoscan.io/transaction/2e63595d45cb9ee55ea18a9b229f3dc0f3782b5450112ae9ece5b31967863171
    - Minting policy ID for both mints: `f1b8b2135ed28a057af7ab94169cc4810b5e3d5453291a837cbb2182`
    - Gated Access only reads the wallet and makes no transaction. The demo gate checked for SNEK, policy `279c909f348e533da5808898f87f9a14bb2c3dfbbacccd631d927a3f`.
  - Preprod test tokens used by the hosted demos: GameCoin and AchievementBadge, policy `ba4d9f471f9d95c74f3a4359b055292cbf882ba682b0f20532692a9a`.
- **Off-chain:**
  - Release v1.0.0: https://github.com/realprodiga/UnityCardanoAssets/releases/tag/v1.0.0
  - Documentation: https://github.com/realprodiga/UnityCardanoAssets/blob/main/CardanoSDK/Assets/CardanoSDK/Documentation/CardanoSDK_Documentation.md
  - Milestone evidence spreadsheet: https://github.com/realprodiga/UnityCardanoAssets/blob/main/MILESTONE_TRACKING.md
- **Live demos (preprod testnet, playable in the browser):** set your CIP-30 wallet (e.g. Eternl) to Preprod and get free test ADA first; instructions and all demos: https://realprodiga.github.io/UnityCardanoAssets/
  - Gated Access: https://realprodiga.github.io/UnityCardanoAssets/GatedAccess/
  - Awarding Tokens: https://realprodiga.github.io/UnityCardanoAssets/AwardingTokens/
  - Minting Tokens: https://realprodiga.github.io/UnityCardanoAssets/MintingTokens/
  - WebGL templates: https://realprodiga.github.io/UnityCardanoAssets/CardanoBasic/ and https://realprodiga.github.io/UnityCardanoAssets/CardanoResponsive/
- **Open source:** Yes, MIT license. Third-party notices are included in the package.
- **Testing performed:**
  - Unity's Asset Store validator passed all checks.
  - Clean-project import tests on Unity 2022.3 (Built-in render pipeline; a URP test found pink demo materials, which are on the roadmap).
  - Live mainnet transactions recorded for all three sample dApps.
  - Preprod builds hosted and tested end to end.
  - Gated Access with touch controls tested on a phone in Eternl's dApp browser.
  - A scan of every published build checks that no mainnet keys are included.
- **User feedback:** a reply to the release announcement on X (31 Oct 2026, @mitansh_j07): "Open source Unity SDK with NFT gating built in, game devs will love this." https://x.com/mitansh_j07/status/2116706249937133939
- **Visual evidence:** videos for every milestone, all in one playlist: https://www.youtube.com/playlist?list=PLOo6w61IkGqs

## 2. Usage

**Who it's for:** Unity developers building Cardano games, or adding Cardano features to existing games, mainly for WebGL. They import the package, drop in prefabs, configure them in the Inspector, and call simple methods such as `TriggerMint()` and `TriggerAward()` from game events. Players interact through their own CIP-30 wallet.

**Numbers one month after release (as of 1 December 2026):**

| Metric | Count |
|---|---|
| GitHub release downloads | `.unitypackage` 2 · documentation 4 · MeshJS bundle 1 |
| GitHub stars / forks | 1 / 0 |
| YouTube views (5 project videos) | 102 (M1 18 · M2 5 · M3 51 · M4 22 · Final 6) |
| Cardano Forum post | 27 views, 1 link click |
| On-chain | 3 mainnet transactions from the M3 demo (award, NFT mint, token mint); 4 preprod transactions setting up and testing the hosted demos |

Adoption is at an early stage. The Asset Store, the channel the proposal planned to reach most Unity developers through, isn't available for Web3 packages, so outreach now runs through GitHub, the Cardano Forum, X and YouTube (see Sustainability).

## 3. Impact

**Before:** a Unity developer adding Cardano to a game had to write their own JavaScript bridge between WebGL and CIP-30 wallets, wrap the Blockfrost or Koios REST APIs in C#, find and bundle a transaction-building library, and write NFT-gating, minting and awarding logic from scratch. Few open Unity resources existed for this.

**After:** the same features come in one import:
- A wallet connects through a ready-made WebGL template.
- An NFT gate is a prefab with a policy ID typed into the Inspector.
- A mint or an award is one method call that returns a transaction hash.
- Each sample scene can be rebuilt with one click and comes with a written and a video tutorial.

**Cardano ecosystem benefit:**
- Lowers the barrier for the large Unity developer base to build on Cardano, using standard CIPs (CIP-30 wallets, CIP-25 metadata).
- Covers the most common game patterns: token-gated content, in-game minting, and rewards.
- Every transaction a game built with the SDK makes is a real Cardano transaction.
- MIT licensing means teams can use and fork it without restriction.

**Quality and recognition:**
- The package passed Unity's official Asset Store validator.
- Each milestone was verified by Catalyst reviewers against public evidence.

## 4. Sustainability

**Status: ongoing.** The project continues past Catalyst funding as a maintained open-source SDK.

**Maintenance model:**
- Maintained by the project manager on GitHub.
- Bug reports and requests come through GitHub issues.
- Releases are versioned, with release notes.
- Fixes found after v1.0.0 are already in progress (mobile touch controls shipped on the hosted demo).

**Revenue model:**
- None. The SDK is free and MIT licensed, and will stay that way.
- Further work may be funded through future Catalyst rounds or ecosystem grants.

**Roadmap:**
- **v1.0.1 (fixes and polish):**
  - mobile touch controls for the demos (done on the hosted Gated Access demo)
  - automatic retry when an indexer returns stale UTXOs
  - honoring the NFT/token type setting when minting
  - URP compatibility for the demo materials
  - Wallet Setup assigns secrets to the prefabs automatically
  - testnet-friendly defaults for the demos
  - documentation fixes
- **v1.1 (production-ready signing):**
  - an optional server-relay signer, so treasury and minting keys stay on the developer's server instead of in the WebGL build
  - the server builds each transaction and enforces per-player limits; players prove wallet ownership with CIP-30 `signData`
  - Awarding first, then Minting, with a deployment guide
- **Easier installation:** install through Unity's Package Manager from a Git URL, and list on OpenUPM, the main package registry for open-source Unity packages outside the Asset Store.
- **Unity Asset Store:** Unity's Verified Solutions team has been contacted. If a listing becomes possible, it will be added to the repository.
- **Community:** GitHub Discussions and issue templates for feedback, plus tutorials and posts aimed at Unity developers.

**Permanent storage and forking:**
- The source, release and documentation are on GitHub: https://github.com/realprodiga/UnityCardanoAssets
- To fork it, fork the repository on GitHub, or download `CardanoSDK_v1.0.0.unitypackage` from the release and import it into any Unity 2022.3+ project (Assets > Import Package > Custom Package). Documentation sections 3-5 cover installation and setup.

## Links
- GitHub repository: https://github.com/realprodiga/UnityCardanoAssets
- Release v1.0.0: https://github.com/realprodiga/UnityCardanoAssets/releases/tag/v1.0.0
- Milestone evidence spreadsheet: https://github.com/realprodiga/UnityCardanoAssets/blob/main/MILESTONE_TRACKING.md
- Project Completion Video: https://youtu.be/hTamqiFrlSA
- All project videos: https://www.youtube.com/playlist?list=PLOo6w61IkGqs
- Cardano Forum: https://forum.cardano.org/t/cardano-game-development-sdk-for-unity/157648
- X announcement: https://x.com/realprodiga/status/2116671287443825015
