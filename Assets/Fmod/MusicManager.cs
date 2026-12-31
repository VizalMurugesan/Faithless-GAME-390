using System;
using FMOD.Studio;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;

public class MusicManager
{
    EventReference musicEvent;
    EventInstance fmodInstance;

    public MusicManager(EventReference eventRef)
    {
        musicEvent = eventRef;
        fmodInstance = RuntimeManager.CreateInstance(musicEvent);
        fmodInstance.setParameterByName("Music State", 0);
        fmodInstance.start();      
    }

    public void SetMusicState(int state)
    {
        fmodInstance.setParameterByName("Music State", state);
    }

    void OnDestroy()
    {
        if (FMODUnity.RuntimeManager.IsInitialized)
        {
            fmodInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            fmodInstance.release();
        }
    }
}
