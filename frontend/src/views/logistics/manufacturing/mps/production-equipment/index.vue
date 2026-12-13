<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mps/production-equipment -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：生产设备主数据管理页面，含查询、增删改，由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4">
    <!-- 查询栏 -->
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleReset"
    >
      <template #leading>
        <a-range-picker
          v-model:value="listPeriodRange"
          picker="month"
          format="YYYY-MM"
          value-format="YYYY-MM"
          :placeholder="[t('common.page.form.periodRange'), t('common.page.form.periodRange')]"
          :disabled-date="listPeriodLimit.disabledDate"
          @calendar-change="listPeriodLimit.onCalendarChange"
          @open-change="listPeriodLimit.onOpenChange"
        />
      </template>
    </TaktQueryBar>

    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="logistics:manufacturing:mps:production:equipment:create"
      update-permission="logistics:manufacturing:mps:production:equipment:update"
      delete-permission="logistics:manufacturing:mps:production:equipment:delete"
      import-permission="logistics:manufacturing:mps:production:equipment:import"
      export-permission="logistics:manufacturing:mps:production:equipment:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-import="true"
      :show-export="true"
      :show-expand="false"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :show-refresh="true"
      :create-disabled="false"
      :create-loading="loading"
      :update-disabled="updateDisabled"
      :update-loading="loading"
      :delete-disabled="deleteDisabled"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      @refresh="handleRefresh"
    />

    <!-- 表格 -->
    <TaktSingleTable
      entity-scope="company"
      :columns="columns"
      :visible-column-keys="visibleColumnKeys"
      :id-column-key="'productionEquipmentId'"
      table-mode="single"
      :data-source="dataSource"
      :loading="loading"
      :stripe="true"
      :virtual="true"
      :row-key="getProductionEquipmentId"
      :row-selection="rowSelection"
      :custom-row="onClickRow"

      @change="handleTableChange"
      @resize-column="handleResizeColumn"
    >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'prodEquipStatus'">
          <a-switch
            :checked="getProductionEquipmentDictValue(record, 'prodEquipStatus') === 1"
            :checked-children="t('common.page.button.enable')" :un-checked-children="t('common.page.button.disable')"
            @change="(checked: unknown) => handleProdEquipStatusChange(record, Boolean(checked))"
          />
        </template>
        <template v-else-if="column.key === 'equipCategory'">
          <TaktDictTag
            :value="getProductionEquipmentDictValue(record, 'equipCategory')"
            dict-type="logistics_maintenance_equip_category"
          />
        </template>
        <template v-else-if="column.key === 'ejectionType'">
          <TaktDictTag
            :value="getProductionEquipmentDictValue(record, 'ejectionType')"
            dict-type="logistics_ejection_type"
          />
        </template>
        <template v-else-if="column.key === 'quickToolingChange'">
          <TaktDictTag
            :value="getProductionEquipmentDictValue(record, 'quickToolingChange')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'isCriticalResource'">
          <TaktDictTag
            :value="getProductionEquipmentDictValue(record, 'isCriticalResource')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'allowRushOrder'">
          <TaktDictTag
            :value="getProductionEquipmentDictValue(record, 'allowRushOrder')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'equipmentRunStatus'">
          <TaktDictTag
            :value="getProductionEquipmentDictValue(record, 'equipmentRunStatus')"
            dict-type="logistics_equipment_run_status"
          />
        </template>
      </template>

    </TaktSingleTable>

    <!-- 分页（服务端分页，外置 TaktPagination） -->
    <TaktPagination
      v-model:current="currentPage"
      v-model:page-size="pageSize"
      :total="total"
      @change="handlePaginationChange"
      @show-size-change="handlePaginationSizeChange"
    />

    <!-- 新增/编辑对话框 -->
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      wrap-class-name="takt-form-modal-resizable"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <ProductionEquipmentForm
        :key="formData?.productionEquipmentId ?? 'create'"
        ref="formRef"
        :form-data="formData"
        :loading="formLoading"
      />
    </TaktModal>
    <!-- 高级查询抽屉 -->
    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      :storage-key="'takt-query-fields-logistics-manufacturing-mps-production-equipment'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('equipCategory')">
      <a-form-item :label="pi.queryLabel('equipCategory')">
        <TaktSelect
          v-model:value="advancedQueryForm.equipCategory"
          dict-type="logistics_maintenance_equip_category"
          :placeholder="pi.queryPh('equipCategory', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodEquipCode')">
      <a-form-item :label="pi.queryLabel('prodEquipCode')">
        <a-input
          v-model:value="advancedQueryForm.prodEquipCode"
          :placeholder="pi.queryPh('prodEquipCode', 'required')"
          show-count
          :maxlength="18"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodEquipName')">
      <a-form-item :label="pi.queryLabel('prodEquipName')">
        <a-input
          v-model:value="advancedQueryForm.prodEquipName"
          :placeholder="pi.queryPh('prodEquipName', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('manufacturer')">
      <a-form-item :label="pi.queryLabel('manufacturer')">
        <a-input
          v-model:value="advancedQueryForm.manufacturer"
          :placeholder="pi.queryPh('manufacturer', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('equipBrand')">
      <a-form-item :label="pi.queryLabel('equipBrand')">
        <a-input
          v-model:value="advancedQueryForm.equipBrand"
          :placeholder="pi.queryPh('equipBrand', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('machineType')">
      <a-form-item :label="pi.queryLabel('machineType')">
        <a-input
          v-model:value="advancedQueryForm.machineType"
          :placeholder="pi.queryPh('machineType', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('modelCode')">
      <a-form-item :label="pi.queryLabel('modelCode')">
        <a-input
          v-model:value="advancedQueryForm.modelCode"
          :placeholder="pi.queryPh('modelCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('serialCode')">
      <a-form-item :label="pi.queryLabel('serialCode')">
        <a-input
          v-model:value="advancedQueryForm.serialCode"
          :placeholder="pi.queryPh('serialCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('manufacturingDateStart')">
      <a-form-item :label="pi.queryLabel('manufacturingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.manufacturingDateStart"
          :placeholder="pi.queryPh('manufacturingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('manufacturingDateEnd')">
      <a-form-item :label="pi.queryLabel('manufacturingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.manufacturingDateEnd"
          :placeholder="pi.queryPh('manufacturingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('equipSpecification')">
      <a-form-item :label="pi.queryLabel('equipSpecification')">
        <a-input
          v-model:value="advancedQueryForm.equipSpecification"
          :placeholder="pi.queryPh('equipSpecification', 'required')"
          show-count
          :maxlength="200"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stdCycleTimeSeconds')">
      <a-form-item :label="pi.queryLabel('stdCycleTimeSeconds')">
        <a-input-number
          v-model:value="advancedQueryForm.stdCycleTimeSeconds"
          :placeholder="pi.queryPh('stdCycleTimeSeconds', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stdMinutesPerUnit')">
      <a-form-item :label="pi.queryLabel('stdMinutesPerUnit')">
        <a-input-number
          v-model:value="advancedQueryForm.stdMinutesPerUnit"
          :placeholder="pi.queryPh('stdMinutesPerUnit', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stdMinutesPerCycle')">
      <a-form-item :label="pi.queryLabel('stdMinutesPerCycle')">
        <a-input-number
          v-model:value="advancedQueryForm.stdMinutesPerCycle"
          :placeholder="pi.queryPh('stdMinutesPerCycle', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('theoreticalSpm')">
      <a-form-item :label="pi.queryLabel('theoreticalSpm')">
        <a-input-number
          v-model:value="advancedQueryForm.theoreticalSpm"
          :placeholder="pi.queryPh('theoreticalSpm', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('theoreticalCycleTimeSeconds')">
      <a-form-item :label="pi.queryLabel('theoreticalCycleTimeSeconds')">
        <a-input-number
          v-model:value="advancedQueryForm.theoreticalCycleTimeSeconds"
          :placeholder="pi.queryPh('theoreticalCycleTimeSeconds', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stdEquipHourlyCapacity')">
      <a-form-item :label="pi.queryLabel('stdEquipHourlyCapacity')">
        <a-input-number
          v-model:value="advancedQueryForm.stdEquipHourlyCapacity"
          :placeholder="pi.queryPh('stdEquipHourlyCapacity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('availabilityRate')">
      <a-form-item :label="pi.queryLabel('availabilityRate')">
        <a-input-number
          v-model:value="advancedQueryForm.availabilityRate"
          :placeholder="pi.queryPh('availabilityRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('performanceRate')">
      <a-form-item :label="pi.queryLabel('performanceRate')">
        <a-input-number
          v-model:value="advancedQueryForm.performanceRate"
          :placeholder="pi.queryPh('performanceRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('setupMinutes')">
      <a-form-item :label="pi.queryLabel('setupMinutes')">
        <a-input-number
          v-model:value="advancedQueryForm.setupMinutes"
          :placeholder="pi.queryPh('setupMinutes', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('toolingChangeMinutes')">
      <a-form-item :label="pi.queryLabel('toolingChangeMinutes')">
        <a-input-number
          v-model:value="advancedQueryForm.toolingChangeMinutes"
          :placeholder="pi.queryPh('toolingChangeMinutes', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialChangeMinutes')">
      <a-form-item :label="pi.queryLabel('materialChangeMinutes')">
        <a-input-number
          v-model:value="advancedQueryForm.materialChangeMinutes"
          :placeholder="pi.queryPh('materialChangeMinutes', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('mtbfHours')">
      <a-form-item :label="pi.queryLabel('mtbfHours')">
        <a-input-number
          v-model:value="advancedQueryForm.mtbfHours"
          :placeholder="pi.queryPh('mtbfHours', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('mttrHours')">
      <a-form-item :label="pi.queryLabel('mttrHours')">
        <a-input-number
          v-model:value="advancedQueryForm.mttrHours"
          :placeholder="pi.queryPh('mttrHours', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('repeatabilityAccuracy')">
      <a-form-item :label="pi.queryLabel('repeatabilityAccuracy')">
        <a-input-number
          v-model:value="advancedQueryForm.repeatabilityAccuracy"
          :placeholder="pi.queryPh('repeatabilityAccuracy', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('shutHeightAccuracy')">
      <a-form-item :label="pi.queryLabel('shutHeightAccuracy')">
        <a-input-number
          v-model:value="advancedQueryForm.shutHeightAccuracy"
          :placeholder="pi.queryPh('shutHeightAccuracy', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('injectionAccuracy')">
      <a-form-item :label="pi.queryLabel('injectionAccuracy')">
        <a-input-number
          v-model:value="advancedQueryForm.injectionAccuracy"
          :placeholder="pi.queryPh('injectionAccuracy', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('temperatureControlAccuracy')">
      <a-form-item :label="pi.queryLabel('temperatureControlAccuracy')">
        <a-input-number
          v-model:value="advancedQueryForm.temperatureControlAccuracy"
          :placeholder="pi.queryPh('temperatureControlAccuracy', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pressureControlAccuracy')">
      <a-form-item :label="pi.queryLabel('pressureControlAccuracy')">
        <a-input-number
          v-model:value="advancedQueryForm.pressureControlAccuracy"
          :placeholder="pi.queryPh('pressureControlAccuracy', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processCapabilityCpk')">
      <a-form-item :label="pi.queryLabel('processCapabilityCpk')">
        <a-input-number
          v-model:value="advancedQueryForm.processCapabilityCpk"
          :placeholder="pi.queryPh('processCapabilityCpk', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maxDimensionalTolerance')">
      <a-form-item :label="pi.queryLabel('maxDimensionalTolerance')">
        <a-input-number
          v-model:value="advancedQueryForm.maxDimensionalTolerance"
          :placeholder="pi.queryPh('maxDimensionalTolerance', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maxToolingDimension')">
      <a-form-item :label="pi.queryLabel('maxToolingDimension')">
        <a-input
          v-model:value="advancedQueryForm.maxToolingDimension"
          :placeholder="pi.queryPh('maxToolingDimension', 'required')"
          show-count
          :maxlength="100"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('minToolingDimension')">
      <a-form-item :label="pi.queryLabel('minToolingDimension')">
        <a-input
          v-model:value="advancedQueryForm.minToolingDimension"
          :placeholder="pi.queryPh('minToolingDimension', 'required')"
          show-count
          :maxlength="100"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maxToolingWeightTon')">
      <a-form-item :label="pi.queryLabel('maxToolingWeightTon')">
        <a-input-number
          v-model:value="advancedQueryForm.maxToolingWeightTon"
          :placeholder="pi.queryPh('maxToolingWeightTon', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('toolingHeightRange')">
      <a-form-item :label="pi.queryLabel('toolingHeightRange')">
        <a-input
          v-model:value="advancedQueryForm.toolingHeightRange"
          :placeholder="pi.queryPh('toolingHeightRange', 'required')"
          show-count
          :maxlength="100"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ejectionType')">
      <a-form-item :label="pi.queryLabel('ejectionType')">
        <TaktSelect
          v-model:value="advancedQueryForm.ejectionType"
          dict-type="logistics_ejection_type"
          :placeholder="pi.queryPh('ejectionType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ejectionStrokeMm')">
      <a-form-item :label="pi.queryLabel('ejectionStrokeMm')">
        <a-input-number
          v-model:value="advancedQueryForm.ejectionStrokeMm"
          :placeholder="pi.queryPh('ejectionStrokeMm', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cavityCount')">
      <a-form-item :label="pi.queryLabel('cavityCount')">
        <a-input-number
          v-model:value="advancedQueryForm.cavityCount"
          :placeholder="pi.queryPh('cavityCount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quickToolingChange')">
      <a-form-item :label="pi.queryLabel('quickToolingChange')">
        <TaktSelect
          v-model:value="advancedQueryForm.quickToolingChange"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('quickToolingChange', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('toolingCode')">
      <a-form-item :label="pi.queryLabel('toolingCode')">
        <a-input
          v-model:value="advancedQueryForm.toolingCode"
          :placeholder="pi.queryPh('toolingCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ratedTonnage')">
      <a-form-item :label="pi.queryLabel('ratedTonnage')">
        <a-input-number
          v-model:value="advancedQueryForm.ratedTonnage"
          :placeholder="pi.queryPh('ratedTonnage', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('clampingForceKn')">
      <a-form-item :label="pi.queryLabel('clampingForceKn')">
        <a-input-number
          v-model:value="advancedQueryForm.clampingForceKn"
          :placeholder="pi.queryPh('clampingForceKn', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maxStrokeMm')">
      <a-form-item :label="pi.queryLabel('maxStrokeMm')">
        <a-input-number
          v-model:value="advancedQueryForm.maxStrokeMm"
          :placeholder="pi.queryPh('maxStrokeMm', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('openStrokeMm')">
      <a-form-item :label="pi.queryLabel('openStrokeMm')">
        <a-input-number
          v-model:value="advancedQueryForm.openStrokeMm"
          :placeholder="pi.queryPh('openStrokeMm', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('platenSize')">
      <a-form-item :label="pi.queryLabel('platenSize')">
        <a-input
          v-model:value="advancedQueryForm.platenSize"
          :placeholder="pi.queryPh('platenSize', 'required')"
          show-count
          :maxlength="100"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ratedVoltage')">
      <a-form-item :label="pi.queryLabel('ratedVoltage')">
        <a-input-number
          v-model:value="advancedQueryForm.ratedVoltage"
          :placeholder="pi.queryPh('ratedVoltage', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ratedPowerKw')">
      <a-form-item :label="pi.queryLabel('ratedPowerKw')">
        <a-input-number
          v-model:value="advancedQueryForm.ratedPowerKw"
          :placeholder="pi.queryPh('ratedPowerKw', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('airConsumptionLpm')">
      <a-form-item :label="pi.queryLabel('airConsumptionLpm')">
        <a-input-number
          v-model:value="advancedQueryForm.airConsumptionLpm"
          :placeholder="pi.queryPh('airConsumptionLpm', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('coolingWaterFlowLpm')">
      <a-form-item :label="pi.queryLabel('coolingWaterFlowLpm')">
        <a-input-number
          v-model:value="advancedQueryForm.coolingWaterFlowLpm"
          :placeholder="pi.queryPh('coolingWaterFlowLpm', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('operatorCount')">
      <a-form-item :label="pi.queryLabel('operatorCount')">
        <a-input-number
          v-model:value="advancedQueryForm.operatorCount"
          :placeholder="pi.queryPh('operatorCount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isCriticalResource')">
      <a-form-item :label="pi.queryLabel('isCriticalResource')">
        <TaktSelect
          v-model:value="advancedQueryForm.isCriticalResource"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isCriticalResource', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('parallelCapacity')">
      <a-form-item :label="pi.queryLabel('parallelCapacity')">
        <a-input-number
          v-model:value="advancedQueryForm.parallelCapacity"
          :placeholder="pi.queryPh('parallelCapacity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('allowRushOrder')">
      <a-form-item :label="pi.queryLabel('allowRushOrder')">
        <TaktSelect
          v-model:value="advancedQueryForm.allowRushOrder"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('allowRushOrder', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('warmupMinutes')">
      <a-form-item :label="pi.queryLabel('warmupMinutes')">
        <a-input-number
          v-model:value="advancedQueryForm.warmupMinutes"
          :placeholder="pi.queryPh('warmupMinutes', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('operatingTempRange')">
      <a-form-item :label="pi.queryLabel('operatingTempRange')">
        <a-input
          v-model:value="advancedQueryForm.operatingTempRange"
          :placeholder="pi.queryPh('operatingTempRange', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('operatingHumidityRange')">
      <a-form-item :label="pi.queryLabel('operatingHumidityRange')">
        <a-input
          v-model:value="advancedQueryForm.operatingHumidityRange"
          :placeholder="pi.queryPh('operatingHumidityRange', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('noiseLevelDb')">
      <a-form-item :label="pi.queryLabel('noiseLevelDb')">
        <a-input-number
          v-model:value="advancedQueryForm.noiseLevelDb"
          :placeholder="pi.queryPh('noiseLevelDb', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('equipmentRunStatus')">
      <a-form-item :label="pi.queryLabel('equipmentRunStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.equipmentRunStatus"
          dict-type="logistics_equipment_run_status"
          :placeholder="pi.queryPh('equipmentRunStatus', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceIntervalHours')">
      <a-form-item :label="pi.queryLabel('maintenanceIntervalHours')">
        <a-input-number
          v-model:value="advancedQueryForm.maintenanceIntervalHours"
          :placeholder="pi.queryPh('maintenanceIntervalHours', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cumulativeRunHours')">
      <a-form-item :label="pi.queryLabel('cumulativeRunHours')">
        <a-input-number
          v-model:value="advancedQueryForm.cumulativeRunHours"
          :placeholder="pi.queryPh('cumulativeRunHours', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('interfaceType')">
      <a-form-item :label="pi.queryLabel('interfaceType')">
        <a-input
          v-model:value="advancedQueryForm.interfaceType"
          :placeholder="pi.queryPh('interfaceType', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('commissioningDateStart')">
      <a-form-item :label="pi.queryLabel('commissioningDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.commissioningDateStart"
          :placeholder="pi.queryPh('commissioningDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('commissioningDateEnd')">
      <a-form-item :label="pi.queryLabel('commissioningDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.commissioningDateEnd"
          :placeholder="pi.queryPh('commissioningDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('decommissioningDateStart')">
      <a-form-item :label="pi.queryLabel('decommissioningDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.decommissioningDateStart"
          :placeholder="pi.queryPh('decommissioningDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('decommissioningDateEnd')">
      <a-form-item :label="pi.queryLabel('decommissioningDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.decommissioningDateEnd"
          :placeholder="pi.queryPh('decommissioningDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('scrapDateStart')">
      <a-form-item :label="pi.queryLabel('scrapDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.scrapDateStart"
          :placeholder="pi.queryPh('scrapDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('scrapDateEnd')">
      <a-form-item :label="pi.queryLabel('scrapDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.scrapDateEnd"
          :placeholder="pi.queryPh('scrapDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('placementLocation')">
      <a-form-item :label="pi.queryLabel('placementLocation')">
        <a-input
          v-model:value="advancedQueryForm.placementLocation"
          :placeholder="pi.queryPh('placementLocation', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('equipAdministratorId')">
      <a-form-item :label="pi.queryLabel('equipAdministratorId')">
        <TaktSelect
          v-model:value="advancedQueryForm.equipAdministratorId"
          api-url="TaktEmployeeHeaders/options"
          :placeholder="pi.queryPh('equipAdministratorId', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('equipAdministratorName')">
      <a-form-item :label="pi.queryLabel('equipAdministratorName')">
        <a-input
          v-model:value="advancedQueryForm.equipAdministratorName"
          :placeholder="pi.queryPh('equipAdministratorName', 'required')"
          show-count
          :maxlength="80"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodEquipStatus')">
      <a-form-item :label="pi.queryLabel('prodEquipStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.prodEquipStatus"
          dict-type="sys_normal_disable"
          :placeholder="pi.queryPh('prodEquipStatus', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cultureCode')">
      <a-form-item :label="pi.queryLabel('cultureCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.cultureCode"
          dict-type="sys_culture_code"
          :placeholder="pi.queryPh('cultureCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('extField')">
      <a-form-item
        name="extField"
        class="takt-form-item-ext-field"
        :label-col="{ style: { width: 'auto', maxWidth: 'none', flex: '0 0 auto' } }"
        :wrapper-col="{ style: { flex: '1 1 0', minWidth: 0 } }"
      >
        <template #label>
          <span class="takt-form-ext-field-label">
            <a-tooltip
              :title="t('common.page.entity.extfieldhint')"
              placement="top"
            >
              <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
            </a-tooltip>
            <span>{{ pi.queryLabel('extField') }}</span>
          </span>
        </template>
        <a-textarea
          v-model:value="advancedQueryForm.extField"
          :placeholder="t('common.page.form.placeholder.extfield')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('remark')">
      <a-form-item :label="pi.queryLabel('remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="pi.queryPh('remark', 'optional')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtStart')">
      <a-form-item :label="pi.queryLabel('createdAtStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtStart"
          :placeholder="pi.queryPh('createdAtStart', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtEnd')">
      <a-form-item :label="pi.queryLabel('createdAtEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtEnd"
          :placeholder="pi.queryPh('createdAtEnd', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>

    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: pi.self() })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        v-if="importVisible"
        :entity-i18n-key="PRODUCTIONEQUIPMENT_SELF_I18N_KEY"
        file-type="xlsx"
        :sheet-name="excelNames.sheet"
        :template-file-name="excelNames.fileBase"
        :download-template="handleDownloadTemplate"
        :import-file="handleImportFile"
        :max-size="10"
        :max-rows="1000"
        @success="handleImportSuccess"
      />
    </TaktModal>
    <!-- 列设置抽屉 -->
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      :id-column-key="'productionEquipmentId'"
      :action-column-key="'action'"
      entity-scope="company"
      table-mode="single"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * 生产设备主数据管理页 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mps/production-equipment
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import ProductionEquipmentForm from './components/ProductionEquipmentForm.vue'
import { getProductionEquipmentList, getProductionEquipmentById, createProductionEquipment, updateProductionEquipment, deleteProductionEquipmentById, deleteProductionEquipmentBatch, getProductionEquipmentTemplate, importProductionEquipment, exportProductionEquipment, updateProductionEquipmentStatus } from '@/api/logistics/manufacturing/mps/productionEquipment.api'
import type { ProductionEquipment, ProductionEquipmentQuery } from '@/types/logistics/manufacturing/mps/productionEquipment.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useProductionEquipmentI18n,
  PRODUCTIONEQUIPMENT_LIST_FIELDS,
  PRODUCTIONEQUIPMENT_QUERY_STRING_FIELDS,
  PRODUCTIONEQUIPMENT_QUERY_FIELDS,
  PRODUCTIONEQUIPMENT_SELF_I18N_KEY,
} from './composables/useProductionEquipmentI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useProductionEquipmentI18n()
/** 表格行类型（TaktSingleTable slot record 与 dataSource 行兼容） */
type ProductionEquipmentRowRecord = ProductionEquipment | Record<string, unknown>
/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktProductionEquipment')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<ProductionEquipment[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<ProductionEquipmentRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<ProductionEquipmentRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<ProductionEquipment> | null>(null)
/** 表单提交 loading */
const formLoading = ref(false)
/** 内嵌表单组件 ref（validate / getValues / resetFields） */
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

