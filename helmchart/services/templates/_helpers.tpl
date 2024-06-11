{{- define "app.config" -}}
{{- $app := .Values.app -}}
{{- index .Values $app -}}
{{- end -}}




{{/*
Create chart name and version as used by the chart label.
*/}}
{{- define "app.chart" -}}
{{- printf "%s-%s" .Chart.Name .Chart.Version | replace "+" "_" | trunc 63 | trimSuffix "-" -}}
{{- end -}}