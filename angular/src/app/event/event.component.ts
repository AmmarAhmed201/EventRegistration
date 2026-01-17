import { Component, inject, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { DatePipe, CommonModule } from '@angular/common';
import { NgbDatepickerModule, NgbDateStruct, NgbDropdownModule, NgbNavModule } from '@ng-bootstrap/ng-bootstrap';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import {
  ListService,
  PagedResultDto,
  LocalizationPipe,
  PermissionDirective,
  AutofocusDirective,
  LocalizationService,
  PermissionService
} from '@abp/ng.core';
import {
  ConfirmationService,
  Confirmation,
  NgxDatatableDefaultDirective,
  NgxDatatableListDirective,
  ModalCloseDirective,
  ModalComponent,
  ToasterService
} from '@abp/ng.theme.shared';
import { EventService, EventRegistrationService, EventDto, EventRegistrationDto, GetEventListDto } from '../proxy/events';

@Component({
  selector: 'app-event',
  templateUrl: './event.component.html',
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NgbDatepickerModule,
    NgbDropdownModule,
    NgbNavModule,
    NgxDatatableModule,
    ModalComponent,
    AutofocusDirective,
    NgxDatatableListDirective,
    NgxDatatableDefaultDirective,
    PermissionDirective,
    ModalCloseDirective,
    LocalizationPipe,
    DatePipe
  ],
  providers: [ListService],
})
export class EventComponent implements OnInit {
  public readonly list = inject(ListService);
  private eventService = inject(EventService);
  private registrationService = inject(EventRegistrationService);
  private fb = inject(FormBuilder);
  private confirmation = inject(ConfirmationService);
  private toaster = inject(ToasterService);
  private localization = inject(LocalizationService);
  public permission = inject(PermissionService);

  events = { items: [], totalCount: 0 } as PagedResultDto<EventDto>;
  registrations = { items: [], totalCount: 0 } as PagedResultDto<EventRegistrationDto>;
  selectedEvent = {} as EventDto;
  form!: FormGroup;
  isModalOpen = false;
  isRegistrationsModalOpen = false;
  activeTab = 1;
  filterInput: Partial<GetEventListDto> = { myEventsOnly: false };

  get canCreate(): boolean {
    return this.permission.getGrantedPolicy('EventRegistration.Events.Create');
  }

  get canEdit(): boolean {
    return this.permission.getGrantedPolicy('EventRegistration.Events.Edit');
  }

  get canDelete(): boolean {
    return this.permission.getGrantedPolicy('EventRegistration.Events.Delete');
  }

  get canViewRegistrations(): boolean {
    return this.permission.getGrantedPolicy('EventRegistration.Events.ViewRegistrations');
  }

  get canRegister(): boolean {
    return this.permission.getGrantedPolicy('EventRegistration.EventRegistrations.Register');
  }

  get canCancelRegistration(): boolean {
    return this.permission.getGrantedPolicy('EventRegistration.EventRegistrations.Cancel');
  }

  ngOnInit() {
    this.loadEvents();
  }

  loadEvents() {
    const streamCreator = (query: any) => this.eventService.getList({ ...query, ...this.filterInput });
    this.list.hookToQuery(streamCreator).subscribe(response => {
      this.events = response;
    });
  }

  onTabChange(tabId: number) {
    this.activeTab = tabId;
    this.filterInput.myEventsOnly = tabId === 2;
    this.list.get();
  }

  createEvent() {
    this.selectedEvent = {} as EventDto;
    this.buildForm();
    this.isModalOpen = true;
  }

  editEvent(event: EventDto) {
    this.eventService.get(event.id!).subscribe(e => {
      this.selectedEvent = e;
      this.buildForm();
      this.isModalOpen = true;
    });
  }

  deleteEvent(event: EventDto) {
    const eventName = this.localization.currentLang === 'ar' ? event.nameAr : event.nameEn;
    this.confirmation.warn(
      'EventRegistration:EventDeletionConfirmationMessage',
      '::AreYouSure',
      { messageLocalizationParams: [eventName || ''] }
    ).subscribe(status => {
      if (status === Confirmation.Status.confirm) {
        this.eventService.delete(event.id!).subscribe(() => this.list.get());
      }
    });
  }

  viewRegistrations(event: EventDto) {
    this.selectedEvent = event;
    this.registrationService.getList({ eventId: event.id, maxResultCount: 100 }).subscribe(response => {
      this.registrations = response;
      this.isRegistrationsModalOpen = true;
    });
  }

