import React from 'react';
import { Table, Tag, Alert, Typography } from 'antd';
import type { TableProps } from 'antd';
// Импорт сгенерированного типа и хука
import type { ClientResponseDto } from '../api/model';
import { useGetApiClients } from '../api/generated/clients/clients';

const { Title } = Typography;

export const ClientsTable: React.FC = () => {
  // Вызов сгенерированного TanStack Query хука
  const { data: clients, isLoading, isError, error } = useGetApiClients();

  // Типизация колонок согласно стандарту Ant Design v5
  const columns: TableProps<ClientResponseDto>['columns'] = [
    {
      title: 'ID',
      dataIndex: 'id',
      key: 'id',
      width: 80,
    },
    {
      title: 'Имя',
      dataIndex: 'firstName',
      key: 'firstName',
      render: (text: string) => <strong>{text}</strong>,
    },
    {
      title: 'Фамилия',
      dataIndex: 'lastName',
      key: 'lastName',
      render: (text: string) => <strong>{text}</strong>,
    },
    {
      title: 'Отчество',
      dataIndex: 'patronymic',
      key: 'patronymic',
      render: (text: string) => <strong>{text}</strong>,
    },
    {
      title: "Дата рождения",
      dataIndex: 'birthday',
      key: 'birthday',
      render: (text: string) => <strong>{text}</strong>
    },
  ];

  if (isError) {
    return (
      <Alert
        message="Ошибка загрузки данных"
        description={(error as any)?.message || 'Не удалось получить список клиентов'}
        type="error"
        showIcon
      />
    );
  }

  return (
    <div style={{ padding: 24 }}>
      <Title level={3}>Список клиентов</Title>
      <Table<ClientResponseDto>
        rowKey="id"
        columns={columns}
        dataSource={clients}
        loading={isLoading}
        pagination={{ pageSize: 10 }}
      />
    </div>
  );
};