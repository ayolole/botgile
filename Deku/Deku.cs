using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class Deku : Bot
{
    bool movingForward = true;
    bool targetLocked = false;

    int lostTargetTicks = 0;
    const int MAX_LOST = 25;

    const double WALL_MARGIN = 120;

    Random rnd = new Random();

    static void Main()
    {
        new Deku().Start();
    }

    Deku()
        : base(
            BotInfo.FromFile(
                "Deku.json"
            )
        ) { }


    public override void Run()
    {
        BodyColor = Color.Red;
        GunColor = Color.Black;
        RadarColor = Color.Yellow;
        BulletColor = Color.Orange;
        ScanColor = Color.Cyan;

        while (IsRunning)
        {

            //----------------------------------
            // TARGET HILANG
            //----------------------------------

            if (targetLocked)
            {
                lostTargetTicks++;

                if (
                    lostTargetTicks >
                    MAX_LOST
                )
                {
                    targetLocked =
                        false;
                }
            }


            //----------------------------------
            // WALL AVOIDANCE
            //----------------------------------

            bool nearWall =
                X < WALL_MARGIN ||
                X > ArenaWidth - WALL_MARGIN ||

                Y < WALL_MARGIN ||
                Y > ArenaHeight - WALL_MARGIN;


            if (nearWall)
            {
                double centerX =
                    ArenaWidth / 2;

                double centerY =
                    ArenaHeight / 2;


                double bearing =
                    BearingTo(
                        centerX,
                        centerY
                    );


                SetTurnLeft(
                    bearing
                );

                SetForward(
                    250
                );

                targetLocked =
                    false;
            }

            //----------------------------------
            // NORMAL MOVEMENT
            //----------------------------------

            else
            {
                SetForward(
                    40000
                );


                int turn =
                    rnd.Next(
                        10,
                        25
                    );


                if (
                    movingForward
                )
                    SetTurnRight(
                        turn
                    );

                else
                    SetTurnLeft(
                        turn
                    );
            }


            //----------------------------------
            // SEARCH MODE
            //----------------------------------

            if (!targetLocked)
            {
                SetTurnGunRight(
                    180
                );
            }

            Go();
        }
    }



    //----------------------------------
    // TARGET DETECTED
    //----------------------------------

    public override void OnScannedBot(
        ScannedBotEvent e
    )
    {
        targetLocked =
            true;

        lostTargetTicks =
            0;


        double distance =
            DistanceTo(
                e.X,
                e.Y
            );


        //----------------------------------
        // PREDICTIVE SHOOTING
        //----------------------------------

        double firePower =
            distance < 120 ? 3 :
            distance < 250 ? 2 :
            1;


        double bulletSpeed =
            20 -
            (3 * firePower);


        double time =
            distance /
            bulletSpeed;



        double futureX =
            e.X +

            Math.Sin(
                e.Direction
                *
                Math.PI
                / 180
            )

            *

            e.Speed

            *

            time;



        double futureY =
            e.Y +

            Math.Cos(
                e.Direction
                *
                Math.PI
                / 180
            )

            *

            e.Speed

            *

            time;



        double gunBearing =
            GunBearingTo(
                futureX,
                futureY
            );



        //----------------------------------
        // LOCK TARGET
        //----------------------------------

        SetTurnGunRight(
            gunBearing
            *
            1.2
        );



        //----------------------------------
        // FIRE
        //----------------------------------

        if (

            Math.Abs(
                gunBearing
            )

            < 2

            &&

            GunHeat == 0
        )
        {
            Fire(
                firePower
            );
        }
    }



    //----------------------------------
    // WALL HIT
    //----------------------------------

    public override void OnHitWall(
        HitWallEvent e
    )
    {
        ReverseDirection();

        targetLocked =
            false;
    }



    //----------------------------------
    // BOT COLLISION
    //----------------------------------

    public override void OnHitBot(
        HitBotEvent e
    )
    {
        Fire(3);

        ReverseDirection();

        SetTurnRight(
            90
        );

        targetLocked =
            false;
    }



    //----------------------------------
    // HIT BY BULLET
    //----------------------------------

    public override void OnHitByBullet(
        HitByBulletEvent e
    )
    {
        ReverseDirection();

        SetTurnRight(
            rnd.Next(
                30,
                70
            )
        );

        Go();
    }



    //----------------------------------
    // REVERSE
    //----------------------------------

    void ReverseDirection()
    {
        if (
            movingForward
        )
        {
            SetBack(
                40000
            );

            movingForward =
                false;
        }

        else
        {
            SetForward(
                40000
            );

            movingForward =
                true;
        }
    }
}