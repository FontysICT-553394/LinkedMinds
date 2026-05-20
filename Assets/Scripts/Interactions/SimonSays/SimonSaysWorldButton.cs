using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class WorldButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string colorName;
    [SerializeField] private SimonSaysInput SimonSaysInput;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private Color startingColor;

    private void Start()
    {
        startingColor = spriteRenderer.color;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SimonSaysInput.ReceiveInput(colorName);
        StartCoroutine(ChangeColorTemporarily());
    }

    private IEnumerator ChangeColorTemporarily()
    {
        switch(colorName)
        {
            case "R":
                spriteRenderer.color = Color.red;
                break;
            case "G":
                spriteRenderer.color = Color.green;
                break;
            case "B":
                spriteRenderer.color = Color.blue;
                break;
            case "Y":
                spriteRenderer.color = Color.yellow;
                break;
        }
        
        yield return new WaitForSeconds(0.5f);
        spriteRenderer.color = startingColor;
    }
}
