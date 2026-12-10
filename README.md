# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
1. I had a multitude of issues with the jump and animation functions of the Katamari. 

### Milestone 2
1. One of the issues I encountered while building my Milestone 2 build was getting the NPCs to run away from the player. At first, when I tried using the SetDestination method, the NPC wouldn't run away, and the Katamari's sphere would instead avoid the NPC. This led me to check in the Inspector and ensure that everything was hooked up properly. I figured out that I didn't have the NPC component attatched to the NPC at first. When my code still worked the same as before, I tried checking the isTrigger, first for the Katamari, then for the NPC. When I did this, the NPC finally started running away from the player, and the shpere's physics stopped acting strangely. However, I wasn't able to collect the NPCs. For this, I hooked up the collectable component to the NPCs, so that the Unity would recognize that the NPCs should be able to be collected. 

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
This is exceptionally polished! There are only some minor bugs I encountered while playing. When too big, sometimes the Katamari's physics would act strangely when near the Geckos. Also, when the game ends, the Katamari would also start spinning around when it's not supposed to move.

#### Report 2
These are very minor, as they are not a requirement of the rubric, but I noticed that before the game starts, the environment is tilted a bit, and when the game ends, the Katamari's physics act weird. Other than that, this is pretty good!

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)