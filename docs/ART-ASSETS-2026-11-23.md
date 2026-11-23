# 새 인물 자산 생성 기록

내장 image_gen 도구로 생성했다. 사용자 제공 인물 사진을 편집하거나 신원을 복제하지 않은 허구 인물이다. 투명 배경과 기존 4방향 입체 재구성 방식을 유지했다. 생성한 비트맵만으로 완전한 스캔 기반 인체나 얼굴 리깅 품질을 보장하지 않는다.

- Resources/UncleTurnaround.bytes: 4열 1행, 삼촌 정면/좌측/뒤/우측. 네이비 재킷과 회색 티셔츠, 일상복의 38세 한국인 남성.
- Resources/PoliceTurnaround.bytes: 4열 1행, 경찰 정면/좌측/뒤/우측. 청색 셔츠·네이비 경찰 재킷·바지·무전기, 무기 없는 35세 한국인 남성.
- Resources/WitnessKids.bytes: 4열 2행, 위 남아·아래 여아 각각 정면/좌측/뒤/우측. 10세 한국 어린이, 일상복.

## 생성 프롬프트 세트

공통: Production character turnaround texture sheet for a Korean first-person narrative game. Transparent alpha background. Four equal-width columns, consistent orthographic FRONT, LEFT PROFILE facing left, BACK, RIGHT PROFILE facing right. Full body at matching scale and foot baseline. Neutral relaxed stance, arms down slightly separated, realistic natural anatomy, soft consistent diffuse studio illumination. No scene, no captions, no borders, no checkerboard pattern, no crops. Intended for existing volumetric reconstruction, no overlapping directions.

삼촌: Same fictional Korean uncle age 38 in one row, short black hair, kind serious natural face, navy casual unbuttoned jacket over light-gray crewneck t-shirt, charcoal trousers, brown casual shoes. No apron, no uniform, no held accessories. Around 82% of cell height. Detailed skin, seams and cloth folds.

경찰: Same fictional Korean male police officer age 35 in one row. Medium-blue long-sleeve shirt, dark-navy police duty jacket and trousers, simple radio on black belt, black shoes. Modest recognizable Korean-style police uniform with small muted patches. No hat, no weapons, no threatening pose. About 82% of cell height.

두 아이: Four equal columns, two rows. Top same fictional Korean schoolboy age 10, short black hair, navy padded vest over cream sweatshirt, gray trousers, white sneakers. Bottom same fictional Korean schoolgirl age 10, black ponytail, pale-green sweatshirt, navy trousers and white sneakers. Calm neutral expressions, ordinary natural child faces and realistic child proportions. Complete heads and shoes with ample transparent margin.

위 프롬프트는 프로젝트 재현을 위해 정리한 생성 사양이다. 원본 출력 파일의 알파를 보존해 bytes로 복사했으며 이미지 내용을 코드로 편집하지 않았다.
