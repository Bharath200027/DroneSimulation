
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using static System.Net.Mime.MediaTypeNames;


public class UserManager : MonoBehaviour
{
    public static UI_Functionality uiFunctionality;
    public static RestClientUWR restClientUWR;

    [SerializeField] public TMP_InputField[] signInInputFields;
    [SerializeField] public TMP_InputField requestOTPInputFields;
    [SerializeField] public TMP_InputField otpInputFields_ForgotPass;
    [SerializeField] public TMP_InputField[] resetPasswordInputFields;

   
    public static float lastLogInTime = 0;
    float lastClickSeconds = 0;
    private void OnEnable()
    {
        foreach (TMP_InputField g in signInInputFields)
        {
            g.text = "";
        }
    }

    void Start()
    {
        restClientUWR = GetComponent<RestClientUWR>();
        uiFunctionality=GetComponent<UI_Functionality>();
    }

    private void Update()
    {
        if (lastClickSeconds != 0)
        {
            lastClickSeconds += Time.deltaTime;
            if (lastClickSeconds >= 3)
            {
                lastClickSeconds = 0;
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {


        }
    }

    private void RemoveOutline(GameObject g)
    {
        Outline1 outline = g.GetComponent<Outline1>();
        if (outline)
        {
            Destroy(outline);
        }
    }
    public void clearpopup()
    {
    }

    public void clearSignIndata()
    {
        signInInputFields[0].GetComponent<TMP_InputField>().text = "";
        signInInputFields[1].GetComponent<TMP_InputField>().text = "";
    }
 /*   public void clearResetPassworddata()
    {
        requestOTPInputFields[0].GetComponent<TMP_InputField>().text = "";
        resetPasswordInputFields[0].GetComponent<TMP_InputField>().text = "";
        resetPasswordInputFields[1].GetComponent<TMP_InputField>().text = "";
        otpInputFields_ForgotPass.GetComponent<TMP_InputField>().text = "";
    }*/
/* public void LoadScence(int SceneID)
    {
        StartCoroutine(restClientUWR.LoadSceneAsync(SceneID));
    }*/
    public void SignInUser()
    {
        if (lastClickSeconds == 0)
        {

            lastClickSeconds = 1;
            User user = new User();
            user.EmailID = signInInputFields[0].GetComponent<TMP_InputField>().text;
            user.Password = signInInputFields[1].GetComponent<TMP_InputField>().text;
            Debug.Log("Testing");
            Debug.Log(signInInputFields[0].GetComponent<TMP_InputField>().text);
            Debug.Log(signInInputFields[1].GetComponent<TMP_InputField>().text);
            StartCoroutine(restClientUWR.LoginUser(user, "user/login"));

        }

    }



    public void RequestOTPUser()
    {
        if (lastClickSeconds == 0)
        {
            lastClickSeconds = 1;
            User user = new User();
            user.EmailID = requestOTPInputFields.GetComponent<TMP_InputField>().text.Trim();
            StartCoroutine(restClientUWR.RequestOTP(user, "auth/send-otp"));

        }
    }
    public void VerifyOTP()
    {
        if (lastClickSeconds == 0)
        {
            lastClickSeconds = 1;
            User user = new User();
            user.OTP = otpInputFields_ForgotPass.GetComponent<TMP_InputField>().text.Trim();
            StartCoroutine(restClientUWR.OTPVarification(user, "auth/verify-otp"));

        }
    }

    public void ResetPasswordUser()
    {

        if (lastClickSeconds == 0)
        {
            lastClickSeconds = 1;
            User user = new User();
            user.Password_Reset_Password= resetPasswordInputFields[0].GetComponent<TMP_InputField>().text.Trim();  
            StartCoroutine(restClientUWR.ResetPassword(user, "update/password"));
        }
    }

    /*public void LogOutUser()
    {

        GameEventMessage.SendEvent("LogOutUser");
        StartCoroutine(restClientUWR.LogoutUser("user/logout"));

    }*/
    
}

