import { RoutesService, eLayoutType } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

function configureRoutes() {
  const routes = inject(RoutesService);
  routes.add([
      {
        path: '/',
        name: '::Menu:Home',
        iconClass: 'fas fa-home',
        order: 1,
        layout: eLayoutType.application,
      },
      {
        path: '/dashboard',
        name: '::Menu:Dashboard',
        iconClass: 'fas fa-chart-line',
        order: 2,
        layout: eLayoutType.application,
        requiredPolicy: 'EventRegistration.Dashboard.Host  || EventRegistration.Dashboard.Tenant',
      },
      {
        path: '/events',
        name: '::Menu:Events',
        iconClass: 'fas fa-calendar-alt',
        order: 3,
        layout: eLayoutType.application,
        requiredPolicy: 'EventRegistration.Events',
      },
      {
        path: '/my-registrations',
        name: '::Menu:MyRegistrations',
        iconClass: 'fas fa-clipboard-list',
        order: 4,
        layout: eLayoutType.application,
        requiredPolicy: 'EventRegistration.EventRegistrations',
      },
      {
        path: '/books',
        name: '::Menu:Books',
        iconClass: 'fas fa-book',
        order: 10,
        layout: eLayoutType.application,
        requiredPolicy: 'EventRegistration.Books',
      },
  ]);
}