/** 高级查询抽屉是否打开 */
const advancedQueryVisible = ref(false)
/**
 * 是否存在任一业务查询条件（分页除外）；无参时不请求列表/导出
 * @returns {boolean}
 */
function hasAnyListQueryFilter(): boolean {
  const kw = (queryKeyword.value ?? '').trim()
  if (kw.length > 0) {
    return true
  }
  if (hasListPeriod()) {
    return true
  }
  const form = advancedQueryForm.value
  for (const key of PRODUCTIONEQUIPMENT_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.equipCategory !== undefined && form.equipCategory !== null) {
    return true
  }
  if (form.stdCycleTimeSeconds !== undefined && form.stdCycleTimeSeconds !== null) {
    return true
  }
  if (form.stdMinutesPerUnit !== undefined && form.stdMinutesPerUnit !== null) {
    return true
  }
  if (form.stdMinutesPerCycle !== undefined && form.stdMinutesPerCycle !== null) {
    return true
  }
  if (form.theoreticalSpm !== undefined && form.theoreticalSpm !== null) {
    return true
  }
  if (form.theoreticalCycleTimeSeconds !== undefined && form.theoreticalCycleTimeSeconds !== null) {
    return true
  }
  if (form.stdEquipHourlyCapacity !== undefined && form.stdEquipHourlyCapacity !== null) {
    return true
  }
  if (form.availabilityRate !== undefined && form.availabilityRate !== null) {
    return true
  }
  if (form.performanceRate !== undefined && form.performanceRate !== null) {
    return true
  }
  if (form.setupMinutes !== undefined && form.setupMinutes !== null) {
    return true
  }
  if (form.toolingChangeMinutes !== undefined && form.toolingChangeMinutes !== null) {
    return true
  }
  if (form.materialChangeMinutes !== undefined && form.materialChangeMinutes !== null) {
    return true
  }
  if (form.mtbfHours !== undefined && form.mtbfHours !== null) {
    return true
  }
  if (form.mttrHours !== undefined && form.mttrHours !== null) {
    return true
  }
  if (form.repeatabilityAccuracy !== undefined && form.repeatabilityAccuracy !== null) {
    return true
  }
  if (form.shutHeightAccuracy !== undefined && form.shutHeightAccuracy !== null) {
    return true
  }
  if (form.injectionAccuracy !== undefined && form.injectionAccuracy !== null) {
    return true
  }
  if (form.temperatureControlAccuracy !== undefined && form.temperatureControlAccuracy !== null) {
    return true
  }
  if (form.pressureControlAccuracy !== undefined && form.pressureControlAccuracy !== null) {
    return true
  }
  if (form.processCapabilityCpk !== undefined && form.processCapabilityCpk !== null) {
    return true
  }
  if (form.maxDimensionalTolerance !== undefined && form.maxDimensionalTolerance !== null) {
    return true
  }
  if (form.maxToolingWeightTon !== undefined && form.maxToolingWeightTon !== null) {
    return true
  }
  if (form.ejectionType !== undefined && form.ejectionType !== null) {
    return true
  }
  if (form.ejectionStrokeMm !== undefined && form.ejectionStrokeMm !== null) {
    return true
  }
  if (form.cavityCount !== undefined && form.cavityCount !== null) {
    return true
  }
  if (form.quickToolingChange !== undefined && form.quickToolingChange !== null) {
    return true
  }
  if (form.ratedTonnage !== undefined && form.ratedTonnage !== null) {
    return true
  }
  if (form.clampingForceKn !== undefined && form.clampingForceKn !== null) {
    return true
  }
  if (form.maxStrokeMm !== undefined && form.maxStrokeMm !== null) {
    return true
  }
  if (form.openStrokeMm !== undefined && form.openStrokeMm !== null) {
    return true
  }
  if (form.ratedVoltage !== undefined && form.ratedVoltage !== null) {
    return true
  }
  if (form.ratedPowerKw !== undefined && form.ratedPowerKw !== null) {
    return true
  }
  if (form.airConsumptionLpm !== undefined && form.airConsumptionLpm !== null) {
    return true
  }
  if (form.coolingWaterFlowLpm !== undefined && form.coolingWaterFlowLpm !== null) {
    return true
  }
  if (form.operatorCount !== undefined && form.operatorCount !== null) {
    return true
  }
  if (form.isCriticalResource !== undefined && form.isCriticalResource !== null) {
    return true
  }
  if (form.parallelCapacity !== undefined && form.parallelCapacity !== null) {
    return true
  }
  if (form.allowRushOrder !== undefined && form.allowRushOrder !== null) {
    return true
  }
  if (form.warmupMinutes !== undefined && form.warmupMinutes !== null) {
    return true
  }
  if (form.noiseLevelDb !== undefined && form.noiseLevelDb !== null) {
    return true
  }
  if (form.equipmentRunStatus !== undefined && form.equipmentRunStatus !== null) {
    return true
  }
  if (form.maintenanceIntervalHours !== undefined && form.maintenanceIntervalHours !== null) {
    return true
  }
  if (form.cumulativeRunHours !== undefined && form.cumulativeRunHours !== null) {
    return true
  }
  if (form.prodEquipStatus !== undefined && form.prodEquipStatus !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(PRODUCTIONEQUIPMENT_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof PRODUCTIONEQUIPMENT_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    equipCategory: undefined as number | undefined,
    stdCycleTimeSeconds: undefined as number | undefined,
    stdMinutesPerUnit: undefined as number | undefined,
    stdMinutesPerCycle: undefined as number | undefined,
    theoreticalSpm: undefined as number | undefined,
    theoreticalCycleTimeSeconds: undefined as number | undefined,
    stdEquipHourlyCapacity: undefined as number | undefined,
    availabilityRate: undefined as number | undefined,
    performanceRate: undefined as number | undefined,
    setupMinutes: undefined as number | undefined,
    toolingChangeMinutes: undefined as number | undefined,
    materialChangeMinutes: undefined as number | undefined,
    mtbfHours: undefined as number | undefined,
    mttrHours: undefined as number | undefined,
    repeatabilityAccuracy: undefined as number | undefined,
    shutHeightAccuracy: undefined as number | undefined,
    injectionAccuracy: undefined as number | undefined,
    temperatureControlAccuracy: undefined as number | undefined,
    pressureControlAccuracy: undefined as number | undefined,
    processCapabilityCpk: undefined as number | undefined,
    maxDimensionalTolerance: undefined as number | undefined,
    maxToolingWeightTon: undefined as number | undefined,
    ejectionType: undefined as number | undefined,
    ejectionStrokeMm: undefined as number | undefined,
    cavityCount: undefined as number | undefined,
    quickToolingChange: undefined as number | undefined,
    ratedTonnage: undefined as number | undefined,
    clampingForceKn: undefined as number | undefined,
    maxStrokeMm: undefined as number | undefined,
    openStrokeMm: undefined as number | undefined,
    ratedVoltage: undefined as number | undefined,
    ratedPowerKw: undefined as number | undefined,
    airConsumptionLpm: undefined as number | undefined,
    coolingWaterFlowLpm: undefined as number | undefined,
    operatorCount: undefined as number | undefined,
    isCriticalResource: undefined as number | undefined,
    parallelCapacity: undefined as number | undefined,
    allowRushOrder: undefined as number | undefined,
    warmupMinutes: undefined as number | undefined,
    noiseLevelDb: undefined as number | undefined,
    equipmentRunStatus: undefined as number | undefined,
    maintenanceIntervalHours: undefined as number | undefined,
    cumulativeRunHours: undefined as number | undefined,
    prodEquipStatus: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  PRODUCTIONEQUIPMENT_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
)
/** 高级查询当前可见字段 key */
const visibleQueryFieldKeys = ref<string[]>([])
/** 列设置抽屉是否打开 */
const columnSettingVisible = ref(false)
/** 导入对话框是否打开 */
const importVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([])
/** 实体主键字段名（row-key、API 路径参数） */
const entityIdName = 'productionEquipmentId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；commissioningDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 commissioningDateStart / commissioningDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'commissioningDateStart', 'commissioningDateEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()


/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {ProductionEquipmentQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<ProductionEquipmentQuery>): ProductionEquipmentQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: ProductionEquipmentQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof ProductionEquipmentQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of PRODUCTIONEQUIPMENT_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.equipCategory !== undefined && form.equipCategory !== null) {
    query.equipCategory = form.equipCategory
  }
  if (form.stdCycleTimeSeconds !== undefined && form.stdCycleTimeSeconds !== null) {
    query.stdCycleTimeSeconds = form.stdCycleTimeSeconds
  }
  if (form.stdMinutesPerUnit !== undefined && form.stdMinutesPerUnit !== null) {
    query.stdMinutesPerUnit = form.stdMinutesPerUnit
  }
  if (form.stdMinutesPerCycle !== undefined && form.stdMinutesPerCycle !== null) {
    query.stdMinutesPerCycle = form.stdMinutesPerCycle
  }
  if (form.theoreticalSpm !== undefined && form.theoreticalSpm !== null) {
    query.theoreticalSpm = form.theoreticalSpm
  }
  if (form.theoreticalCycleTimeSeconds !== undefined && form.theoreticalCycleTimeSeconds !== null) {
    query.theoreticalCycleTimeSeconds = form.theoreticalCycleTimeSeconds
  }
  if (form.stdEquipHourlyCapacity !== undefined && form.stdEquipHourlyCapacity !== null) {
    query.stdEquipHourlyCapacity = form.stdEquipHourlyCapacity
  }
  if (form.availabilityRate !== undefined && form.availabilityRate !== null) {
    query.availabilityRate = form.availabilityRate
  }
  if (form.performanceRate !== undefined && form.performanceRate !== null) {
    query.performanceRate = form.performanceRate
  }
  if (form.setupMinutes !== undefined && form.setupMinutes !== null) {
    query.setupMinutes = form.setupMinutes
  }
  if (form.toolingChangeMinutes !== undefined && form.toolingChangeMinutes !== null) {
    query.toolingChangeMinutes = form.toolingChangeMinutes
  }
  if (form.materialChangeMinutes !== undefined && form.materialChangeMinutes !== null) {
    query.materialChangeMinutes = form.materialChangeMinutes
  }
  if (form.mtbfHours !== undefined && form.mtbfHours !== null) {
    query.mtbfHours = form.mtbfHours
  }
  if (form.mttrHours !== undefined && form.mttrHours !== null) {
    query.mttrHours = form.mttrHours
  }
  if (form.repeatabilityAccuracy !== undefined && form.repeatabilityAccuracy !== null) {
    query.repeatabilityAccuracy = form.repeatabilityAccuracy
  }
  if (form.shutHeightAccuracy !== undefined && form.shutHeightAccuracy !== null) {
    query.shutHeightAccuracy = form.shutHeightAccuracy
  }
  if (form.injectionAccuracy !== undefined && form.injectionAccuracy !== null) {
    query.injectionAccuracy = form.injectionAccuracy
  }
  if (form.temperatureControlAccuracy !== undefined && form.temperatureControlAccuracy !== null) {
    query.temperatureControlAccuracy = form.temperatureControlAccuracy
  }
  if (form.pressureControlAccuracy !== undefined && form.pressureControlAccuracy !== null) {
    query.pressureControlAccuracy = form.pressureControlAccuracy
  }
  if (form.processCapabilityCpk !== undefined && form.processCapabilityCpk !== null) {
    query.processCapabilityCpk = form.processCapabilityCpk
  }
  if (form.maxDimensionalTolerance !== undefined && form.maxDimensionalTolerance !== null) {
    query.maxDimensionalTolerance = form.maxDimensionalTolerance
  }
  if (form.maxToolingWeightTon !== undefined && form.maxToolingWeightTon !== null) {
    query.maxToolingWeightTon = form.maxToolingWeightTon
  }
  if (form.ejectionType !== undefined && form.ejectionType !== null) {
    query.ejectionType = form.ejectionType
  }
  if (form.ejectionStrokeMm !== undefined && form.ejectionStrokeMm !== null) {
    query.ejectionStrokeMm = form.ejectionStrokeMm
  }
  if (form.cavityCount !== undefined && form.cavityCount !== null) {
    query.cavityCount = form.cavityCount
  }
  if (form.quickToolingChange !== undefined && form.quickToolingChange !== null) {
    query.quickToolingChange = form.quickToolingChange
  }
  if (form.ratedTonnage !== undefined && form.ratedTonnage !== null) {
    query.ratedTonnage = form.ratedTonnage
  }
  if (form.clampingForceKn !== undefined && form.clampingForceKn !== null) {
    query.clampingForceKn = form.clampingForceKn
  }
  if (form.maxStrokeMm !== undefined && form.maxStrokeMm !== null) {
    query.maxStrokeMm = form.maxStrokeMm
  }
  if (form.openStrokeMm !== undefined && form.openStrokeMm !== null) {
    query.openStrokeMm = form.openStrokeMm
  }
  if (form.ratedVoltage !== undefined && form.ratedVoltage !== null) {
    query.ratedVoltage = form.ratedVoltage
  }
  if (form.ratedPowerKw !== undefined && form.ratedPowerKw !== null) {
    query.ratedPowerKw = form.ratedPowerKw
  }
  if (form.airConsumptionLpm !== undefined && form.airConsumptionLpm !== null) {
    query.airConsumptionLpm = form.airConsumptionLpm
  }
  if (form.coolingWaterFlowLpm !== undefined && form.coolingWaterFlowLpm !== null) {
    query.coolingWaterFlowLpm = form.coolingWaterFlowLpm
  }
  if (form.operatorCount !== undefined && form.operatorCount !== null) {
    query.operatorCount = form.operatorCount
  }
  if (form.isCriticalResource !== undefined && form.isCriticalResource !== null) {
    query.isCriticalResource = form.isCriticalResource
  }
  if (form.parallelCapacity !== undefined && form.parallelCapacity !== null) {
    query.parallelCapacity = form.parallelCapacity
  }
  if (form.allowRushOrder !== undefined && form.allowRushOrder !== null) {
    query.allowRushOrder = form.allowRushOrder
  }
  if (form.warmupMinutes !== undefined && form.warmupMinutes !== null) {
    query.warmupMinutes = form.warmupMinutes
  }
  if (form.noiseLevelDb !== undefined && form.noiseLevelDb !== null) {
    query.noiseLevelDb = form.noiseLevelDb
  }
  if (form.equipmentRunStatus !== undefined && form.equipmentRunStatus !== null) {
    query.equipmentRunStatus = form.equipmentRunStatus
  }
  if (form.maintenanceIntervalHours !== undefined && form.maintenanceIntervalHours !== null) {
    query.maintenanceIntervalHours = form.maintenanceIntervalHours
  }
  if (form.cumulativeRunHours !== undefined && form.cumulativeRunHours !== null) {
    query.cumulativeRunHours = form.cumulativeRunHours
  }
  if (form.prodEquipStatus !== undefined && form.prodEquipStatus !== null) {
    query.prodEquipStatus = form.prodEquipStatus
  }
  applyListPeriod(query)
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置；无查询条件时 loadData 保持空表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  void dictLineStore.loadAllDictLineAsync()
  loadData()
})


