import React, { useState, useEffect, useReducer, useCallback } from 'react';
import { Table, Spin, Button, Space } from 'antd';
import type { TableProps, TablePaginationConfig } from 'antd';
import type {
  FilterValue,
  SorterResult as AntSorterResult,
  TableCurrentDataSource,
} from 'antd/es/table/interface';

type SorterResult = {
  field?: React.Key | readonly React.Key[];
  order?: 'ascend' | 'descend';
};

interface ServerTableProps<T extends object> {
  columns: TableProps<T>['columns'];
  apiUrl: string;
  rowKey: keyof T;
}

interface TableState {
  pagination: Pick<TablePaginationConfig, 'current' | 'pageSize'>;
  filters: Record<string, any>;
  sorter: SorterResult;
}

type TableAction = {
  type: 'TABLE_CHANGE';
  payload: {
    pagination: TablePaginationConfig;
    filters: Record<string, any>;
    sorter: SorterResult;
  };
};

function tableReducer(state: TableState, action: TableAction): TableState {
  switch (action.type) {
    case 'TABLE_CHANGE':
      return {
        ...state,
        pagination: {
          current: action.payload.pagination.current,
          pageSize: action.payload.pagination.pageSize,
        },
        filters: action.payload.filters,
        sorter: action.payload.sorter,
      };
    default:
      throw new Error(`Unhandled action type: ${action.type}`);
  }
}

const initialState: TableState = {
  pagination: {
    current: 1,
    pageSize: 10,
  },
  filters: {},
  sorter: {},
};

const ServerTable = <T extends object>({
  columns,
  apiUrl,
  rowKey,
}: ServerTableProps<T>) => {
  const [data, setData] = useState<T[]>([]);
  const [loading, setLoading] = useState(false);
  const [totalCount, setTotalCount] = useState(0);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [state, dispatch] = useReducer(tableReducer, initialState);
  const { pagination, filters, sorter } = state;

  useEffect(() => {
    const fetchData = async () => {
      setLoading(true);
      setSelectedRowKeys([]);

      const params = new URLSearchParams();
      params.append('pageNumber', pagination.current?.toString() ?? '1');
      params.append('pageSize', pagination.pageSize?.toString() ?? '10');

      // Add sorting parameters
      if (sorter.field && sorter.order) {
        params.append('sortBy', sorter.field.toString());
        params.append('sortOrder', sorter.order === 'ascend' ? 'asc' : 'desc');
      }

      // Add filtering parameters
      Object.entries(filters).forEach(([key, value]) => {
        if (Array.isArray(value)) {
          params.append(key, value.join(','));
        } else if (value) {
          params.append(key, value.toString());
        }
      });

      try {
        const response = await fetch(`${apiUrl}?${params.toString()}`);
        if (!response.ok) {
          throw new Error('Network response was not ok');
        }

        // Read the pagination total from the response headers
        const totalFromServer = parseInt(
          response.headers.get('X-Pagination-TotalCount') || '0',
          10
        );
        const items: T[] = await response.json();

        setData(items);
        setTotalCount(totalFromServer);
      } catch (error) {
        console.error('Failed to fetch data:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [apiUrl, pagination, filters, sorter]);

  const handleTableChange: TableProps<T>['onChange'] = useCallback(
    (
      newPagination: TablePaginationConfig,
      newFilters: Record<string, FilterValue | null>,
      newSorter: AntSorterResult<T> | AntSorterResult<T>[],
      extra: TableCurrentDataSource<T>
    ) => {
      // Ant Design sorter can be an array
      const sorterResult = Array.isArray(newSorter) ? newSorter[0] : newSorter;
      const singleSorter: SorterResult = {
        field: sorterResult.field,
        order: sorterResult.order as 'ascend' | 'descend' | undefined,
      };

      dispatch({
        type: 'TABLE_CHANGE',
        payload: {
          pagination: newPagination,
          filters: newFilters,
          sorter: singleSorter,
        },
      });
    },
    []
  );

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange,
  };

  const hasSelected = selectedRowKeys.length > 0;

  const tablePagination: TablePaginationConfig = {
    ...pagination,
    total: totalCount,
    pageSizeOptions: [10, 20, 50],
    showSizeChanger: true, // Show the size changer dropdown
  };

  const handleDelete = () => {
    console.log(`selectedRowKeys: ${selectedRowKeys}`, 'delete');
  };

  const renderActionToolbar = () => (
    <div
      style={{
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
      }}
    >
      <Space>
        <Button type="link" onClick={handleDelete} disabled={!hasSelected}>
          Delete
        </Button>
        <Button type="link" disabled={!hasSelected}>
          Move
        </Button>
        <Button type="link" disabled={!hasSelected}>
          Copy
        </Button>
        <Button type="link" disabled={!hasSelected}>
          Download
        </Button>
      </Space>
      {hasSelected && (
        <span style={{ marginRight: 8, color: '#888' }}>
          {selectedRowKeys.length} items selected
        </span>
      )}
    </div>
  );

  return (
    <Spin spinning={loading}>
      <Table
        title={renderActionToolbar}
        rowSelection={rowSelection}
        columns={columns}
        dataSource={data}
        rowKey={rowKey}
        pagination={tablePagination} // Use the combined pagination object
        onChange={handleTableChange}
        loading={loading} // Use Ant Design's built-in loading spinner
        scroll={{ y: 600 }} // Make table scrollable
      />
    </Spin>
  );
};

export default ServerTable;
