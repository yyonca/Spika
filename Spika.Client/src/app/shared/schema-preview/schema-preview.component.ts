import { Component, input } from '@angular/core';

export interface SchemaField {
  name: string;
  type: string;
  note?: string;
}

export interface SchemaModel {
  name: string;
  label: string;
  fields: SchemaField[];
}

export interface EmptyTable {
  title: string;
  columns: string[];
}

// Henüz akışı yazılmamış modeller için şemasal önizleme: modelin alanları ve boş tablolar.
// Veri çekmez; yalnızca ekranın ileride nasıl görüneceğini gösterir.
@Component({
  selector: 'app-schema-preview',
  templateUrl: './schema-preview.component.html',
  styleUrl: './schema-preview.component.css',
  host: { style: 'display: block' }
})
export class SchemaPreviewComponent {
  models = input<SchemaModel[]>([]);
  tables = input<EmptyTable[]>([]);
}
