using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class BasicAddresableTest : MonoBehaviour
{
    public AssetReference baseCube;
    public string objName;

    public void SpawnThing()
    {
        //Forget() : 비동기 아닌 함수에서 비동기 함수를 호출하는 함수다.
        //InstantiateAsync : 비동기로 생성하는 함수다. / 1. 생성하는 오브젝트가 올라가있는지 확인 , 2. 안올라가 있으면 로딩하는 과정을 거친다.
        //이렇게 바로 비동기 생성하면 ReleaseInstance를 오브젝트에 붙여서 신경써야한다.
        //신경안쓰려면 ListOfReference를 확인
        //어드레서블 에셋의 ID(이름)으로 지정해서 생성할 수 있다.
        baseCube.InstantiateAsync().ToUniTask().Forget();
    }
}
