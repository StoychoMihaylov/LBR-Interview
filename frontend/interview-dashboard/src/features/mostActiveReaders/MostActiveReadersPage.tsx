import { useState } from 'react';
import {
  Alert, Box, Card, CardContent, CardHeader, Chip,
  FormControl, InputLabel, MenuItem, Select, Skeleton,
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Typography,
} from '@mui/material';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Cell } from 'recharts';
import { useFilters } from '../../common/FilterContext';
import { useMostActiveReaders } from './useMostActiveReaders';

const COLOURS = ['#e65100', '#ef6c00', '#fb8c00', '#ffa726', '#ffcc02', '#e65100', '#ef6c00', '#fb8c00', '#ffa726', '#ffcc02'];

export function MostActiveReadersPage() {
  const { contentIdFilter, setUserNameFilter, clearFilters } = useFilters();
  const [topN, setTopN] = useState(10);
  const { data, isLoading, isError } = useMostActiveReaders(topN, contentIdFilter);

  return (
    <Box sx={{ py: 2 }}>
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2, flexWrap: 'wrap' }}>
        <FormControl size="small" sx={{ minWidth: 100 }}>
          <InputLabel>Top N</InputLabel>
          <Select label="Top N" value={topN} onChange={(e) => setTopN(Number(e.target.value))}>
            {[5, 10, 20].map((n) => <MenuItem key={n} value={n}>{n}</MenuItem>)}
          </Select>
        </FormControl>

        {contentIdFilter && (
          <Chip label={`Content: ${contentIdFilter}`} color="warning" variant="outlined" onDelete={clearFilters} />
        )}

        <Typography variant="body2" color="text.secondary" sx={{ ml: 'auto' }}>
          Click a row to filter Most-Read by that user
        </Typography>
      </Box>

      {isLoading && (
        <Card variant="outlined">
          <CardContent>
            {[...Array(5)].map((_, i) => <Skeleton key={i} height={40} sx={{ mb: 0.5 }} />)}
          </CardContent>
        </Card>
      )}

      {isError && <Alert severity="error">Failed to load most-active readers data.</Alert>}

      {!isLoading && !isError && data?.length === 0 && (
        <Alert severity="info">No data yet — services may still be seeding.</Alert>
      )}

      {data && data.length > 0 && (
        <>
          <Card variant="outlined" sx={{ mb: 2 }}>
            <CardHeader
              title="Reads per user"
              titleTypographyProps={{ variant: 'subtitle2', color: 'text.secondary' }}
              sx={{ pb: 0 }}
            />
            <CardContent>
              <ResponsiveContainer width="100%" height={Math.max(200, data.length * 36)}>
                <BarChart
                  data={data}
                  layout="vertical"
                  margin={{ top: 4, right: 40, left: 80, bottom: 4 }}
                >
                  <CartesianGrid strokeDasharray="3 3" horizontal={false} />
                  <XAxis type="number" allowDecimals={false} tick={{ fontSize: 11 }} />
                  <YAxis type="category" dataKey="userName" tick={{ fontSize: 12 }} width={75} />
                  <Tooltip />
                  <Bar dataKey="readCount" name="Reads" radius={[0, 4, 4, 0]}>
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
                    <TableCell>User</TableCell>
                    <TableCell align="right">Reads</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {data.map((row, i) => (
                    <TableRow
                      key={row.userName}
                      hover
                      sx={{ cursor: 'pointer' }}
                      onClick={() => setUserNameFilter(row.userName)}
                    >
                      <TableCell>{i + 1}</TableCell>
                      <TableCell>
                        <Typography variant="body2" color="secondary" sx={{ textDecoration: 'underline' }}>
                          {row.userName}
                        </Typography>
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
