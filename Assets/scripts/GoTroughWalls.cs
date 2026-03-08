using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GoTroughWalls : MonoBehaviour
{
    public void onAllWalsBroken()
    {
        
    }
    
    public struct Range
    {
        private float m_st, m_end;

        public Range(float st, float end)
        {
            m_st = st;
            m_end = end;
        }
        
        public float pick()
        {
            return Random.Range(m_st, m_end);
        }
    }
    
    private Collider[] m_kids;
    public Range pickAnother = new Range(0.9f, 11f);
    
    void Start()
    {
        m_kids = GetComponentsInChildren<Collider>();
    }

    void Update()
    {
        executeEvent();
    }
    
    private float m_counter = 0.0f;
    private float m_chosenTime = 10f;
    
    void executeEvent()
    {
        m_counter += Time.deltaTime;

        Debug.Log(m_counter);
        Debug.Log(m_chosenTime);
        Debug.Log('\n');
        
        if (m_counter >= m_chosenTime)
        {
            m_chosenTime = pickAnother.pick();
            m_counter = 0;
            
            var index = Random.Range(0, m_kids.Length);

            while (m_kids[index] == null)
            {
                index = Random.Range(0, m_kids.Length);
            }

            m_kids[index].enabled = false;
            
            for (int i = 0; i < m_kids.Length; i++)
                if (m_kids[i].enabled == true)
                    return;
            
            onAllWalsBroken();
        }
    }
}
