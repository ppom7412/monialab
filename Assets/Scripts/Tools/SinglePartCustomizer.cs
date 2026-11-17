using NaughtyAttributes;
using UnityEngine;

public class SinglePartCustomizer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _partRenderer;

    private MaterialPropertyBlock _mpb;

    private static readonly int MainColorID = Shader.PropertyToID("_PartColor");

    private void Awake()
    {
        InitPropertyBlock();
    }

    private void InitPropertyBlock()
    {
        if (_mpb == null)
        {
            _mpb = new MaterialPropertyBlock();
        }
    }

    /// <summary>
    /// 해당 파츠(예: 머리카락)의 세부 색상을 지정
    /// </summary>
    public void SetPartColors(Color main)
    {
        if (_partRenderer == null) return;

        // 에디터 비실행 상태에서 호출되어도 mpb가 null이 아니도록 보장
        InitPropertyBlock();

        _partRenderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(MainColorID, main);
        _partRenderer.SetPropertyBlock(_mpb);
    }

    #region Testing Methods (Editor Only)

    [ColorUsage(false)] public Color _testMainColor = Color.black;

    [Button]
    public void RandomMaskColors()
    {
        _testMainColor = Random.ColorHSV();
        SetPartColors(_testMainColor);
        Debug.Log("랜덤 마스크 색상 적용 완료");
    }

    #endregion
}