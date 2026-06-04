import { useQuery } from '@tanstack/react-query';
import { fetchMostRead } from './api';

export function useMostRead(topN: number, userName?: string) {
  return useQuery({
    queryKey: ['mostRead', topN, userName],
    queryFn: () => fetchMostRead(topN, userName),
  });
}
