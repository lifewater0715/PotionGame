using System;
using UnityEngine;

public enum PotionBottleType
{
    Triangle,
    Capsule,
    Circle,
    Square
}

public class PotionBottleVisual : MonoBehaviour
{
    [Serializable]
    public class BottleStyle
    {
        public PotionBottleType type;
        public RuntimeAnimatorController controller;
        public Sprite[] liquid;
        public int idleIndex;
        public Sprite[] bottle;
        public Sprite[] frame;
        public Sprite[] overlay;
        public Sprite[] shadow;
        public float bottomY;
        public Vector2 boilPosition;
        public Vector2 boilSize;
        public Vector2 bodyOffset;
        public float bodyRadius;
        public Vector2 neckOffset;
        public Vector2 neckSize;
    }

    [SerializeField] private SpriteRenderer liquidRenderer;
    [SerializeField] private SpriteRenderer bottleRenderer;
    [SerializeField] private SpriteRenderer frameRenderer;
    [SerializeField] private SpriteRenderer overlayRenderer;
    [SerializeField] private SpriteRenderer shadowRenderer;
    [SerializeField] private Animator liquidAnimator;
    [SerializeField] private SpriteRenderer boilRenderer;
    [SerializeField] private BottleStyle[] styles;
    [SerializeField] private PotionBottleType currentType;

    private BottleStyle currentStyle;
    private MaterialPropertyBlock liquidProperties;

    public PotionBottleType CurrentType
    {
        get { return currentType; }
    }

    public PotionBottleType GetRandomType()
    {
        if (styles == null || styles.Length == 0)
        {
            return PotionBottleType.Triangle;
        }

        return styles[UnityEngine.Random.Range(0, styles.Length)].type;
    }

    public void Apply(PotionBottleType type)
    {
        if (styles == null)
        {
            return;
        }

        foreach (BottleStyle style in styles)
        {
            if (style.type != type)
            {
                continue;
            }

            currentStyle = style;
            currentType = type;
            liquidAnimator.runtimeAnimatorController = style.controller;
            liquidRenderer.sprite = style.liquid[style.idleIndex];
            ApplyLiquidTextures();
            ApplyLayers(style.idleIndex);
            ApplyBoilPlacement(style);

            CircleCollider2D body = GetComponent<CircleCollider2D>();
            if (body != null)
            {
                body.offset = style.bodyOffset;
                body.radius = style.bodyRadius;
            }

            CapsuleCollider2D neck = GetComponent<CapsuleCollider2D>();
            if (neck != null)
            {
                neck.offset = style.neckOffset;
                neck.size = style.neckSize;
            }

            return;
        }

        Debug.LogWarning("Potion bottle appearance is not configured: " + type, this);
    }

    public Vector3 GetRestPosition(Vector3 referencePosition)
    {
        if (currentStyle == null || styles == null)
        {
            return referencePosition;
        }

        foreach (BottleStyle style in styles)
        {
            if (style.type == PotionBottleType.Triangle)
            {
                referencePosition.y += (style.bottomY - currentStyle.bottomY) * transform.lossyScale.y;
                break;
            }
        }

        return referencePosition;
    }

    private void ApplyBoilPlacement(BottleStyle style)
    {
        if (boilRenderer == null || boilRenderer.sprite == null)
        {
            return;
        }

        Vector3 position = boilRenderer.transform.localPosition;
        position.x = style.boilPosition.x;
        position.y = style.boilPosition.y;
        boilRenderer.transform.localPosition = position;
        Vector3 size = boilRenderer.sprite.bounds.size;
        if (size.x > 0f && size.y > 0f)
        {
            Vector3 scale = boilRenderer.transform.localScale;
            scale.x = style.boilSize.x / size.x;
            scale.y = style.boilSize.y / size.y;
            boilRenderer.transform.localScale = scale;
        }
    }

    private void ApplyLiquidTextures()
    {
        if (liquidProperties == null)
        {
            liquidProperties = new MaterialPropertyBlock();
        }

        liquidRenderer.GetPropertyBlock(liquidProperties);
        Texture2D texture = liquidRenderer.sprite.texture;
        Material material = liquidRenderer.sharedMaterial;

        if (material != null && material.HasProperty("_Mainimg"))
        {
            liquidProperties.SetTexture("_Mainimg", texture);
        }

        if (material != null && material.HasProperty("_Glowimg"))
        {
            liquidProperties.SetTexture("_Glowimg", texture);
        }

        liquidRenderer.SetPropertyBlock(liquidProperties);
    }

    private void LateUpdate()
    {
        if (currentStyle == null)
        {
            return;
        }

        int index = Array.IndexOf(currentStyle.liquid, liquidRenderer.sprite);
        if (index >= 0)
        {
            ApplyLayers(index);
        }
    }

    private void ApplyLayers(int index)
    {
        SetSprite(bottleRenderer, currentStyle.bottle, index);
        SetSprite(frameRenderer, currentStyle.frame, index);
        SetSprite(overlayRenderer, currentStyle.overlay, index);
        SetSprite(shadowRenderer, currentStyle.shadow, index);
    }

    private static void SetSprite(SpriteRenderer renderer, Sprite[] sprites, int index)
    {
        if (renderer == null || sprites == null || sprites.Length == 0)
        {
            return;
        }

        renderer.sprite = sprites[Mathf.Min(index, sprites.Length - 1)];
    }
}
