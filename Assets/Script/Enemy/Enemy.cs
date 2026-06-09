using MFarm.AStar;
using UnityEngine;
namespace Mor.Enemy
{   
    public class Enemy : MonoBehaviour
    {
        [Header("基础组件")]
        protected Animator animator;
        [HideInInspector] public Rigidbody2D rb;
        [HideInInspector] public BoxCollider2D boxCollider;
        private Grid grid;
        [HideInInspector] public bool isWaiting;
        //private Transform currentAttacker;
        
        public bool isHurt;

        // public PhysicalCheck physicalCheck;
        public bool isIdle;
        [Header("状态")]
        private BaseState currentState;
        protected BaseState patrolState;
        protected BaseState chaseState;
        protected BaseState skillState;
        protected BaseState attackState;
        [Header("敌人属性")]
        public float currentSpeed;
        public int health;
        [Header("追击属性")]
        public bool isChasing;
        public float chaseSpee;
        
        [Header("巡逻属性")]
        public float patrolSpeed;
        public int wanderRange = 5;
        public float waitTime;
        public bool isPatroling;
        [Header("攻击属性")]
        public float AttackRange;
        public bool isAttacking;
        public float AttackDemage;
        [Header("技能属性")]
        public float SkillRange;
        public bool isSkilling;
        public float SkillDemage;
        
        protected virtual void Awake()
        {
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
            //physicalCheck = new PhysicalCheck();
        }
        protected virtual void OnEnable()
        {
            // FSM.Instance.AddState(EnemyState.patrolState, patrolState);
            // FSM.Instance.AddState(EnemyState.chaseState, chaseState);
            // FSM.Instance.AddState(EnemyState.skillState, skillState);
            // FSM.Instance.AddState(EnemyState.attackState, attackState);
            currentState = patrolState;
            if (currentState != null)
                currentState.EnterState(this);  
            grid = FindObjectOfType<Grid>();
        }
        protected virtual void Update()
        {
            if (currentState == null) return;
            currentState.LogicUpdate();
        }
        protected virtual void FixedUpdate()
        {
            if (currentState == null) return;
            currentState.PhysicsUpdate();
        }
        protected virtual void OnDisable()
        {
            if (currentState != null)
                currentState.ExitState();
        }
        /// <summary>
        /// 状态切换
        /// </summary>
        /// <param name="State">状态类型</param>
        public void SwitchState(EnemyState State)
        {
            var newState = State switch
            {
                EnemyState.patrolState => patrolState,
                EnemyState.chaseState => chaseState,
                EnemyState.skillState => skillState,
                EnemyState.attackState => attackState,
                _ => null
            };
            if (newState == null)
            {
                Debug.LogWarning($"状态切换失败：{State} 未初始化");
                return;
            }
            currentState.ExitState();
            currentState = newState;
            currentState.EnterState(this);
        }
        /// <summary>
        /// 根据格子坐标获取世界坐标（格子中心点）
        /// </summary>
        /// <param name="gridPos"></param>
        /// <returns></returns>
        public Vector3 GetWorldPosition(Vector3Int gridPos)
        {
            Vector3 worldPos = grid.CellToWorld(gridPos);
            return new Vector3(
                worldPos.x + Setting.gridCellSize / 2f,
                worldPos.y + Setting.gridCellSize / 2f,
                0
            );
        }
        /// <summary>
        /// 检测玩家是否进入追击范围
        /// </summary>
        /// <param name="enemy"></param>
        /// <param name="checkRange"></param>
        /// <param name="checkLayer"></param>
        /// <returns></returns>
        public bool CanChasePlayer(Transform enemy, int checkRange, LayerMask checkLayer)
        {
            return Physics2D.OverlapBox(enemy.position, new Vector2(checkRange * 2, checkRange * 2), 0f, checkLayer);
        }        
        /// <summary>
        /// 判断玩家是否进入攻击距离
        /// </summary>
        /// <param name="enemy">enemy坐标</param>
        /// <param name="player">玩家坐标</param>
        /// <param name="attackRange">攻击距离</param>
        /// <returns></returns>
        public bool CanAttackPlayer(Transform enemy,Transform player,float attackRange)
        {
            return Vector2.Distance(enemy.position, player.position) <= attackRange;
        }
        /// <summary>
        /// 绘制检测范围
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, new Vector3(wanderRange * 2, wanderRange * 2, 0f));
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position, new Vector3(AttackRange * 2, AttackRange * 2, 0f));
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position, new Vector3(SkillRange * 2, SkillRange * 2, 0f));
        }
    }
}