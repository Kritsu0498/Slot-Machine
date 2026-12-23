# Slot Machine

A three-reel arcade game built in Unity 6.7 LTS with C# and the supplied slot machine artwork. Click **SPIN** or the red lever to play. Match all three symbols to earn virtual credits.

## Run the WebGL build

Use Git LFS and Python 3.9 or newer. From a terminal, clone the project and serve the [WebGL build](Build/WebGL) locally.

```sh
git lfs install
git clone https://github.com/Kritsu0498/Slot-Machine.git
cd Slot-Machine
git lfs pull
python -m http.server 8000 --bind 127.0.0.1 --directory Build/WebGL
```

Open [http://127.0.0.1:8000](http://127.0.0.1:8000) in a desktop browser. Keep the terminal open while playing. Press **Ctrl+C** to stop the server.

On Windows, use `py -3` in place of `python` if needed. On macOS or Linux, use `python3`. Opening `index.html` directly can prevent the browser from loading the game files.

## Rules and payouts

Each session starts with **1,000 credits**. A spin costs **10 credits**, deducted once when the spin begins. The reels stop from left to right. Only the three final center symbols count.

| Matching symbols | Credits awarded |
| --- | ---: |
| Three red sevens | 500 |
| Three BARs | 200 |
| Three bells | 150 |
| Three cherries | 100 |
| Any other result | 0 |

For example, three bells on the first spin leave a balance of 1,140 credits. When the remaining balance cannot cover a spin, **RESTART** restores the initial balance. Credits have no cash value.

## Design approach

Both controls call the same spin method. It rejects repeat clicks during a spin, checks the balance and draws one symbol index per reel using Unity's integer `Random.Range`. The final choices are stored before the reels move, so changing the animation speed leaves the chosen result intact.

Each reel scrolls two images through a masked window. A coroutine slows the motion and centers the selected symbol. The payout check waits for all three reels to finish, so even the last affordable spin can pay out before the game checks whether to offer a restart.

## Extra features

- A clickable lever moves in sync with the spin button.
- Hover and press animations give feedback on both buttons.
- Rolling audio softens as each reel stops. A win triggers a chime and pulses the matching symbols and reward text.

## Open the Unity project

In Unity Hub, add the repository root and open it with Unity **6000.7.1f1**. Open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**. To rebuild, install Web Build Support, activate the Web desktop release profile, include SampleScene as the first enabled scene and build into `Build/WebGL`. Use disabled web compression for the simple HTTP server above.

The [C# scripts](Assets/Scripts) separate spin timing and outcomes (`SlotMachineManager`), credits and rewards (`PayoutManager`), and presentation (`LeverController`, `ButtonAnimator`, `WinEffects`, `SlotAudio`).

## Credits

Karthikeya S P · Unity Developer Intern assignment for Underpin Technology

The game uses the visual assets provided with the assignment.
