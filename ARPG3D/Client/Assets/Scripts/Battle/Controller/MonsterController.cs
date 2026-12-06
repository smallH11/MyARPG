using System;
using System.Collections.Generic;
using UnityEngine;

public class MonsterController : Controller
{
    private void Update()
    {
        Vector3 velocity = Vector3.zero;
        if (isMove)
        {
            SetDir();
            velocity = transform.forward * Constants.MonsterMoveSpeed;
        }
        MoveCharacter(velocity);
    }
    private void SetDir()
    {
        float angle = Vector2.SignedAngle(Dir, new Vector2(0, 1));
        Vector3 eulerAngles = new Vector3(0, angle, 0);
        transform.localEulerAngles = eulerAngles;
    }
}
