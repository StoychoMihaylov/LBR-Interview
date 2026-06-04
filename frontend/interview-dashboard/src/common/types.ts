export interface MostReadContentDto {
  contentId: string;
  title: string;
  readCount: number;
}

export interface ReadsOverTimeDto {
  date: string; // ISO date string
  readCount: number;
}

export interface MostActiveReaderDto {
  userName: string;
  readCount: number;
}

export interface ContentItemDto {
  id: string;
  title: string;
  body: string;
  author: string;
  createdAt: string;
  updatedAt?: string;
}

export interface ReadEventDto {
  id: string;
  contentId: string;
  userName: string;
  readDateTime: string;
}
