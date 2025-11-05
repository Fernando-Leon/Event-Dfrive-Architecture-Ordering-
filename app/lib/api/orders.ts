import { Order, OrderFormData } from '@/lib/types/order';

// Use server-side URL for SSR, client-side URL for browser
const getApiUrl = () => {
  // Server-side (dentro de Docker)
  if (typeof window === 'undefined') {
    return process.env.API_URL || 'http://ordering-api:5000/api/v1';
  }
  // Client-side (navegador del usuario)
  return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000/api/v1';
};

export async function getOrdersByUserName(userName: string): Promise<Order[]> {
  const API_BASE_URL = getApiUrl();
  const response = await fetch(`${API_BASE_URL}/order/${userName}`, {
    cache: 'no-store',
  });
  
  if (!response.ok) {
    throw new Error('Failed to fetch orders');
  }
  
  return response.json();
}

export async function createOrder(order: OrderFormData): Promise<number> {
  const API_BASE_URL = getApiUrl();
  const response = await fetch(`${API_BASE_URL}/order`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(order),
  });
  
  if (!response.ok) {
    throw new Error('Failed to create order');
  }
  
  return response.json();
}

export async function updateOrder(order: Order): Promise<void> {
  const API_BASE_URL = getApiUrl();
  const response = await fetch(`${API_BASE_URL}/order`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(order),
  });
  
  if (!response.ok) {
    throw new Error('Failed to update order');
  }
}

export async function deleteOrder(id: number): Promise<void> {
  const API_BASE_URL = getApiUrl();
  const response = await fetch(`${API_BASE_URL}/order/${id}`, {
    method: 'DELETE',
  });
  
  if (!response.ok) {
    throw new Error('Failed to delete order');
  }
}
