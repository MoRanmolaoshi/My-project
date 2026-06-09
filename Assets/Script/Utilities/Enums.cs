public enum ItemType
{
    Seed,Commodity,Furniture,
    HoeTool,ChopTool,BreakTool,WaterTool,CollectTool,ReapTool,
    ReapableScenery,
    Weapon
}
public enum SlotType
{ 
    Bag,Box, Shop
}
public enum InventoryLocation
{ 
    playerBag, Box, Shop
}

public enum HoldType
{ 
    None,Carry,Hoe,Break,Water,Collect,Chop,Reap,Weapon
}

public enum BodyType
{ 
    Arm,Hair,Body,Tool
}

public enum Season
{
    春季,夏季,秋季,冬季
}

public enum SceneType
{ 
    Location,Menu
}

public enum GridType
{ 
    Diggable,DropItem,PlaceFurniture, NPCObstacle
}

public enum ParticaleEffect
{
    None,LeaveFalling1,LeaveFalling2,Rock, ReapableScenery
}

public enum GameState
{
    GamePlay,Pause
}

public enum LightSwitch
{
    moring,night,rain,snow
}
public enum SoundName
{
    none, FootStepSoft, FootStepHard,
    Axe, Pickaxe, Hoe, Reap, Water, Basket,
    Pickup, Plant, TreeFalling, Rustle,
    AmbientCountryside1, AmbientCountryside2, MusicCalm1, MusicCalm2, MusicCalm3, MusicCalm4, MusicCalm5, MusicCalm6, AmbientIndoor1,
    FrsitSceneRainAm,HomeSceneRainAm
}
public enum EnemyState
{
    patrolState, chaseState, skillState,attackState
}
public enum Weathers
{
   sun,rain,snow
}
public enum MissionType
{
    collect,talk,exploration,fight
}
public enum MissionState
{
    completed,inProgress,notStart
}