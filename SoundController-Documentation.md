DESCRIPTION

The sound controller is essentially a built in audio library to keep track of all of the sounds the game uses. 
It tracks every type of sound ie walk, jump, menu music etc and the corresponding sound effects.
This keeps things organized and streamlines the process of adding and removing sound effects.

HOW TO USE SOUND CONTROLLER

CREATING A SOUND CONTROLLER:
Create a empty object in inspector and go to ~/scripts/sound and drag SoundController.cs into that empty.
There should be a bunch of sound categories initialized in the inspector.

PLAYING A SOUND:
To play a sound, call SoundController.PlaySound(SoundType.ENUM_NAME); 
For example, if there is an enum called JUMP for jump sounds, call SoundController.PlaySound(SoundType.JUMP);
This method plays a random sound in the sounds list under that enum. You may have multiple sounds under one enum for variety.

ADDING SOUND FILES: 
To add a sound effect, drag the sound file (.wav/.pm3) into ~/Assets/Audio
Then drag the sound under the enum category. 

ADDING A NEW ENUM:
Open the script and find the enum section near the top. Simply add the name of the category you want to add.
Upon reloading, the new category should be automatically updated in the inspector.
If not, curse upon my bloodline and ping me and I'll fix it.
