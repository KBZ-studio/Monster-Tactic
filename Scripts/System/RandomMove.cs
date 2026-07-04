using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMove : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] public float minX = -5f;           // 最左位置
    [SerializeField] public float maxX = 5f;            // 最右位置
    [SerializeField] public float minY = -3f;           // 最下位置（可选）
    [SerializeField] public float maxY = 3f;            // 最上位置（可选）
    [SerializeField] public float moveSpeed = 2f;       // 固定移动速度（可配置）
    [SerializeField] public bool loopForever = true;    // 是否无限循环

    private Tweener currentTween;
    private Vector3 currentTarget;

    void Start()
    {
        StartRandomMovement();
    }
    public void StartRandomMovement()
    {
        // 停止当前移动
        currentTween?.Kill();

        // 获取当前位置
        Vector3 startPos = transform.position;

        // 生成随机目标位置
        currentTarget = GetRandomPosition();

        // 计算距离
        float distance = Vector3.Distance(startPos, currentTarget);

        // 根据距离和速度计算移动时间
        float duration = distance / moveSpeed;

        // 使用DoTween移动到随机位置
        currentTween = transform.DOMove(currentTarget, duration)
            .SetEase(Ease.Linear)  // 匀速移动
            .OnComplete(() =>
            {
                if (loopForever)
                {
                    StartRandomMovement(); // 移动完成后再次随机
                }
            });
    }
    private Vector3 GetRandomPosition()
    {
        return new Vector3(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY),
            transform.position.z
        );
    }
    // 停止移动
    public void StopMovement()
    {
        currentTween?.Kill();
    }
    // 设置移动速度
    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = Mathf.Max(0.001f, newSpeed); // 确保速度为正数
        // 如果正在移动，重新开始以应用新速度
        if (currentTween != null && currentTween.IsPlaying())
        {
            StartRandomMovement();
        }
    }
}
