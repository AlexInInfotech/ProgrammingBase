UML-диаграмма: https://boards.yandex.ru/whiteboard/?hash=49bad0c2ff9638c3807e54c9a60f0f5c
Структура сцен
• Field (Главная сцена) — корневое 3D-пространство (Node3D) с полом (MeshInstance3D), врагом (Enemy), игроком (Player) и точками патрулирования (Marker3D, Marker3D2, Marker3D3).
• Enemy (Враг) — сущность (CharacterBody3D) с коллизией, мешем, двумя метками Label3D, машиной состояний StateMachine (дочерние ноды: PatrolState, ChaseState, AttackState, RetreatState, RecoveryState) и компонентами MoveComponent и HealthComponent.
• Player (Игрок) — тестовая цель (Node3D) для проверки переходов между состояниями.
Взаимодействие компонентов
• StateMachine при старте собирает дочерние состояния, инициализирует их и запускает PatrolState. В каждом кадре вызывает Process(delta) активного состояния и обновляет его название в Label3D при смене.
• Состояния в Process(delta) проверяют условия и запрашивают смену состояния через _stateMachine.ChangeState(). При переходе вызываются Exit() старого состояния и Enter() нового.
• Движение и здоровье делегируются компонентам MoveComponent и HealthComponent.
Описание классов
• StateMachine.cs — хранит ссылку на entity, список состояний _states, текущее состояние currentState и метку _stateLabel. Управляет циклом жизни и переключением состояний.
• State.cs — абстрактный базовый класс состояния с защищённой ссылкой _stateMachine и методами Initialize(), Enter(), Process(double delta) и Exit().
• PatrolState.cs — перемещает сущность по массиву _patrolPoints через MoveComponent. При сближении с _target на дистанцию _detectionRadius переключает на преследование.
• ChaseState.cs — направляет сущность к _target через MoveComponent. При сближении до _attackRadius переводит в атаку, при удалении дальше _loseTargetRadius — в патруль.
• AttackState.cs — с интервалом _attackCooldown наносит урон через HealthComponent. При падении currentHealth ниже _minHealth переводит в отступление, при выходе цели из _attackRadius — в преследование.
• RetreatState.cs — задаёт точку отхода от текущей позиции по оси Z на _retreatRadius через MoveComponent. При превышении _retreatRadius до цели переводит в восстановление.
• RecoveryState.cs — раз в _tickInterval секунд вызывает Heal(_healthPerSecond) у HealthComponent. При достижении maxHealth возвращает в патрулирование.
• MoveComponent.cs — двигает CharacterBody3D к точке target со скоростью speed через MoveAndSlide().
• HealthComponent.cs — управляет maxHealth и currentHealth (TakeDamage, Heal) и обновляет текст здоровья в _stateLabel.