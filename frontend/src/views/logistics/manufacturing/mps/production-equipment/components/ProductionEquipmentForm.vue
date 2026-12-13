<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mps/production-equipment/components -->
<!-- 文件名称：ProductionEquipmentForm.vue -->
<!-- 功能描述：生产设备主数据维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="production-equipment-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plantCode')"
                name="plantCode"
              >
                <TaktSelect
                  v-model:value="formState.plantCode"
                  api-url="TaktPlants/options"
                  :placeholder="pi.ph('plantCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('equipCategory')"
                name="equipCategory"
              >
                <TaktSelect
                  v-model:value="formState.equipCategory"
                  dict-type="logistics_maintenance_equip_category"
                  :placeholder="pi.ph('equipCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '生产设备' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.productionEquipmentId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodEquipCode')"
                name="prodEquipCode"
              >
                <a-input
                  v-model:value="formState.prodEquipCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodEquipName')"
                name="prodEquipName"
              >
                <a-input
                  v-model:value="formState.prodEquipName"
                  :placeholder="pi.ph('prodEquipName')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('manufacturer')"
                name="manufacturer"
              >
                <a-input
                  v-model:value="formState.manufacturer"
                  :placeholder="pi.ph('manufacturer')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('equipBrand')"
                name="equipBrand"
              >
                <a-input
                  v-model:value="formState.equipBrand"
                  :placeholder="pi.ph('equipBrand')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('machineType')"
                name="machineType"
              >
                <a-input
                  v-model:value="formState.machineType"
                  :placeholder="pi.ph('machineType')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('modelCode')"
                name="modelCode"
              >
                <a-input
                  v-model:value="formState.modelCode"
                  :placeholder="pi.ph('modelCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.productionEquipmentId"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('serialCode')"
                name="serialCode"
              >
                <a-input
                  v-model:value="formState.serialCode"
                  :placeholder="pi.ph('serialCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.productionEquipmentId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('manufacturingDate')"
                name="manufacturingDate"
              >
                <a-date-picker
                  v-model:value="formState.manufacturingDate"
                  :placeholder="pi.ph('manufacturingDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('equipSpecification')"
                name="equipSpecification"
              >
                <a-input
                  v-model:value="formState.equipSpecification"
                  :placeholder="pi.ph('equipSpecification')"
                  show-count
                  :maxlength="200"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stdCycleTimeSeconds')"
                name="stdCycleTimeSeconds"
              >
                <a-input-number
                  v-model:value="formState.stdCycleTimeSeconds"
                  :placeholder="pi.ph('stdCycleTimeSeconds')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stdMinutesPerUnit')"
                name="stdMinutesPerUnit"
              >
                <a-input-number
                  v-model:value="formState.stdMinutesPerUnit"
                  :placeholder="pi.ph('stdMinutesPerUnit')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stdMinutesPerCycle')"
                name="stdMinutesPerCycle"
              >
                <a-input-number
                  v-model:value="formState.stdMinutesPerCycle"
                  :placeholder="pi.ph('stdMinutesPerCycle')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('theoreticalSpm')"
                name="theoreticalSpm"
              >
                <a-input-number
                  v-model:value="formState.theoreticalSpm"
                  :placeholder="pi.ph('theoreticalSpm')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('theoreticalCycleTimeSeconds')"
                name="theoreticalCycleTimeSeconds"
              >
                <a-input-number
                  v-model:value="formState.theoreticalCycleTimeSeconds"
                  :placeholder="pi.ph('theoreticalCycleTimeSeconds')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stdEquipHourlyCapacity')"
                name="stdEquipHourlyCapacity"
              >
                <a-input-number
                  v-model:value="formState.stdEquipHourlyCapacity"
                  :placeholder="pi.ph('stdEquipHourlyCapacity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('availabilityRate')"
                name="availabilityRate"
              >
                <a-input-number
                  v-model:value="formState.availabilityRate"
                  :placeholder="pi.ph('availabilityRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('performanceRate')"
                name="performanceRate"
              >
                <a-input-number
                  v-model:value="formState.performanceRate"
                  :placeholder="pi.ph('performanceRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('setupMinutes')"
                name="setupMinutes"
              >
                <a-input-number
                  v-model:value="formState.setupMinutes"
                  :placeholder="pi.ph('setupMinutes')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('toolingChangeMinutes')"
                name="toolingChangeMinutes"
              >
                <a-input-number
                  v-model:value="formState.toolingChangeMinutes"
                  :placeholder="pi.ph('toolingChangeMinutes')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialChangeMinutes')"
                name="materialChangeMinutes"
              >
                <a-input-number
                  v-model:value="formState.materialChangeMinutes"
                  :placeholder="pi.ph('materialChangeMinutes')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('mtbfHours')"
                name="mtbfHours"
              >
                <a-input-number
                  v-model:value="formState.mtbfHours"
                  :placeholder="pi.ph('mtbfHours')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('mttrHours')"
                name="mttrHours"
              >
                <a-input-number
                  v-model:value="formState.mttrHours"
                  :placeholder="pi.ph('mttrHours')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('repeatabilityAccuracy')"
                name="repeatabilityAccuracy"
              >
                <a-input-number
                  v-model:value="formState.repeatabilityAccuracy"
                  :placeholder="pi.ph('repeatabilityAccuracy')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('shutHeightAccuracy')"
                name="shutHeightAccuracy"
              >
                <a-input-number
                  v-model:value="formState.shutHeightAccuracy"
                  :placeholder="pi.ph('shutHeightAccuracy')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('injectionAccuracy')"
                name="injectionAccuracy"
              >
                <a-input-number
                  v-model:value="formState.injectionAccuracy"
                  :placeholder="pi.ph('injectionAccuracy')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('temperatureControlAccuracy')"
                name="temperatureControlAccuracy"
              >
                <a-input-number
                  v-model:value="formState.temperatureControlAccuracy"
                  :placeholder="pi.ph('temperatureControlAccuracy')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('pressureControlAccuracy')"
                name="pressureControlAccuracy"
              >
                <a-input-number
                  v-model:value="formState.pressureControlAccuracy"
                  :placeholder="pi.ph('pressureControlAccuracy')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('processCapabilityCpk')"
                name="processCapabilityCpk"
              >
                <a-input-number
                  v-model:value="formState.processCapabilityCpk"
                  :placeholder="pi.ph('processCapabilityCpk')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('maxDimensionalTolerance')"
                name="maxDimensionalTolerance"
              >
                <a-input-number
                  v-model:value="formState.maxDimensionalTolerance"
                  :placeholder="pi.ph('maxDimensionalTolerance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('maxToolingDimension')"
                name="maxToolingDimension"
              >
                <a-input
                  v-model:value="formState.maxToolingDimension"
                  :placeholder="pi.ph('maxToolingDimension')"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('minToolingDimension')"
                name="minToolingDimension"
              >
                <a-input
                  v-model:value="formState.minToolingDimension"
                  :placeholder="pi.ph('minToolingDimension')"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('maxToolingWeightTon')"
                name="maxToolingWeightTon"
              >
                <a-input-number
                  v-model:value="formState.maxToolingWeightTon"
                  :placeholder="pi.ph('maxToolingWeightTon')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('toolingHeightRange')"
                name="toolingHeightRange"
              >
                <a-input
                  v-model:value="formState.toolingHeightRange"
                  :placeholder="pi.ph('toolingHeightRange')"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('ejectionType')"
                name="ejectionType"
              >
                <TaktSelect
                  v-model:value="formState.ejectionType"
                  dict-type="logistics_ejection_type"
                  :placeholder="pi.ph('ejectionType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('ejectionStrokeMm')"
                name="ejectionStrokeMm"
              >
                <a-input-number
                  v-model:value="formState.ejectionStrokeMm"
                  :placeholder="pi.ph('ejectionStrokeMm')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cavityCount')"
                name="cavityCount"
              >
                <a-input-number
                  v-model:value="formState.cavityCount"
                  :placeholder="pi.ph('cavityCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-4"
        :tab="t('common.page.form.tabs.basicinfo') + ' (5/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('quickToolingChange')"
                name="quickToolingChange"
              >
                <TaktSelect
                  v-model:value="formState.quickToolingChange"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('quickToolingChange')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('toolingCode')"
                name="toolingCode"
              >
                <a-input
                  v-model:value="formState.toolingCode"
                  :placeholder="pi.ph('toolingCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.productionEquipmentId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('ratedTonnage')"
                name="ratedTonnage"
              >
                <a-input-number
                  v-model:value="formState.ratedTonnage"
                  :placeholder="pi.ph('ratedTonnage')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('clampingForceKn')"
                name="clampingForceKn"
              >
                <a-input-number
                  v-model:value="formState.clampingForceKn"
                  :placeholder="pi.ph('clampingForceKn')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('maxStrokeMm')"
                name="maxStrokeMm"
              >
                <a-input-number
                  v-model:value="formState.maxStrokeMm"
                  :placeholder="pi.ph('maxStrokeMm')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('openStrokeMm')"
                name="openStrokeMm"
              >
                <a-input-number
                  v-model:value="formState.openStrokeMm"
                  :placeholder="pi.ph('openStrokeMm')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('platenSize')"
                name="platenSize"
              >
                <a-input
                  v-model:value="formState.platenSize"
                  :placeholder="pi.ph('platenSize')"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('ratedVoltage')"
                name="ratedVoltage"
              >
                <a-input-number
                  v-model:value="formState.ratedVoltage"
                  :placeholder="pi.ph('ratedVoltage')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('ratedPowerKw')"
                name="ratedPowerKw"
              >
                <a-input-number
                  v-model:value="formState.ratedPowerKw"
                  :placeholder="pi.ph('ratedPowerKw')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('airConsumptionLpm')"
                name="airConsumptionLpm"
              >
                <a-input-number
                  v-model:value="formState.airConsumptionLpm"
                  :placeholder="pi.ph('airConsumptionLpm')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-5"
        :tab="t('common.page.form.tabs.basicinfo') + ' (6/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('coolingWaterFlowLpm')"
                name="coolingWaterFlowLpm"
              >
                <a-input-number
                  v-model:value="formState.coolingWaterFlowLpm"
                  :placeholder="pi.ph('coolingWaterFlowLpm')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('operatorCount')"
                name="operatorCount"
              >
                <a-input-number
                  v-model:value="formState.operatorCount"
                  :placeholder="pi.ph('operatorCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isCriticalResource')"
                name="isCriticalResource"
              >
                <TaktSelect
                  v-model:value="formState.isCriticalResource"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isCriticalResource')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('parallelCapacity')"
                name="parallelCapacity"
              >
                <a-input-number
                  v-model:value="formState.parallelCapacity"
                  :placeholder="pi.ph('parallelCapacity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('allowRushOrder')"
                name="allowRushOrder"
              >
                <TaktSelect
                  v-model:value="formState.allowRushOrder"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('allowRushOrder')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('warmupMinutes')"
                name="warmupMinutes"
              >
                <a-input-number
                  v-model:value="formState.warmupMinutes"
                  :placeholder="pi.ph('warmupMinutes')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('operatingTempRange')"
                name="operatingTempRange"
              >
                <a-input
                  v-model:value="formState.operatingTempRange"
                  :placeholder="pi.ph('operatingTempRange')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('operatingHumidityRange')"
                name="operatingHumidityRange"
              >
                <a-input
                  v-model:value="formState.operatingHumidityRange"
                  :placeholder="pi.ph('operatingHumidityRange')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('noiseLevelDb')"
                name="noiseLevelDb"
              >
                <a-input-number
                  v-model:value="formState.noiseLevelDb"
                  :placeholder="pi.ph('noiseLevelDb')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('equipmentRunStatus')"
                name="equipmentRunStatus"
              >
                <TaktSelect
                  v-model:value="formState.equipmentRunStatus"
                  dict-type="logistics_equipment_run_status"
                  :placeholder="pi.ph('equipmentRunStatus')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-6"
        :tab="t('common.page.form.tabs.basicinfo') + ' (7/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('maintenanceIntervalHours')"
                name="maintenanceIntervalHours"
              >
                <a-input-number
                  v-model:value="formState.maintenanceIntervalHours"
                  :placeholder="pi.ph('maintenanceIntervalHours')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cumulativeRunHours')"
                name="cumulativeRunHours"
              >
                <a-input-number
                  v-model:value="formState.cumulativeRunHours"
                  :placeholder="pi.ph('cumulativeRunHours')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('interfaceType')"
                name="interfaceType"
              >
                <a-input
                  v-model:value="formState.interfaceType"
                  :placeholder="pi.ph('interfaceType')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('commissioningDate')"
                name="commissioningDate"
              >
                <a-date-picker
                  v-model:value="formState.commissioningDate"
                  :placeholder="pi.ph('commissioningDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('decommissioningDate')"
                name="decommissioningDate"
              >
                <a-date-picker
                  v-model:value="formState.decommissioningDate"
                  :placeholder="pi.ph('decommissioningDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('scrapDate')"
                name="scrapDate"
              >
                <a-date-picker
                  v-model:value="formState.scrapDate"
                  :placeholder="pi.ph('scrapDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('placementLocation')"
                name="placementLocation"
              >
                <a-input
                  v-model:value="formState.placementLocation"
                  :placeholder="pi.ph('placementLocation')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('equipAdministratorId')"
                name="equipAdministratorId"
              >
                <TaktSelect
                  v-model:value="formState.equipAdministratorId"
                  api-url="TaktEmployeeHeaders/options"
                  :placeholder="pi.ph('equipAdministratorId')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('equipAdministratorName')"
                name="equipAdministratorName"
              >
                <a-input
                  v-model:value="formState.equipAdministratorName"
                  :placeholder="pi.ph('equipAdministratorName')"
                  show-count
                  :maxlength="80"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodEquipStatus')"
                name="prodEquipStatus"
              >
                <TaktSelect
                  v-model:value="formState.prodEquipStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('prodEquipStatus')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-7"
        :tab="t('common.page.form.tabs.basicinfo') + ' (8/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('tenantCode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="pi.ph('tenantCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('companyCode')"
                name="companyCode"
              >
                <TaktSelect
                  v-model:value="formState.companyCode"
                  api-url="TaktCompanies/options"
                  :placeholder="pi.ph('companyCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cultureCode')"
                name="cultureCode"
              >
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="pi.ph('cultureCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                name="extField"
                class="takt-form-item-ext-field"
              >
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip
                      :title="t('common.page.entity.extfieldhint')"
                      placement="top"
                    >
                      <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
                    </a-tooltip>
                    <span>{{ pi.label('extField') }}</span>
                  </span>
                </template>
                <a-textarea
                  v-model:value="formState.extField"
                  :placeholder="t('common.page.form.placeholder.extfield')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('remark')"
                name="remark"
              >
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 生产设备主数据维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mps/production-equipment/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useProductionEquipmentI18n } from '../composables/useProductionEquipmentI18n'

