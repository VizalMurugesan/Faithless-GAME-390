using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    // Arrays to hold active characters and their cameras
    [SerializeField]List<GameObject> currentPlayers = new List<GameObject>();
    [SerializeField]List<GameObject> UIStatPanel = new List<GameObject>();
    [SerializeField]List<GameObject> UIMiracles = new List<GameObject>();
    [SerializeField]List<GameObject> UILootSeleciton = new List<GameObject>();
    List<bool> playersInCam = new List<bool>();
    [SerializeField] List<Camera> mainCamList = new List<Camera>();
    [SerializeField] Canvas[] barCanvases;
    Canvas mainBarCanvas;
    bool multiplayer = false;
    [SerializeField]GameObject camPrefab;
    int activeCams = 1;
    int maxCams;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        currentPlayers.AddRange(GameObject.FindGameObjectsWithTag("Player"));  
        foreach(GameObject player in currentPlayers)
        {
            playersInCam.Add(true);
            UIStatPanel.Add(player.transform.GetChild(1).GetChild(0).GetChild(0).gameObject);
            UIMiracles.Add(player.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(3).gameObject);
        }

        foreach (GameObject lootCanvas in UILootSeleciton)
        {
            lootCanvas.gameObject.SetActive(false);
        }

        switch (currentPlayers.Count)
        {
            case 2:
                multiplayer = true;
                Instantiate(barCanvases[0], transform);
                break;
            case 3:
                multiplayer = true;
                Instantiate(barCanvases[1], transform);
                break;
            case 4:
                multiplayer = true;
                Instantiate(barCanvases[2], transform);
                break;
        }

        if (multiplayer)
        {
            mainBarCanvas = GameObject.FindWithTag("Bars").GetComponent<Canvas>();
            mainBarCanvas.enabled = false;
        }     
        SetupCams();    
    }

    // Update is called once per frame
    void Update()
    {
        CheckPlayerSeparation();
    }

    #region Camera Management

    void SetupCams()
    {  
        foreach(GameObject player in currentPlayers)
        {

            var cam = Instantiate(camPrefab, player.transform);
            mainCamList.Add(cam.GetComponent<Camera>());
            cam.GetComponent<Camera>().enabled = false;
            cam.GetComponent<CameraFollow>().camID = currentPlayers.IndexOf(player);    
            cam.GetComponent<CameraFollow>().target = player;
        }

        switch(UIStatPanel.Count)
        {
            case 2:
                //Player 1
                UIStatPanel[0].GetComponent<RectTransform>().anchoredPosition = new Vector2(69, -13);

                //Player 2
                UIStatPanel[1].GetComponent<RectTransform>().anchorMax = new Vector2(0, 0);
                UIStatPanel[1].GetComponent<RectTransform>().anchorMin = new Vector2(0, 0);
                UIStatPanel[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(69, 13);
                UIMiracles[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(-41, 27);
                break;
            case 3:
                //Player 1
                UIStatPanel[0].GetComponent<RectTransform>().anchoredPosition = new Vector2(69, -13);

                //Player 2
                UIStatPanel[1].GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
                UIStatPanel[1].GetComponent<RectTransform>().anchorMin = new Vector2(1, 1);
                UIStatPanel[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(-69, -13);
                UIMiracles[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(41, -27);

                //Player 3
                UIStatPanel[2].GetComponent<RectTransform>().anchorMax = new Vector2(.25f, 0);
                UIStatPanel[2].GetComponent<RectTransform>().anchorMin = new Vector2(.25f, 0);
                UIStatPanel[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(69, 13);
                UIMiracles[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(-41, 27);
                break;
            case 4:
                //Player 1
                UIStatPanel[0].GetComponent<RectTransform>().anchoredPosition = new Vector2(69, -13);

                //Player 2
                UIStatPanel[1].GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
                UIStatPanel[1].GetComponent<RectTransform>().anchorMin = new Vector2(1, 1);
                UIStatPanel[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(-69, -13);
                UIMiracles[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(41, -27);
                //Player 3
                UIStatPanel[2].GetComponent<RectTransform>().anchorMax = new Vector2(0, 0);
                UIStatPanel[2].GetComponent<RectTransform>().anchorMin = new Vector2(0, 0);
                UIStatPanel[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(69, 13);
                UIMiracles[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(-41, 27);

                //Player 4
                UIStatPanel[3].GetComponent<RectTransform>().anchorMax = new Vector2(1, 0);
                UIStatPanel[3].GetComponent<RectTransform>().anchorMin = new Vector2(1, 0);
                UIStatPanel[3].GetComponent<RectTransform>().anchoredPosition = new Vector2(-69, 13);
                UIMiracles[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(41, 27);
                break;
        }

        ResetCams();
        maxCams = currentPlayers.Count;
    }

    void SplitCams()
    {
        mainCamList[0].GetComponent<CameraFollow>().target = currentPlayers[0];
        mainCamList[0].GetComponent<CameraFollow>().mainCam = false;
        mainBarCanvas.enabled = true;

        switch (currentPlayers.Count)
        {
            case 2:
                //Player 1
                mainCamList[0].rect = new Rect(0, .5f, 1, .5f);

                //Player 2
                mainCamList[1].enabled = true;
                mainCamList[1].gameObject.GetComponent<CameraFollow>().target = currentPlayers[1];
                mainCamList[1].rect = new Rect(0, 0, 1f, .5f);           
                break;
            case 3:
                //Player 1
                mainCamList[0].rect = new Rect(0, .5f, .5f, .5f);

                //Player 2
                mainCamList[1].enabled = true;
                mainCamList[1].gameObject.GetComponent<CameraFollow>().target = currentPlayers[1];
                mainCamList[1].rect = new Rect(.5f, .5f, .5f, .5f);

                //Player 3
                mainCamList[2].enabled = true;
                mainCamList[2].gameObject.GetComponent<CameraFollow>().target = currentPlayers[2];
                mainCamList[2].rect = new Rect(.25f, 0, .5f, .5f);
                break;
            case 4:
                //Player 1
                mainCamList[0].rect = new Rect(0, .5f, .5f, .5f);

                //Player 2
                mainCamList[1].enabled = true;
                mainCamList[1].gameObject.GetComponent<CameraFollow>().target = currentPlayers[1];
                mainCamList[1].rect = new Rect(.5f, .5f, .5f, .5f);

                //Player 3
                mainCamList[2].enabled = true;
                mainCamList[2].gameObject.GetComponent<CameraFollow>().target = currentPlayers[2];
                mainCamList[2].rect = new Rect(0, 0, .5f, .5f);

                //Player 4
                mainCamList[3].enabled = true;
                mainCamList[3].gameObject.GetComponent<CameraFollow>().target = currentPlayers[3];
                mainCamList[3].rect = new Rect(.5f, 0, .5f, .5f);
                break;
        }

        if (activeCams == currentPlayers.Count)
        {
            mainCamList[0].GetComponent<CameraFollow>().mainCam = false;
        }
    }

    private void CheckPlayerSeparation()
    {
        List<bool> checkList = new List<bool>(playersInCam);

        foreach(GameObject player in currentPlayers)
        {
            Vector3 playerPos = mainCamList[0].WorldToViewportPoint(player.transform.position);
            int index = currentPlayers.IndexOf(player);

            if (playerPos.y < 1f && playerPos.y > 0f && playerPos.x < .7f && playerPos.x > .3f)
            {
                if (playersInCam != checkList)
                {
                    if (CheckAllInCam())
                        ResetCams();
                    playersInCam[index] = true;
                }

            }
            else if (playerPos.y > 1f || playerPos.y < 0f || playerPos.x > 1f || playerPos.x < 0f)
            {
                if (playersInCam != checkList)
                {
                    SplitCams();
                    playersInCam[index] = false;
                }
            }
        }
    }

    bool CheckAllInCam()
    {
        foreach (bool inCam in playersInCam)
        {
            if (!inCam)
                return false;
        }
        return true;
    }

    private void CheckPlayerInView()
    {
        List<bool> checkList = new List<bool>(playersInCam);

        foreach (GameObject player in currentPlayers)
        {
            Vector3 playerPos = mainCamList[0].WorldToViewportPoint(player.transform.position);
            int index = currentPlayers.IndexOf(player);
            //Debug.Log("Checking Player " + index + " Position: " + playerPos);

            if (playerPos.y < 1f && playerPos.y > 0f && playerPos.x < .7f && playerPos.x > .3f)
            {
                if (playersInCam != checkList)
                {
                    if (!playersInCam[index] && activeCams > 1)
                    {
                        mainCamList[0].gameObject.GetComponent<CameraFollow>().SetPlayers();
                        activeCams--;
                        //Debug.Log("Active Cameras " + activeCams);
                        JoinCams(mainCamList[index]);
                        playersInCam[index] = true;
                       
                        //Debug.Log("Player in view, Active Cameras " + activeCams);
                    }
                }
               
            }
            else if(playerPos.y > 1f || playerPos.y < 0f || playerPos.x > 1f || playerPos.x < 0f)
            {
                if (playersInCam != checkList)
                {
                    if (playersInCam[index] && activeCams < maxCams)
                    {
                        mainCamList[0].gameObject.GetComponent<CameraFollow>().SetPlayers();
                        activeCams++;
                        //Debug.Log("Active Cameras " + activeCams);
                        SplitCams(mainCamList[index], player);
                        playersInCam[index] = false;
                        //Debug.Log("Player out of view, Active Cameras " + activeCams);
                    }
                }
               
            }
        }
        if (activeCams == 1)
        {
            ResetCams();
        }

    }

    void SplitCams(Camera cam, GameObject target)
    {
        cam.enabled = true;
        cam.gameObject.GetComponent<CameraFollow>().target = target;

        switch (currentPlayers.Count)
        {
            case 2:
                mainCamList[0].rect = new Rect(0, .5f, 1, .5f);
                mainCamList[1].rect = new Rect(0, 0, 1f, .5f);
                cam.rect = new Rect(0, 0, 1f, .5f);
                break;
            case 3:
                mainCamList[0].rect = new Rect(0, .5f, 1, .5f);
                cam.rect = new Rect(.5f, 0, .5f, .5f);
                break;
            case 4:
                mainCamList[0].rect = new Rect(0, .5f, .5f, .5f);
                cam.rect = new Rect(.5f, .5f, .5f, .5f);
                break;
        }

        if (activeCams == currentPlayers.Count)
        {
            mainCamList[0].GetComponent<CameraFollow>().mainCam = false;
        }
    }

    void JoinCams(Camera cam)
    {
        cam.enabled = false;
        switch (activeCams)
        {
            case 2:
                if (mainCamList[0].GetComponent<CameraFollow>().mainCam == false)
                {
                    mainCamList[0].GetComponent<CameraFollow>().mainCam = true;
                }
                mainCamList[0].rect = new Rect(0, .5f, 1, .5f);
                break;
            case 3:
                mainCamList[0].rect = new Rect(0, .5f, 1, .5f);
                break;
        }
    }

    void ResetCams()
    {
        foreach (Camera cam in mainCamList)
        {
            cam.enabled = false;
        }

        mainCamList[0].enabled = true;
        mainCamList[0].rect = new Rect(0, 0, 1, 1);

        if (multiplayer)
        {
            mainCamList[0].GetComponent<CameraFollow>().mainCam = true;
            mainBarCanvas.enabled = false;
        }
            
        //Debug.Log("Reset Cameras");
    }
    #endregion

    public List<GameObject> GetPlayers()
    {
        return currentPlayers;
    }

    public List<bool> GetPlayersInCam()
    {
        return playersInCam;
    }
}
