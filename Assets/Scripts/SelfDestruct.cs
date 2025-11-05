using UnityEngine;
using UnityEngine.AddressableAssets;

public class SelfDestruct : MonoBehaviour
{
    public float lifeTime = 2f;

    private void Start()
    {
        //이제 이렇게 하면 안된다. -> 파괴할 오브젝트가 '비동기'로 생성되기 떄문이다. / 비동기는 비동기로 제거해야한다.
        Destroy(gameObject, lifeTime); //비동기를 그냥 하게되면 참조카운트를 직접 조작하지 않는 이상 메모리에서 삭제되지 않게된다.
    }

    private void OnDestroy()
    {
        Addressables.ReleaseInstance(gameObject); //비동기로 메모리에 올라간 오브젝트 해제 함수
    }
}
