using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;


namespace _2024CS
{
    internal class Class1
    {
        // 데이터 타입
        // 기본 타입과 참조 타입

        // c#의 데이터 영역
        // 코드 영역, 데이터 영역, 힙, 스택


        // c#은 힙 영역을 관리해주고, 관리되는 힙을 managed Heap이라고 부른다.
        // 이 힙은 GC이 관리한다.

        // GC (가비지 콜렉터)
        // 참조할 수 없는 힙에 할당된 데이터가 가비지 컬렉터가 수집하여
        // 일정 시간 후에 자동으로 메모리를 해제해준다.

        // 메모리를 해제해주기 위해서 GC는 1,2,3 세대별로 나누어서
        // Garbage Collection을 실행한다.
        // 3세대 GC가 발생할 때 컴퓨터를 잠시 멈추고 메모미를 해제해주기 때문에
        // 3세대 GC를 최대한 적게 발생하기 위해서 노력해야 한다.
    }
}
