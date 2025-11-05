using UnityEngine;
using UnityEngine.AddressableAssets;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;

public class ListOfReference : MonoBehaviour
{
    //AssetReference : 유니티의 모든 어드레서블 오브젝트를 할당할 수 있다.
    public List<AssetReference> shapes;

    private bool isReady = false;
    private int currentIndex = 0; //번갈아 가면서 생성하려고한다.

    private async UniTaskVoid Start()
    {
        await LoadAllShapesAsync();
    }

    private void OnDestroy()
    {
        foreach(var shape in shapes)
        {
            shape.ReleaseAsset(); //파괴될때 해당 에셋의 참조 카운트를 줄인다.
        }
    }

    private async UniTask LoadAllShapesAsync()
    {
        //게임오브젝트를 반환하는 비동기 작업
        var loadTasks = new List<UniTask<GameObject>>();

        foreach (var shape in shapes)
        {
            //LoadAssetAsync<GameObject> : 비동기 에셋 로딩 함수
            //Resources.Load와 같은 역할의 함수다.
            var task = shape.LoadAssetAsync<GameObject>().ToUniTask();
            loadTasks.Add(task);
        }

        await UniTask.WhenAll(loadTasks);
        isReady = true;
    }
    
    public void SpawnThing()
    {
        //isReady가 true이면 shapes[currentIndex].Asset가 null이 아닌게 보장된다.
        //isReady만 잘 관리하면 이 작업 하지 않아도 isReady만 가지고 관리할 수 있다.
        //로드되지 않았을때 생성하는것을 막는 작업이다.
        if(isReady && shapes[currentIndex].Asset != null)
        {
            Instantiate(shapes[currentIndex].Asset);
            currentIndex = (currentIndex + 1) % shapes.Count; //끝 인덱스에 도달하면 처음 인덱스로 돌아간다.
        }
    }
}
