# DECISIONS.md - Bunny Quest

I lead, the AI helps. AI chat used: Claude. I test everything in Unity and on my iPhone myself.

## Week 11 (Assignment 10)

- 2026-11-09  Shared my EnemyBase, PatrollerEnemy and ShooterEnemy for review. Two problems found: Obstacle Mask was "Nothing", so walls did not block the Raycast, and ShooterEnemy had no player null check. Created a Ground layer, set it on the ground and on every enemy, added the check.
- 2026-11-09  Shooter only stood still and turned red, which felt boring next to the Patroller. Asked for movement. Got a keep-distance version (minDistance, maxDistance, leash). I checked that maxDistance stays below sightRange so he can still see the player.
- 2026-11-09  Fireball flew tail first and passed through platforms, so hiding behind a wall did not work. Rotated the sprite along its direction and added a groundMask so walls destroy it.
- 2026-11-09  Charger hung in the air and could not reach the player. Asked for a fix: it now locks the player's position during the 0.7 s windup, dives there, then flies back to its place.
- 2026-11-10  Claude suggested a yellow warning flash for the Patroller. It did not work, because the tint multiplies the red sprite. Switched to a dark grey flash.
- 2026-11-10  Player bullets left the screen too fast. Speed 10 -> 5, lifetime 2 -> 3.
- 2026-11-10  Playtest 1 (before tuning), iPhone: Daniyar needed 6 tries, the target is 2-4. After it I enlarged the joystick background (StickBG) from 300 to 350, because it was too small to use with a thumb, and raised the player speed 4 -> 5.
- 2026-11-12  Started moving balance numbers into data. Created PlayerStats.asset (speed, jump, health, shooting). My first copy had jump force 10, but the player really had 9. Fixed to 9, then Shooter and Bullet read their numbers from the asset.
- 2026-11-12  Moved enemy numbers from three scripts into PatrollerStats, ShooterStats and ChargerStats assets. I also found values hidden in code (hit height, fireball spawn offset, wall check distance, fireball lifetime) and made them fields.

## Week 12 (Assignment 11)

- 2026-11-16  Level exit calls ProgressTracker, which updates the best score, unlocks the next level and saves right away, before the win sound plays.
- 2026-11-16  Level1 Exit still pointed to the Win scene from the playtest, so Level2 was skipped. I cleared the field.
- 2026-11-16  After copying the pause UI between scenes, the Coin Text and Hp Text references were empty and the HUD did not update. I reassigned them from the scene Hierarchy.
- 2026-11-16  Boss Die() calls ProgressTracker.CompleteLevel(0) before the death delay, so the final score is saved even if the app closes during the death sound.
- 2026-11-16  Level numbers (coins, unlocked level, next scene) moved from scene objects into LevelData assets Level_01..03, so one script can load any level from data.
- 2026-11-16  Assignment requires saving in OnApplicationPause(true), my code only saved after a level. Added AppSaveHook: it creates itself before the first scene with RuntimeInitializeOnLoadMethod, survives scene changes and saves on pause and on quit.
- 2026-11-16  musicVol was in SaveData but nothing used it, so the settings test was impossible. Added SettingsPanel with a volume slider in MainMenu that saves on every change.
- 2026-11-18  Added a Reset progress button in the settings window with an in-game YES/NO confirm panel. Changed SaveSystem.ResetProgress to keep the volume, because reset should clear progress, not the player's settings.
- 2026-11-18  PLAY loaded Level1 by build index and ignored the save. Added a level select window: buttons read levelNumber and sceneName from LevelData, locks come from the unlocked list in save.json.
- 2026-11-18  Win scene had a GameManager with an empty LevelData, so the console showed an error. Removed it, the Win scene does not need it.

## Week 13 (Assignment 12)

