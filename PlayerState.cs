using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorial2
{
    public enum PlayerState
    {
        Normal,
        Attacking,
        Invincible,
        Dead,
        Respawning
    }

    public enum EnemyState
    {
        Idle,
        Chasing,
        Attacking,
        Knockback,
        Dead
    }
    public enum GameState
    {
        MainMenu,
        Playing,
        GameOver,
        Victory
    }

}