/**
 * 构建列表标准文本列
 * @param key 列 key / dataIndex
 * @param title 列标题
 * @param options 宽度与固定列
 */
function buildProductionEquipmentListColumn(
  key: string,
  title: string,
  options?: { width?: number; fixed?: 'left' },
) {
  return {
    title,
    dataIndex: key,
    key,
    width: options?.width ?? 120,
    resizable: true,
    ellipsis: true,
    ...(options?.fixed ? { fixed: options.fixed } : {}),
  }
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  buildProductionEquipmentListColumn('productionEquipmentId', t('common.page.entity.id'), { width: 80, fixed: 'left' }),
  ...PRODUCTIONEQUIPMENT_LIST_FIELDS.map((key) => buildProductionEquipmentListColumn(key, pi.label(key))),
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:mps:production:equipment:update',
        onClick: (record: ProductionEquipmentRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:mps:production:equipment:delete',
        onClick: (record: ProductionEquipmentRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getProductionEquipmentId = (record: ProductionEquipmentRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getProductionEquipmentDictValue = (
  record: ProductionEquipmentRowRecord,
  field: string,
): string | number | undefined => {
  const value = readRecordField(record, field)
  if (value === null || value === undefined) return undefined
  if (typeof value === 'string' || typeof value === 'number') return value
  return String(value)
}

/** 将行字段/字典值转为有限 number */
const toProductionEquipmentNumber = (value: string | number | undefined | null): number => {
  if (typeof value === 'number' && Number.isFinite(value)) return value
  const num = Number(value ?? 0)
  return Number.isFinite(num) ? num : 0
}



/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: ProductionEquipmentRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: ProductionEquipmentRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getProductionEquipmentId(selecmedRow.value) === getProductionEquipmentId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: ProductionEquipmentRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: ProductionEquipmentRowRecord) => ({
  onClick: () => {
    const key = getProductionEquipmentId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getProductionEquipmentId(item)))
    selecmedRow.value = selecmedRowKeys.value.length === 1 ? (selecmedRows.value[0] ?? null) : null
    if (rowSelection.value.onChange) {
      rowSelection.value.onChange(selecmedRowKeys.value, selecmedRows.value)
    }
  }
})

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    if (!hasAnyListQueryFilter()) {
      dataSource.value = []
      total.value = 0
      return
    }
    const res = await getProductionEquipmentList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[ProductionEquipment] 加载数据失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

/** 租户/公司切换时由 bootstrap 发出 table:refresh，自动重载列表 */
useTableRefresh(loadData)

/** 快捷查询 */
function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/** 重置查询条件并刷新列表 */
function handleReset() {
  queryKeyword.value = ''
  resetListPeriod()
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/** 打开新增弹窗 */
function handleCreate() {
  formTitle.value = t('common.dialog.title.create', { entity: pi.self() })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（拉取详情，避免列表列裁剪字段） */
async function handleEdit(record: ProductionEquipmentRowRecord) {
  const id = getProductionEquipmentId(record)
  if (!id) {
    return
  }
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getProductionEquipmentById(id)
    formData.value = detail ?? ({ ...record } as Partial<ProductionEquipment>)
    formVisible.value = true
  } catch (error: unknown) {
    message.error(t('common.feedback.load.data.failed'))
  } finally {
    formLoading.value = false
  }
}

/** 工具栏编辑：打开当前单选行 */
function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: pi.self() }))
  }
}
/** 提交新增/编辑表单 */
async function handleFormSubmit() {
  const refInst = formRef.value
  if (!refInst?.validate) return
  try {
    await refInst.validate()
  } catch {
    return
  }
  formLoading.value = true
  try {
    const payload = refInst.getValues?.() ?? copyUnknownRecord(formData.value)
    const id = readRecordId(formData.value, entityIdName)
    if (id) {
      await updateProductionEquipment(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createProductionEquipment(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    loadData()
  } finally {
    formLoading.value = false
  }
}

/** 关闭新增/编辑弹窗（不提交） */
function handleFormCancel() {
  formVisible.value = false
  formData.value = null
  nextTick(() => formRef.value?.resetFields())
}
/** 打开导入对话框 */
function handleImport() {
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getProductionEquipmentTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importProductionEquipment(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()
  if (result.fail === 0 && result.success > 0) {
    setTimeout(() => { importVisible.value = false }, 2000)
  }
}

/** 关闭导入对话框 */
function handleImportCancel() {
  importVisible.value = false
}
/** 导出当前查询条件下的 Excel */
async function handleExport() {
  try {
    loading.value = true
    if (!hasAnyListQueryFilter()) {
      return
    }
    const exportMeta = await exportProductionEquipment(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const download = readExportDownload(exportMeta)
    const fileName = resolveExportDownloadFileName({
      contentDisposition: download.contentDisposition,
      contentType: download.contentType,
      fallbackBase
    })
    const blob = download.blob
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('common.feedback.export.success', { target: pi.self() }))
  } catch (error: unknown) {
    logger.error('[ProductionEquipment] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: ProductionEquipmentRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteProductionEquipmentById(id)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      loadData()
    }
  })
}
/** 批量删除选中行 */
async function handleDelete() {
  if (selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: pi.self() }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: pi.self(), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteProductionEquipmentBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      loadData()
    }
  })
}
/**
 * 行内状态切换
 * @param record 当前行
 * @param checked 是否启用
 */
