using System.Collections;
using UnityEngine.Networking;
using UnityEngine;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;
using System.Text;
using TMPro;
using System.Threading.Tasks;
using System;
using System.Net;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
public class User
{
    public string EmailID { get; set; }
    public string Password { get; set; }
    public string Password_Reset_Password { get; set; }
    public string ConfirmPassword_Reset_Password { get; set; }
    public string AuthKey { get; set; }
    public string OTP { get; set; }
}

public class RestClientUWR : MonoBehaviour
{
    UserManager userManager;
    [SerializeField] int SceneID;
    [SerializeField] GameObject LoadingScreen;
    [SerializeField] GameObject LoadingProgressScreen;
    [SerializeField] GameObject LoginSuccess;
    [SerializeField] GameObject LoginFailure;
    [SerializeField] GameObject OTPSentSuccess;
    [SerializeField] GameObject OTPSentFailure;
    [SerializeField] GameObject OTPVerified;
    [SerializeField] GameObject OTPVerifiedFailure;
    [SerializeField] GameObject OTPExpired;
    [SerializeField] GameObject ResetPasswordSuccess;
    [SerializeField] GameObject ResetPasswordFailure;
    [SerializeField] Image LoadingFill;
    [SerializeField] TextMeshProUGUI ProgressorValue;
    public const string URL = "https://tylo.axsemu.com/";

    string StoreEmail = null;
    [HideInInspector]
    public static string authToken;
    public static string hash;
    public bool isInternet;


    private void Awake()
    {

    }

    private void Start()
    {
        LoadingScreen.SetActive(false);
        LoadingProgressScreen.SetActive(false);
        StartCoroutine(CheckInternetConnection());
        userManager = GetComponent<UserManager>();

    }

    public void HandleInternetConnectionRetry()
    {
        StartCoroutine(CheckInternetConnection());
    }

    public IEnumerator CheckInternetConnection()
    {
        UnityWebRequest request = UnityWebRequest.Get("http://google.com");
        yield return request.SendWebRequest();

        if (request.error != null)
        {
            Debug.Log("No Internet");
            isInternet = false;
            yield break;
        }

        else
        {
            Debug.Log("Internet is connected");
            isInternet = true;

        }
    }

