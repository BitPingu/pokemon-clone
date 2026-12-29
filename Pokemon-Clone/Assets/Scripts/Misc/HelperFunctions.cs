
using UnityEngine;

public static class HelperFunctions
{
   public static float GetGroundY(Vector3 rayStartPosition)
    {
        //Shoot ray downwards til hit ground
        RaycastHit hit;
        bool hitGround = Physics.Raycast(rayStartPosition, Vector3.down, out hit, 1000, LayerMask.GetMask("Ground"));

        if (hitGround)
        {
            return hit.point.y;
        }
        return rayStartPosition.y;
    }

    public static Color32 GetColourFromElementType(EElementalType elementType)
    {
        switch (elementType)
        {
            case EElementalType.Normal:
                return new Color32(164, 164, 164, 255);

            case EElementalType.Fire:
                return new Color32(227, 121, 37, 255);

            case EElementalType.Water:
                return new Color32(37, 197, 227, 255);

            case EElementalType.Grass:
                return new Color32(34, 209, 43, 255);

            case EElementalType.Electric:
                return new Color32(227, 198, 37, 255);

            case EElementalType.Poison:
                return new Color32(124, 31, 204, 255);

            case EElementalType.Ground:
                return new Color32(101, 79, 46, 255);

            case EElementalType.Rock:
                return new Color32(162, 132, 59, 255);

            case EElementalType.Flying:
                return new Color32(138, 227, 209, 255);

            case EElementalType.Steel:
                return new Color32(118, 161, 158, 255);

            case EElementalType.Dark:
                return new Color32(67, 64, 109, 255);

            case EElementalType.Ghost:
                return new Color32(97, 75, 116, 255);

            case EElementalType.Fairy:
                return new Color32(217, 92, 212, 255);

            case EElementalType.Bug:
                return new Color32(153, 176, 89, 255);

            case EElementalType.Ice:
                return new Color32(140, 237, 241, 255);

            case EElementalType.Dragon:
                return new Color32(136, 110, 113, 255);

            case EElementalType.Psychic:
                return new Color32(184, 129, 171, 255);
        }

        return Color.white;
    }
}
