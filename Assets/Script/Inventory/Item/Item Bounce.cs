using System.Collections;
using System.Collections.Generic;
using System.Drawing.Printing;
using Unity.VisualScripting;
using UnityEngine;
namespace Mor.Inventory
{
    public class ItemBounce : MonoBehaviour
    {
        private Transform spriteTransform;
        private BoxCollider2D boxCollider;
        private float distance;
        public float grivate = -3.5f;
        private Vector3 targetPos;
        private Vector2 direction;
        private bool isGround;
        private void Awake()
        {
            spriteTransform = transform.GetChild(0);
            boxCollider = GetComponent<BoxCollider2D>();
            boxCollider.enabled = false;
        }
        private void Update()
        {
            Bounce();
        }
        public void InitBounceItem(Vector3 target, Vector2 dir)
        {
            boxCollider.enabled = false;
            targetPos = target;
            direction = dir;
            distance = Vector3.Distance(targetPos,transform.position);
            spriteTransform.position += Vector3.up * 1.5f;
        }
        public void Bounce()
        {
            isGround = spriteTransform.position.y <= transform.position.y;
            if (Vector3.Distance(targetPos, transform.position) > 0.1f)
            {
                transform.position += (Vector3)direction * -grivate * distance * Time.deltaTime;
            }
            if (!isGround)
            {
                spriteTransform.position += Vector3.up * grivate * Time.deltaTime;
            }
            else
            {
                spriteTransform.position = transform.position;
                boxCollider.enabled = true;
            }
        }
    }
}

