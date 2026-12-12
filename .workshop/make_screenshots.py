"""Regenerates the Workshop screenshots of Fancy Liquid Scanner, in game, through the local MCP bridge.

Usage: python make_screenshots.py [shot ...]      (shots: tap, memory, reaction; default: all)

Needs the local McpBridge mod (Mods/McpBridge, token + test mode) and the game's Developer mode for it.
The script restarts the game in test mode at 3840x2160 (save sandbox, nothing is saved), loads the
latest save in English for this session only (bridge option locale="en"; the game's own language
setting is not touched), builds each scene from scratch and crops the scanner casing out of a full screenshot.

Every scene is deterministic:
- tap:      an emptied large water bottle filled exactly like the faucet does it
            (WaterHelper.AddWater(item, 1, 9999999, useRange: true, p, p)) with a fixed gutterflow purity.
- memory:   MS on that tap water, then a second bottle with rust water tap + chlorine is scanned (MR on).
- reaction: alcohol + dream cap mush + a little tap water, heated to 45 C: the extraction card runs live.
"""
import json
import os
import subprocess
import sys
import time

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "screenshots")
SERVER = os.path.normpath(os.path.join(HERE, "..", "..", "McpBridge", ".mcp", "server.py"))
TMP = os.path.join(OUT, "_full.png")

SIZE = "3840x2160"
GUTTERFLOW_PURITY = 8139       # faucet purity (0..10000), fixed so the tap water is always the same
RUSTWATER_PURITY = 9144
INV = "EmporiumEntry.Instance.invElement.items"
MARGIN = 6                     # screen pixels around the casing


def tool(name, args=None):
    """Calls a bridge tool through the server's CLI; returns the parsed JSON (or the raw text)."""
    out = subprocess.run([sys.executable, SERVER, name, json.dumps(args or {})],
                         capture_output=True, text=True, encoding="utf-8").stdout.strip()
    if out.startswith("ERROR"):
        raise RuntimeError(f"{name} {args}: {out}")
    try:
        return json.loads(out)
    except ValueError:
        return out


def call(path, *args):
    return tool("game_call", {"path": path, "args": [str(a) for a in args], "depth": 0})


def get(path, depth=1):
    value = tool("game_get", {"path": path, "depth": depth})
    return value.get("value", value) if isinstance(value, dict) else value


def wait(seconds):
    tool("game_wait", {"seconds": seconds})


def start_game():
    print("restarting the game in test mode ...")
    # English from the start (bridge: MCP_BRIDGE_LOCALE, not saved). Switching the locale while the game
    # runs breaks its own string lookups ("invalid operation handle"), so it is not done here.
    tool("game_restart", {"size": SIZE, "locale": "en"})
    for label in ("Load Game", "Spiel laden"):
        try:
            tool("game_click", {"text": label})
            break
        except RuntimeError:
            continue
    for label in ("Load Latest", "Neuesten laden"):
        try:
            tool("game_click", {"text": label, "settle_seconds": 3})
            break
        except RuntimeError:
            continue
    for label in ("Confirm", "Bestätigen"):
        try:
            tool("game_click", {"text": label, "settle_seconds": 15})
            break
        except RuntimeError:
            continue
    for _ in range(30):
        status = tool("game_status")
        if isinstance(status, dict) and "InventoryScene" in status.get("scenes", []):
            break
        time.sleep(2)
    wait(5)
    # The nightly report opens on load; close it.
    ui = tool("game_ui", {"filter": ""})
    for c in ui.get("clickables", []) if isinstance(ui, dict) else []:
        if c["object"].endswith("_AdvCalendar/CloseButton"):
            tool("game_click", {"id": c["id"], "settle_seconds": 2})


def spawn_items():
    """One chem scanner and three large bottles; returns their inventory paths (indices are stable from here on)."""
    for item in ("chem_scanner", "large_bottled_water", "large_bottled_water", "large_bottled_water"):
        call("CustomUIItemSpawner.Spawn", item)
    wait(1)
    items = get(INV, depth=2)["items"]
    found = {}
    for n, it in enumerate(items):
        if isinstance(it, dict):
            found.setdefault(it.get("identifier"), []).append(f"@{INV}.{n}")
    scanner = found["chem_scanner"][0]
    bottles = found["large_bottled_water"][:3]
    for bottle in bottles:
        call("WaterHelper.EmptyContainer", bottle)
        call("ChemicalHelper.HandleReceiveLiquidTemp", bottle, 100000000, 22)
    return scanner, bottles


def tap(bottle, purity, amount=500000):
    """What the faucet does (WaterHelper item use on a faucet) with a fixed purity; the faucet fills
    up to 9999999 uL, here 500 mL so the 2 L bottle is a quarter full."""
    call("WaterHelper.AddWater", bottle, 1, amount, "true", purity, purity)


def close_scanner():
    try:
        call("ChemScannerUIManager.Instance.Close")
    except RuntimeError:
        pass   # not open: Close throws ("routine is null")


def open_scanner(scanner, container, settle=2.5):
    close_scanner()
    call("ChemScannerUIManager.Instance.Open", scanner, container)
    wait(settle)   # the scanner rescans once per second


def shoot(name):
    """Full screenshot, cropped to the scanner casing (its rect in screen pixels on the overlay canvas)."""
    tool("game_screenshot", {"max_width": int(SIZE.split("x")[0]), "save_to": TMP})
    casing = "FancyLiquidScanner.ModEntry.chemPanel.slimCasing"
    pos = get(casing + ".position")
    size = get(casing + ".sizeDelta")
    scale = get(casing + ".lossyScale")
    w, h = size["x"] * scale["x"], size["y"] * scale["y"]
    image = Image.open(TMP)
    screen_h = image.height
    left = round(pos["x"] - w / 2) - MARGIN
    top = round(screen_h - (pos["y"] + h / 2)) - MARGIN
    box = (max(0, left), max(0, top), min(image.width, left + round(w) + 2 * MARGIN), min(screen_h, top + round(h) + 2 * MARGIN))
    path = os.path.join(OUT, name)
    image.crop(box).save(path)
    os.remove(TMP)
    print("wrote", path, box)


def main(shots):
    start_game()
    scanner, (bottle_a, bottle_b, bottle_c) = spawn_items()

    # 1: plain tap water (gutterflow).
    tap(bottle_a, GUTTERFLOW_PURITY)
    if "tap" in shots:
        open_scanner(scanner, bottle_a)
        shoot("screenshot1.png")

    # 2: memory: store the tap water, then scan rust water + chlorine against it.
    if "memory" in shots:
        open_scanner(scanner, bottle_a)
        tool("game_click", {"text": "MS"})
        tap(bottle_b, RUSTWATER_PURITY, 450000)
        call("WaterHelper.AddLiquid", bottle_b, "chlorine", 6000)
        open_scanner(scanner, bottle_b)
        shoot("screenshot2memory.png")
        tool("game_click", {"text": "MC"})

    # 3: extraction card: dream cap mush in alcohol at 45 C.
    if "reaction" in shots:
        call("WaterHelper.AddLiquid", bottle_c, "alcohol", 400000)
        call("WaterHelper.AddLiquid", bottle_c, "dream_cap_mush", 60000)
        tap(bottle_c, GUTTERFLOW_PURITY, 20000)
        call("ChemicalHelper.HandleReceiveLiquidTemp", bottle_c, 100000000, 45)
        open_scanner(scanner, bottle_c, settle=4)
        shoot("screenshot3.png")

    close_scanner()


if __name__ == "__main__":
    main(set(sys.argv[1:]) or {"tap", "memory", "reaction"})
