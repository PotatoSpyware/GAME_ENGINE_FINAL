# GAME_ENGINE_FINAL

For the singleton pattern I applied it to both the enemy manager, and the bullet factory, as having more than one enemy manager could cause issues in how the enemies behave,
and lead to inconsistencies such as either methods being called multiple times or not at all when called. I also used it for the bullet factory as I set it up to be able to spawn bullets
both for the player and enemies, and so additional factories would not be required.

I applied the factory pattern to the bullet spawning script as it allows the potential expansion to having multiple different bullets and projectile effects without 
requiring you to search through several scripts to find where changes would be required.

For the observer and state pattern I was unable to complete the implementation but I intended to apply it to some systems of the enemy manager, and handling game end cleanup processes.
The intended function on the enemy manager was to have the manager listen for whenever one of the enemies died, and recalculate the total swarm area
(Also dirty flag, will be expanded later) as well as listen for when an enemy reaches the edge of the play area, and reverse the direction while stepping down once.
These were unable to be implemented as I had several issues with Unity's handling of tags and identifying the correct object as mentioned to Marcus and Constantine during the exam period

For the dirty flag I chose to selectively update the swarm's overall collider as it is an intensive process which requires looping through each enemy in the hierarchy,
calculating their bounds based on their renderer, and applying that to a new bound to be applied to the swarm collider. This is a prime usage for a dirty flag as it is 
something that does not need to be updated constantly, and uses a decent amount of resources to perform. I have the flag be flipped by the enemies as they perform their death actions.

For object pooling I was unable to implement it due to time constraints caused by the issues mentioned earlier, but I had planned to implement it on the bullets, allowing the
factory to pull from a set pool that can be accessed by both the player and enemies. The bullets would have handled their collection to this pool internally by deactivating 
and changing their parent to the pool upon contact, as well as when they go out of bounds/off screen. The factory would have then checked this pool when a bullet is requested
by checking for gameobjects childed to the pool empty. If there were none available a new bullet would be instantiated, and the pool would self monitor by checking the 
number of children it had, and above a certain number it would cull down to the assigned number. This would only apply to the inactive bullets as they're the only ones under
the pool, and this would prevent the chance of a bullet that's in use being culled.

Sources:
https://discussions.unity.com/t/auto-sizing-primitive-collider-based-on-child-meshes/5444/4
Used for resizing collider to children through script.

I also used a handful of Unity documentation pages to double check uses of certain methods, I do not have the links to each specific one but it was the docs not forums and no code was taken.