- 2026-11-23  I could not find win and lose jingles with a clear license. Asked Claude to synthesize all SFX and both music loops in one 8-bit style with Python scripts (Tools/). License is clear (own work, CC0) and the style matches the game.
- 2026-11-23  Sounds played with PlayClipAtPoint could not be routed to the mixer. Made one SoundManager (8 AudioSources in the SFX group) and a SoundLibrary asset: clips, volume and pitch range 0.92-1.08 are data, not code. Win and lose have no random pitch, it made the melody sound out of tune.
- 2026-11-23  Enemy attacks had no warning sound. Added the wind-up sound at the start of the wind-up (Patroller, Charger), the aim (Shooter) and before the boss rain, so the player hears the attack before it lands.
- 2026-11-23  Music had to survive scene loads. Put MusicManager on the DontDestroyOnLoad AudioManager with two AudioSources and a 1 s crossfade; the same clip is not restarted, so Level1 -> Level2 and a death restart keep the music going.
- 2026-11-23  One slider changed AudioListener.volume for everything. Made two sliders (Music, SFX) that set the mixer exposed parameters in dB with Log10 x 20; a linear value made 50% sound almost silent. Added sfxVol and save version 2 so old saves get a default.
- 2026-11-23  The agent put Start() between [RuntimeInitializeOnLoadMethod] and Create() when I pasted the code, so the attribute moved to the wrong method. I put Create() back right under the attribute.
- 2026-11-23  Pause only stopped time. Added Normal and Paused snapshots (MusicBed -10 dB, lowpass 800 Hz). MusicBed is a child of Music, so the Music slider and the snapshot do not fight over one volume. Mixer Update Mode is Unscaled Time, otherwise the transition never finishes with timeScale = 0.
## Week 14 (Assignment 13)