async function handleProdEquipStatusChange(record: ProductionEquipmentRowRecord, checked: boolean) {
  const newVal = checked ? 1 : 0
  const oldVal = toProductionEquipmentNumber(getProductionEquipmentDictValue(record, 'prodEquipStatus'))
  const id = getProductionEquipmentId(record)
  const row = dataSource.value.find((item) => getProductionEquipmentId(item) === id)
  if (row) {
    row.prodEquipStatus = newVal
  }
  try {
    await updateProductionEquipmentStatus({ productionEquipmentId: id, prodEquipStatus: newVal })
    message.success(t('common.feedback.updated'))
    
  } catch (error: unknown) {
    if (row) {
      row.prodEquipStatus = oldVal
    }
    message.error(t('common.feedback.failed'))
  }
}
/** 打开高级查询抽屉 */
function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

/** 高级查询提交：关闭抽屉并重置分页 */
function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
}

/** 打开列设置抽屉 */
function handleColumnSetting() {
  columnSettingVisible.value = true
}

/** 列设置：更新可见列 key */
function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

/** 列设置：恢复默认可见列 */
function handleColumnSettingReset() {
  visibleColumnKeys.value = []
}

/** 刷新列表 */
function handleRefresh() {
  loadData()
}

/** 表格 change 占位 */
function handleTableChange() {}
/** 列宽拖拽回调占位 */
function handleResizeColumn() {}
/** 分页页码变更 */
function handlePaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  loadData()
}

/** 分页每页条数变更（重置到第 1 页） */
function handlePaginationSizeChange(_current: number, size: number) {
  currentPage.value = getTaktDefaultPageIndex()
  pageSize.value = size
  loadData()
}
</script>
