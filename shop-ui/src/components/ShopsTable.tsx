import React from 'react';
import { Table, Tag, Alert, Typography } from 'antd';
import type { TableProps } from 'antd';
// Импорт сгенерированного типа и хука
import type { ShopResponseDto } from '../api/model';
import { useGetApiShops } from '../api/generated/shops/shops';

const { Title } = Typography;

export const ShopsTable: React.FC = () => {
  // Вызов сгенерированного TanStack Query хука
  const { data: shops, isLoading, isError, error } = useGetApiShops();

  // Типизация колонок согласно стандарту Ant Design v5
  const columns: TableProps<ShopResponseDto>['columns'] = [
    {
      title: 'ID',
      dataIndex: 'id',
      key: 'id',
      width: 80,
    },
    {
      title: 'Название магазина',
      dataIndex: 'name',
      key: 'name',
      render: (text: string) => <strong>{text}</strong>,
    },
    {
      title: 'Код магазина',
      dataIndex: 'code',
      key: 'code',
      render: (text: string) => <strong>{text}</strong>,
    },
  ];

  if (isError) {
    return (
      <Alert
        message="Ошибка загрузки данных"
        description={(error as any)?.message || 'Не удалось получить список магазинов'}
        type="error"
        showIcon
      />
    );
  }

  return (
    <div style={{ padding: 24 }}>
      <Title level={3}>Список магазинов</Title>
      <Table<ShopResponseDto>
        rowKey="id"
        columns={columns}
        dataSource={shops}
        loading={isLoading}
        pagination={{ pageSize: 10 }}
      />
    </div>
  );
};