# 3D 1인칭 슈팅 | ShotGame

적을 처치해 목표 점수를 채우고 계단을 통해 다음 스테이지로 이동하는 1인칭 슈팅 게임입니다. 기본 도형으로 전투 공간과 적을 만들고, 조준한 부위에 따라 달라지는 피해와 스테이지 전환을 구현했습니다.

## 실행과 조작

- Unity Hub에서 이 저장소를 **Unity 2021.3.16f1**로 열고 [Main 씬](Assets/Scenes/Main.unity)을 재생합니다.
- WASD로 이동하고 마우스로 조준합니다. 왼쪽 클릭으로 발사하고 R로 재장전합니다. Space는 점프, Esc는 메뉴입니다.

## 학습 목표와 구현

| 목표 | 구현 방식 |
| --- | --- |
| 이동과 시선 분리 | [PlayerMove](Assets/Scripts/PlayerMove.cs)에서 좌우 회전은 캐릭터에, 상하 회전은 자식 카메라에 적용했습니다. 발밑의 지면을 Raycast로 확인해 연속 점프를 막았습니다. |
| 부위별 피격 판정 | [BulletMove](Assets/Scripts/BulletMove.cs)가 충돌한 태그를 읽고 부모 오브젝트의 체력에서 머리는 100, 몸통은 25를 차감합니다. |
| 스테이지 진행 | [EnemyMove](Assets/Scripts/EnemyMove.cs)에서 적 처치 시 10점을 더하고 [Stage_Clear](Assets/Scripts/Stage_Clear.cs)에서 목표 점수 도달 여부를 확인합니다. |

[3D 1인칭 슈팅 시연 영상 보기 (YouTube)](https://youtu.be/1KItpOfGOzw)

## 트러블슈팅 | 벽과 계단의 충돌 구분

플레이어의 피격용 Box Collider가 일반 벽에도 반응해 계단 진입을 구분하기 어려웠습니다. 계단에 전환 전용 충돌체를 두고, [PlayerMove](Assets/Scripts/PlayerMove.cs)의 진입·이탈 이벤트에서 상대 태그가 `Trigger`인지 먼저 검사했습니다. 이 구역을 통과할 때만 다음 맵을 생성하고 이전 맵을 정리하도록 했습니다.

## 사용 에셋

- Unity 기본 도형과 [직접 구성한 프리팹](Assets/Prefabs)으로 적, 탄환, 계단과 스테이지를 만들었습니다.
- [TextMesh Pro](Assets/TextMesh%20Pro)로 점수, 체력, 탄약을 표시했습니다.

## 제한사항

총기 모델과 사격 효과음, 폭탄 등 보조 아이템은 구현하지 않았습니다. 탄환은 Rigidbody에 힘을 가해 발사하며, 거리별 낙차를 검증하는 작업은 남아 있습니다.
