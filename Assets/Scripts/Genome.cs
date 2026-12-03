using System;
using UnityEngine;

// 부위 하나의 유전 정보: 모양 카드 이름 2개 + 색 1개
[Serializable]
public class PartGene
{
    public string shapeA;  // 한쪽 부모에게서 받은 모양 (카드 이름)
    public string shapeB;  // 다른 쪽 부모에게서 받은 모양 (카드 이름)
    public Color color;    // 색 (섞임 유전이라 1개)
}

// 미니지니 한 마리의 유전자 수첩
[Serializable]
public class Genome
{
    public Color bodyColor;  // 머리·몸통·팔·다리 공통 색

    public PartGene ears = new PartGene();
    public PartGene eyes = new PartGene();
    public PartGene mouth = new PartGene();
    public PartGene deco = new PartGene();
    public PartGene tail = new PartGene();

    // 부위 이름으로 그 부위 칸을 꺼낸다 (5부위를 반복문으로 돌 때 편하게)
    public PartGene Get(PartType part)
    {
        switch (part)
        {
            case PartType.Ears: return ears;
            case PartType.Eyes: return eyes;
            case PartType.Mouth: return mouth;
            case PartType.Deco: return deco;
            default: return tail;
        }
    }
}