[READEME](../README.md)
# 💬 Dialog Node Based System (Unity asset tool)

*Last Updated: Publisher: cherrydev*

## 💡 About

Nodes 기반 대화 시스템 에셋은 게임 개발자가 게임 캐릭터의 분기형 대화
트리를 손쉽게 만들 수 있도록 돕는 도구입니다. 시각적 에디터를 통해
노드를 생성하고 연결하여 캐릭터 간의 대화를 구성할 수 있습니다. 각
노드는 하나의 대사를 나타내며, 노드 간의 연결이 대화의 흐름을
결정합니다.

------------------------------------------------------------------------

Node Editor는 편집 가능한 그래프를 제공하며, 노드와 그 속성 간의 연결을
시각적으로 보여줍니다. 간단한 문장 노드나 답변이 있는 노드를 생성하여
원하는 대화를 구성할 수 있습니다.

🎥 유튜브 튜토리얼 참고:\
`07/09/2025 Dialog Node Based System (Unity asset tool)`

------------------------------------------------------------------------

## 📑 Navigation Links

빠른 탐색을 위해 아래 링크를 이용하세요:

1️⃣ Node Editor\
2️⃣ Variables\
3️⃣ Sentence Node\
4️⃣ Answer Node\
5️⃣ Modify Variable Node\
6️⃣ Variable Condition Node\
🔧 How to Use and Technical Part\
🌐 Localization Integration\
⏱️ Timeline Integration\
🧭 Tool Bar Navigation

------------------------------------------------------------------------

## 1️⃣ Node Editor

### STEP 1: 노드 에디터 열기

-   Assets 폴더에서 **우클릭** → Create/ScribtableObjects/Node
    Graph/Node Graph 선택\
-   새로 생성된 **DialogNodeGraph** 에셋을 더블 클릭\
-   또는 Window/DialogNodeBasedEditor 메뉴에서 열 수 있음 (단, NodeGraph
    SO를 먼저 생성해야 함)

### STEP 2: 기본 조작 (Orientation)

#### 🖱️ 마우스 조작

-   **좌클릭**
    -   노드 클릭: 선택 및 이동\
    -   빈 공간 드래그: 선택 영역 생성\
    -   빈 공간 클릭: 전체 선택 해제
-   **휠 버튼**
    -   빈 공간 드래그: 뷰 이동\
    -   노드 드래그: 노드 간 연결 생성
-   **우클릭**
    -   컨텍스트 메뉴 열기 (Sentence Node 생성, Answer Node 생성,
        선택/삭제 등)

------------------------------------------------------------------------

## 2️⃣ Variables

변수 시스템은 게임 상태, 플레이어 선택, 외부 트리거에 따라 대화가
동적으로 반응하도록 해줍니다.

### 지원 변수 타입

-   Bool\
-   Int\
-   Float\
-   String

변수는 **Variable Config (ScriptableObject)** 안에 저장됩니다.\
직접 생성하거나, Variable Node를 만들면 자동으로 추가됩니다.

✔ "Save to Prefs" 옵션을 선택하면, 값이 PlayerPrefs에 저장되어 게임 종료
후에도 유지됩니다.

### 📖 Sentence/Answer 노드에서의 변수 사용

대화 텍스트 내에서 변수를 `{ }` 안에 입력하여 사용합니다.

예시: `"You have {coinCount} coins!"`\
자동으로 실제 값으로 치환됩니다.

``` csharp
// 변수 접근 예시
int coins = dialogBehaviour.GetVariableValue("coinCount");
dialogBehaviour.SetVariableValue("coinCount", 15);
dialogBehaviour.SetVariableValue("isDoorOpen", true);
```

------------------------------------------------------------------------

## 3️⃣ Sentence Node

-   하나의 부모와 하나의 자식 노드만 가질 수 있음\
-   매개변수:
    1.  Name\
    2.  Sentence\
    3.  Sprite (선택 사항)
-   "Add external function" 버튼: 외부 함수 호출 추가 가능\
-   "Remove external function" 버튼: 외부 함수 제거

------------------------------------------------------------------------

## 4️⃣ Answer Node

-   여러 개의 부모 노드를 가질 수 있음\
-   자식 노드는 답변 개수에 따라 달라짐\
-   Answer Node → Answer Node 연결은 불가\
-   "Add Answer" 버튼: 답변 옵션 추가 (무제한)\
-   "Delete" 버튼: 마지막 답변 옵션 삭제

------------------------------------------------------------------------

## 5️⃣ Modify Variable Node

변수의 값을 변경하는 노드

-   대상 변수 선택\
-   동작 선택
    -   **Bool**: Set(True/False), Toggle\
    -   **Int/Float**: Set, Increase, Decrease

------------------------------------------------------------------------

## 6️⃣ Variable Condition Node

변수 조건에 따라 대화를 분기하는 노드

-   변수 선택 후 비교 연산 지정
    -   Bool: ==, ≠\
    -   Int/Float: ==, ≠, ≥, ≤, \>, \<\
-   조건에 맞는 경우/아닌 경우 각각 다른 노드로 연결 가능

------------------------------------------------------------------------

## 🔧 How to Use and Technical Part

Dialog Prefab을 씬에 배치 후, `DialogBehaviour` 스크립트의 `StartDialog`
메서드를 호출하여 사용합니다.

``` csharp
public class TestDialogStarter : MonoBehaviour
{
    [SerializeField] private DialogBehaviour dialogBehaviour;
    [SerializeField] private DialogNodeGraph dialogGraph;
    private void Start()
    {
        dialogBehaviour.StartDialog(dialogGraph);
    }
}
```

외부 함수는 **BindExternalFunction**을 통해 등록 후 Sentence Node에서
호출할 수 있습니다.

``` csharp
dialogBehaviour.BindExternalFunction("Test", DebugExternal);
```

------------------------------------------------------------------------

## 🌐 Localization Integration

-   Unity Localization 패키지와 연동 가능\
-   다국어 지원을 위한 로컬라이제이션 테이블 자동 생성\
-   키값은 자동 생성되며, 필요 시 직접 수정 가능

------------------------------------------------------------------------

## ⏱️ Timeline Integration

-   Unity Timeline과 통합 가능\
-   Dialog Behavior Track 추가 → Sentence Clip 배치\
-   클립 길이에 따라 타이핑 속도 자동 조절\
-   Call External Function Clip을 통해 외부 함수 호출 가능

------------------------------------------------------------------------

## 🧭 Tool Bar Navigation

-   **Nodes Dropdown**: 모든 노드 리스트 확인 및 빠른 이동\
-   **Search 기능**: 텍스트 검색 후 노드 찾기\
-   **Find My Nodes**: 그래프의 모든 노드 뷰에 표시\
-   **Localization Tools**: 키 편집 및 로컬라이제이션 관리

------------------------------------------------------------------------

## 📬 Contact

-   Gmail: olegmroleg@gmail.com\
-   Github: <https://github.com/OlegVishnivetsky>\
-   Itch.io: <https://oleg-vishnivetsky.itch.io/>

> 이 문서는 시간이 지남에 따라 업데이트됩니다. 버그나 제안이 있다면 연락
> 주세요.

 <color=yellow>{Backsook}</color>원<br>여기요!잘 먹겠습니다.
 <color=yellow>{Dakdori}</color>원<br>여기요!찹찹찹
 <color=yellow>{Horid}</color>원<br>여기요!병아리바사삭
 <color=yellow>{yangnyum}</color>원<br>여기요!맛좋고 영양좋은 병아리ㄷ
 <color=yellow>{juk}</color>원<br>여기요!건강한 맛이당


 <color=yellow> {Backsook}</color>