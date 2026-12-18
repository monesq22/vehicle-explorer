import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { VehicleModelDto } from '@shared/service-proxies/vehicle-explorer.dto';

/** Displays models as cards with a quick client-side name filter. */
@Component({
  selector: 'app-model-list',
  templateUrl: './model-list.component.html',
  styleUrl: './model-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ModelListComponent {
  readonly models = input.required<VehicleModelDto[]>();

  readonly filter = signal('');

  readonly visible = computed(() => {
    const term = this.filter().trim().toLowerCase();
    const models = this.models();
    return term ? models.filter((m) => m.name.toLowerCase().includes(term)) : models;
  });
}
