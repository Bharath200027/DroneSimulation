using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoPlayCheck : MonoBehaviour
{

    [SerializeField]
    private VideoPlayer videoPlayer;
    bool skipped = false;

    [SerializeField]
    ActionPerformer actionToPerformAfterSkip;
    bool videoPlaying;
    [SerializeField]
    private int lengthInsecs;
    // Start is called before the first frame update
    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlaying = true;
        print("frame :" + videoPlayer.frame);
        print("frame count:" + videoPlayer.frameCount);
        StartCoroutine(nextstep());
    }
    public void skipVideo()
    {
        actionToPerformAfterSkip.PerfromAction();
        skipped = true;
    }

    IEnumerator nextstep()
    {
        yield return new WaitForSeconds(lengthInsecs);
        if(skipped==false)
            skipVideo();
    }
    // Update is called once per frame
    void Update()
    {
        //if (videoPlayer.frame ==(long) videoPlayer.frameCount)
        //{
        //    if(skipped==false)
        //        skipVideo();
        //}

        //if(!videoPlayer.isPlaying&&videoPlaying)
        //{
        //    if (skipped == false)
        //        skipVideo();
        //}
    }
}
