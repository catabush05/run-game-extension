# Run Game Improvement

The game is an endless runner where the player has to race against time to increase their score and stay alive. 

[Unity Play Link](https://play.unity.com/en/games/3676d059-ff5a-4e11-8702-80ef35e106e8/improved-run-game)

Instructions:
- To play, simply click on the above link and start a new game.
- Controls:<br>
   To move up, press <kbd>Up</kbd> or <kbd>W</kbd> key<br>
   To move down, press <kbd>Down</kbd> or <kbd>S</kbd> key<br>
   To move left, press <kbd>Left</kbd> or <kbd>A</kbd> key<br>
   To move right, press <kbd>Right</kbd> or <kbd>D</kbd> key<br>
   You can also scroll using a mouse or touchpad.
- You have 30 seconds to survive. Pass checkpoints to add time to your life!<br>
- Collect coins to increase your score!<br>
- Pick up apples to run faster!<br>

## Base Game

**Completion**: All required elements have been added.<br> 
**Known Bugs**: None<br>
**Features Added**:<br>
- Restart Button<br>
  - Improved game over screen with stylized background and restart button that begins the game anew.<br>
- Input Control<br>
  - Improved input handling to allow users flexibiliy in deciding how they are going to play the game. Takes WASD, arrow, and mouse/trackpad scroll input to determine direction.<br>
- Start Screen<br>
  - Added title screen with start button to greet viewer so the game doesn't start instantly.<br>
  
## Extension Added

**Content & Polish**<br>
- Pause/Play Screen<br>
  - Created a pause button in the bottom left hand corner that pauses the game in the middle of the run. This allows the user to take a break or step away before returning. On pause, the button is replaced with a "resume" button that allows the user to restart play. A color effect is added to dim the screen on pause.<br>
- Persistent High Score and Game Over screen<br>
  - Instead of a simple game over screen, the game now has a restart button, high score, and stylized background. The high score uses `PlayerPrefs` and is reset every time a new high score is reached.<br>

**Gameplay Mechanics**<br>
- Difficulty scaling system<br>
  - The game increases in difficulty as it progresses, with obstacles approaching at higher and higher speeds. This makes the game more challenging for users and ensure that reaction times must be quick!<br>

**Creative Extensions**<br>
- Screen shake on collision<br>
  - The screen now shakes when the user collides with an obstacle, creating tactile feedback and adding a level of chaos to the game that challenges the user even more. This fun quirk works alongside the pre-existing ground shake implemented by the Rock C# file.<br>


## Reflection

**Challenges**: A major challenge was understanding the code layout and assets and how it all worked together. Because I did not build the game, it was a challenge at first to understand what was going on and how I needed to implement fixes/changes. Thankfully, I was able to figure it out and work within the existing structure, adding targeted scripts and assets following the SOLID principles. Another challenge was coordinating existing UI components in the Canvas with UI Toolkit components. I had a UI component that I wanted to add that was impossible without UI toolkit, but having UI objects strewn across two different methods was difficult to manage at first. As such, creating clear code to manage both solutions was important. 

**Future Improvements**: The first main future improvement I would make is making the start screen more pretty. It currently has little information — adding a tutorial or story explanation screen would go a long way in making this game even more enjoyable to play. Additionally, it would be good to add other levels or tracks and create a menu system for seeing high score across these levels.

