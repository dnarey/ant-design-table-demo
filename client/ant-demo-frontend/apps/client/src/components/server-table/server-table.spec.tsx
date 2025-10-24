import { render } from '@testing-library/react';

import ServerTable from './server-table';

describe('ServerTable', () => {
  it('should render successfully', () => {
    const { baseElement } = render(<ServerTable />);
    expect(baseElement).toBeTruthy();
  });
});
