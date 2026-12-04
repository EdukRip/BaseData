import React, { useState } from 'react';
import { Modal, Form, Input, Button, message } from 'antd';
import { PlusOutlined } from '@ant-design/icons';
// Импортируем сгенерированный мутационный хук и хук для получения списка
import { usePostApiGoods } from '../api/generated/goods/goods';
import { useQueryClient } from '@tanstack/react-query';

export const GoodsModal: React.FC = () => {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [form] = Form.useForm();
  const queryClient = useQueryClient();

  const { mutate: createGood, isPending } = usePostApiGoods({
    mutation: {
      onSuccess: () => {
        message.success('Товар успешно создан!');
        setIsModalOpen(false);
        form.resetFields();
        
        queryClient.invalidateQueries({ queryKey: ['/api/Goods'] });
      },
      onError: (error: any) => {
        message.error(error?.response?.data?.message || 'Ошибка при создании товара');
      }
    }
  });

  const handleOk = () => {
    form.validateFields().then((values) => {
      createGood({ data: values });
    }).catch((info) => {
      console.log('Validate Failed:', info);
    });
  };

  return (
    <>
      <Button type="primary" icon={<PlusOutlined />} onClick={() => setIsModalOpen(true)}>
        Добавить товар
      </Button>

      <Modal
        title="Создание нового товара"
        open={isModalOpen}
        onOk={handleOk}
        onCancel={() => setIsModalOpen(false)}
        confirmLoading={isPending}
        okText="Создать"
        cancelText="Отмена"
      >
        <Form form={form} layout="vertical">
          <Form.Item
            name="name"
            label="Название товара"
            rules={[{ required: true, message: 'Введите название товара' }]}
          >
            <Input placeholder="Хлеб" />
          </Form.Item>

          <Form.Item
            name="code"
            label="Код товара"
            rules={[{ required: true, message: 'Введите код товара' }]}
          >
            <Input placeholder="GD-001" />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};