# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
Off the top of my head, the most difficulty I've had related to the project was simply due to not reading instructions and functions properly. At first, after implementing the katamari, I was picking up objects well enough after making sure all the objects had colliders, but then after collecting more items I discovered that, since I didn't change the position of the katamari after increasing its size, it would eventually clip into the player and even in some cases the terrain and obstacles, making movement extremely difficult the more objects were collected. Having not read the SetSpherePosition function, I tried manually setting the position of the katamari via the transform.Translate function or just increasing the transform.position parameter of the katamari, passing through the same _radiusGrowthAmount variable for the distance set. However, all of those attempts ended up placing the katamari too far aparat from the player after collecting just a few collectables. Eventually, I read the commented instructions more carefully and discovered the SetSpherePosition function, so I replaced all of my attempts with just that one function. 

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
ui is very clear and sound effects work, but it does feel like there aren't a lot of collectables for this type of game

#### Report 2
mechanically everything works well, however items are a bit sparse and the sphere can phase through and get blocked off by buildings and terrain. other than that though there's no very obvious problems

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
