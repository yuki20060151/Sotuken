using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
    public static Loader Instance { get; private set; }

    [Header("Animator State Names")]
    [SerializeField] private string fadeOutStateName = "FadeOut";
    [SerializeField] private string fadeInStateName = "FadeIn";
    [SerializeField] private string completeTriggerName = "IsComplete";

    private Animator anim;
    private bool isLoading;
    private CancellationTokenSource cts;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        cts = new CancellationTokenSource();

        anim = GetComponentInChildren<Animator>(true);
        if (anim != null)
        {
            anim.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        cts?.Cancel();
        cts?.Dispose();
    }

    /// <summary>
    /// ロード画面を表示してシーンを非同期遷移します
    /// </summary>
    public async void OnLoad(string sceneName)
    {
        if (isLoading) return;

        isLoading = true;
        CancellationToken token = cts.Token;

        try
        {
            if (anim != null)
            {
                anim.gameObject.SetActive(true);
                // ロード画面表示（フェードアウト演出）のアニメ再生終了まで待機
                await WaitForAnimationStateAsync(fadeOutStateName, token);
            }

            // 非同期シーンロードを開始し、完了まで待機
            AsyncOperation asyncOp = SceneManager.LoadSceneAsync(sceneName);
            if (asyncOp == null)
            {
                Debug.LogWarning($"シーン '{sceneName}' を読み込めませんでした。Build Profiles / Build Settings を確認してください。");
                return;
            }

            while (!asyncOp.isDone)
            {
                token.ThrowIfCancellationRequested();
                await Task.Yield();
            }

            // シーンロード完了後にフェードインを起動し、再生終了まで待機
            if (anim != null)
            {
                anim.SetTrigger(completeTriggerName);
                await WaitForAnimationStateAsync(fadeInStateName, token);
            }
        }
        catch (System.OperationCanceledException)
        {
            // オブジェクト破棄時のキャンセルは正常終了扱い
        }
        finally
        {
            FinishLoading();
        }
    }

    /// <summary>
    /// 指定した Animator ステートに入り、再生が完了（normalizedTime >= 1.0）するまで待機します
    /// </summary>
    private async Task WaitForAnimationStateAsync(string stateName, CancellationToken token)
    {
        if (anim == null || string.IsNullOrEmpty(stateName)) return;

        // ステートへ遷移するまで待機
        while (!token.IsCancellationRequested)
        {
            if (anim == null || !anim.gameObject.activeInHierarchy) return;

            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (!anim.IsInTransition(0) && stateInfo.IsName(stateName))
            {
                break;
            }

            await Task.Yield();
        }

        // 該当ステートの再生が完了するまで待機（ループしないアニメーション前提）
        while (!token.IsCancellationRequested)
        {
            if (anim == null || !anim.gameObject.activeInHierarchy) return;

            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (!anim.IsInTransition(0) && stateInfo.IsName(stateName) && stateInfo.normalizedTime >= 1f)
            {
                break;
            }

            await Task.Yield();
        }
    }

    private void FinishLoading()
    {
        if (anim != null)
        {
            anim.gameObject.SetActive(false);
        }

        isLoading = false;
    }
}