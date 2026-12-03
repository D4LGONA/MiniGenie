using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 짝 후보 친구들이 찾아오게 한다 (지금은 테스트용으로 F1 키)
public class VisitorManager : MonoBehaviour
{
    [SerializeField] GenieAppearance geniePrefab;
    [SerializeField] PartDatabase database;
    [SerializeField] int visitorCount = 3;

    List<GenieAppearance> visitors = new List<GenieAppearance>();  // 지금 와 있는 친구들
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            CallVisitors();
    }

    // 친구들 부르기
    public void CallVisitors()
    {
        SendAway();  // 와 있던 친구들은 먼저 보낸다

        float halfWidth = cam.orthographicSize * cam.aspect;
        float left = cam.transform.position.x - halfWidth;
        float top = cam.transform.position.y + cam.orthographicSize - 1.5f;

        for (int i = 0; i < visitorCount; i++)
        {
            float t = (i + 1f) / (visitorCount + 1f);
            Vector3 pos = new Vector3(left + halfWidth * 2f * t, top, 0f);

            GenieAppearance visitor = Instantiate(geniePrefab, pos, Quaternion.identity);
            visitor.name = "Visitor " + (i + 1);
            visitor.Apply(Genetics.RandomGenome(database));
            visitors.Add(visitor);
        }
    }

    // 친구들 보내기
    public void SendAway()
    {
        foreach (GenieAppearance visitor in visitors)
        {
            if (visitor != null) Destroy(visitor.gameObject);
        }
        visitors.Clear();
    }
}