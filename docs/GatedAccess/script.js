// Responsive Mobile Check
if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) {
    var meta = document.createElement('meta');
    meta.name = 'viewport';
    meta.content = 'width=device-width, height=device-height, initial-scale=1.0, user-scalable=no, shrink-to-fit=yes';
    document.getElementsByTagName('head')[0].appendChild(meta);
}

// Function called by HTML Button
function toggleWallet() {
    // Blur immediately so the button doesn't keep keyboard focus after the click --
    // otherwise, with no other page element clicked afterward, a Space press meant for
    // the Unity jump input is also interpreted by the browser as "activate this button"
    // and silently re-triggers Connect/Disconnect.
    var connectButton = document.getElementById("connect-btn");
    if (connectButton) connectButton.blur();

    // Check if the Unity instance has loaded from the main HTML file
    if (typeof myGameInstance === 'undefined' || !myGameInstance) {
        console.log("Unity not loaded yet");
        return;
    }
    
    // Update button text to give user feedback
    document.getElementById("connect-btn").innerText = "Connecting...";
    
    // Trigger the connection loop 
    myGameInstance.SendMessage("CardanoManager", "RequestConnection");
}

// Network check for the hosted preprod demos: if the connected wallet is on Mainnet,
// show a banner telling the player to switch to Preprod. Reads the wallet data the SDK's
// jslib caches on connect ("addressHex|networkId|rewardHex"), so no extra wallet prompt.
(function () {
    function getBanner() {
        var banner = document.getElementById("network-banner");
        if (banner) return banner;
        banner = document.createElement("div");
        banner.id = "network-banner";
        banner.style.cssText = "display:none;position:absolute;top:0;left:0;right:0;z-index:20;" +
            "background:#b3261e;color:#fff;font-family:sans-serif;font-size:15px;line-height:1.4;" +
            "padding:10px 15px;text-align:center;";
        banner.innerHTML = "<strong>Your wallet is on Mainnet.</strong> This demo runs on the Cardano " +
            "<strong>preprod testnet</strong>. Switch your wallet to <strong>Preprod</strong> and reload this page. " +
            "Free test ADA: <a style='color:#fff;text-decoration:underline' target='_blank' rel='noopener' " +
            "href='https://docs.cardano.org/cardano-testnets/tools/faucet'>Cardano testnet faucet</a>.";
        var container = document.getElementById("canvas-container") || document.body;
        container.appendChild(banner);
        return banner;
    }

    setInterval(function () {
        var btn = document.getElementById("connect-btn");
        var connected = btn && btn.innerText.trim() === "Disconnect";
        var data = window._cardanoCurrentWalletData;
        var networkId = (connected && typeof data === "string") ? data.split("|")[1] : null;
        getBanner().style.display = (networkId === "1") ? "block" : "none";
    }, 1000);
})();
