using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class Bakugo : Bot
{
    bool hasTarget = false;

    // double targetX;
    // double targetY;

    int lostTargetTicks = 0;
    int fireCooldown = 0;

    static void Main(string[] args)
    {
        new Bakugo().Start();
    }

    Bakugo()
        : base(BotInfo.FromFile("Bakugo.json")) { }


    public override void Run()
    {
        BodyColor = Color.Blue;
        GunColor = Color.Black;
        RadarColor = Color.Red;
        BulletColor = Color.Yellow;

        // radar + gun satu kesatuan
        AdjustGunForBodyTurn = false;
        AdjustRadarForGunTurn = false;
        AdjustRadarForBodyTurn = false;


        while(IsRunning)
        {

            if(fireCooldown > 0)
                fireCooldown--;


            // kalau ada target, tapi lepas dari radar maka target dianggap hilang

            if(hasTarget)
            {
                lostTargetTicks++;

                if(lostTargetTicks > 25)
                {
                    hasTarget = false;
                }
            }


            // kalau gak ada target, muter aja

            if(!hasTarget)
            {
                TurnRight(30);
            }
        }
    }



    public override void OnScannedBot(
    ScannedBotEvent e)
    {
    hasTarget = true;
    lostTargetTicks = 0;

    double distance =
        DistanceTo(e.X, e.Y);

    double bearing =
        BearingTo(e.X, e.Y);

    // belok sebagian saja
    SetTurnLeft(
        bearing * 0.6
    );


    // jaga jarak
    if(distance > 220)
    {
        SetForward(80);
    }

    else if(distance > 120)
    {
        SetForward(40);
    }

    else if(distance < 80)
    {
        SetBack(30);
    }

    else
    {
        SetForward(10);
    }


    // tembak kalau pas gak panas dan gak cooldown

    if(
        GunHeat == 0 &&
        fireCooldown == 0 &&
        Math.Abs(bearing) < 15
    )
    {

        if(distance < 150)
            Fire(2);

        else
            Fire(1);


        fireCooldown = 12;
    }


    Go();
    }




    public override void OnHitByBullet(
        HitByBulletEvent e)
    {

        SetTurnRight(20);

        SetForward(40);

        Go();
    }




    public override void OnHitWall(
        HitWallEvent e)
    {

        SetBack(100);

        SetTurnRight(120);

        Go();
    }




    public override void OnBotDeath(
        BotDeathEvent e)
    {
        hasTarget = false;
    }
}