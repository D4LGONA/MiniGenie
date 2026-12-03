using UnityEngine;

// 유전자 수첩을 읽고 캐릭터 그림과 색을 바꾼다
public class GenieAppearance : MonoBehaviour
{
    [SerializeField] PartDatabase database;

    [Tooltip("켜 두면 시작할 때 랜덤 유전자로 바뀜 (테스트용)")]
    [SerializeField] bool randomOnStart = true;

    [Header("몸 (몸통 색 하나로 함께 칠함)")]
    [SerializeField] SpriteRenderer[] bodyParts;  // head, body, arm_L, arm_R, leg_L, leg_R

    [Header("유전 부위")]
    [SerializeField] SpriteRenderer ears;
    [SerializeField] SpriteRenderer eyes;
    [SerializeField] SpriteRenderer mouth;
    [SerializeField] SpriteRenderer deco;
    [SerializeField] SpriteRenderer tail;

    public Genome Genome { get; private set; }  // 지금 입고 있는 유전자 (밖에서는 읽기만)

    void Start()
    {
        if (randomOnStart && Genome == null)
            Apply(Genetics.RandomGenome(database));
    }

    // 수첩대로 겉모습을 바꾼다
    public void Apply(Genome genome)
    {
        Genome = genome;

        // 1. 몸: 같은 색으로 칠하기
        foreach (SpriteRenderer r in bodyParts)
            r.color = genome.bodyColor;

        // 2. 유전 부위 5곳: 보이는 카드의 그림 + 그 부위 색
        foreach (PartType part in System.Enum.GetValues(typeof(PartType)))
        {
            SpriteRenderer r = GetRenderer(part);
            PartGene gene = genome.Get(part);

            r.sprite = Genetics.Visible(gene, database).sprite;
            r.color = gene.color;
        }
    }

    // 부위 이름 → 그 부위 SpriteRenderer
    SpriteRenderer GetRenderer(PartType part)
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