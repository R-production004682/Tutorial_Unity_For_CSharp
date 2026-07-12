using System.Collections;
using UnityEngine;

public class PlayerDamageController_ForBool : MonoBehaviour
{
    // SerializeField : Unity の Inspector で変数を表示するための属性
    [SerializeField] private int hp = 100;
    [SerializeField] private int damage = 10;

    // ゲームオーバー状態を管理するフラグ
    private bool isGameOver = false;

    private void Update()
    {
        if (isGameOver)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            hp = Mathf.Max(hp - damage, 0);

            Debug.Log($"<color=green>被弾しました！【Player HP: {hp}】</color>");

            StartCoroutine(Blink()); // 実装任意

            if (hp <= 0)
            {
                isGameOver = true;
                Debug.Log("<color=red>ゲームオーバー！</color>");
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