    public IEnumerator LoadSceneAsync(int sceneId)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        LoadingProgressScreen.SetActive(true);
        while (!operation.isDone)
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            LoadingFill.fillAmount = progressValue;
            ProgressorValue.text = (LoadingFill.fillAmount * 10f).ToString();
            if (operation.isDone)
            {
                LoadingProgressScreen.SetActive(false);
            }
            yield return null;
        }
    }

    /*public IEnumerator ResendOTP(string endpoint)
    {
        yield return StartCoroutine(CheckInternetConnection());

        if (!isInternet)
        {
            yield break;
        }

        if (!loadingUIView.IsVisible || !loadingUIView.IsShowing) loadingUIView.Show();

        JObject result = new JObject();
        result["hash"] = hash;

        Debug.Log("Sending Resend otp Command");

        string bodyJsonString = JsonConvert.SerializeObject(result);

        var request = new UnityWebRequest(URL + endpoint, "POST");
        byte[] bodyRaw = new UTF8Encoding().GetBytes(bodyJsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        Debug.Log(request.downloadHandler.text);
        JObject signInResponse = Deserialize(request.downloadHandler.text);
        request.Dispose();
        var response = signInResponse["message"].ToString();
        Debug.Log("signInResponse" + signInResponse);


        // if (signInResponse != null && signInResponse["success"] != null)
        if (signInResponse != null && response == "verification email sent")
        {

            registrationSuccess.Show();
            hash = signInResponse["data"]["resendHash"].ToString().Trim();

        }

        else
        {
            registrationFailed.Show();

        }

        loadingUIView.Hide();
    }*/




    public IEnumerator LoginUser(User user, string endpoint)
    {
        yield return StartCoroutine(CheckInternetConnection());

        if (!isInternet)
        {
            yield break;
        }

        if (!LoadingScreen.activeSelf) LoadingScreen.SetActive(true);

        JObject result = new JObject();
        result["email"] = user.EmailID;
        result["password"] = user.Password;
        Debug.Log("Sending Login Command");

        string bodyJsonString = JsonConvert.SerializeObject(result);

        var request = new UnityWebRequest(URL + endpoint, "POST");
        byte[] bodyRaw = new UTF8Encoding().GetBytes(bodyJsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        Debug.Log(request.downloadHandler.text);
        JObject signInResponse = Deserialize(request.downloadHandler.text);
        request.Dispose();
        var response = signInResponse["message"].ToString();
        Debug.Log("signInResponse" + signInResponse);
        Debug.Log(response);
        // if (signInResponse != null && signInResponse["success"] != null)
        if (signInResponse != null && response == "Login successfully")
        {
            foreach (TMP_InputField g in userManager.signInInputFields)
            {
                g.text = "";
            }
            LoginSuccess.SetActive(true);
            StartCoroutine(LoadSceneAsync(SceneID));
            authToken = signInResponse["token"].ToString().Trim();
            Debug.Log(authToken);

        }
        else
        {
           LoginFailure.SetActive(true) ;
        }

        LoadingScreen.SetActive(false);
    }


    public IEnumerator RequestOTP(User user, string endpoint)
    {

        yield return StartCoroutine(CheckInternetConnection());
        if (!isInternet)
        {
            yield break;
        }

        if (!LoadingScreen.activeSelf) LoadingScreen.SetActive(true);

        JObject result = new JObject();
        result["email"] = user.EmailID;
        Debug.Log("Sending ");

        string bodyJsonString = JsonConvert.SerializeObject(result);

        var request = new UnityWebRequest(URL + endpoint, "POST");
        byte[] bodyRaw = new UTF8Encoding().GetBytes(bodyJsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        JObject RequestOTPResponse = Deserialize(request.downloadHandler.text);

        request.Dispose();
        Debug.Log("RequestOTPResponse" + RequestOTPResponse);

        var response = RequestOTPResponse["status"].ToString().ToLower();

        if (RequestOTPResponse != null && response == "true")
        {
            StoreEmail = user.EmailID;

            //On OTP Send Success
            OTPSentSuccess.SetActive(true);
           

        }
        else
        {
            StoreEmail = "";
            //On OTP Send Fail
            OTPSentFailure.SetActive(true);

        }

        LoadingScreen.SetActive(false);
    }

    public IEnumerator OTPVarification( User user, string endpoint)
    {
        yield return StartCoroutine(CheckInternetConnection());
        if (!isInternet)
        {
            yield break;
        }


        if (!LoadingScreen.activeSelf) LoadingScreen.SetActive(true);

        JObject result = new JObject();
        result["email"] = StoreEmail;
        result["otp"] = user.OTP;
        Debug.Log("Sending OTP varification Command " + StoreEmail +" "+ user.OTP);

        string bodyJsonString = JsonConvert.SerializeObject(result);

        var request = new UnityWebRequest(URL + endpoint, "POST");
        byte[] bodyRaw = new UTF8Encoding().GetBytes(bodyJsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        JObject OTPVarificationResponse = Deserialize(request.downloadHandler.text);

        request.Dispose();
        Debug.Log("OTPvarification Response" + OTPVarificationResponse);
        var response = OTPVarificationResponse["status"].ToString().Trim();

        if (OTPVarificationResponse != null && response == "-1")
        {

            OTPExpired.SetActive(true);

        }
        else if (OTPVarificationResponse != null && response == "0")
        {
            OTPVerifiedFailure.SetActive(true);
        }
        else if (OTPVarificationResponse != null && response == "1")
        {
            //On OTP varified failed reset
            OTPVerified.SetActive(true);
            userManager.otpInputFields_ForgotPass.text = "";
            userManager.requestOTPInputFields.text = "";
        }
        else

        {
            OTPVerifiedFailure.SetActive(true);
        }

        LoadingScreen.SetActive(false);
    }

    public IEnumerator ResetPassword(User user, string endpoint)
    {
        yield return StartCoroutine(CheckInternetConnection());
        if (!isInternet)
        {
            yield break;
        }


        if (!LoadingScreen.activeSelf) LoadingScreen.SetActive(true);
        JObject result = new JObject();
        result["email"] = StoreEmail;
        result["password"] = user.Password_Reset_Password;
        Debug.Log("Sending Reset Password Command");

        string bodyJsonString = JsonConvert.SerializeObject(result);

        var request = new UnityWebRequest(URL + endpoint, "PATCH");
        byte[] bodyRaw = new UTF8Encoding().GetBytes(bodyJsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        JObject ResetPasswordResponse = Deserialize(request.downloadHandler.text);

        request.Dispose();
        Debug.Log("ResetPasswordResponse" + ResetPasswordResponse);
        var response = ResetPasswordResponse["status"].ToString().ToLower();

        if (ResetPasswordResponse != null && response == "true")
        {

            StoreEmail = null;
            ResetPasswordSuccess.SetActive(true);
/*            userManager.resetPasswordInputFields[0].text = "";
            userManager.resetPasswordInputFields[1].text = "";*/

        }
        else
        {
            //On password reset fail
            ResetPasswordFailure.SetActive(true);
        }
        LoadingScreen.SetActive(false);
    }

    public static string Serialize(JObject data)
     {
         return data.ToString();
     }

     public static JObject Deserialize(string data)
     {
         Debug.Log(data);
         return JObject.Parse(data);
     }


}