'use client';

import { Order } from '@/lib/types/order';
import { useState } from 'react';

interface OrderCardProps {
  order: Order;
  onDelete: (id: number) => void;
  onEdit: (order: Order) => void;
}

export default function OrderCard({ order, onDelete, onEdit }: OrderCardProps) {
  const [isExpanded, setIsExpanded] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleDelete = async () => {
    if (confirm('¿Estás seguro de que quieres eliminar esta orden?')) {
      setIsDeleting(true);
      try {
        await onDelete(order.id!);
      } catch (error) {
        console.error('Error deleting order:', error);
        alert('Error al eliminar la orden');
      } finally {
        setIsDeleting(false);
      }
    }
  };

  return (
    <div className="border border-neutral-200 rounded-lg overflow-hidden bg-white shadow-sm hover:shadow-md transition-shadow">
      {/* Header */}
      <div className="p-4 bg-neutral-50 border-b border-neutral-200">
        <div className="flex justify-between items-start">
          <div className="flex-1">
            <h3 className="text-lg font-semibold text-neutral-900">
              Orden #{order.id}
            </h3>
            <p className="text-sm text-neutral-600 mt-1">
              Usuario: <span className="font-medium">{order.userName}</span>
            </p>
          </div>
          <div className="text-right">
            <p className="text-2xl font-bold text-neutral-900">
              ${order.totalPrice.toFixed(2)}
            </p>
          </div>
        </div>
      </div>

      {/* Content */}
      <div className="p-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <p className="text-xs text-neutral-500 uppercase tracking-wide mb-1">
              Cliente
            </p>
            <p className="text-sm text-neutral-900">
              {order.firstName} {order.lastName}
            </p>
            <p className="text-xs text-neutral-600">{order.emailAddress}</p>
          </div>
          <div>
            <p className="text-xs text-neutral-500 uppercase tracking-wide mb-1">
              Dirección
            </p>
            <p className="text-sm text-neutral-900">{order.addressLine}</p>
            <p className="text-xs text-neutral-600">
              {order.state} {order.zipCode}
            </p>
          </div>
        </div>

        {isExpanded && (
          <div className="mt-4 pt-4 border-t border-neutral-200">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <p className="text-xs text-neutral-500 uppercase tracking-wide mb-2">
                  Información de Pago
                </p>
                <p className="text-sm text-neutral-900">
                  <span className="text-neutral-600">Tarjeta:</span> {order.cardName}
                </p>
                <p className="text-sm text-neutral-900">
                  <span className="text-neutral-600">Número:</span> •••• {order.cardNumber.slice(-4)}
                </p>
                <p className="text-sm text-neutral-900">
                  <span className="text-neutral-600">Método:</span> {
                    order.paymentMethod === 1 ? 'Tarjeta de Crédito' :
                    order.paymentMethod === 2 ? 'PayPal' :
                    'Otro'
                  }
                </p>
              </div>
              <div>
                <p className="text-xs text-neutral-500 uppercase tracking-wide mb-2">
                  Metadata
                </p>
                {order.createdDate && (
                  <p className="text-xs text-neutral-600">
                    Creada: {new Date(order.createdDate).toLocaleDateString()}
                  </p>
                )}
                {order.lastModifiedDate && (
                  <p className="text-xs text-neutral-600">
                    Modificada: {new Date(order.lastModifiedDate).toLocaleDateString()}
                  </p>
                )}
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Footer */}
      <div className="p-4 bg-neutral-50 border-t border-neutral-200 flex justify-between items-center">
        <button
          onClick={() => setIsExpanded(!isExpanded)}
          className="text-sm text-neutral-600 hover:text-neutral-900 transition-colors"
        >
          {isExpanded ? '▲ Mostrar menos' : '▼ Ver detalles'}
        </button>
        <div className="flex gap-2">
          <button
            onClick={() => onEdit(order)}
            className="px-4 py-2 text-sm font-medium text-neutral-700 bg-white border border-neutral-300 rounded-md hover:bg-neutral-50 transition-colors"
          >
            Editar
          </button>
          <button
            onClick={handleDelete}
            disabled={isDeleting}
            className="px-4 py-2 text-sm font-medium text-white bg-red-600 rounded-md hover:bg-red-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {isDeleting ? 'Eliminando...' : 'Eliminar'}
          </button>
        </div>
      </div>
    </div>
  );
}
