// ***************************************************************************
// Copyright (c) 2026, Industrial Logic, Inc., All Rights Reserved.
//
// This code is the exclusive property of Industrial Logic, Inc. It may ONLY be
// used by students during Industrial Logic's workshops or by individuals
// who are being coached by Industrial Logic on a project.
//
// This code may NOT be copied or used for any other purpose without the prior
// written consent of Industrial Logic, Inc.
// ****************************************************************************

using System;
using System.IO;

namespace IndustrialLogic;

public class Product
{
    private readonly string _id;
    private readonly string _name;
    private readonly Color _color;
    private readonly decimal _price;
    private readonly ProductSize _size;

    public Product(string id, string name, Color color, decimal price, ProductSize size)
    {
        _id = id;
        _name = name;
        _color = color;
        _price = price;
        _size = size;
    }

    public string Id => _id;
    public string Name => _name;
    public Color Color => _color;
    public decimal Price => _price;
    public ProductSize Size => _size;
}
