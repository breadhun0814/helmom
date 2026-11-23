# 후속 기능 자동 실행 검증

이 폴더는 Unity가 가져오지 않는 프로젝트 루트의 검증 소스 보관 위치다. 실제 배포 Assets에 포함하지 않는다.

실행하려면 ContinuationQA.cs를 Assets에, ContinuationBuild.cs를 Assets/Editor에 임시 복사한 뒤 Unity Editor batchmode에서 ContinuationBuild.Run을 실행한다. 결과는 프로젝트 바깥의 HelmomContinuationQA/HelmomQA.exe로 빌드된다. 이 별도 실행 파일은 게임 함수를 호출해 검증하고 종료한다. 검사 시작 전에 보관한 기존 체크포인트를 정상 종료 시 복원한다. 별도 테스트 사용자 프로필에서 실행하는 것이 가장 안전하다.

검사가 끝나면 임시 복사한 두 파일과 meta를 Assets에서 제거한 뒤 Chapter2Build.Windows로 실제 배포 빌드를 만든다. 실제 입력에 의한 플레이 검증을 대체하는 것으로 표기하지 않는다.

검증 요약과 한계는 ../docs/IMPLEMENTATION-2026-11-23.md에 있다.
