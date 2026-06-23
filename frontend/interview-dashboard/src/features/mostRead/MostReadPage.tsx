import { useState } from 'react';
import {
  Alert, Box, Card, CardContent, CardHeader, Chip,
  FormControl, InputLabel, MenuItem, Select, Skeleton,
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Typography,
} from '@mui/material';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Cell } from 'recharts';
import { useFilters } from '../../common/FilterContext';
import { useMostRead } from './useMostRead';

const COLOURS = ['#1565c0', '#1976d2', '#1e88e5', '#42a5f5', '#90caf9', '#1565c0', '#1976d2', '#1e88e5', '#42a5f5', '#90caf9'];

export function MostReadPage() {
  const { userNameFilter, setContentIdFilter, clearFilters } = useFilters();
  const [topN, setTopN] = useState(10);
  const { data, isLoading, isError } = useMostRead(topN, userNameFilter);

  return (
    <Box sx={{ py: 2 }}>
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2, flexWrap: 'wrap' }}>
        <FormControl size="small" sx={{ minWidth: 100 }}>
          <InputLabel>Top N</InputLabel>
          <Select label="Top N" value={topN} onChange={(e) => setTopN(Number(e.target.value))}>
            {[5, 10, 20].map((n) => <MenuItem key={n} value={n}>{n}</MenuItem>)}
          </Select>
        </FormControl>

        {userNameFilter && (
          <Chip
            label={`User: ${userNameFilter}`}
            color="primary"
            variant="outlined"
            onDelete={clearFilters}
          />
        )}

        <Typography variant="body2" color="text.secondary" sx={{ ml: 'auto' }}>
          Click a row to filter other charts by that content
        </Typography>
      </Box>

      {isLoading && (
        <Card variant="outlined">
          <CardContent>
            {[...Array(5)].map((_, i) => <Skeleton key={i} height={40} sx={{ mb: 0.5 }} />)}
          </CardContent>
        </Card>
      )}

      {isError && <Alert severity="error">Failed to load most-read data. Is the API running?</Alert>}

      {!isLoading && !isError && data?.length === 0 && (
        <Alert severity="info">No data yet — services may still be seeding (check back in ~15 seconds).</Alert>
      )}

      {data && data.length > 0 && (
        <>
          <Card variant="outlined" sx={{ mb: 2 }}>
            <CardHeader title="Read counts by content" titleTypographyProps={{ variant: 'subtitle2', color: 'text.secondary' }} sx={{ pb: 0 }} />
            <CardContent>
              <ResponsiveContainer width="100%" height={280}>
                <BarChart data={data} margin={{ top: 4, right: 16, left: 0, bottom: 60 }}>
                  <CartesianGrid strokeDasharray="3 3" vertical={false} />
                  <XAxis dataKey="title" angle={-30} textAnchor="end" interval={0} tick={{ fontSize: 11 }} />
                  <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
                  <Tooltip />
                  <Bar dataKey="readCount" name="Reads" radius={[4, 4, 0, 0]}>
                    {data.map((_, i) => <Cell key={i} fill={COLOURS[i % COLOURS.length]} />)}
                  </Bar>
                </BarChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>

          <Card variant="outlined">
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow sx={{ bgcolor: 'grey.50' }}>
                    <TableCell width={40}>#</TableCell>
                    <TableCell>Title</TableCell>
                    <TableCell align="right">Reads</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {data.map((row, i) => (
                    <TableRow
                      key={row.contentId}
                      hover
                      sx={{ cursor: 'pointer' }}
                      onClick={() => setContentIdFilter(row.contentId)}
                    >
                      <TableCell>{i + 1}</TableCell>
                      <TableCell>
                        <Typography variant="body2" color="primary" sx={{ textDecoration: 'underline' }}>
                          {row.title}
                        </Typography>
                        <Typography variant="caption" color="text.disabled">{row.contentId}</Typography>
                      </TableCell>
                      <TableCell align="right"><strong>{row.readCount}</strong></TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          </Card>
        </>
      )}
    </Box>
  );
}
