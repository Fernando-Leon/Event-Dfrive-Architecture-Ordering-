'use client';

import { useState, useEffect } from 'react';
import OrderCard from '@/components/OrderCard';
import OrderForm from '@/components/OrderForm';
import { Order, OrderFormData } from '@/lib/types/order';
import { getOrdersByUserName, createOrder, updateOrder, deleteOrder } from '@/lib/api/orders';

export default function Home() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingOrder, setEditingOrder] = useState<Order | null>(null);
  const [searchUser, setSearchUser] = useState('');
  const [currentUser, setCurrentUser] = useState('testuser');

  useEffect(() => {
    loadOrders();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [currentUser]);

  const loadOrders = async () => {
    try {
      setLoading(true);
      const data = await getOrdersByUserName(currentUser);
      setOrders(data);
    } catch (error) {
      console.error('Error loading orders:', error);
      setOrders([]);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateOrder = async (orderData: OrderFormData) => {
    try {
      await createOrder(orderData);
      await loadOrders();
      setShowForm(false);
    } catch (error) {
      console.error('Error creating order:', error);
      throw error;
    }
  };

  const handleUpdateOrder = async (orderData: Order) => {
    try {
      await updateOrder(orderData);
      await loadOrders();
      setShowForm(false);
      setEditingOrder(null);
    } catch (error) {
      console.error('Error updating order:', error);
      throw error;
    }
  };

  const handleDeleteOrder = async (id: number) => {
    try {
      await deleteOrder(id);
      await loadOrders();
    } catch (error) {
      console.error('Error deleting order:', error);
      throw error;
    }
  };

  const handleEdit = (order: Order) => {
    setEditingOrder(order);
    setShowForm(true);
  };

  const handleSearch = () => {
    if (searchUser.trim()) {
      setCurrentUser(searchUser.trim());
    }
  };

  return (
    <div className="min-h-screen bg-neutral-100">
      {/* Header */}
      <header className="bg-white border-b border-neutral-200">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
          <div className="flex justify-between items-center">
            <div>
              <h1 className="text-3xl font-bold text-neutral-900">
                Sistema de Órdenes
              </h1>
              <p className="text-sm text-neutral-600 mt-1">
                Gestión de órdenes - Event Driven Architecture
              </p>
            </div>
            <button
              onClick={() => {
                setEditingOrder(null);
                setShowForm(true);
              }}
              className="px-6 py-3 bg-neutral-900 text-white rounded-lg hover:bg-neutral-800 transition-colors font-medium"
            >
              + Nueva Orden
            </button>
          </div>

          {/* Search Bar */}
          <div className="mt-6 flex gap-3">
            <input
              type="text"
              value={searchUser}
              onChange={(e) => setSearchUser(e.target.value)}
              onKeyPress={(e) => e.key === 'Enter' && handleSearch()}
              placeholder="Buscar por usuario..."
              className="flex-1 px-4 py-2 border border-neutral-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-neutral-500 focus:border-transparent"
            />
            <button
              onClick={handleSearch}
              className="px-6 py-2 bg-neutral-700 text-white rounded-lg hover:bg-neutral-600 transition-colors"
            >
              Buscar
            </button>
            <button
              onClick={loadOrders}
              className="px-6 py-2 bg-neutral-200 text-neutral-700 rounded-lg hover:bg-neutral-300 transition-colors"
            >
              Recargar
            </button>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Form Modal */}
        {showForm && (
          <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50 overflow-y-auto">
            <div className="max-w-4xl w-full my-8">
              <OrderForm
                order={editingOrder}
                onSubmit={editingOrder ? handleUpdateOrder : handleCreateOrder}
                onCancel={() => {
                  setShowForm(false);
                  setEditingOrder(null);
                }}
              />
            </div>
          </div>
        )}

        {/* Orders List */}
        {loading ? (
          <div className="text-center py-12">
            <div className="inline-block h-8 w-8 animate-spin rounded-full border-4 border-solid border-neutral-900 border-r-transparent"></div>
            <p className="mt-4 text-neutral-600">Cargando órdenes...</p>
          </div>
        ) : orders.length === 0 ? (
          <div className="text-center py-12">
            <div className="text-6xl mb-4">📦</div>
            <h3 className="text-xl font-semibold text-neutral-900 mb-2">
              No hay órdenes
            </h3>
            <p className="text-neutral-600 mb-6">
              No se encontraron órdenes para el usuario &quot;{currentUser}&quot;
            </p>
            <button
              onClick={() => setShowForm(true)}
              className="px-6 py-3 bg-neutral-900 text-white rounded-lg hover:bg-neutral-800 transition-colors"
            >
              Crear primera orden
            </button>
          </div>
        ) : (
          <div>
            <div className="mb-4 flex justify-between items-center">
              <p className="text-sm text-neutral-600">
                Mostrando {orders.length} orden{orders.length !== 1 ? 'es' : ''} para{' '}
                <span className="font-semibold text-neutral-900">{currentUser}</span>
              </p>
            </div>
            <div className="grid gap-4">
              {orders.map((order) => (
                <OrderCard
                  key={order.id}
                  order={order}
                  onDelete={handleDeleteOrder}
                  onEdit={handleEdit}
                />
              ))}
            </div>
          </div>
        )}
      </main>

      {/* Footer */}
      <footer className="mt-12 border-t border-neutral-200 bg-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
          <p className="text-center text-sm text-neutral-600">
            Sistema de Órdenes - Microservicios con Event Driven Architecture
          </p>
        </div>
      </footer>
    </div>
  );
}
