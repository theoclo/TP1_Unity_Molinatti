using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RotateCubeIfRPressed : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler
{

    private Rigidbody m_rigidBody;
    private Renderer m_renderer;
    private Color m_originalColor;
    
    // Start is called before the first frame update
    void Start()
    {
        m_rigidBody = GetComponent<Rigidbody>();
        m_renderer = GetComponent<Renderer>();
        m_originalColor = m_renderer.material.color;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OnPointerEnter(PointerEventData
        pointerEventData)
    {
        //à completer
        Debug.Log("La souris est entrée sur le cube");
        m_renderer.material.color = Color.yellow;
    }
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        // à completer
        Debug.Log("La souris est sortie du cube");
        m_renderer.material.color = m_originalColor;
    }
    public void OnPointerDown(PointerEventData pointerEventData)
    {
        // à completer

        Debug.Log("La souris a cliqué sur le cube");
        m_rigidBody.AddForce(Camera.main.transform.forward * 1500f);
        
    }
}
