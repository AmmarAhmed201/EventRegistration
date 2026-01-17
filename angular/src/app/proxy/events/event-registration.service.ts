import type { EventRegistrationDto, GetEventRegistrationListDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class EventRegistrationService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  cancel = (registrationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: `/api/app/event-registration/cancel/${registrationId}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: GetEventRegistrationListDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<EventRegistrationDto>>({
      method: 'GET',
      url: '/api/app/event-registration',
      params: { eventId: input.eventId, sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getMyRegistrations = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<EventRegistrationDto>>({
      method: 'GET',
      url: '/api/app/event-registration/my-registrations',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  register = (eventId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, EventRegistrationDto>({
      method: 'POST',
      url: `/api/app/event-registration/register/${eventId}`,
    },
    { apiName: this.apiName,...config });
}