
import { Button, Card, Typography, Space } from "antd";

const { Title, Text } = Typography;

function App() {
  return (
    <div style={{ padding: 40 }}>
      <Card style={{ maxWidth: 500 }}>
        <Space direction="vertical" size="large">
          <Title level={2}>RetailHub</Title>

          <Text>
            Retail Management System
          </Text>

          <Text type="success">
            Frontend is running successfully!
          </Text>

          <Button type="primary">
            Get Started
          </Button>
        </Space>
      </Card>
    </div>
  );
}

export default App;
