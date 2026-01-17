import type { CreationAuditedEntityDto, FullAuditedEntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface CreateEventDto {
  nameEn: string;
  nameAr: string;
  capacity?: number | null;
  isOnline?: boolean;
  startDate: string;
  endDate: string;
  link?: string | null;
  location?: string | null;
  isActive?: boolean;
}

export interface EventDto extends FullAuditedEntityDto<string> {
  nameEn?: string;
  nameAr?: string;
  capacity?: number | null;
  isOnline?: boolean;
  startDate?: string;
  endDate?: string;
  organizerId?: string;
  organizerName?: string | null;
  link?: string | null;
  location?: string | null;
  isActive?: boolean;
  currentRegistrationCount?: number;
  isRegistered?: boolean;
  currentUserRegistrationId?: string | null;
}

export interface EventRegistrationDto extends CreationAuditedEntityDto<string> {
  eventId?: string;
  eventNameEn?: string | null;
  eventNameAr?: string | null;
  userId?: string;
  userName?: string | null;
  userEmail?: string | null;
}

export interface GetEventListDto extends PagedAndSortedResultRequestDto {
  filter?: string | null;
  isActive?: boolean | null;
  isOnline?: boolean | null;
  myEventsOnly?: boolean;
}

export interface GetEventRegistrationListDto extends PagedAndSortedResultRequestDto {
  eventId?: string | null;
}

export interface UpdateEventDto {
  nameEn: string;
  nameAr: string;
  capacity?: number | null;
  isOnline?: boolean;
  startDate: string;
  endDate: string;
  link?: string | null;
  location?: string | null;
  isActive?: boolean;
}
