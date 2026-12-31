using UnityEngine;
using UnityEngine.Audio;
using FMODUnity;
using FMOD.Studio;
using System.Collections.Generic;
using System;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] AudioSource audioSourcePrefab;

    // Track currently playing single SFX by EventReference
    private Dictionary<EventReference, EventInstance> singleSFXInstances = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {

            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(EventReference clip)
    {
        if (clip.IsNull) return;
        RuntimeManager.PlayOneShot(clip);
    }

    public void PlaySingleSFX(EventReference clip, string name)
    {
        //if (clip.IsNull) return;
        //// If an instance for this clip is already playing, do nothing
        //if (singleSFXInstances.TryGetValue(clip, out var existingInstance))
        //{
        //    PLAYBACK_STATE state;
        //    existingInstance.getPlaybackState(out state);
        //    if (state == PLAYBACK_STATE.PLAYING || state == PLAYBACK_STATE.STARTING)
        //        return;
        //    // Clean up if not playing
        //    existingInstance.release();
        //    singleSFXInstances.Remove(clip);
        //}

        //EventInstance instance = RuntimeManager.CreateInstance(clip);
        //singleSFXInstances[clip] = instance;
        //instance.start();
        //instance.release(); // Release FMOD's handle when done

        //// Remove from dictionary when finished
        //instance.setCallback((FMOD.Studio.EVENT_CALLBACK_TYPE type, IntPtr eventInstancePtr, IntPtr parameterPtr) =>
        //{
        //    if (type == FMOD.Studio.EVENT_CALLBACK_TYPE.STOPPED)
        //    {
        //        // Remove the instance from the dictionary
        //        singleSFXInstances.Remove(clip);
        //    }
        //    return FMOD.RESULT.OK;
        //});
    }

    public void StopSingleSFX(string name)
    {
        // This method would need to be updated if you want to stop by EventReference
        // For now, it is left unchanged
    }
}
