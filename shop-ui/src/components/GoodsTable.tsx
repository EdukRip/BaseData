import React from 'react';
import { Table, Tag, Alert, Typography } from 'antd';
import type { TableProps } from 'antd';
// Импорт сгенерированного типа и хука
import type { GoodResponseDto } from '../api/model';
import { useGetApiGoods } from '../api/generated/goods/goods';

const { Title } = Typography;

export const GoodsTable: React.FC = () => {
  // Вызов сгенерированного TanStack Query хука
  const { data: goods, isLoading, isError, error } = useGetApiGoods();

  // Типизация колонок согласно стандарту Ant Design v5
  const columns: TableProps<GoodResponseDto>['columns'] = [
    {
      title: 'ID',
      dataIndex: 'id',
      key: 'id',
      width: 80,
    },
    {
      title: 'Название товара',
      dataIndex: 'name',
      key: 'name',
      render: (text: string) => <strong>{text}</strong>,
    },
    {
      title: 'Код товара',
      dataIndex: 'code',
      key: 'code',
      render: (text: string) => <strong>{text}</strong>,
    },
  ];

  if (isError) {
    return (
      <Alert
        message="Ошибка загрузки данных"
        description={(error as any)?.message || 'Не удалось получить список товаровы'}
        type="error"
        showIcon
      />
    );
  }

  return (
    <div style={{ padding: 24 }}>
      <Title level={3}>Список товаров</Title>
      <Table<GoodResponseDto>
        rowKey="id"
        columns={columns}
        dataSource={goods}
        loading={isLoading}
        pagination={{ pageSize: 10 }}
      />
    </div>
  );
};