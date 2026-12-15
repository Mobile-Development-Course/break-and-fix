# Break it, fix it

One Unity project full of small broken games. Each scene is one exercise with planted bugs: find them before your players do.

## Open it

1. Clone this repo.
2. Unity Hub → **Add** → **Add project from disk** → pick the cloned `break-and-fix` folder. Open it with the same Unity version you use in class.
3. Open the exercise's scene from `Assets/Scenes`.

| Scene | Exercise |
| --- | --- |
| `01_ShipToPhone` | Six bugs that only show up on real phones |
| `02_Performance` | Three performance problems: a stutter, too many draw calls, a texture that eats memory |
| `03_Lifecycle` | Three bugs that only show up when the phone interrupts the game |

## 01_ShipToPhone

A tiny game: tap the green button to earn a coin. Every coin makes the orange box spin faster.

1. Open `Assets/Scenes/01_ShipToPhone.unity`.
2. Look at the game in the **Device Simulator** (Window → General → Device Simulator). Try a phone with a camera hole and an old 16:9 phone.
3. Build it to a real Android phone (File → Build Profiles → Android → Build And Run).

There are six bugs. Each card below tells you what a player would see, and how to see it yourself. Your job is to find the cause.

### 1. The coin counter disappears

On a phone with a camera hole or a notch, the coin counter at the top is hidden behind the camera.

**See it:** Device Simulator, pick a phone with a camera hole.

### 2. The game looks different on every phone

On one phone the button and the text are big, on another they are tiny.

**See it:** Device Simulator, switch between a small old phone and a big new one. Watch the button.

### 3. Your thumb misses the button

Even when it looks fine on the screen, the button is hard to hit.

**See it:** on a real phone, tap the button 10 times fast with your thumb. How many taps missed?

### 4. The game opens sideways

On the phone, the game starts in landscape, and turning the phone doesn't help.

**See it:** build it to a real phone.

### 5. It installs on one phone, but not the other

The build works on a new phone and fails to install on an older one.

**See it:** build to both phones in your pair. Check each phone's Android version (Settings → About phone). If both run Android 15 or newer you won't see this one, so borrow an older phone from another pair.

### 6. Your neighbour's game kills yours

Install your build, then your neighbour's build, on the same phone. Only one game is left: the second one replaces the first, or fails to install.

**See it:** two laptops, one phone.

### Write it down

For each card:

| Card | Which setting or line causes it | The fix |
| --- | --- | --- |
| 1 | | |

Fix all six, build again, and show the fixed game running on a phone.

## 02_Performance

A win screen: hundreds of coins and gems rain down, with a line of counts at the top and an FPS counter in the corner. It looks fine. It isn't.

1. **Tools → Break and Fix → Create 02_Performance scene.** Do this once: it draws the art, builds the scene and opens it. After that, open `Assets/Generated/02_Performance.unity`. (`Assets/Generated` is made on your computer and never committed, so `git pull` stays clean.)
2. Press **Play**. Watch the FPS counter, then use the tools on each card.
3. Optional, on a phone: File → Build Profiles → **Scene List**: add the open scene and tick only `02_Performance`. Tick **Development Build** and **Autoconnect Profiler**, then **Build And Run**. Player Settings are shared with `01_ShipToPhone`: if you didn't fix those, first run `git checkout origin/solution -- ProjectSettings`.

There are three problems. Each card says what a player would notice and which tool shows it. Your job is to find the cause, fix it, and prove the fix with a number.

### 1. It hitches every few seconds

The coins fall smoothly, then the whole game catches for a moment. Again and again, and worse on an old phone.

**See it:** Window → Analysis → **Profiler** → CPU Usage. Click a normal frame (not a spike), switch the bottom pane to Hierarchy and sort by **GC Alloc**. A frame in the middle of play should say 0 B.

### 2. Hundreds of coins, hundreds of draws

Two kinds of picture on the screen, many copies of each, and the phone gets slow and warm.

**See it:** Game view → **Stats** → Batches. Then Window → Analysis → **Frame Debugger** → Enable: how many draws does the coin rain take, and why can't they be combined?

### 3. A simple picture eats the memory

The game is tiny, but it takes a lot of memory and starts slowly on an old phone.

**See it:** select each texture in `Assets/Generated/02_Performance` and read the size under the Inspector preview (switch the platform to Android first). Or capture a snapshot in the **Memory Profiler** package.

### Write it down

| Card | Number before | Cause (script and line, or setting) | The fix | Number after |
| --- | --- | --- | --- | --- |
| 1 | | | | |
| 2 | | | | |
| 3 | | | | |

Don't change Project Settings for this exercise: the problems are all in the scene, its scripts and its art.

## 03_Lifecycle

A tap game: tap the green button to earn coins before the 30-second round ends. Players who leave and come back get a "welcome back" gift. At the bottom, a log shows every lifecycle message the game receives, with the time. The log is written to a file at once, so after the game is killed you can open it again and read how the last run ended. The log has no bugs: it is your tool.

1. **Tools → Break and Fix → Create 03_Lifecycle scene.** Do this once. After that, open `Assets/Generated/03_Lifecycle.unity`.
2. Press **Play** and tap a few coins. Stop and Play again. Everything looks fine in the Editor.
3. Now on a phone: File → Build Profiles → **Scene List**: add the open scene and tick only `03_Lifecycle`, then **Build And Run**. Player Settings are shared with `01_ShipToPhone`: if you didn't fix those, first run `git checkout origin/solution -- ProjectSettings`.

There are three bugs. Each card says what a player would see and how to see it on the phone. Your job is to find the cause in the scripts, using the log.

### 1. My coins are gone

Earn 20 coins. Leave the game the way players do: Home, then swipe it away in the recent apps screen. Open it again: the coins are back to what they were before.

**See it:** do exactly that on the phone, then read the end of the log from the last run. Which message never arrived?

### 2. A phone call ate my round

Start a round, then leave the game for 30 seconds (answer a call, check a message, or just press Home). Come back: the round is over, and you never got to play it.

**See it:** start a round, press Home, count to 30, come back.

### 3. Free coins, for nothing

Pull down the notification shade, then push it back up. "Welcome back! +10 coins". Again. And again. You never left the game.

**See it:** pull the shade down and up five times and watch the coins and the log. Compare it with pressing Home and coming back.

### Write it down

| Card | Script and line | Which lifecycle message is wrong (or missing) | The fix |
| --- | --- | --- | --- |
| 1 | | | |
| 2 | | | |
| 3 | | | |

Fix all three, build again, and repeat each card on the phone. Don't change Project Settings: the bugs are all in `Assets/Scripts/Lifecycle`.

**After each exercise:** the fixed games and the answers are on the `solution` branch (`git checkout solution`, then read `SOLUTION.md`). Try it yourself first.