- 2026-11-25  Added FxManager and a JuiceSettings asset: all effect numbers (hit stop 0.05 s, small and big shake, flash time) are data, and one Effects On switch turns everything off for the before/after video. Hit stop uses real time and always returns timeScale to 1, but never unfreezes the game if pause was pressed during it.
- 2026-11-25  Landing code threw a NullReferenceException before isGrounded = true, so the bunny could not jump. Moved isGrounded = true to the top and made JuiceSettings.Get null-safe.
- 2026-11-25  With hit stop 0.05 s and shake 0.08 I could not see if they work. Tested with 0.3 s / 0.5, then returned to small values so the effect is felt, not annoying.
- 2026-11-25  Made 5 short particle bursts (hit, pickup, death, landing dust, win) as prefabs with Stop Action = Destroy. The first FX_Hit had rotation X -90 (Unity's 3D default) and Duration 5; set rotation 0 and Duration 0.5 for a short 2D burst. Landing dust only spawns above a fall speed, otherwise it appeared on every small step.
- 2026-11-25  Win confetti was hard to see: small and flew off screen. Size 0.1-0.2 -> 0.2-0.35, speed 4-8 -> 3-6, gravity 1 -> 0.6, and it now spawns one unit above the bunny instead of at the exit.
- 2026-11-27  Hit flash: Sprite Lit Shader Graph with _FlashAmount (Lerp to white), set through a MaterialPropertyBlock, not a new material per hit. Replaced the boss red tint with it. The texture reference must be _MainTex, otherwise the sprite is empty.
- 2026-11-27  The bunny's white flash was invisible: the invincibility blink turned the sprite off on the same frame. Invincibility now waits FlashTime before blinking.
- 2026-11-27  Boss was invisible in Play: Boss_Phase1_Idle and Boss_Phase2_Idle still pointed to missing sprites. Re-added the boss sprites to both clips.
- 2026-11-27  Added a Global Volume prefab (PostFX) with bloom 0.5, contrast +10, saturation +15 and vignette 0.2 in every scene. Post Processing had to be enabled on each camera. Kept the vignette low so the corners with the joystick stay readable; PostFxToggle follows the Effects On switch.
- 2026-11-27  iOS runs at 30 FPS by default. Set Application.targetFrameRate = 60 and added an FpsCounter that creates itself; it is centered at the top so it does not cover the HUD or the controls.
- 2026-11-27  Boss rain warnings floated above the ground. A debug log showed the raycast to the Ground layer hit the ground correctly (y = -2.28), so the problem was the warning png: transparent space under the sign. Moved the sprite pivot to the bottom of the red sign in the Sprite Editor, so it stands on the hit point.
- 2026-11-29  Profiler connected to the iPhone (Development Build + Autoconnect Profiler; iOS asked for Local Network access). Median frame 33.3 ms, 0% frames over target. Most of the frame is VSync waiting; real work is about 3 ms including bloom, so the effects are cheap on the phone.
- 2026-12-03  Bullets, fireballs, rain warnings and particles used Instantiate/Destroy on every shot. Added PoolManager with UnityEngine.Pool.ObjectPool, one pool per prefab; objects return on hit and after their lifetime, particles return in OnParticleSystemStopped. Get resets position and rotation, because a pooled fireball could keep the Shooter's rotation.
## Week 15 (Assignment 14-15)

- 2026-12-03  Bullets, fireballs, rain warnings and particles used Instantiate/Destroy on every shot. Added PoolManager with UnityEngine.Pool.ObjectPool, one pool per prefab; objects return on hit and after their lifetime, particles return in OnParticleSystemStopped. Get resets position and rotation, because a pooled fireball could keep the Shooter's rotation.
- 2026-12-04  The capture-wide GC total did not show the difference: in the editor most allocations come from EditorLoop and UI text. Added a Use Pooling switch and compared one shooting frame in the Hierarchy: without the pool, Instantiate took 3.10 ms (30% of the frame); with the pool there is no Instantiate during the fight. GC Alloc of Instantiate is 0 B because the object is created on the native side; the garbage came from Destroy.
- 2026-12-04  Added localization for Kazakh, Russian and English: a LocalizationTable asset in Resources, a LocalizedText component and Loc.Format for texts with numbers. Noto Sans SDF (dynamic atlas) has ә ғ қ ң ө ұ ү һ і; LiberationSans had no Cyrillic. The language is saved in save.json (version 3); on first launch it follows the phone language.
- 2026-12-04  HudHealth rebuilt the HP string every frame. Now it updates only when HP or the language changes, so there is no per-frame garbage. Added the "hp" key: Lives / Жизни / Өмір.
- 2026-12-04  Added KZ / RU / EN buttons in the settings window (LanguageSwitcher). The selected language is highlighted and saved in save.json. My first try put LocalizedText on the Button object, which has no TMP_Text, so Unity refused; it belongs on the child Text (TMP).
- 2026-12-05  Replaced the settings title, reset button and confirm window images with empty ones and put localized TMP text on top. The Kazakh question was too long for the ribbon, so I turned on Auto Size.
- 2026-12-05  Main menu PLAY / QUIT, settings title and reset button now use empty button images with localized TMP text. Kept the BUNNY QUEST logo as an image: it is the game name, a brand, so it stays the same in all languages.
- 2026-12-05  The new pause panel existed only in Level1 as scene additions, so Level2 and Level3 kept the old one. Applied the HUD overrides to the prefab and deleted the old pause objects in each level. Level3 keeps its own HpText, CarrotIcon and the boss Slider; the level number is an Arg override per scene (1, 2, 3).
- 2026-12-07  Win and level select now use localized text. YOU WIN looked stretched because the ribbon image had scale 3.4 x 1.3, which also stretched the text inside; set scale to 1 and used width/height. Kept the BUNNY QUEST logo as an image because it is the game name.
## Release sprint — AdMob
- AdMob uses Google test IDs only (iOS + Android), never real ad units.
- Banner only in MainMenu and Win scenes; destroyed when a level loads.
- Interstitial only between levels (LevelExit and boss death), at least 180 s apart; the next scene loads on close or on fail, so the game never gets stuck.
- Rewarded "+1 life" in the pause menu: the heal is given only in the reward callback, not on close. Button is disabled when HP is full or no ad is loaded.
- Privacy policy (en/ru/kk) hosted on GitHub Pages: https://dina-45.github.io/bunny-quest/privacy.html, opened from Settings.