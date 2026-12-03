using System.Collections.Generic;
using UnityEngine;

// 모양 카드를 모아 둔 앨범
[CreateAssetMenu(fileName = "PartDatabase", menuName = "MiniGenie/Part Database")]
public class PartDatabase : ScriptableObject
{
    public List<PartShape> shapes = new List<PartShape>();  // 카드 목록

    // 1. 이름으로 카드 찾기 (없으면 null)
    public PartShape Get(string id)
    {
        foreach (PartShape shape in shapes)
        {
            if (shape.id == id) return shape;
        }
        return null;
    }

    // 2. 그 부위의 일반 카드 중 하나를 랜덤으로 뽑기
    public PartShape RandomCommon(PartType part)
    {
        List<PartShape> list = new List<PartShape>();
        foreach (PartShape shape in shapes)
        {
            if (shape.part == part && !shape.isRare) list.Add(shape);
        }
        return list[Random.Range(0, list.Count)];
    }
}