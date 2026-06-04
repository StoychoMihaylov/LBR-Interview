import { useState } from 'react';
import {
  Alert, Box, Card, CardContent, CardHeader, Chip, Skeleton, Stack, TextField,
} from '@mui/material';
import {
  AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
} from 'recharts';
import { useFilters } from '../../common/FilterContext';
import { useReadsOverTime } from './useReadsOverTime';

function toDateInput(d: Date) {
  return d.toISOString().split('T')[0];
}

export function ReadsOverTimePage() {
  const { contentIdFilter, userNameFilter, clearFilters } = useFilters();

  const defaultTo = new Date();
  const defaultFrom = new Date();
  defaultFrom.setMonth(defaultFrom.getMonth() - 6);

  const [from, setFrom] = useState(toDateInput(defaultFrom));
  const [to, setTo] = useState(toDateInput(defaultTo));

  const { data, isLoading, isError } = useReadsOverTime(
    new Date(from).toISOString(),
    new Date(to).toISOString(),
    contentIdFilter,
    userNameFilter,
  );

  const chartData = data?.map((d) => ({ date: d.date.split('T')[0], reads: d.readCount }));

  return (
    <Box sx={{ py: 2 }}>
      <Stack direction="row" spacing={2} sx={{ mb: 2, flexWrap: 'wrap', alignItems: 'center' }}>
        <TextField
          label="From"
          type="date"
          size="small"
          value={from}
          onChange={(e) => setFrom(e.target.value)}
          slotProps={{ inputLabel: { shrink: true } }}
        />
        <TextField
          label="To"
          type="date"
          size="small"
          value={to}
          onChange={(e) => setTo(e.target.value)}
          slotProps={{ inputLabel: { shrink: true } }}
        />

        {contentIdFilter && (
          <Chip label={`Content: ${contentIdFilter}`} color="success" variant="outlined" onDelete={clearFilters} />
        )}
        {userNameFilter && (
          <Chip label={`User: ${userNameFilter}`} color="success" variant="outlined" onDelete={clearFilters} />
        )}
      </Stack>

      {isLoading && (
        <Card variant="outlined">
          <CardContent>
            <Skeleton variant="rectangular" height={280} />
          </CardContent>
        </Card>
      )}

      {isError && <Alert severity="error">Failed to load reads-over-time data.</Alert>}

      {!isLoading && !isError && data?.length === 0 && (
        <Alert severity="info">No reads in the selected date range.</Alert>
      )}

      {chartData && chartData.length > 0 && (
        <Card variant="outlined">
          <CardHeader
            title="Daily reads"
            titleTypographyProps={{ variant: 'subtitle2', color: 'text.secondary' }}
            sx={{ pb: 0 }}
          />
          <CardContent>
            <ResponsiveContainer width="100%" height={320}>
              <AreaChart data={chartData} margin={{ top: 4, right: 24, left: 0, bottom: 0 }}>
                <defs>
                  <linearGradient id="colorReads" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#2e7d32" stopOpacity={0.3} />
                    <stop offset="95%" stopColor="#2e7d32" stopOpacity={0} />
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" vertical={false} />
                <XAxis dataKey="date" tick={{ fontSize: 11 }} />
                <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
                <Tooltip />
                <Area
                  type="monotone"
                  dataKey="reads"
                  name="Reads"
                  stroke="#2e7d32"
                  fill="url(#colorReads)"
                  strokeWidth={2}
                  dot={false}
                />
              </AreaChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>
      )}
    </Box>
  );
}
