using PEProtocal;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

//功能：登录注册业务系统
public class LoginSys : SystemRoot
{
    //单例模式
    private static LoginSys instance = null;
    public static LoginSys Instance => instance;

    //登录界面
    public LoginWnd loginWnd;
    //角色选择界面
    public CreateWnd createWnd;

    [SerializeField, Min(0.01f)] private float createCameraMoveDuration = 2f;
    private Coroutine createCameraTransition;

    //初始化该脚本
    public override void InitSys()
    {
        base.InitSys();
        instance = this;
        PECommon.Log("Init LoginSys...");
    }

    //进入登录场景
    public void EnterLogin()
    {
        CancelCreateCameraTransition();
        Debug.Log("EnterLogin");
        //加载登录场景
        resSvc.AsyncLoadScene(Constants.SceneLogin,()=>
        {
            Debug.Log("加载完成");
            loginWnd.SetWndState();
            audioSvc.PlayBGMusic(Constants.BGLogin);
        });
    }

    //处理服务器发来的登录消息
    public void RspLogin(GameMsg gameMsg)
    {
        //登陆成功提示
        GameRoot.AddTips("登录成功");
        GameRoot.Instance.SetPlayerData(gameMsg.rspLogin);

        CancelCreateCameraTransition();
        loginWnd.SetWndState(false);

        if(gameMsg.rspLogin.playerData.name == "")
        {
            // 镜头到达角色展示机位后，才允许选择角色。
            createWnd.SetWndState(false);
            createCameraTransition = StartCoroutine(MoveCameraToCreate());
        }
        else
        {
            //进入主城中
            MainCitySys.Instance.EnterMainCity();
        }
    }

    private IEnumerator MoveCameraToCreate()
    {
        // 让 StartCoroutine 返回后再完成，保证协程句柄能够正确清理。
        yield return null;
        Scene loginScene = SceneManager.GetActiveScene();
        Camera loginCamera = Camera.main;
        Transform target = null;
        foreach (GameObject root in loginScene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "targetpos")
                {
                    target = child;
                    break;
                }
            }
            if (target != null) break;
        }

        if (loginCamera != null && target != null)
        {
            Transform cameraTransform = loginCamera.transform;
            Vector3 startPosition = cameraTransform.position;
            Quaternion startRotation = cameraTransform.rotation;
            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, createCameraMoveDuration);
            while (elapsed < duration)
            {
                // 切换场景或销毁机位时，不在其他场景打开创建窗口。
                if (cameraTransform == null || target == null ||
                    SceneManager.GetActiveScene() != loginScene)
                {
                    createCameraTransition = null;
                    yield break;
                }
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                cameraTransform.SetPositionAndRotation(
                    Vector3.Lerp(startPosition, target.position, progress),
                    Quaternion.Slerp(startRotation, target.rotation, progress));
                yield return null;
            }
            if (cameraTransform == null || target == null ||
                SceneManager.GetActiveScene() != loginScene)
            {
                createCameraTransition = null;
                yield break;
            }
            cameraTransform.SetPositionAndRotation(target.position, target.rotation);
        }
        else
        {
            Debug.LogWarning("登录场景缺少 MainCamera 或 targetpos，跳过镜头过渡。");
        }

        createCameraTransition = null;
        createWnd.SetWndState(true);
    }

    private void CancelCreateCameraTransition()
    {
        if (createCameraTransition == null) return;
        StopCoroutine(createCameraTransition);
        createCameraTransition = null;
    }

    //处理服务器发来的名字消息
    public void RspName(GameMsg gameMsg)
    {
        CancelCreateCameraTransition();
        GameRoot.Instance.SetPlayerName(gameMsg.rspName.name);

        //待实现
        //跳转场景进入主城
        MainCitySys.Instance.EnterMainCity();
        //打开主城的界面

        //关闭创建界面
        createWnd.SetWndState(false);
    }
}
