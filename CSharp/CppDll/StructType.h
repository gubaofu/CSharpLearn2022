#pragma once

struct MyStruct
{
    int id;
    float value;
    char name[32];
    char addr[128];
};

// 非内存对齐，会自动填充
// 在C++中自动内存对齐，char 按1字节对齐，int按4字节对齐，float按4字节对齐，double按8字节对齐
struct NoAlignedStruct
{
    char data1;
    char data2[2]; // char 1字节对齐，不偏移填充
    char data3[3];
    char data4[4];
    int count; // 此处4字节对齐，位置为12；
};


// 强制 1字节对齐
#pragma pack(push, 1)  // 设置为 1 字节对齐
struct AlignedStruct_1Byte
{
    char data1;
    char data2[2];
    char data3[3];
    char data4[4];
    int count;
};
#pragma pack(pop)