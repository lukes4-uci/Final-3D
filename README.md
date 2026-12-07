# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
Off the top of my head, the most difficulty I've had related to the project was simply due to not reading instructions and functions properly. At first, after implementing the katamari, I was picking up objects well enough after making sure all the objects had colliders, but then after collecting more items I discovered that, since I didn't change the position of the katamari after increasing its size, it would eventually clip into the player and even in some cases the terrain and obstacles, making movement extremely difficult the more objects were collected. Having not read the SetSpherePosition function, I tried manually setting the position of the katamari via the transform.Translate function or just increasing the transform.position parameter of the katamari, passing through the same _radiusGrowthAmount variable for the distance set. However, all of those attempts ended up placing the katamari too far aparat from the player after collecting just a few collectables. Eventually, I read the commented instructions more carefully and discovered the SetSpherePosition function, so I replaced all of my attempts with just that one function. 

### Milestone 2
When I was initially implemented the NPCs within the game, the most pressing issue I found was that occasionally, the NPC would explode and be destroyed without being removed from the _katamariCollection list, so the katamari script would try to access it even though the GameObject has already been destroyed. As I experimented with the game more, I realized that this would sometimes also happen with other collectables as well. After some more testing, I found out that the main culprit was the SetSpherePosition function, as I always call it before changing the _katamariCollection. This made it so that any changes to the item positions within the katamari were made before changes to the _karamariCollection List which SetSpherePosition uses, which would bug out likely because the List was being changed while it was being accessed by SetSpherePosition. As an additional consequence, it also made it so the most recent item added to the katamari was not placed within the katamari correctly. However, after placing SetSpherePosition after adding or removing any items to the List. However, that still did not fix the issue of NPCs exploding after being collected. However, what I did notice was that the _wasCollected boolean was being set at the moment of being collected, and so what I think was happening was that at the same time as _wasCollected is set to true by the katamari, the NPC collides with the katamari and (since _wasCollected was set to true, which is the trigger for the explosion in OnCollisionEnter) the NPC decides to explode even though it was still being referenced in the _katamariCollection list. What I changed was added a SetWasCollected function so that the katamari iteself can set _wasCollected to true after the NPC is dropped, as opposed to the NPC itself setting it to true after being collected, which fixed the issue. 

## Playtesting Reports
### Milestone 1
#### Report 1
https://oyster-ken.itch.io/gdim31-final
ui is very clear and sound effects work, but it does feel like there aren't a lot of collectables for this type of game

#### Report 2
https://nana-chien.itch.io/final-3d
mechanically everything works well, however items are a bit sparse and the sphere can phase through and get blocked off by buildings and terrain. other than that though there's no very obvious problems

### Milestone 2
#### Report 1
https://aquaflora.itch.io/milestone-2
animations are very well done, and mechanically everything works. however, falling speed (specifically after the highest jump point) is very fast, the foreground/background items sometimes disappear around 10 seconds into the game, and the UI extends past the top of the screen
#### Report 2
https://deeel.itch.io/gdim-31-final
a couple of issues i found, mostly related to items: items are being counted for points twice, and the mushroom is stuck out of bounds inside of the leftmost building. fix some of these minor issues and you should be good to go

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
