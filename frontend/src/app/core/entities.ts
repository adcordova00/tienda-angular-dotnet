export type FieldType = 'text' | 'email' | 'number' | 'date' | 'bool' | 'ref';

export interface Field {
  name: string;
  label: string;
  type: FieldType;
  required?: boolean;
  step?: string;
  ref?: { entity: string; display: string; shown: string };
  inForm?: boolean;
}

export interface EntityConfig {
  key: string;
  title: string;
  endpoint: string;
  fields: Field[];
}

export const ENTITIES: EntityConfig[] = [
  {
    key: 'categorias', title: 'Categorías', endpoint: 'categorias',
    fields: [
      { name: 'nombre', label: 'Nombre', type: 'text', required: true },
      { name: 'descripcion', label: 'Descripción', type: 'text' },
      { name: 'activa', label: 'Activa', type: 'bool' },
      { name: 'fechaCreacion', label: 'Fecha creación', type: 'date', inForm: false },
    ],
  },
  {
    key: 'productos', title: 'Productos', endpoint: 'productos',
    fields: [
      { name: 'nombre', label: 'Nombre', type: 'text', required: true },
      { name: 'precio', label: 'Precio', type: 'number', required: true, step: '0.01' },
      { name: 'stock', label: 'Stock', type: 'number', required: true },
      { name: 'categoriaId', label: 'Categoría', type: 'ref', required: true,
        ref: { entity: 'categorias', display: 'nombre', shown: 'categoriaNombre' } },
    ],
  },
  {
    key: 'clientes', title: 'Clientes', endpoint: 'clientes',
    fields: [
      { name: 'nombre', label: 'Nombre', type: 'text', required: true },
      { name: 'email', label: 'Email', type: 'email', required: true },
      { name: 'telefono', label: 'Teléfono', type: 'text' },
      { name: 'ciudad', label: 'Ciudad', type: 'text' },
    ],
  },
  {
    key: 'pedidos', title: 'Pedidos', endpoint: 'pedidos',
    fields: [
      { name: 'fecha', label: 'Fecha', type: 'date', required: true },
      { name: 'estado', label: 'Estado', type: 'text', required: true },
      { name: 'total', label: 'Total', type: 'number', required: true, step: '0.01' },
      { name: 'clienteId', label: 'Cliente', type: 'ref', required: true,
        ref: { entity: 'clientes', display: 'nombre', shown: 'clienteNombre' } },
    ],
  },
  {
    key: 'detalles', title: 'Detalle de pedidos', endpoint: 'detalles',
    fields: [
      { name: 'pedidoId', label: 'Pedido', type: 'ref', required: true,
        ref: { entity: 'pedidos', display: 'id', shown: 'pedidoId' } },
      { name: 'productoId', label: 'Producto', type: 'ref', required: true,
        ref: { entity: 'productos', display: 'nombre', shown: 'productoNombre' } },
      { name: 'cantidad', label: 'Cantidad', type: 'number', required: true },
      { name: 'precioUnitario', label: 'Precio unitario', type: 'number', required: true, step: '0.01' },
    ],
  },
];
