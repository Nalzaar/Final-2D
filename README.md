# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
A technical problem I encountered while working on my final was getting my Timer Text to update. I initially approached like previous timers I've encountered in this class were we normally just get the value we need and turn it into a string and just project into the text. But to my surprise, the text didn't update and then was when I realized I had to pay attention to the component side of things and not just the scripts. Unfortunately I gave the wrong object the component and kept repeating the process until I decided to step back and went through each object whether it be a parent and an object and checked what components were already on an object before and then finally tied the text onto the component attached to the HUD object. 
### Milestone 2
A technical problem that I encountered while building my final was that I was occasionally getting my UI marked as if I kicked 2 items even though I only kicked the item once. When I thought of I realized I needed a way to to tell the system that it was already kicked and didn't need to be counted as kicked again. So I made a variable that I named _timesKicked that starts and always increments whenever an item is kicked. I did this so that it tells the GameController that an item was kicked only once when the variable is equal to 1.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
Hello, when playing your build I noticed at times that the player couldn't move like if there was some invisible barrier, I noticed this kept happening at the bottom section. I couldn't really figure out what triggered it, but I did manage to pull it off multiple times. I also noticed that when I ended pushing an item like coffee mug all the way to the cabinet that it sometimes took a few kicks to finally register that item was kicked.

#### Report 2
Hello, I also noticed some of the issues mentioned in the other feedback comment, but aside from those I only noticed visual things that I'm pretty sure weren't intentional. The issues aren't anything bad as they don't impact the player's ability to play the game, but when jumping and going up the scene I sometimes see pink lines flicker for a second which I assume has something to do with how you layered your things around the map. Aside from that visual hiccup, I also noticed that the kickable items are layered behind your background objects while the player is layered in front of them, which isn't an issue, but just something that caught my eye. Other than that, your game came out looking really good and feels really smooth with the character's movement speed.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)