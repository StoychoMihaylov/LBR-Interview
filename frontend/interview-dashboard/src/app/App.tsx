import { useState } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import {
  AppBar, Box, Chip, CssBaseline, Tab, Tabs, Toolbar, Typography,
  Alert, ThemeProvider, createTheme,
} from '@mui/material';
import BarChartIcon from '@mui/icons-material/BarChart';
import TimelineIcon from '@mui/icons-material/Timeline';
import PeopleIcon from '@mui/icons-material/People';
import FilterListIcon from '@mui/icons-material/FilterList';
import { FilterProvider, useFilters } from '../common/FilterContext';
import { MostReadPage } from '../features/mostRead';
import { ReadsOverTimePage } from '../features/readsOverTime';
import { MostActiveReadersPage } from '../features/mostActiveReaders';

const queryClient = new QueryClient();

const theme = createTheme({
  palette: {
    primary: { main: '#1565c0' },
    secondary: { main: '#e65100' },
  },
  typography: { fontFamily: 'system-ui, -apple-system, sans-serif' },
});

type TabId = 0 | 1 | 2;

function ActiveFilterBanner() {
  const { contentIdFilter, userNameFilter, clearFilters } = useFilters();
  if (!contentIdFilter && !userNameFilter) return null;
  return (
    <Alert
      severity="info"
      icon={<FilterListIcon fontSize="small" />}
      sx={{ borderRadius: 0, py: 0.5 }}
      action={
        <Chip label="Clear filters" size="small" onClick={clearFilters} sx={{ cursor: 'pointer' }} />
      }
    >
      Active filters:&nbsp;
      {contentIdFilter && <Chip label={`Content: ${contentIdFilter}`} size="small" sx={{ mr: 0.5 }} onDelete={clearFilters} />}
      {userNameFilter && <Chip label={`User: ${userNameFilter}`} size="small" onDelete={clearFilters} />}
    </Alert>
  );
}

function Dashboard() {
  const [tab, setTab] = useState<TabId>(0);

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <AppBar position="static" elevation={2}>
        <Toolbar variant="dense">
          <BarChartIcon sx={{ mr: 1.5 }} />
          <Typography variant="h6" sx={{ fontWeight: 700, letterSpacing: 0.5 }}>
            Interview Analytics Dashboard
          </Typography>
        </Toolbar>
      </AppBar>

      <Box sx={{ bgcolor: 'background.paper', borderBottom: 1, borderColor: 'divider' }}>
        <Tabs
          value={tab}
          onChange={(_, v) => setTab(v as TabId)}
          indicatorColor="primary"
          textColor="primary"
          variant="fullWidth"
        >
          <Tab icon={<BarChartIcon />} iconPosition="start" label="Most-Read Content" />
          <Tab icon={<TimelineIcon />} iconPosition="start" label="Reads Over Time" />
          <Tab icon={<PeopleIcon />} iconPosition="start" label="Most-Active Readers" />
        </Tabs>
      </Box>

      <ActiveFilterBanner />

      <Box component="main" sx={{ flex: 1, maxWidth: 1100, width: '100%', mx: 'auto', px: 2, py: 1 }}>
        {tab === 0 && <MostReadPage />}
        {tab === 1 && <ReadsOverTimePage />}
        {tab === 2 && <MostActiveReadersPage />}
      </Box>
    </Box>
  );
}

export default function App() {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <QueryClientProvider client={queryClient}>
        <FilterProvider>
          <Dashboard />
        </FilterProvider>
      </QueryClientProvider>
    </ThemeProvider>
  );
}
