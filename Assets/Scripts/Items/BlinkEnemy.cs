using System.Collections;
using UnityEngine;

public class BlinkEnemy : MonoBehaviour, IDamagable
{
    [SerializeField] Collider2D enemyCollider;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Color hitColor;
    [SerializeField] float blinkWait;
    [SerializeField] int blinkTimes;

    public void Damage(int direction)
    {
        StartCoroutine(Blink());//TODO BN HASTA ACÁ PORQUE ESOT INICIA LA CUESITON
    }

    IEnumerator Blink() 
    {
        enemyCollider.enabled = false;
        spriteRenderer.color = hitColor;

        for (int i = 0; i < blinkTimes; i++)
        {
            spriteRenderer.enabled = false;//gameObject.SetActive(false); //SETACTIVE EN CORRUTINA?
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.enabled = true;//gameObject.SetActive(true);//cambio de llamar a GameObject a pasar a llamar al SpriteRenderer (cambio de color). Llamando al GObject disableamos el objeto en si.
            yield return new WaitForSeconds(blinkWait);
        }

        spriteRenderer.color = Color.white;
        enemyCollider.enabled = true;
    }
}
