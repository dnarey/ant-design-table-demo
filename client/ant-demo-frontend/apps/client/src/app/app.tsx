import { Layout, Typography } from 'antd';
import type { TableProps } from 'antd';
import ServerTable from '../components/server-table/server-table';

const { Content } = Layout;
const { Title } = Typography;

interface AttachmentDto {
  attachmentId: string;
  name: string;
  fileType: string;
  uploadedBy: string;
  uploadDateTime: string;
  version: number;
}

// Define the columns for the table
const columns: TableProps<AttachmentDto>['columns'] = [
  {
    title: 'Name',
    dataIndex: 'name',
    sorter: true, // Enable server-side sorting for this column
  },
  {
    title: 'File Type',
    dataIndex: 'fileType',
    sorter: true,
    // Add server-side filters
    filters: [
      { text: 'PDF', value: 'pdf' },
      { text: 'PNG', value: 'png' },
      { text: 'Text', value: 'txt' },
      { text: 'ZIP', value: 'zip' },
    ],
    filterMultiple: true, // Allow selecting multiple file types
  },
  {
    title: 'Uploaded By',
    dataIndex: 'uploadedBy',
    sorter: true,
    // Add a filter for uploader
    filters: [
      { text: 'admin-user', value: 'admin-user' },
      { text: 'test-user-1', value: 'test-user-1' },
      { text: 'test-user-2', value: 'test-user-2' },
    ],
    filterMultiple: false,
  },
  {
    title: 'Uploaded Date',
    dataIndex: 'uploadDateTime',
    sorter: true,
    render: (text: string) => new Date(text).toLocaleString(),
  },
  {
    title: 'Version',
    dataIndex: 'version',
    sorter: true,
  },
];

function App() {
  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Content style={{ padding: '24px 48px' }}>
        <Title level={2}>Documents</Title>
        <div style={{ padding: 24, background: '#fff' }}>
          <ServerTable<AttachmentDto>
            columns={columns}
            apiUrl="http://localhost:8080/api/Attachments"
            rowKey="attachmentId"
          />
        </div>
      </Content>
    </Layout>
  );
}

export default App;
