// CppDll.cpp : Defines the exported functions for the DLL.
//

#include "pch.h"
#include "framework.h"
#include "CppDll.h"
#include <string>


// This is the constructor of a class that has been exported.
// 导出一个类，不需要 导出声明
CCppDll::CCppDll()
{
	return;
}

// This is an example of an exported variable
// 导出一个变量，需要加 导出声明
CPPDLL_API int nCppDll=0;

// This is an example of an exported function.
// 导出一个函数，需要加 导出声明
CPPDLL_API int fnCppDll(void)
{
    return 0;
}

CPPDLL_API int AddNumbers(int a, int b)
{
	return a + b;
}

CPPDLL_API const char * GetString()
{
	return "Hello from C++ DLL!";
}

CPPDLL_API int GetStringLen(const char * msg)
{
	return strlen(msg);
}

CPPDLL_API const char * GetStringHello_old(const char * msg)
{
	std::string str = std::string(msg) + ", hello, from C++ DLL!";
	return str.c_str(); // result 是栈变量，离开函数就会被销毁，不能返回
}

/* 如果在调试中要设置断点，需要再C#项目属性[Debug]中勾选“enable native code debug”
* 在启动时，断点可能还是空心圆，不用理会，当执行到C++代码时，断点才会变成实心圆；
*/
CPPDLL_API int GetStringHello(char * input, char * output, int outputSize)
{
	std::string str = std::string(input) + ", hello, from C++ DLL!";
	strncpy_s(output, outputSize, str.c_str(), _TRUNCATE);
	return 0;
}

CPPDLL_API void TestStruct(MyStruct* data)
{
	printf("C++ DLL: id=%d, value=%.2f, name=%s, addr=%s\n", data->id, data->value, data->name, data->addr);
	
	data->id += 100;
	data->value += 100.0;
	strcat_s(data->name, ", C++ DLL");
	strcat_s(data->addr, ", CppDll.cpp");
}


CPPDLL_API void TestStruct_NoAligned(NoAlignedStruct* data)
{
	data->data1 += 100;

    data->data2[0] += 100;
	data->data2[1] += 100;

	data->data3[0] += 100;
	data->data3[1] += 100;
	data->data3[2] += 100;

	data->data4[0] += 100;
	data->data4[1] += 100;
	data->data4[2] += 100;
	data->data4[3] += 100;

	data->count += 1;
}

CPPDLL_API void TestStruct_Aligned_1Byte(AlignedStruct_1Byte* data)
{
	data->data1 += 100;

	data->data2[0] += 100;
	data->data2[1] += 100;

	data->data3[0] += 100;
	data->data3[1] += 100;
	data->data3[2] += 100;

	data->data4[0] += 100;
	data->data4[1] += 100;
	data->data4[2] += 100;
	data->data4[3] += 100;

	data->count += 1;
}


CPPDLL_API void TestStruct_ByteArr(NoAlignedStruct* data)
{
	data->data1 += 100;

	data->data2[0] += 100;
	data->data2[1] += 100;

	data->data3[0] += 100;
	data->data3[1] += 100;
	data->data3[2] += 100;

	data->data4[0] += 100;
	data->data4[1] += 100;
	data->data4[2] += 100;
	data->data4[3] += 100;

	data->count += 1;
}