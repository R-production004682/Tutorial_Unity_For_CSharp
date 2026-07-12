using System.Collections;
using UnityEngine;

public class PlayerDamageController : MonoBehaviour
{
    // SerializeField : Unity の Inspector で変数を表示するための属性
    [SerializeField] private int hp = 100;
    [SerializeField] private int damage = 10;

    private void Update()
    {
        // HP が 0 以下になったらゲームオーバー
        if (hp < 0)
        {
            // HP が 0 以下にならないようにする
            hp = 0;
            Debug.Log("<color=green>ゲームオーバー！</color>");
        }

        // スペース Key が押下されたらダメージを受ける
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // ダメージ受けた際に点滅させる
            StartCoroutine(Blink()); // 実装任意

            hp = Mathf.Max(hp - damage, 0);
            Debug.Log($"<color=red>被弾しました！【Player HP: {hp}】</color>");

            if (hp <= 0)
            {
                Debug.Log("<color=green>ゲームオーバー！</color>");
            }
            else if (hp <= 30)
            {
                Debug.Log("<color=yellow>ピンチ！</color>");
            }
            else
            {
                Debug.Log("まだ大丈夫！");
            }
        }
    }

    // 実装任意（点滅させたい場合は実装してください）
    [SerializeField] private Renderer renderer;
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private Color normalColor = Color.white;
    // ここまで

    /// <summary>
    /// 点滅処理（実装任意）
    /// </summary>
    /// <returns></returns>
    private IEnumerator Blink()
    {
        renderer.material.color = damageColor;
        yield return new WaitForSeconds(0.1f);

        renderer.material.color = normalColor;
        yield return new WaitForSeconds(0.1f);

        renderer.material.color = damageColor;
        yield return new WaitForSeconds(0.1f);

        renderer.material.color = normalColor;
    }
}
