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

public class OrdersWriter
{
    private readonly Orders _orders;

    public OrdersWriter(Orders orders)
    {
        _orders = orders;
    }

    public string GetContents()
    {
        var contents = "";
        contents += "{\"orders\": [";
        var orderList = _orders.GetOrders();
        for (int i = 0; i < orderList.Count; i++)
        {
            var order = orderList[i];
            if (i > 0) contents += ", ";
            contents += "{\"id\": \"" + order.OrderId + "\", ";
            contents += "\"products\": [";
            var products = order.GetProducts();
            for (int j = 0; j < products.Count; j++)
            {
                var product = products[j];
                if (j > 0) contents += ", ";
                contents += "{\"id\": \"" + product.Id + "\"";
                contents += ", \"color\": \"" + GetColorFor(product) + "\"";
                if (product.Size != ProductSize.NotApplicable)
                {
                    contents += ", \"size\": \"" + GetSizeFor(product) + "\"";
                }
                contents += ", \"price\": ";
                contents += "{\"currency\": \"" + GetCurrencyFor(product) + "\", ";
                contents += "\"amount\": " + product.Price + "}";
                contents += ", \"name\": \"" + product.Name + "\"";
                contents += "}";
            }
            contents += "]}";
        }
        contents += "]}";
        return contents;
    }

    private string GetCurrencyFor(Product product)
    {
        return "USD";
    }

    private string GetColorFor(Product product)
    {
        if (product.Color == Color.Red) return "red";
        if (product.Color == Color.Pink) return "pink";
        if (product.Color == Color.White) return "white";
        if (product.Color == Color.Yellow) return "yellow";
        return "";
    }

    private string GetSizeFor(Product product)
    {
        if (product.Size == ProductSize.Small) return "small";
        if (product.Size == ProductSize.Medium) return "medium";
        if (product.Size == ProductSize.Large) return "large";
        return "";
    }
}