/** 实体字段 i18n */
const pi = useProductionEquipmentI18n()
import type { ProductionEquipmentCreate } from '@/types/logistics/manufacturing/mps/productionEquipment.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文（当前公司 CultureCode 注入源） */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入；只读）
 * @param target 表单数据
 * @param force 为 true 时强制覆盖（新增态或上下文切换）
 */
function applyScopeDefaults(target: Record<string, unknown>, force = false) {
  if (force || !target.tenantCode) {
    target.tenantCode = tenantStore.tenantCode
  }
  if (force || !target.companyCode) {
    target.companyCode = tenantStore.companyCode
  }
  if (force || !target.cultureCode) {
    target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  }
  if (force || !target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) {
      target.plantCode = nextPlant
    }
  }
}
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')


/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<ProductionEquipmentCreate & { productionEquipmentId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})
/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  prodEquipStatus: 1
}

/** 写入表单默认值（新增 / resetFields / 弹窗再次打开时） */
function applyFormDefaults(target: Record<string, unknown>) {
  Object.assign(target, FORM_FIELD_DEFAULTS)
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})


/** 是否编辑态（编码规则取号仅新增） */
const isEditMode = computed(() => !!props.formData?.productionEquipmentId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'prodEquipCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 productionEquipmentId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.productionEquipmentId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      Object.assign(formState, next)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState, true)
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.productionEquipmentId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  equipCategory: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('equipCategory'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('equipCategory'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  numberingRuleCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingRuleRequired'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  prodEquipCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingCodePreview'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  prodEquipName: [
    {
      required: true,
      message: pi.ph('prodEquipName'),
      trigger: 'blur'
    }
  ],
  machineType: [
    {
      required: true,
      message: pi.ph('machineType'),
      trigger: 'blur'
    }
  ],
  stdCycleTimeSeconds: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stdCycleTimeSeconds'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stdCycleTimeSeconds'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  stdMinutesPerUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stdMinutesPerUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stdMinutesPerUnit'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  stdMinutesPerCycle: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stdMinutesPerCycle'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stdMinutesPerCycle'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  theoreticalSpm: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('theoreticalSpm'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('theoreticalSpm'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  theoreticalCycleTimeSeconds: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('theoreticalCycleTimeSeconds'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('theoreticalCycleTimeSeconds'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  stdEquipHourlyCapacity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stdEquipHourlyCapacity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stdEquipHourlyCapacity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  availabilityRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('availabilityRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('availabilityRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  performanceRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('performanceRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('performanceRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  setupMinutes: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('setupMinutes'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('setupMinutes'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  toolingChangeMinutes: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('toolingChangeMinutes'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('toolingChangeMinutes'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  materialChangeMinutes: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('materialChangeMinutes'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('materialChangeMinutes'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  mtbfHours: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('mtbfHours'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('mtbfHours'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  mttrHours: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('mttrHours'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('mttrHours'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  cavityCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('cavityCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('cavityCount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  quickToolingChange: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('quickToolingChange'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('quickToolingChange'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  operatorCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('operatorCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('operatorCount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isCriticalResource: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isCriticalResource'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isCriticalResource'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  parallelCapacity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('parallelCapacity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('parallelCapacity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  allowRushOrder: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('allowRushOrder'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('allowRushOrder'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  warmupMinutes: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('warmupMinutes'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('warmupMinutes'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  equipmentRunStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('equipmentRunStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('equipmentRunStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maintenanceIntervalHours: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('maintenanceIntervalHours'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('maintenanceIntervalHours'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  cumulativeRunHours: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('cumulativeRunHours'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('cumulativeRunHours'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  placementLocation: [
    {
      required: true,
      message: pi.ph('placementLocation'),
      trigger: 'blur'
    }
  ],
  prodEquipStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('prodEquipStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('prodEquipStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('equipCategory' in payload) {
    const rawequipCategory = payload.equipCategory
    if (rawequipCategory === undefined || rawequipCategory === null || rawequipCategory === '') {
      delete payload.equipCategory
    } else {
      const numequipCategory = typeof rawequipCategory === 'number' ? rawequipCategory : Number(rawequipCategory)
      if (Number.isFinite(numequipCategory)) payload.equipCategory = numequipCategory
      else delete payload.equipCategory
    }
  }
  if ('stdCycleTimeSeconds' in payload) {
    const rawstdCycleTimeSeconds = payload.stdCycleTimeSeconds
    if (rawstdCycleTimeSeconds === undefined || rawstdCycleTimeSeconds === null || rawstdCycleTimeSeconds === '') {
      delete payload.stdCycleTimeSeconds
    } else {
      const numstdCycleTimeSeconds = typeof rawstdCycleTimeSeconds === 'number' ? rawstdCycleTimeSeconds : Number(rawstdCycleTimeSeconds)
      if (Number.isFinite(numstdCycleTimeSeconds)) payload.stdCycleTimeSeconds = numstdCycleTimeSeconds
      else delete payload.stdCycleTimeSeconds
    }
  }
  if ('stdMinutesPerUnit' in payload) {
    const rawstdMinutesPerUnit = payload.stdMinutesPerUnit
    if (rawstdMinutesPerUnit === undefined || rawstdMinutesPerUnit === null || rawstdMinutesPerUnit === '') {
      delete payload.stdMinutesPerUnit
    } else {
      const numstdMinutesPerUnit = typeof rawstdMinutesPerUnit === 'number' ? rawstdMinutesPerUnit : Number(rawstdMinutesPerUnit)
      if (Number.isFinite(numstdMinutesPerUnit)) payload.stdMinutesPerUnit = numstdMinutesPerUnit
      else delete payload.stdMinutesPerUnit
    }
  }
  if ('stdMinutesPerCycle' in payload) {
    const rawstdMinutesPerCycle = payload.stdMinutesPerCycle
    if (rawstdMinutesPerCycle === undefined || rawstdMinutesPerCycle === null || rawstdMinutesPerCycle === '') {
      delete payload.stdMinutesPerCycle
    } else {
      const numstdMinutesPerCycle = typeof rawstdMinutesPerCycle === 'number' ? rawstdMinutesPerCycle : Number(rawstdMinutesPerCycle)
      if (Number.isFinite(numstdMinutesPerCycle)) payload.stdMinutesPerCycle = numstdMinutesPerCycle
      else delete payload.stdMinutesPerCycle
    }
  }
  if ('theoreticalSpm' in payload) {
    const rawtheoreticalSpm = payload.theoreticalSpm
    if (rawtheoreticalSpm === undefined || rawtheoreticalSpm === null || rawtheoreticalSpm === '') {
      delete payload.theoreticalSpm
    } else {
      const numtheoreticalSpm = typeof rawtheoreticalSpm === 'number' ? rawtheoreticalSpm : Number(rawtheoreticalSpm)
      if (Number.isFinite(numtheoreticalSpm)) payload.theoreticalSpm = numtheoreticalSpm
      else delete payload.theoreticalSpm
    }
  }
  if ('theoreticalCycleTimeSeconds' in payload) {
    const rawtheoreticalCycleTimeSeconds = payload.theoreticalCycleTimeSeconds
    if (rawtheoreticalCycleTimeSeconds === undefined || rawtheoreticalCycleTimeSeconds === null || rawtheoreticalCycleTimeSeconds === '') {
      delete payload.theoreticalCycleTimeSeconds
    } else {
      const numtheoreticalCycleTimeSeconds = typeof rawtheoreticalCycleTimeSeconds === 'number' ? rawtheoreticalCycleTimeSeconds : Number(rawtheoreticalCycleTimeSeconds)
      if (Number.isFinite(numtheoreticalCycleTimeSeconds)) payload.theoreticalCycleTimeSeconds = numtheoreticalCycleTimeSeconds
      else delete payload.theoreticalCycleTimeSeconds
    }
  }
  if ('stdEquipHourlyCapacity' in payload) {
    const rawstdEquipHourlyCapacity = payload.stdEquipHourlyCapacity
    if (rawstdEquipHourlyCapacity === undefined || rawstdEquipHourlyCapacity === null || rawstdEquipHourlyCapacity === '') {
      delete payload.stdEquipHourlyCapacity
    } else {
      const numstdEquipHourlyCapacity = typeof rawstdEquipHourlyCapacity === 'number' ? rawstdEquipHourlyCapacity : Number(rawstdEquipHourlyCapacity)
      if (Number.isFinite(numstdEquipHourlyCapacity)) payload.stdEquipHourlyCapacity = numstdEquipHourlyCapacity
      else delete payload.stdEquipHourlyCapacity
    }
  }
  if ('availabilityRate' in payload) {
    const rawavailabilityRate = payload.availabilityRate
    if (rawavailabilityRate === undefined || rawavailabilityRate === null || rawavailabilityRate === '') {
      delete payload.availabilityRate
    } else {
      const numavailabilityRate = typeof rawavailabilityRate === 'number' ? rawavailabilityRate : Number(rawavailabilityRate)
      if (Number.isFinite(numavailabilityRate)) payload.availabilityRate = numavailabilityRate
      else delete payload.availabilityRate
    }
  }
  if ('performanceRate' in payload) {
    const rawperformanceRate = payload.performanceRate
    if (rawperformanceRate === undefined || rawperformanceRate === null || rawperformanceRate === '') {
      delete payload.performanceRate
    } else {
      const numperformanceRate = typeof rawperformanceRate === 'number' ? rawperformanceRate : Number(rawperformanceRate)
      if (Number.isFinite(numperformanceRate)) payload.performanceRate = numperformanceRate
      else delete payload.performanceRate
    }
  }
  if ('setupMinutes' in payload) {
    const rawsetupMinutes = payload.setupMinutes
    if (rawsetupMinutes === undefined || rawsetupMinutes === null || rawsetupMinutes === '') {
      delete payload.setupMinutes
    } else {
      const numsetupMinutes = typeof rawsetupMinutes === 'number' ? rawsetupMinutes : Number(rawsetupMinutes)
      if (Number.isFinite(numsetupMinutes)) payload.setupMinutes = numsetupMinutes
      else delete payload.setupMinutes
    }
  }
  if ('toolingChangeMinutes' in payload) {
    const rawtoolingChangeMinutes = payload.toolingChangeMinutes
    if (rawtoolingChangeMinutes === undefined || rawtoolingChangeMinutes === null || rawtoolingChangeMinutes === '') {
      delete payload.toolingChangeMinutes
    } else {
      const numtoolingChangeMinutes = typeof rawtoolingChangeMinutes === 'number' ? rawtoolingChangeMinutes : Number(rawtoolingChangeMinutes)
      if (Number.isFinite(numtoolingChangeMinutes)) payload.toolingChangeMinutes = numtoolingChangeMinutes
      else delete payload.toolingChangeMinutes
    }
  }
  if ('materialChangeMinutes' in payload) {
    const rawmaterialChangeMinutes = payload.materialChangeMinutes
    if (rawmaterialChangeMinutes === undefined || rawmaterialChangeMinutes === null || rawmaterialChangeMinutes === '') {
      delete payload.materialChangeMinutes
    } else {
      const nummaterialChangeMinutes = typeof rawmaterialChangeMinutes === 'number' ? rawmaterialChangeMinutes : Number(rawmaterialChangeMinutes)
      if (Number.isFinite(nummaterialChangeMinutes)) payload.materialChangeMinutes = nummaterialChangeMinutes
      else delete payload.materialChangeMinutes
    }
  }
  if ('mtbfHours' in payload) {
    const rawmtbfHours = payload.mtbfHours
    if (rawmtbfHours === undefined || rawmtbfHours === null || rawmtbfHours === '') {
      delete payload.mtbfHours
    } else {
      const nummtbfHours = typeof rawmtbfHours === 'number' ? rawmtbfHours : Number(rawmtbfHours)
      if (Number.isFinite(nummtbfHours)) payload.mtbfHours = nummtbfHours
      else delete payload.mtbfHours
    }
  }
  if ('mttrHours' in payload) {
    const rawmttrHours = payload.mttrHours
    if (rawmttrHours === undefined || rawmttrHours === null || rawmttrHours === '') {
      delete payload.mttrHours
    } else {
      const nummttrHours = typeof rawmttrHours === 'number' ? rawmttrHours : Number(rawmttrHours)
      if (Number.isFinite(nummttrHours)) payload.mttrHours = nummttrHours
      else delete payload.mttrHours
    }
  }
  if ('repeatabilityAccuracy' in payload) {
    const rawrepeatabilityAccuracy = payload.repeatabilityAccuracy
    if (rawrepeatabilityAccuracy === undefined || rawrepeatabilityAccuracy === null || rawrepeatabilityAccuracy === '') {
      delete payload.repeatabilityAccuracy
    } else {
      const numrepeatabilityAccuracy = typeof rawrepeatabilityAccuracy === 'number' ? rawrepeatabilityAccuracy : Number(rawrepeatabilityAccuracy)
      if (Number.isFinite(numrepeatabilityAccuracy)) payload.repeatabilityAccuracy = numrepeatabilityAccuracy
      else delete payload.repeatabilityAccuracy
    }
  }
  if ('shutHeightAccuracy' in payload) {
    const rawshutHeightAccuracy = payload.shutHeightAccuracy
    if (rawshutHeightAccuracy === undefined || rawshutHeightAccuracy === null || rawshutHeightAccuracy === '') {
      delete payload.shutHeightAccuracy
    } else {
      const numshutHeightAccuracy = typeof rawshutHeightAccuracy === 'number' ? rawshutHeightAccuracy : Number(rawshutHeightAccuracy)
      if (Number.isFinite(numshutHeightAccuracy)) payload.shutHeightAccuracy = numshutHeightAccuracy
      else delete payload.shutHeightAccuracy
    }
  }
  if ('injectionAccuracy' in payload) {
    const rawinjectionAccuracy = payload.injectionAccuracy
    if (rawinjectionAccuracy === undefined || rawinjectionAccuracy === null || rawinjectionAccuracy === '') {
      delete payload.injectionAccuracy
    } else {
      const numinjectionAccuracy = typeof rawinjectionAccuracy === 'number' ? rawinjectionAccuracy : Number(rawinjectionAccuracy)
      if (Number.isFinite(numinjectionAccuracy)) payload.injectionAccuracy = numinjectionAccuracy
      else delete payload.injectionAccuracy
    }
  }
  if ('temperatureControlAccuracy' in payload) {
    const rawtemperatureControlAccuracy = payload.temperatureControlAccuracy
    if (rawtemperatureControlAccuracy === undefined || rawtemperatureControlAccuracy === null || rawtemperatureControlAccuracy === '') {
      delete payload.temperatureControlAccuracy
    } else {
      const numtemperatureControlAccuracy = typeof rawtemperatureControlAccuracy === 'number' ? rawtemperatureControlAccuracy : Number(rawtemperatureControlAccuracy)
      if (Number.isFinite(numtemperatureControlAccuracy)) payload.temperatureControlAccuracy = numtemperatureControlAccuracy
      else delete payload.temperatureControlAccuracy
    }
  }
  if ('pressureControlAccuracy' in payload) {
    const rawpressureControlAccuracy = payload.pressureControlAccuracy
    if (rawpressureControlAccuracy === undefined || rawpressureControlAccuracy === null || rawpressureControlAccuracy === '') {
      delete payload.pressureControlAccuracy
    } else {
      const numpressureControlAccuracy = typeof rawpressureControlAccuracy === 'number' ? rawpressureControlAccuracy : Number(rawpressureControlAccuracy)
      if (Number.isFinite(numpressureControlAccuracy)) payload.pressureControlAccuracy = numpressureControlAccuracy
      else delete payload.pressureControlAccuracy
    }
  }
  if ('processCapabilityCpk' in payload) {
    const rawprocessCapabilityCpk = payload.processCapabilityCpk
    if (rawprocessCapabilityCpk === undefined || rawprocessCapabilityCpk === null || rawprocessCapabilityCpk === '') {
      delete payload.processCapabilityCpk
    } else {
      const numprocessCapabilityCpk = typeof rawprocessCapabilityCpk === 'number' ? rawprocessCapabilityCpk : Number(rawprocessCapabilityCpk)
      if (Number.isFinite(numprocessCapabilityCpk)) payload.processCapabilityCpk = numprocessCapabilityCpk
      else delete payload.processCapabilityCpk
    }
  }
  if ('maxDimensionalTolerance' in payload) {
    const rawmaxDimensionalTolerance = payload.maxDimensionalTolerance
    if (rawmaxDimensionalTolerance === undefined || rawmaxDimensionalTolerance === null || rawmaxDimensionalTolerance === '') {
      delete payload.maxDimensionalTolerance
    } else {
      const nummaxDimensionalTolerance = typeof rawmaxDimensionalTolerance === 'number' ? rawmaxDimensionalTolerance : Number(rawmaxDimensionalTolerance)
      if (Number.isFinite(nummaxDimensionalTolerance)) payload.maxDimensionalTolerance = nummaxDimensionalTolerance
      else delete payload.maxDimensionalTolerance
    }
  }
  if ('maxToolingWeightTon' in payload) {
    const rawmaxToolingWeightTon = payload.maxToolingWeightTon
    if (rawmaxToolingWeightTon === undefined || rawmaxToolingWeightTon === null || rawmaxToolingWeightTon === '') {
      delete payload.maxToolingWeightTon
    } else {
      const nummaxToolingWeightTon = typeof rawmaxToolingWeightTon === 'number' ? rawmaxToolingWeightTon : Number(rawmaxToolingWeightTon)
      if (Number.isFinite(nummaxToolingWeightTon)) payload.maxToolingWeightTon = nummaxToolingWeightTon
      else delete payload.maxToolingWeightTon
    }
  }
  if ('ejectionType' in payload) {
    const rawejectionType = payload.ejectionType
    if (rawejectionType === undefined || rawejectionType === null || rawejectionType === '') {
      delete payload.ejectionType
    } else {
      const numejectionType = typeof rawejectionType === 'number' ? rawejectionType : Number(rawejectionType)
      if (Number.isFinite(numejectionType)) payload.ejectionType = numejectionType
      else delete payload.ejectionType
    }
  }
  if ('ejectionStrokeMm' in payload) {
    const rawejectionStrokeMm = payload.ejectionStrokeMm
    if (rawejectionStrokeMm === undefined || rawejectionStrokeMm === null || rawejectionStrokeMm === '') {
      delete payload.ejectionStrokeMm
    } else {
      const numejectionStrokeMm = typeof rawejectionStrokeMm === 'number' ? rawejectionStrokeMm : Number(rawejectionStrokeMm)
      if (Number.isFinite(numejectionStrokeMm)) payload.ejectionStrokeMm = numejectionStrokeMm
      else delete payload.ejectionStrokeMm
    }
  }
  if ('cavityCount' in payload) {
    const rawcavityCount = payload.cavityCount
    if (rawcavityCount === undefined || rawcavityCount === null || rawcavityCount === '') {
      delete payload.cavityCount
    } else {
      const numcavityCount = typeof rawcavityCount === 'number' ? rawcavityCount : Number(rawcavityCount)
      if (Number.isFinite(numcavityCount)) payload.cavityCount = numcavityCount
      else delete payload.cavityCount
    }
  }
  if ('quickToolingChange' in payload) {
    const rawquickToolingChange = payload.quickToolingChange
    if (rawquickToolingChange === undefined || rawquickToolingChange === null || rawquickToolingChange === '') {
      delete payload.quickToolingChange
    } else {
      const numquickToolingChange = typeof rawquickToolingChange === 'number' ? rawquickToolingChange : Number(rawquickToolingChange)
      if (Number.isFinite(numquickToolingChange)) payload.quickToolingChange = numquickToolingChange
      else delete payload.quickToolingChange
    }
  }
  if ('ratedTonnage' in payload) {
    const rawratedTonnage = payload.ratedTonnage
    if (rawratedTonnage === undefined || rawratedTonnage === null || rawratedTonnage === '') {
      delete payload.ratedTonnage
    } else {
      const numratedTonnage = typeof rawratedTonnage === 'number' ? rawratedTonnage : Number(rawratedTonnage)
      if (Number.isFinite(numratedTonnage)) payload.ratedTonnage = numratedTonnage
      else delete payload.ratedTonnage
    }
  }
  if ('clampingForceKn' in payload) {
    const rawclampingForceKn = payload.clampingForceKn
    if (rawclampingForceKn === undefined || rawclampingForceKn === null || rawclampingForceKn === '') {
      delete payload.clampingForceKn
    } else {
      const numclampingForceKn = typeof rawclampingForceKn === 'number' ? rawclampingForceKn : Number(rawclampingForceKn)
      if (Number.isFinite(numclampingForceKn)) payload.clampingForceKn = numclampingForceKn
      else delete payload.clampingForceKn
    }
  }
  if ('maxStrokeMm' in payload) {
    const rawmaxStrokeMm = payload.maxStrokeMm
    if (rawmaxStrokeMm === undefined || rawmaxStrokeMm === null || rawmaxStrokeMm === '') {
      delete payload.maxStrokeMm
    } else {
      const nummaxStrokeMm = typeof rawmaxStrokeMm === 'number' ? rawmaxStrokeMm : Number(rawmaxStrokeMm)
      if (Number.isFinite(nummaxStrokeMm)) payload.maxStrokeMm = nummaxStrokeMm
      else delete payload.maxStrokeMm
    }
  }
  if ('openStrokeMm' in payload) {
    const rawopenStrokeMm = payload.openStrokeMm
    if (rawopenStrokeMm === undefined || rawopenStrokeMm === null || rawopenStrokeMm === '') {
      delete payload.openStrokeMm
    } else {
      const numopenStrokeMm = typeof rawopenStrokeMm === 'number' ? rawopenStrokeMm : Number(rawopenStrokeMm)
      if (Number.isFinite(numopenStrokeMm)) payload.openStrokeMm = numopenStrokeMm
      else delete payload.openStrokeMm
    }
  }
  if ('ratedVoltage' in payload) {
    const rawratedVoltage = payload.ratedVoltage
    if (rawratedVoltage === undefined || rawratedVoltage === null || rawratedVoltage === '') {
      delete payload.ratedVoltage
    } else {
      const numratedVoltage = typeof rawratedVoltage === 'number' ? rawratedVoltage : Number(rawratedVoltage)
      if (Number.isFinite(numratedVoltage)) payload.ratedVoltage = numratedVoltage
      else delete payload.ratedVoltage
    }
  }
  if ('ratedPowerKw' in payload) {
    const rawratedPowerKw = payload.ratedPowerKw
    if (rawratedPowerKw === undefined || rawratedPowerKw === null || rawratedPowerKw === '') {
      delete payload.ratedPowerKw
    } else {
      const numratedPowerKw = typeof rawratedPowerKw === 'number' ? rawratedPowerKw : Number(rawratedPowerKw)
      if (Number.isFinite(numratedPowerKw)) payload.ratedPowerKw = numratedPowerKw
      else delete payload.ratedPowerKw
    }
  }
  if ('airConsumptionLpm' in payload) {
    const rawairConsumptionLpm = payload.airConsumptionLpm
    if (rawairConsumptionLpm === undefined || rawairConsumptionLpm === null || rawairConsumptionLpm === '') {
      delete payload.airConsumptionLpm
    } else {
      const numairConsumptionLpm = typeof rawairConsumptionLpm === 'number' ? rawairConsumptionLpm : Number(rawairConsumptionLpm)
      if (Number.isFinite(numairConsumptionLpm)) payload.airConsumptionLpm = numairConsumptionLpm
      else delete payload.airConsumptionLpm
    }
  }
  if ('coolingWaterFlowLpm' in payload) {
    const rawcoolingWaterFlowLpm = payload.coolingWaterFlowLpm
    if (rawcoolingWaterFlowLpm === undefined || rawcoolingWaterFlowLpm === null || rawcoolingWaterFlowLpm === '') {
      delete payload.coolingWaterFlowLpm
    } else {
      const numcoolingWaterFlowLpm = typeof rawcoolingWaterFlowLpm === 'number' ? rawcoolingWaterFlowLpm : Number(rawcoolingWaterFlowLpm)
      if (Number.isFinite(numcoolingWaterFlowLpm)) payload.coolingWaterFlowLpm = numcoolingWaterFlowLpm
      else delete payload.coolingWaterFlowLpm
    }
  }
  if ('operatorCount' in payload) {
    const rawoperatorCount = payload.operatorCount
    if (rawoperatorCount === undefined || rawoperatorCount === null || rawoperatorCount === '') {
      delete payload.operatorCount
    } else {
      const numoperatorCount = typeof rawoperatorCount === 'number' ? rawoperatorCount : Number(rawoperatorCount)
      if (Number.isFinite(numoperatorCount)) payload.operatorCount = numoperatorCount
      else delete payload.operatorCount
    }
  }
  if ('isCriticalResource' in payload) {
    const rawisCriticalResource = payload.isCriticalResource
    if (rawisCriticalResource === undefined || rawisCriticalResource === null || rawisCriticalResource === '') {
      delete payload.isCriticalResource
    } else {
      const numisCriticalResource = typeof rawisCriticalResource === 'number' ? rawisCriticalResource : Number(rawisCriticalResource)
      if (Number.isFinite(numisCriticalResource)) payload.isCriticalResource = numisCriticalResource
      else delete payload.isCriticalResource
    }
  }
  if ('parallelCapacity' in payload) {
    const rawparallelCapacity = payload.parallelCapacity
    if (rawparallelCapacity === undefined || rawparallelCapacity === null || rawparallelCapacity === '') {
      delete payload.parallelCapacity
    } else {
      const numparallelCapacity = typeof rawparallelCapacity === 'number' ? rawparallelCapacity : Number(rawparallelCapacity)
      if (Number.isFinite(numparallelCapacity)) payload.parallelCapacity = numparallelCapacity
      else delete payload.parallelCapacity
    }
  }
  if ('allowRushOrder' in payload) {
    const rawallowRushOrder = payload.allowRushOrder
    if (rawallowRushOrder === undefined || rawallowRushOrder === null || rawallowRushOrder === '') {
      delete payload.allowRushOrder
    } else {
      const numallowRushOrder = typeof rawallowRushOrder === 'number' ? rawallowRushOrder : Number(rawallowRushOrder)
      if (Number.isFinite(numallowRushOrder)) payload.allowRushOrder = numallowRushOrder
      else delete payload.allowRushOrder
    }
  }
  if ('warmupMinutes' in payload) {
    const rawwarmupMinutes = payload.warmupMinutes
    if (rawwarmupMinutes === undefined || rawwarmupMinutes === null || rawwarmupMinutes === '') {
      delete payload.warmupMinutes
    } else {
      const numwarmupMinutes = typeof rawwarmupMinutes === 'number' ? rawwarmupMinutes : Number(rawwarmupMinutes)
      if (Number.isFinite(numwarmupMinutes)) payload.warmupMinutes = numwarmupMinutes
      else delete payload.warmupMinutes
    }
  }
  if ('noiseLevelDb' in payload) {
    const rawnoiseLevelDb = payload.noiseLevelDb
    if (rawnoiseLevelDb === undefined || rawnoiseLevelDb === null || rawnoiseLevelDb === '') {
      delete payload.noiseLevelDb
    } else {
      const numnoiseLevelDb = typeof rawnoiseLevelDb === 'number' ? rawnoiseLevelDb : Number(rawnoiseLevelDb)
      if (Number.isFinite(numnoiseLevelDb)) payload.noiseLevelDb = numnoiseLevelDb
      else delete payload.noiseLevelDb
    }
  }
  if ('equipmentRunStatus' in payload) {
    const rawequipmentRunStatus = payload.equipmentRunStatus
    if (rawequipmentRunStatus === undefined || rawequipmentRunStatus === null || rawequipmentRunStatus === '') {
      delete payload.equipmentRunStatus
    } else {
      const numequipmentRunStatus = typeof rawequipmentRunStatus === 'number' ? rawequipmentRunStatus : Number(rawequipmentRunStatus)
      if (Number.isFinite(numequipmentRunStatus)) payload.equipmentRunStatus = numequipmentRunStatus
      else delete payload.equipmentRunStatus
    }
  }
  if ('maintenanceIntervalHours' in payload) {
    const rawmaintenanceIntervalHours = payload.maintenanceIntervalHours
    if (rawmaintenanceIntervalHours === undefined || rawmaintenanceIntervalHours === null || rawmaintenanceIntervalHours === '') {
      delete payload.maintenanceIntervalHours
    } else {
      const nummaintenanceIntervalHours = typeof rawmaintenanceIntervalHours === 'number' ? rawmaintenanceIntervalHours : Number(rawmaintenanceIntervalHours)
      if (Number.isFinite(nummaintenanceIntervalHours)) payload.maintenanceIntervalHours = nummaintenanceIntervalHours
      else delete payload.maintenanceIntervalHours
    }
  }
  if ('cumulativeRunHours' in payload) {
    const rawcumulativeRunHours = payload.cumulativeRunHours
    if (rawcumulativeRunHours === undefined || rawcumulativeRunHours === null || rawcumulativeRunHours === '') {
      delete payload.cumulativeRunHours
    } else {
      const numcumulativeRunHours = typeof rawcumulativeRunHours === 'number' ? rawcumulativeRunHours : Number(rawcumulativeRunHours)
      if (Number.isFinite(numcumulativeRunHours)) payload.cumulativeRunHours = numcumulativeRunHours
      else delete payload.cumulativeRunHours
    }
  }
  if ('prodEquipStatus' in payload) {
    const rawprodEquipStatus = payload.prodEquipStatus
    if (rawprodEquipStatus === undefined || rawprodEquipStatus === null || rawprodEquipStatus === '') {
      delete payload.prodEquipStatus
    } else {
      const numprodEquipStatus = typeof rawprodEquipStatus === 'number' ? rawprodEquipStatus : Number(rawprodEquipStatus)
      if (Number.isFinite(numprodEquipStatus)) payload.prodEquipStatus = numprodEquipStatus
      else delete payload.prodEquipStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.productionEquipmentId) {
    payload.productionEquipmentId = props.formData.productionEquipmentId
    delete payload.numberingRuleCode
  }
  return payload
}

/** 重置表单与子表行（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.productionEquipmentId) {
    applyScopeDefaults(formState, true)
  }

  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
:deep(.ant-tabs-content-holder) {
  min-height: 50vh;
}

:deep(.ant-tabs-tabpane) {
  min-height: 50vh;
}
</style>
