import { ChangeDetectionStrategy, Component } from '@angular/core';
import { VehicleExplorerComponent } from './vehicle-explorer/vehicle-explorer.component';

@Component({
  selector: 'app-root',
  imports: [VehicleExplorerComponent],
  template: '<app-vehicle-explorer />',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent {}