  register(event: EventDto) {
    this.registrationService.register(event.id!).subscribe({
      next: () => {
        this.toaster.success('::SuccessfullyRegistered');
        this.list.get();
      },
      error: err => this.toaster.error(err.error?.error?.message || 'Error')
    });
  }

  cancelRegistration(event: EventDto) {
    if (!event.currentUserRegistrationId) return;

    this.confirmation.warn('::RegistrationCancellationConfirmationMessage', '::AreYouSure').subscribe(status => {
      if (status === Confirmation.Status.confirm) {
        this.registrationService.cancel(event.currentUserRegistrationId!).subscribe({
          next: () => {
            this.toaster.success('::RegistrationCancelled');
            this.list.get();
          },
          error: err => this.toaster.error(err.error?.error?.message || 'Error')
        });
      }
    });
  }

  buildForm() {
    const startDate = this.selectedEvent.startDate ? this.parseDate(this.selectedEvent.startDate) : null;
    const endDate = this.selectedEvent.endDate ? this.parseDate(this.selectedEvent.endDate) : null;

    this.form = this.fb.group({
      nameEn: [this.selectedEvent.nameEn || '', [Validators.required, Validators.maxLength(256)]],
      nameAr: [this.selectedEvent.nameAr || '', [Validators.required, Validators.maxLength(256)]],
      isOnline: [this.selectedEvent.isOnline || false],
      capacity: [this.selectedEvent.capacity || null],
      startDate: [startDate, Validators.required],
      startTime: [this.selectedEvent.startDate ? this.extractTime(this.selectedEvent.startDate) : '09:00', Validators.required],
      endDate: [endDate, Validators.required],
      endTime: [this.selectedEvent.endDate ? this.extractTime(this.selectedEvent.endDate) : '17:00', Validators.required],
      link: [this.selectedEvent.link || '', Validators.maxLength(512)],
      location: [this.selectedEvent.location || '', Validators.maxLength(512)],
      isActive: [this.selectedEvent.isActive ?? true]
    });
  }

  save() {
    if (this.form.invalid) return;

    const formValue = this.form.value;
    const requestData = {
      nameEn: formValue.nameEn,
      nameAr: formValue.nameAr,
      isOnline: formValue.isOnline,
      capacity: formValue.isOnline ? null : formValue.capacity,
      startDate: this.combineDateAndTime(formValue.startDate, formValue.startTime),
      endDate: this.combineDateAndTime(formValue.endDate, formValue.endTime),
      link: formValue.isOnline ? formValue.link : null,
      location: formValue.isOnline ? null : formValue.location,
      isActive: formValue.isActive
    };

    const request = this.selectedEvent.id
      ? this.eventService.update(this.selectedEvent.id, requestData)
      : this.eventService.create(requestData);

    request.subscribe({
      next: () => {
        this.isModalOpen = false;
        this.form.reset();
        this.list.get();
      },
      error: err => this.toaster.error(err.error?.error?.message || 'Error')
    });
  }

  isOwnEvent(event: EventDto): boolean {
    return this.canEdit || this.canDelete;
  }

  canRegisterToEvent(event: EventDto): boolean {
    if (!this.canRegister || event.isRegistered || !event.isActive) return false;
    if (!event.isOnline && event.capacity && event.currentRegistrationCount! >= event.capacity) return false;
    return true;
  }

  canCancelEventRegistration(event: EventDto): boolean {
    if (!this.canCancelRegistration || !event.isRegistered || !event.currentUserRegistrationId) return false;
    const startDate = new Date(event.startDate!);
    const now = new Date();
    const hourBeforeStart = new Date(startDate.getTime() - 60 * 60 * 1000);
    return now < hourBeforeStart;
  }

  private parseDate(value: string | Date): NgbDateStruct | null {
    if (!value) return null;
    const date = new Date(value);
    if (isNaN(date.getTime())) return null;
    return { year: date.getFullYear(), month: date.getMonth() + 1, day: date.getDate() };
  }

  private extractTime(value: string | Date): string {
    const date = new Date(value);
    return `${date.getHours().toString().padStart(2, '0')}:${date.getMinutes().toString().padStart(2, '0')}`;
  }

  private combineDateAndTime(dateStruct: NgbDateStruct, time: string): string {
    const [hours, minutes] = time.split(':').map(Number);
    const date = new Date(dateStruct.year, dateStruct.month - 1, dateStruct.day, hours, minutes);
    return date.toISOString();
  }
}
