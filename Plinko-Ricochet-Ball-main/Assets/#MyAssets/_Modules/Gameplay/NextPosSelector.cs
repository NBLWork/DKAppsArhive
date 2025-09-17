using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class NextPosSelector
{
    Wall lastWall;

    [Inject]
    List<Wall> walls;

    public Vector2 ChoseWallAndGetPosition()
    {
        var otherWalls = walls.Where(wall => wall != lastWall).ToList();

        var randomWall = RandomExtension.PickRandom(otherWalls);
        lastWall = randomWall;

        return randomWall.GetRandomPointOnWall();
    }

    public Vector2 GetPositionNotOnPlayerWall()
    {
        var notPlayerWalls = walls.Where(wall => wall.GetComponent<PlayerWall>() == null).ToList();

        var randomWall = RandomExtension.PickRandom(notPlayerWalls);
        lastWall = randomWall;

        return randomWall.GetRandomPointOnWall();
    }
}
