using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class AllMight : Bot
{
    Random rnd = new Random();

    bool hasTarget = false;
    int lostTargetTicks = 0;

    double moveAmount;
    double targetX = 0;
    double targetY = 0;
    double targetDistance = double.MaxValue;

    int targetTimeout = 0;

    static void Main()
    {
        new AllMight().Start();
    }

    AllMight()
        : base(BotInfo.FromFile("AllMight.json"))
    {
    }


    public override void Run()
    {
        AdjustGunForBodyTurn = true;
        AdjustRadarForGunTurn = true;
        AdjustRadarForBodyTurn = true;

        moveAmount =
            Math.Max(
                ArenaWidth,
                ArenaHeight
            );


        // menuju wall
        TurnLeft(Direction % 90);

        Forward(moveAmount);

        TurnRight(90);


        while (IsRunning)
        {
            lostTargetTicks++;

            if (lostTargetTicks > 10)
            {
                hasTarget = false;
            }


            // kalau kehilangan target
            if (!hasTarget)
            {
                SetTurnRadarRight(360);
            }


            // bergerak seperti WallsBot
            SetForward(moveAmount);

            SetTurnRight(90);

            Go();
        }
    targetTimeout++;

    if(targetTimeout > 40){
        hasTarget = false;
        targetDistance = double.MaxValue;
        }
    }



    public override void OnScannedBot(
    ScannedBotEvent e)
{
    double distance =
        DistanceTo(
            e.X,
            e.Y
        );


    // ==========================
    // PILIH TARGET TERDEKAT
    // ==========================

    if(
        !hasTarget ||
        distance < targetDistance ||
        targetTimeout > 20
    )
    {
        targetX = e.X;
        targetY = e.Y;

        targetDistance =
            distance;

        targetTimeout = 0;

        hasTarget = true;
    }

    targetTimeout++;


    // abaikan musuh lain
    if(
        DistanceTo(
            targetX,
            targetY
        )
        <
        distance - 20
    )
    {
        return;
    }



    // ==========================
    // RADAR LOCK
    // ==========================

    double radarBearing =
        RadarBearingTo(
            targetX,
            targetY
        );

    SetTurnRadarLeft(
        radarBearing * 2
    );



    // ==========================
    // PREDIKSI AIM
    // ==========================

    double futureX =
        targetX +
        Math.Sin(
            e.Direction *
            Math.PI/180
        )
        *
        e.Speed *
        4;



    double futureY =
        targetY +
        Math.Cos(
            e.Direction *
            Math.PI/180
        )
        *
        e.Speed *
        4;



    double gunBearing =
        GunBearingTo(
            futureX,
            futureY
        );


    SetTurnGunLeft(
        gunBearing
    );



    // ==========================
    // JAGA JARAK
    // ==========================

    if(distance < 120)
    {
        SetBack(60);

        SetTurnRight(90);
    }



    // ==========================
    // FIRE
    // ==========================

    double firePower =
        distance < 80 ? 3 :
        distance < 180 ? 2 :
        1;



    if(
        GunHeat == 0 &&
        Math.Abs(
            gunBearing
        ) < 6
    )
    {
        Fire(
            firePower
        );
    }


    Go();
}



    public override void OnHitByBullet(
        HitByBulletEvent e)
    {
        // dodge kecil
        Back(
            40 +
            rnd.Next(30)
        );


        if (rnd.Next(2) == 0)
        {
            TurnRight(90);
        }
        else
        {
            TurnLeft(90);
        }
    }



    public override void OnHitWall(
        HitWallEvent e)
    {
        Back(30);

        TurnRight(90);
    }



    public override void OnHitBot(
        HitBotEvent e)
    {
        Back(80);

        TurnRight(90);
    }
}