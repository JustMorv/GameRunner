using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Точки патрулирования
    [SerializeField] Transform[] waypoints;

    // Скорость движения
    [SerializeField] float moveSpeed = 2f;

    // Скорость поворота
    [SerializeField] float rotationSpeed = 180f;

    // Время ожидания
    [SerializeField] float waitTime = 2f;

    // Компонент анимации
    [SerializeField] Animator animator;

    // Номер текущей точки
    private int currentWaypoint = 0;

    // Состояние ожидания
    private bool isWaiting = false;

    // Таймер ожидания
    private float waitTimer = 0f;

    void Update()
    {
        // Проверяем наличие точек
        if (waypoints == null || waypoints.Length == 0)
        {
            return;
        }

        if (isWaiting)
        {
            Wait();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        // Получаем текущую точку
        Transform target = waypoints[currentWaypoint];

        // Направление до точки
        Vector3 direction =
            target.position - transform.position;

        direction.y = 0f;

        // Поворачиваем призрака
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // Сначала заканчиваем поворот
            if (Quaternion.Angle(
                transform.rotation,
                targetRotation
            ) > 5f)
            {
                animator.SetBool("isMoving", false);
                return;
            }
        }

        // Двигаемся к точке
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        // Включаем анимацию движения
        animator.SetBool("isMoving", true);

        // Проверяем достижение точки
        if (Vector3.Distance(
            transform.position,
            target.position
        ) < 0.05f)
        {
            // Начинаем ожидание
            isWaiting = true;

            // Устанавливаем время ожидания
            waitTimer = waitTime;

            // Включаем анимацию покоя
            animator.SetBool("isMoving", false);
        }
    }

    void Wait()
    {
        // Уменьшаем таймер
        waitTimer -= Time.deltaTime;

        if (waitTimer <= 0f)
        {
            // Выбираем следующую точку
            currentWaypoint++;

            // Возвращаемся к первой точке
            if (currentWaypoint >= waypoints.Length)
            {
                currentWaypoint = 0;
            }

            // Заканчиваем ожидание
            isWaiting = false;
        }
    }
}
