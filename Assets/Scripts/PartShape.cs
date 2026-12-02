using UnityEngine;

// 유전되는 부위 5곳
public enum PartType { Ears, Eyes, Mouth, Deco, Tail }

// 모양 카드 한 장 (예: 고양이귀)
[CreateAssetMenu(fileName = "PartShape", menuName = "MiniGenie/Part Shape")]
public class PartShape : ScriptableObject
{
    public string id;        // 이름표 (저장할 때 이 이름을 씀)
    public PartType part;    // 어느 부위인지
    public int priority;     // 높을수록 우성
    public Sprite sprite;    // 그림
    public bool isRare;      // 희귀 모양인지

    // 이름표를 비워 두면 파일 이름으로 자동으로 채움
    void OnValidate()
    {
        if (string.IsNullOrEmpty(id)) id = name;
    }
}