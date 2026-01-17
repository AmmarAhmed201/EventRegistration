import { Component, inject, OnInit } from '@angular/core';
import { DatePipe, CommonModule } from '@angular/common';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import {
  ListService,
  PagedResultDto,
  LocalizationPipe,
  LocalizationService
} from '@abp/ng.core';
import {
  ConfirmationService,
  Confirmation,
  NgxDatatableDefaultDirective,
  NgxDatatableListDirective,
  ToasterService
} from '@abp/ng.theme.shared';
import { EventRegistrationService, EventRegistrationDto } from '../proxy/events';

@Component({
  selector: 'app-my-registrations',
  templateUrl: './my-registrations.component.html',
  imports: [
    CommonModule,
    NgxDatatableModule,
    NgxDatatableListDirective,
    NgxDatatableDefaultDirective,
    LocalizationPipe,
    DatePipe
  ],
  providers: [ListService],
})
export class MyRegistrationsComponent implements OnInit {
  public readonly list = inject(ListService);
  private registrationService = inject(EventRegistrationService);
  private confirmation = inject(ConfirmationService);
  private toaster = inject(ToasterService);
  private localization = inject(LocalizationService);

  registrations = { items: [], totalCount: 0 } as PagedResultDto<EventRegistrationDto>;

  ngOnInit() {
    const streamCreator = (query: any) => this.registrationService.getMyRegistrations(query);
    this.list.hookToQuery(streamCreator).subscribe(response => {
      this.registrations = response;
    });
  }

  cancelRegistration(registration: EventRegistrationDto) {
    const eventName = this.localization.currentLang === 'ar' 
      ? registration.eventNameAr 
      : registration.eventNameEn;

    this.confirmation.warn(
      '::RegistrationCancellationConfirmationMessage',
      '::AreYouSure'
    ).subscribe(status => {
      if (status === Confirmation.Status.confirm) {
        this.registrationService.cancel(registration.id!).subscribe({
          next: () => {
            this.toaster.success('::RegistrationCancelled');
            this.list.get();
          },
          error: err => this.toaster.error(err.error?.error?.message || 'Error')
        });
      }
    });
  }
}
