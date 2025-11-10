import React, { useState, useEffect } from "react";

type Item = {
  name: string;
  quantity: number;
  rate: number;
  discount: number;
  finalAmount: number;
};

type Product = {
  id: number;
  sku: string;
  name: string;
  price: number;
  isActive: boolean;
};

type PricingResponse = {
  subTotal: number;
  discountTotal: number;
  total: number;
  appliedDiscounts: {
    ruleCode: string;
    description: string;
    amount: number;
  }[];
};

export const App: React.FC = () => {
  const [items, setItems] = useState<Item[]>([]);
  const [products, setProducts] = useState<Product[]>([]);
  const [selectedItem, setSelectedItem] = useState<string>("");
  const [quantity, setQuantity] = useState(1);
  const [pricingResponse, setPricingResponse] = useState<PricingResponse | null>(null);

  useEffect(() => {
    fetch("https://localhost:51849/api/Pricing/products")
      .then((response) => {
        if (!response.ok) {
          throw new Error("Failed to fetch products");
        }
        return response.json();
      })
      .then((data: Product[]) => {
        const activeProducts = data.filter((product) => product.isActive);
        setProducts(activeProducts);
        if (activeProducts.length > 0) {
          setSelectedItem(activeProducts[0].sku);
        }
      })
      .catch((error) => console.error(error));
  }, []);

  const addItem = () => {
    const product = products.find((p) => p.sku === selectedItem);
    if (!product) return;

    const rate = product.price;
    const discount = quantity > 5 ? rate * 0.1 : 0;
    const finalAmount = quantity * rate - discount;

    const newItem = { name: product.name, quantity, rate, discount, finalAmount };
    const updatedItems = [...items, newItem];
    setItems(updatedItems);

    // Call the pricing API
    const requestBody = {
      items: updatedItems.map((item) => ({ sku: products.find((p) => p.name === item.name)?.sku, quantity: item.quantity })),
    };

    fetch("https://localhost:51849/api/Pricing/calculate", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(requestBody),
    })
      .then((response) => {
        if (!response.ok) {
          throw new Error("Failed to calculate pricing");
        }
        return response.json();
      })
      .then((data: PricingResponse) => {
        setPricingResponse(data);
      })
      .catch((error) => console.error(error));
  };

  return (
    <div style={{ padding: 20, fontFamily: "Arial, sans-serif", backgroundColor: "#add8e6" }}>
      <h1>Item Pricing</h1>
      <div style={{ marginBottom: 20 }}>
        <label>
          Select Item:
          <select
            value={selectedItem}
            onChange={(e) => setSelectedItem(e.target.value)}
            style={{ marginLeft: 10 }}
          >
            {products.map((product) => (
              <option key={product.id} value={product.sku}>
                {product.name}
              </option>
            ))}
          </select>
        </label>
        <label style={{ marginLeft: 20 }}>
          Quantity:
          <input
            type="number"
            value={quantity}
            onChange={(e) => setQuantity(parseInt(e.target.value || "1"))}
            style={{ marginLeft: 10, width: 50 }}
          />
        </label>
        <button onClick={addItem} style={{ marginLeft: 20 }}>Add</button>
      </div>

      <table border="1" style={{ width: "100%", textAlign: "center" }}>
        <thead>
          <tr>
            <th>S. No.</th>
            <th>Item Name</th>
            <th>Quantity</th>
            <th>Rate</th>
            <th>Discount</th>
            <th>Final Amount</th>
          </tr>
        </thead>
        <tbody>
          {items.map((item, index) => (
            <tr key={index}>
              <td>{index + 1}</td>
              <td>{item.name}</td>
              <td>{item.quantity}</td>
              <td>{item.rate}</td>
              <td>{item.discount.toFixed(2)}</td>
              <td>{item.finalAmount.toFixed(2)}</td>
            </tr>
          ))}
        </tbody>
        <tfoot>
          <tr>
            <td colSpan={5}>Total</td>
            <td>
              {items.reduce((sum, item) => sum + item.finalAmount, 0).toFixed(2)}
            </td>
          </tr>
        </tfoot>
      </table>

      {pricingResponse && (
        <div style={{ marginTop: 20 }}>
          <h3>Pricing Summary</h3>
          <div>Subtotal: {pricingResponse.subTotal.toFixed(2)}</div>
          <div>Discounts: {pricingResponse.discountTotal.toFixed(2)}</div>
          <div><strong>Total: {pricingResponse.total.toFixed(2)}</strong></div>
          <ul>
            {pricingResponse.appliedDiscounts.map((discount) => (
              <li key={discount.ruleCode}>
                {discount.description} — {discount.amount.toFixed(2)}
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
};
