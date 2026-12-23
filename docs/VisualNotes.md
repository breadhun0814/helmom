# 헬맘 · 빛과 시야

## 참고한 장면과 적용 범위

| 참고 자료 | 확인한 내용 | 헬맘에 적용한 부분 |
| --- | --- | --- |
| [딱봐도 · 기괴한 숲 속에서 나타난 여자들](https://www.youtube.com/shorts/xisCk_hTKoI) | 어두운 숲의 좁은 광원, 같은 차림의 인물들. 시선을 돌리면 다가오는 규칙은 게시자의 설명에서 확인했다. | 도시 추격에서 손전등의 중심에 들어온 분신만 정지한다. 실제 엄마와 학교 추격에는 정지 효과가 없다. |
| [조성준 · IDEAL](https://www.youtube.com/watch?v=O51BQVMY79A&t=105s) | Unity 2021.3.5f1 프로젝트로 소개됐다. 어두운 복도에서 Unity 통계 창과 최적화 후 목표 수치를 보여 준다. | 조명과 통로의 대비를 조절하고 나무별로 잎을 합쳤다. 영상의 성능 수치는 헬맘의 측정치로 사용하지 않았다. |
| [오늘코딩 · Tripo AI](https://www.youtube.com/watch?v=6Fb845UR2kI&t=445s) | Unity 화면의 Tripo DCC Bridge 설치 안내를 확인했다. 챕터에는 분할, 리토폴로지, 자동 리깅, Unity 후처리도 소개된다. | 무료 GLB의 표면과 부품을 분리해 Unity에서 사용했다. 원본의 금속성, 거칠기, 법선 정보를 추가로 읽는다. 이번 작업은 Tripo 생성 API와 DCC Bridge를 사용하지 않았다. |

세 영상의 일부 구간과 공개 설명을 대조했다. 영상 또는 게임의 원본 캐릭터와 장면 파일은 포함하지 않았다.

## Unity 공식 GitHub 스킬

- [craft-game-floors · scene-lighting](https://github.com/Unity-Technologies/skills/blob/main/skills/craft-game-floors/references/scene-lighting.md)에서 광원 방향, 그림자 거리, 하늘·수평선·지면의 환경광 구분을 참고했다. 기존 Unity 6 Built-in 렌더러를 유지했다. URP 전용 Volume은 사용하지 않는다.
- [fix-3d-physics-collisions](https://github.com/Unity-Technologies/skills/blob/main/skills/fix-3d-physics-collisions/SKILL.md)와 [Unity Raycast](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Physics.Raycast.html)를 참고했다. 조명 원점과 장애물 레이어를 검사하고 트리거를 제외한다. 문이 닫혔을 때와 열린 상태에서 각각 확인한다.
- [Unity Companion License](https://github.com/Unity-Technologies/skills/blob/main/LICENSE.md)가 적용되는 공식 자료다. 공개 문서를 읽고 구현했으며 외부 실행 코드는 설치하지 않았다.

## 검증 방법

Windows Unity Player에서 별도의 HELMOM_QA 빌드를 사용한다. 일반 실행본에서는 촬영과 경로 검사 코드를 제외한다.

- `-hunt-audit`는 실제 게임 카메라와 별도 검증 시점을 사용한다. 손전등 배터리, 문, 아이템과 UI를 확인한다.
- `-hunt-audit -lightfilm`은 30fps로 630프레임을 출력한다. 카메라와 추격 시작 위치를 지정한 연출 영상이다. 분신에는 실제 추격 업데이트 함수를 사용한다. 10초부터 손전등을 켰을 때와 껐을 때의 이동 거리를 기록한다.
- `-city-routes -tour`는 이동 컴포넌트로 은신처, 열쇠 후보 지점, 건물 출입, 집 안의 목표를 검사한다. 일부 구간은 야간 조건을 강제로 설정한다.
- `-school-routes -study`는 각 층 출입문, 화장실 은신, 세 계단의 양방향 이동과 추격을 검사한다. 경로별로 출발점을 배치하고 테스트에 필요한 보호 시간을 설정한다.

위 검사는 실제 키보드로 처음부터 결말까지 플레이한 기록과 구분한다.