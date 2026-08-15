# CustomStaminaDrain

Are you tired of running out of stamina way too quickly in Lethal Company? Do you feel like the game's default stamina system is just unfair when you are trying to escape monsters? If so, this mod is exactly what you need!

**CustomStaminaDrain** is a client-side Lethal Company mod that gives you complete control over your character's endurance. No more constant stopping to catch your breath during intense scrap runs. Adjust the drain rate to match your personal playstyle and enjoy the game the way it was meant to be played!

## Features
* **Client-Side Only:** This mod is fully client-side. Only you need to install it. It works perfectly even if the host or other players do not have it installed!
* **Applies to Everything:** Scales down both normal sprinting stamina consumption and jumping fatigue.
* **Highly Customizable:** Easily tweak the drain rate using the BepInEx configuration file.

---

## Configuration
After running the game at least once with the mod installed, a configuration file named `com.customstaminadrain.plugin.cfg` will be automatically generated in your `BepInEx/config` folder.

You can adjust the following parameter:
* **StaminaDrainMultiplier** (Default: `0.5`)
  * Scales how fast your stamina drops.
  * **Allowed range:** `0.01` (almost infinite stamina) to `10.0` (extremely fast drain).
  * *Example:* Setting it to `0.2` will make your stamina last 5 times longer.

### Manual Installation
1. Ensure you have BepInEx installed for Lethal Company.
2. Download the latest `CustomStaminaDrain.dll` from the Releases section.
3. Move the `.dll` file into your `Lethal Company/BepInEx/plugins` folder.
4. Launch the game!
