#pragma once

#include "StructType.h"

// The following ifdef block is the standard way of creating macros which make exporting
// from a DLL simpler. All files within this DLL are compiled with the CPPDLL_EXPORTS
// symbol defined on the command line. This symbol should not be defined on any project
// that uses this DLL. This way any other project whose source files include this file see
// CPPDLL_API functions as being imported from a DLL, whereas this DLL sees symbols
// defined with this macro as being exported.

/* 宏定义，切换 导出/导入 声明；
*/
#ifdef CPPDLL_EXPORTS
#define CPPDLL_API __declspec(dllexport)
#else
#define CPPDLL_API __declspec(dllimport)
#endif

/* 导出一个类
格式：基础类定义 + 导出声明；
*/
// This class is exported from the dll
class CPPDLL_API CCppDll {
public:
	CCppDll(void);
	// TODO: add your methods here.
};

/* 导出一个变量
格式：基础变量声明 + 导出声明；
*/
extern CPPDLL_API int nCppDll;

/* 导出一个函数
格式：基础函数声明 + 导出声明；
*/
CPPDLL_API int fnCppDll(void);

/* extern "C"，声明为C格式，防止 C++ 名称改编（Name Mangling），便于 C# 调用。
*/
extern "C" {
	CPPDLL_API int AddNumbers(int a, int b);
	CPPDLL_API const char* GetString();
	CPPDLL_API int GetStringLen(const char* msg);
	CPPDLL_API const char* GetStringHello_old(const char* msg);
	CPPDLL_API int GetStringHello(char* input, char* output, int outputSize);

	CPPDLL_API void TestStruct(MyStruct* data);
	CPPDLL_API void TestStruct_NoAligned(NoAlignedStruct* data);
	CPPDLL_API void TestStruct_Aligned_1Byte(AlignedStruct_1Byte* data);
	CPPDLL_API void TestStruct_ByteArr(NoAlignedStruct* data);
}

/* 编译生成，生成DLL

选择配置（Debug/Release）和平台（x86/x64），确保后续C#项目匹配。
生成 → 生成解决方案，生成MyCPPDLL.dll（位于项目\x64\Debug或类似路径）。

C++ DLL 和 C# 项目必须是相同的架构（都选 x86 或 x64），否则会报错：
"An attempt was made to load a program with an incorrect format."

*/

/* 查看 DLL 的导出函数
你可以使用工具检查 DLL 是否成功导出了函数：
Dependency Walker（旧但好用）
Visual Studio 的 dumpbin 工具（命令行）： 
*/