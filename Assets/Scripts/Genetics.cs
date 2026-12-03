using UnityEngine;

// 유전 규칙 모음
public static class Genetics
{
    // 규칙 1: 완전히 랜덤한 유전자 수첩 만들기
    public static Genome RandomGenome(PartDatabase db)
    {
        Genome g = new Genome();
        g.bodyColor = RandomPastel();

        // 5부위를 하나씩 돌면서 채운다
        foreach (PartType part in System.Enum.GetValues(typeof(PartType)))
        {
            PartGene gene = g.Get(part);
            gene.shapeA = db.RandomCommon(part).id;  // 카드 한 장 뽑기
            gene.shapeB = db.RandomCommon(part).id;  // 따로 한 장 더 뽑기
            gene.color = RandomPastel();
        }
        return g;
    }

    // 규칙 2: 카드 2장 중 겉으로 보이는 카드 (우선순위가 높은 쪽)
    public static PartShape Visible(PartGene gene, PartDatabase db)
    {
        PartShape a = db.Get(gene.shapeA);
        PartShape b = db.Get(gene.shapeB);
        if (a.priority >= b.priority) return a;
        else return b;
    }

    // 랜덤 파스텔 색 (색상은 아무거나, 채도는 낮게, 밝기는 높게)
    static Color RandomPastel()
    {
        return Color.HSVToRGB(Random.value, Random.Range(0.35f, 0.55f), Random.Range(0.85f, 1f));
    }
}