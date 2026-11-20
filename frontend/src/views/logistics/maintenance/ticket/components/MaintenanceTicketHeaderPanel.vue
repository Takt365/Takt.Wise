<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/maintenance/ticket/components -->
<!-- 文件名称：MaintenanceTicketHeaderPanel.vue -->
<!-- 功能描述：工厂设备实体主表实体右侧明细 maintenanceTicketHeader 独立 CRUD（按主表选中 equipmentId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="work-order-panel flex h-full min-h-0 flex-col overflow-hidden">
    <div class="mb-2 text-sm font-medium text-text">
      {{ t('entity.maintenanceticketheader._self') }}
    </div>
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleQueryReset"
    />
    <TaktToolsBar
      create-permission="logistics:maintenance:equipment:create"
      update-permission="logistics:maintenance:equipment:update"
      delete-permission="logistics:maintenance:equipment:delete"
      import-permission="logistics:maintenance:equipment:import"
      export-permission="logistics:maintenance:equipment:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-expand="false"
      :show-refresh="true"

      :show-import="true"
      :show-export="true"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :import-disabled="!hasMasterSelection"
      :export-disabled="!hasMasterSelection"
      :import-loading="loading"
      :export-loading="loading"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      :create-disabled="!hasMasterSelection"
      :update-disabled="updateDisabled"
      :delete-disabled="deleteDisabled"
      :create-loading="loading"
      :update-loading="loading"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @refresh="handleRefresh"
    />
    <div class="work-order-panel__table-wrap min-h-0 flex-1 overflow-hidden">
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :row-key="getMaintenanceTicketHeaderId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="maintenanceTicketHeaderId"
        :show-pagination="true"
        v-model:current="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        scroll-layout="headerLineLr"
        table-mode="single"
        :show-row-selection="true"
        @change="handleTableChange"
        @pagination-change="handleMasterDetailPaginationChange"
        @resize-column="handleResizeColumn"
      />
    </div>
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <MaintenanceTicketHeaderForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterEquipmentId"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-maintenance-work-order-work-order"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('ticketCode')">
      <a-form-item :label="t('entity.maintenanceticketheader.workordercode')">
        <a-input
          v-model:value="advancedQueryForm.ticketCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.workordercode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceNotificationId')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancenotificationid')">
        <a-input
          v-model:value="advancedQueryForm.maintenanceNotificationId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.maintenancenotificationid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('notificationCode')">
      <a-form-item :label="t('entity.maintenanceticketheader.notificationcode')">
        <a-input
          v-model:value="advancedQueryForm.notificationCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.notificationcode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('EquipCode')">
      <a-form-item :label="t('entity.maintenanceticketheader.EquipCode')">
        <a-input
          v-model:value="advancedQueryForm.EquipCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.EquipCode') })"
          show-count
          :maxlength="50"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('equipmentName')">
      <a-form-item :label="t('entity.maintenanceticketheader.equipmentname')">
        <a-input
          v-model:value="advancedQueryForm.equipmentName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.equipmentname') })"
          show-count
          :maxlength="200"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceCategory')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancecategory')">
        <TaktSelect
          v-model:value="advancedQueryForm.maintenanceCategory"
          dict-type="logistics_maintenance_category"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.maintenancecategory') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceType')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancetype')">
        <TaktSelect
          v-model:value="advancedQueryForm.maintenanceType"
          dict-type="logistics_maintenance_type"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.maintenancetype') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ticketStatus')">
      <a-form-item :label="t('entity.maintenanceticketheader.workorderstatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.ticketStatus"
          dict-type="sys_ticket_status"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.workorderstatus') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('priority')">
      <a-form-item :label="t('entity.maintenanceticketheader.priority')">
        <a-input-number
          v-model:value="advancedQueryForm.priority"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.priority') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('workCenter')">
      <a-form-item :label="t('entity.maintenanceticketheader.workcenter')">
        <a-input
          v-model:value="advancedQueryForm.workCenter"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.workcenter') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assignedTechnician')">
      <a-form-item :label="t('entity.maintenanceticketheader.assignedtechnician')">
        <a-input
          v-model:value="advancedQueryForm.assignedTechnician"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.assignedtechnician') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceCompany')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancecompany')">
        <a-input
          v-model:value="advancedQueryForm.maintenanceCompany"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.maintenancecompany') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('plannedStartTimeStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.plannedstarttimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.plannedStartTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.plannedstarttimestart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('plannedStartTimeEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.plannedstarttimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.plannedStartTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.plannedstarttimeend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('plannedEndTimeStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.plannedendtimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.plannedEndTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.plannedendtimestart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('plannedEndTimeEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.plannedendtimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.plannedEndTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.plannedendtimeend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualStartTimeStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.actualstarttimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualStartTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.actualstarttimestart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualStartTimeEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.actualstarttimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualStartTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.actualstarttimeend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualEndTimeStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.actualendtimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualEndTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.actualendtimestart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualEndTimeEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.actualendtimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualEndTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.actualendtimeend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('faultDescription')">
      <a-form-item :label="t('entity.maintenanceticketheader.faultdescription')">
        <a-textarea
          v-model:value="advancedQueryForm.faultDescription"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.maintenanceticketheader.faultdescription') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceContent')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancecontent')">
        <a-textarea
          v-model:value="advancedQueryForm.maintenanceContent"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.maintenanceticketheader.maintenancecontent') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('solution')">
      <a-form-item :label="t('entity.maintenanceticketheader.solution')">
        <a-input
          v-model:value="advancedQueryForm.solution"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.solution') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costCenterId')">
      <a-form-item :label="t('entity.maintenanceticketheader.costcenterid')">
        <a-input
          v-model:value="advancedQueryForm.costCenterId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.costcenterid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costCenterCode')">
      <a-form-item :label="t('entity.maintenanceticketheader.costcentercode')">
        <a-input
          v-model:value="advancedQueryForm.costCenterCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.costcentercode') })"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costElementId')">
      <a-form-item :label="t('entity.maintenanceticketheader.costelementid')">
        <a-input
          v-model:value="advancedQueryForm.costElementId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.costelementid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costElementCode')">
      <a-form-item :label="t('entity.maintenanceticketheader.costelementcode')">
        <a-input
          v-model:value="advancedQueryForm.costElementCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.costelementcode') })"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalMaterialCost')">
      <a-form-item :label="t('entity.maintenanceticketheader.totalmaterialcost')">
        <a-input-number
          v-model:value="advancedQueryForm.totalMaterialCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.totalmaterialcost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalLaborCost')">
      <a-form-item :label="t('entity.maintenanceticketheader.totallaborcost')">
        <a-input-number
          v-model:value="advancedQueryForm.totalLaborCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.totallaborcost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalOtherCost')">
      <a-form-item :label="t('entity.maintenanceticketheader.totalothercost')">
        <a-input-number
          v-model:value="advancedQueryForm.totalOtherCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.totalothercost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalCost')">
      <a-form-item :label="t('entity.maintenanceticketheader.totalcost')">
        <a-input-number
          v-model:value="advancedQueryForm.totalCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.totalcost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('settlementStatus')">
      <a-form-item :label="t('entity.maintenanceticketheader.settlementstatus')">
        <a-input-number
          v-model:value="advancedQueryForm.settlementStatus"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.settlementstatus') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('settlementTimeStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.settlementtimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.settlementTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.settlementtimestart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('settlementTimeEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.settlementtimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.settlementTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.settlementtimeend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('completedAtStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.completedatstart')">
        <a-input
          v-model:value="advancedQueryForm.completedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.completedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('completedAtEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.completedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.completedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.completedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('acceptedBy')">
      <a-form-item :label="t('entity.maintenanceticketheader.acceptedby')">
        <a-input
          v-model:value="advancedQueryForm.acceptedBy"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.acceptedby') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('acceptedAtStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.acceptedatstart')">
        <a-input
          v-model:value="advancedQueryForm.acceptedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.acceptedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('acceptedAtEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.acceptedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.acceptedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.acceptedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceResult')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenanceresult')">
        <a-input-number
          v-model:value="advancedQueryForm.maintenanceResult"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.maintenanceresult') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('nextMaintenanceDateStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.nextmaintenancedatestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.nextMaintenanceDateStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.nextmaintenancedatestart') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('nextMaintenanceDateEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.nextmaintenancedateend')">
        <a-date-picker
          v-model:value="advancedQueryForm.nextMaintenanceDateEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.nextmaintenancedateend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceCycleDays')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancecycledays')">
        <a-input-number
          v-model:value="advancedQueryForm.maintenanceCycleDays"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.maintenancecycledays') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceImages')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenanceimages')">
        <a-input
          v-model:value="advancedQueryForm.maintenanceImages"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.maintenanceimages') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('maintenanceDocuments')">
      <a-form-item :label="t('entity.maintenanceticketheader.maintenancedocuments')">
        <a-input
          v-model:value="advancedQueryForm.maintenanceDocuments"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.maintenancedocuments') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('acceptedSummary')">
      <a-form-item :label="t('entity.maintenanceticketheader.acceptedsummary')">
        <a-input
          v-model:value="advancedQueryForm.acceptedSummary"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.acceptedsummary') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isHistoryArchived')">
      <a-form-item :label="t('entity.maintenanceticketheader.ishistoryarchived')">
        <TaktSelect
          v-model:value="advancedQueryForm.isHistoryArchived"
          dict-type="sys_yes_no"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.ishistoryarchived') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvalStatus')">
      <a-form-item :label="t('entity.maintenanceticketheader.approvalstatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.approvalStatus"
          dict-type="sys_approval_status"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.approvalstatus') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('initiatorId')">
      <a-form-item :label="t('entity.maintenanceticketheader.initiatorid')">
        <a-input
          v-model:value="advancedQueryForm.initiatorId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.initiatorid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('initiatedAtStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.initiatedatstart')">
        <a-input
          v-model:value="advancedQueryForm.initiatedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.initiatedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('initiatedAtEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.initiatedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.initiatedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.initiatedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvedBy')">
      <a-form-item :label="t('entity.maintenanceticketheader.approvedby')">
        <a-input
          v-model:value="advancedQueryForm.approvedBy"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.approvedby') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvedAtStart')">
      <a-form-item :label="t('entity.maintenanceticketheader.approvedatstart')">
        <a-input
          v-model:value="advancedQueryForm.approvedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.approvedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvedAtEnd')">
      <a-form-item :label="t('entity.maintenanceticketheader.approvedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.approvedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenanceticketheader.approvedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('flowInstanceId')">
      <a-form-item :label="t('entity.maintenanceticketheader.flowinstanceid')">
        <a-input
          v-model:value="advancedQueryForm.flowInstanceId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenanceticketheader.flowinstanceid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtStart')">
      <a-form-item :label="t('common.page.entity.createdatstart')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('common.page.entity.createdatstart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtEnd')">
      <a-form-item :label="t('common.page.entity.createdatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('common.page.entity.createdatend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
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
            <span>{{ t('common.page.entity.extfield') }}</span>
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
      <a-form-item :label="t('common.page.entity.remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.maintenanceticketheader._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.maintenanceticketheader._self"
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
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      id-column-key="maintenanceTicketHeaderId"
      action-column-key="action"
      entity-scope="company"
      table-mode="single"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * Takt工厂设备实体子表 maintenanceTicketHeader 右栏面板
 * @module views/logistics/maintenance/ticket/components
 */
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import MaintenanceTicketHeaderForm from './MaintenanceTicketHeaderForm.vue'
import { useEquipmentMasterContext } from '../composables/useEquipmentMasterContext'
import {
  getMaintenanceTicketHeaderList,
  getMaintenanceTicketHeaderById,
  createMaintenanceTicketHeader,
  updateMaintenanceTicketHeader,
  deleteMaintenanceTicketHeaderById,
  deleteMaintenanceTicketHeaderBatch,
  getMaintenanceTicketHeaderTemplate,
  importMaintenanceTicketHeader,
  exportMaintenanceTicketHeader,
} from '@/api/logistics/maintenance/ticket.api'
import type { MaintenanceTicketHeader, MaintenanceTicketHeaderQuery } from '@/types/logistics/maintenance/ticket.types'

const { t } = useI18n()
const { selecmedMasterRow } = useEquipmentMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktMaintenanceTicketHeader')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.maintenanceticketheader._self') }),
)

const loading = ref(false)
const dataSource = ref<MaintenanceTicketHeader[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')
const selecmedRow = ref<MaintenanceTicketHeader | null>(null)
const selecmedRows = ref<MaintenanceTicketHeader[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<MaintenanceTicketHeader>>({})
const formLoading = ref(false)
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

const advancedQueryVisible = ref(false)
const advancedQueryForm = ref({
  plantCode: '',
  ticketCode: '',
  maintenanceNotificationId: '',
  notificationCode: '',
  EquipCode: '',
  equipmentName: '',
  maintenanceCategory: undefined as number | undefined,
  maintenanceType: undefined as number | undefined,
  ticketStatus: undefined as number | undefined,
  priority: undefined as number | undefined,
  workCenter: '',
  assignedTechnician: '',
  maintenanceCompany: '',
  plannedStartTimeStart: '',
  plannedStartTimeEnd: '',
  plannedEndTimeStart: '',
  plannedEndTimeEnd: '',
  actualStartTimeStart: '',
  actualStartTimeEnd: '',
  actualEndTimeStart: '',
  actualEndTimeEnd: '',
  faultDescription: '',
  maintenanceContent: '',
  solution: '',
  costCenterId: '',
  costCenterCode: '',
  costElementId: '',
  costElementCode: '',
  totalMaterialCost: undefined as number | undefined,
  totalLaborCost: undefined as number | undefined,
  totalOtherCost: undefined as number | undefined,
  totalCost: undefined as number | undefined,
  settlementStatus: undefined as number | undefined,
  settlementTimeStart: '',
  settlementTimeEnd: '',
  completedAtStart: '',
  completedAtEnd: '',
  acceptedBy: '',
  acceptedAtStart: '',
  acceptedAtEnd: '',
  maintenanceResult: undefined as number | undefined,
  nextMaintenanceDateStart: '',
  nextMaintenanceDateEnd: '',
  maintenanceCycleDays: undefined as number | undefined,
  maintenanceImages: '',
  maintenanceDocuments: '',
  acceptedSummary: '',
  isHistoryArchived: undefined as number | undefined,
  approvalStatus: undefined as number | undefined,
  initiatorId: '',
  initiatedAtStart: '',
  initiatedAtEnd: '',
  approvedBy: '',
  approvedAtStart: '',
  approvedAtEnd: '',
  flowInstanceId: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() => [
  { key: 'ticketCode', label: t('entity.maintenanceticketheader.workordercode') },
  { key: 'maintenanceNotificationId', label: t('entity.maintenanceticketheader.maintenancenotificationid') },
  { key: 'notificationCode', label: t('entity.maintenanceticketheader.notificationcode') },
  { key: 'EquipCode', label: t('entity.maintenanceticketheader.EquipCode') },
  { key: 'equipmentName', label: t('entity.maintenanceticketheader.equipmentname') },
  { key: 'maintenanceCategory', label: t('entity.maintenanceticketheader.maintenancecategory') },
  { key: 'maintenanceType', label: t('entity.maintenanceticketheader.maintenancetype') },
  { key: 'ticketStatus', label: t('entity.maintenanceticketheader.workorderstatus') },
  { key: 'priority', label: t('entity.maintenanceticketheader.priority') },
  { key: 'workCenter', label: t('entity.maintenanceticketheader.workcenter') },
  { key: 'assignedTechnician', label: t('entity.maintenanceticketheader.assignedtechnician') },
  { key: 'maintenanceCompany', label: t('entity.maintenanceticketheader.maintenancecompany') },
  { key: 'plannedStartTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.plannedstarttime')) },
  { key: 'plannedStartTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.plannedstarttime')) },
  { key: 'plannedEndTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.plannedendtime')) },
  { key: 'plannedEndTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.plannedendtime')) },
  { key: 'actualStartTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.actualstarttime')) },
  { key: 'actualStartTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.actualstarttime')) },
  { key: 'actualEndTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.actualendtime')) },
  { key: 'actualEndTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.actualendtime')) },
  { key: 'faultDescription', label: t('entity.maintenanceticketheader.faultdescription') },
  { key: 'maintenanceContent', label: t('entity.maintenanceticketheader.maintenancecontent') },
  { key: 'solution', label: t('entity.maintenanceticketheader.solution') },
  { key: 'costCenterId', label: t('entity.maintenanceticketheader.costcenterid') },
  { key: 'costCenterCode', label: t('entity.maintenanceticketheader.costcentercode') },
  { key: 'costElementId', label: t('entity.maintenanceticketheader.costelementid') },
  { key: 'costElementCode', label: t('entity.maintenanceticketheader.costelementcode') },
  { key: 'totalMaterialCost', label: t('entity.maintenanceticketheader.totalmaterialcost') },
  { key: 'totalLaborCost', label: t('entity.maintenanceticketheader.totallaborcost') },
  { key: 'totalOtherCost', label: t('entity.maintenanceticketheader.totalothercost') },
  { key: 'totalCost', label: t('entity.maintenanceticketheader.totalcost') },
  { key: 'settlementStatus', label: t('entity.maintenanceticketheader.settlementstatus') },
  { key: 'settlementTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.settlementtime')) },
  { key: 'settlementTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.settlementtime')) },
  { key: 'completedAtStart', label: t('entity.maintenanceticketheader.completedatstart') },
  { key: 'completedAtEnd', label: t('entity.maintenanceticketheader.completedatend') },
  { key: 'acceptedBy', label: t('entity.maintenanceticketheader.acceptedby') },
  { key: 'acceptedAtStart', label: t('entity.maintenanceticketheader.acceptedatstart') },
  { key: 'acceptedAtEnd', label: t('entity.maintenanceticketheader.acceptedatend') },
  { key: 'maintenanceResult', label: t('entity.maintenanceticketheader.maintenanceresult') },
  { key: 'nextMaintenanceDateStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.nextmaintenancedate')) },
  { key: 'nextMaintenanceDateEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.maintenanceticketheader.nextmaintenancedate')) },
  { key: 'maintenanceCycleDays', label: t('entity.maintenanceticketheader.maintenancecycledays') },
  { key: 'maintenanceImages', label: t('entity.maintenanceticketheader.maintenanceimages') },
  { key: 'maintenanceDocuments', label: t('entity.maintenanceticketheader.maintenancedocuments') },
  { key: 'acceptedSummary', label: t('entity.maintenanceticketheader.acceptedsummary') },
  { key: 'isHistoryArchived', label: t('entity.maintenanceticketheader.ishistoryarchived') },
  { key: 'approvalStatus', label: t('entity.maintenanceticketheader.approvalstatus') },
  { key: 'initiatorId', label: t('entity.maintenanceticketheader.initiatorid') },
  { key: 'initiatedAtStart', label: t('entity.maintenanceticketheader.initiatedatstart') },
  { key: 'initiatedAtEnd', label: t('entity.maintenanceticketheader.initiatedatend') },
  { key: 'approvedBy', label: t('entity.maintenanceticketheader.approvedby') },
  { key: 'approvedAtStart', label: t('entity.maintenanceticketheader.approvedatstart') },
  { key: 'approvedAtEnd', label: t('entity.maintenanceticketheader.approvedatend') },
  { key: 'flowInstanceId', label: t('entity.maintenanceticketheader.flowinstanceid') },
  { key: 'createdAtStart', label: t('common.page.entity.createdatstart') },
  { key: 'createdAtEnd', label: t('common.page.entity.createdatend') },
  { key: 'extField', label: t('common.page.entity.extfield') },
  { key: 'remark', label: t('common.page.entity.remark') }])

/**
 * 高级查询字段标签
 * @param key 字段 key
 */
function fieldLabel(key: string): string {
  return queryFieldsMeta.value.find((f) => f.key === key)?.label ?? key
}

function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = {
  plantCode: '',
  ticketCode: '',
  maintenanceNotificationId: '',
  notificationCode: '',
  EquipCode: '',
  equipmentName: '',
  maintenanceCategory: undefined as number | undefined,
  maintenanceType: undefined as number | undefined,
  ticketStatus: undefined as number | undefined,
  priority: undefined as number | undefined,
  workCenter: '',
  assignedTechnician: '',
  maintenanceCompany: '',
  plannedStartTimeStart: '',
  plannedStartTimeEnd: '',
  plannedEndTimeStart: '',
  plannedEndTimeEnd: '',
  actualStartTimeStart: '',
  actualStartTimeEnd: '',
  actualEndTimeStart: '',
  actualEndTimeEnd: '',
  faultDescription: '',
  maintenanceContent: '',
  solution: '',
  costCenterId: '',
  costCenterCode: '',
  costElementId: '',
  costElementCode: '',
  totalMaterialCost: undefined as number | undefined,
  totalLaborCost: undefined as number | undefined,
  totalOtherCost: undefined as number | undefined,
  totalCost: undefined as number | undefined,
  settlementStatus: undefined as number | undefined,
  settlementTimeStart: '',
  settlementTimeEnd: '',
  completedAtStart: '',
  completedAtEnd: '',
  acceptedBy: '',
  acceptedAtStart: '',
  acceptedAtEnd: '',
  maintenanceResult: undefined as number | undefined,
  nextMaintenanceDateStart: '',
  nextMaintenanceDateEnd: '',
  maintenanceCycleDays: undefined as number | undefined,
  maintenanceImages: '',
  maintenanceDocuments: '',
  acceptedSummary: '',
  isHistoryArchived: undefined as number | undefined,
  approvalStatus: undefined as number | undefined,
  initiatorId: '',
  initiatedAtStart: '',
  initiatedAtEnd: '',
  approvedBy: '',
  approvedAtStart: '',
  approvedAtEnd: '',
  flowInstanceId: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
}
const columnSettingVisible = ref(false)
const visibleColumnKeys = ref<string[]>([])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = []
}
const importVisible = ref(false)

const entityIdName = 'maintenanceTicketHeaderId'
const hasMasterSelection = computed(() => !!selecmedMasterRow.value?.equipmentId)
const masterEquipmentId = computed(() => selecmedMasterRow.value?.equipmentId ?? '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getMaintenanceTicketHeaderId(record: MaintenanceTicketHeader | Record<string, unknown>): string {
  return String((record as MaintenanceTicketHeader)?.[entityIdName] ?? '')
}

function getMaintenanceTicketHeaderField(record: MaintenanceTicketHeader | Record<string, unknown>, field: string): unknown {
  return (record as MaintenanceTicketHeader)?.[field as keyof MaintenanceTicketHeader]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'maintenanceTicketHeaderId',
    key: 'maintenanceTicketHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'maintenanceTicketHeaderId') ?? ''),
  },
  {
    title: t('common.page.entity.plantcode'),
    dataIndex: 'plantCode',
    key: 'plantCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'plantCode') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.workordercode'),
    dataIndex: 'ticketCode',
    key: 'ticketCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'ticketCode') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.maintenancenotificationid'),
    dataIndex: 'maintenanceNotificationId',
    key: 'maintenanceNotificationId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'maintenanceNotificationId') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.notificationcode'),
    dataIndex: 'notificationCode',
    key: 'notificationCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'notificationCode') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.EquipCode'),
    dataIndex: 'EquipCode',
    key: 'EquipCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'EquipCode') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.equipmentname'),
    dataIndex: 'equipmentName',
    key: 'equipmentName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'equipmentName') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.maintenancecategory'),
    dataIndex: 'maintenanceCategory',
    key: 'maintenanceCategory',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'maintenanceCategory') ?? ''),
  },
  {
    title: t('entity.maintenanceticketheader.maintenancetype'),
    dataIndex: 'maintenanceType',
    key: 'maintenanceType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: MaintenanceTicketHeader }) =>
      String(getMaintenanceTicketHeaderField(record, 'maintenanceType') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:maintenance:equipment:update',
        onClick: (record: MaintenanceTicketHeader) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:maintenance:equipment:delete',
        onClick: (record: MaintenanceTicketHeader) => void handleDeleteOne(record),
      }],
  })])

const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: MaintenanceTicketHeader[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: MaintenanceTicketHeader, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (getMaintenanceTicketHeaderId(selecmedRow.value) === getMaintenanceTicketHeaderId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: MaintenanceTicketHeader[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: MaintenanceTicketHeader) {
  const key = getMaintenanceTicketHeaderId(record)
  return {
    onClick: () => {
      selecmedRowKeys.value = [key]
      selecmedRows.value = [record]
      selecmedRow.value = record
    },
    class: selecmedRowKeys.value.includes(key)
      ? 'takt-header-line-table-row-selecmed cursor-pointer'
      : 'cursor-pointer',
  }
}

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {MaintenanceTicketHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<MaintenanceTicketHeaderQuery>): MaintenanceTicketHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: MaintenanceTicketHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    equipmentId: masterEquipmentId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof MaintenanceTicketHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  assignTrimmed('plantCode', form.plantCode)
  assignTrimmed('ticketCode', form.ticketCode)
  assignTrimmed('maintenanceNotificationId', form.maintenanceNotificationId)
  assignTrimmed('notificationCode', form.notificationCode)
  assignTrimmed('EquipCode', form.EquipCode)
  assignTrimmed('equipmentName', form.equipmentName)
  if (form.maintenanceCategory !== undefined && form.maintenanceCategory !== null) {
    query.maintenanceCategory = form.maintenanceCategory
  }
  if (form.maintenanceType !== undefined && form.maintenanceType !== null) {
    query.maintenanceType = form.maintenanceType
  }
  if (form.ticketStatus !== undefined && form.ticketStatus !== null) {
    query.ticketStatus = form.ticketStatus
  }
  if (form.priority !== undefined && form.priority !== null) {
    query.priority = form.priority
  }
  assignTrimmed('workCenter', form.workCenter)
  assignTrimmed('assignedTechnician', form.assignedTechnician)
  assignTrimmed('maintenanceCompany', form.maintenanceCompany)
  assignTrimmed('plannedStartTimeStart', form.plannedStartTimeStart)
  assignTrimmed('plannedStartTimeEnd', form.plannedStartTimeEnd)
  assignTrimmed('plannedEndTimeStart', form.plannedEndTimeStart)
  assignTrimmed('plannedEndTimeEnd', form.plannedEndTimeEnd)
  assignTrimmed('actualStartTimeStart', form.actualStartTimeStart)
  assignTrimmed('actualStartTimeEnd', form.actualStartTimeEnd)
  assignTrimmed('actualEndTimeStart', form.actualEndTimeStart)
  assignTrimmed('actualEndTimeEnd', form.actualEndTimeEnd)
  assignTrimmed('faultDescription', form.faultDescription)
  assignTrimmed('maintenanceContent', form.maintenanceContent)
  assignTrimmed('solution', form.solution)
  assignTrimmed('costCenterId', form.costCenterId)
  assignTrimmed('costCenterCode', form.costCenterCode)
  assignTrimmed('costElementId', form.costElementId)
  assignTrimmed('costElementCode', form.costElementCode)
  if (form.totalMaterialCost !== undefined && form.totalMaterialCost !== null) {
    query.totalMaterialCost = form.totalMaterialCost
  }
  if (form.totalLaborCost !== undefined && form.totalLaborCost !== null) {
    query.totalLaborCost = form.totalLaborCost
  }
  if (form.totalOtherCost !== undefined && form.totalOtherCost !== null) {
    query.totalOtherCost = form.totalOtherCost
  }
  if (form.totalCost !== undefined && form.totalCost !== null) {
    query.totalCost = form.totalCost
  }
  if (form.settlementStatus !== undefined && form.settlementStatus !== null) {
    query.settlementStatus = form.settlementStatus
  }
  assignTrimmed('settlementTimeStart', form.settlementTimeStart)
  assignTrimmed('settlementTimeEnd', form.settlementTimeEnd)
  assignTrimmed('completedAtStart', form.completedAtStart)
  assignTrimmed('completedAtEnd', form.completedAtEnd)
  assignTrimmed('acceptedBy', form.acceptedBy)
  assignTrimmed('acceptedAtStart', form.acceptedAtStart)
  assignTrimmed('acceptedAtEnd', form.acceptedAtEnd)
  if (form.maintenanceResult !== undefined && form.maintenanceResult !== null) {
    query.maintenanceResult = form.maintenanceResult
  }
  assignTrimmed('nextMaintenanceDateStart', form.nextMaintenanceDateStart)
  assignTrimmed('nextMaintenanceDateEnd', form.nextMaintenanceDateEnd)
  if (form.maintenanceCycleDays !== undefined && form.maintenanceCycleDays !== null) {
    query.maintenanceCycleDays = form.maintenanceCycleDays
  }
  assignTrimmed('maintenanceImages', form.maintenanceImages)
  assignTrimmed('maintenanceDocuments', form.maintenanceDocuments)
  assignTrimmed('acceptedSummary', form.acceptedSummary)
  if (form.isHistoryArchived !== undefined && form.isHistoryArchived !== null) {
    query.isHistoryArchived = form.isHistoryArchived
  }
  if (form.approvalStatus !== undefined && form.approvalStatus !== null) {
    query.approvalStatus = form.approvalStatus
  }
  assignTrimmed('initiatorId', form.initiatorId)
  assignTrimmed('initiatedAtStart', form.initiatedAtStart)
  assignTrimmed('initiatedAtEnd', form.initiatedAtEnd)
  assignTrimmed('approvedBy', form.approvedBy)
  assignTrimmed('approvedAtStart', form.approvedAtStart)
  assignTrimmed('approvedAtEnd', form.approvedAtEnd)
  assignTrimmed('flowInstanceId', form.flowInstanceId)
  assignTrimmed('createdAtStart', form.createdAtStart)
  assignTrimmed('createdAtEnd', form.createdAtEnd)
  assignTrimmed('extField', form.extField)
  assignTrimmed('remark', form.remark)
  return query
}

async function loadData() {
  if (!hasMasterSelection.value) {
    dataSource.value = []
    total.value = 0
    selecmedRowKeys.value = []
    selecmedRows.value = []
    selecmedRow.value = null
    return
  }
  loading.value = true
  try {
    const res = await getMaintenanceTicketHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.load.data.failed'))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

function reload() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

/** 主表选中变更时自动加载子表 */
watch(masterEquipmentId, () => {
  reload()
}, { immediate: true })

/** 租户/公司切换时刷新子表 */
useTableRefresh(loadData)

function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleQueryReset() {
  queryKeyword.value = ''
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleCreate() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.maintenanceticketheader._self') })
  formData.value = {}
  formVisible.value = true
}

async function handleEdit(record: MaintenanceTicketHeader) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.maintenanceticketheader._self') })
  formLoading.value = true
  try {
    const detail = await getMaintenanceTicketHeaderById(getMaintenanceTicketHeaderId(record))
    formData.value = detail ? { ...detail } : { ...record }
    formVisible.value = true
  } finally {
    formLoading.value = false
  }
}

function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.edit'),
      entity: t('entity.maintenanceticketheader._self'),
    }))
  }
}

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
    const payload = refInst.getValues?.()
    const id = formData.value?.maintenanceTicketHeaderId
    if (id) {
      await updateMaintenanceTicketHeader(id, payload)
      message.success(t('common.feedback.updated', { target: t('entity.maintenanceticketheader._self') }))
    } else {
      await createMaintenanceTicketHeader(payload)
      message.success(t('common.feedback.created', { target: t('entity.maintenanceticketheader._self') }))
    }
    formVisible.value = false
    await loadData()
  } finally {
    formLoading.value = false
  }
}

function handleFormCancel() {
  formVisible.value = false
}

async function handleDeleteOne(record: MaintenanceTicketHeader) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: t('entity.maintenanceticketheader._self'),
      name: t('common.tip.this.target', { target: t('entity.maintenanceticketheader._self') }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteMaintenanceTicketHeaderById(getMaintenanceTicketHeaderId(record))
      message.success(t('common.feedback.deleted', { target: t('entity.maintenanceticketheader._self') }))
      await loadData()
    },
  })
}

async function handleDelete() {
  if (!hasMasterSelection.value || selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: t('entity.maintenanceticketheader._self'),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: t('entity.maintenanceticketheader._self'),
      count: selecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = selecmedRows.value.map((r) => getMaintenanceTicketHeaderId(r)).filter(Boolean)
      await deleteMaintenanceTicketHeaderBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.maintenanceticketheader._self') }))
      await loadData()
    },
  })
}

function handleRefresh() {
  void loadData()
}

function handleImport() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  importVisible.value = true
}

async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getMaintenanceTicketHeaderTemplate(sheetName, fileName)
  return (res as { data?: Blob }).data ?? (res as Blob)
}

async function handleImportFile(
  file: File,
  sheetName?: string,
): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importMaintenanceTicketHeader(file, sheetName)
}

function handleImportSuccess(result: { success: number; fail: number; errors: string[] }) {
  void loadData()
  if (result.fail === 0) {
    setTimeout(() => {
      importVisible.value = false
    }, 2000)
  }
}

function handleImportCancel() {
  importVisible.value = false
}
async function handleExport() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  try {
    loading.value = true
    const exportMeta = await exportMaintenanceTicketHeader(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const fileName = resolveExportDownloadFileName({
      contentDisposition: (exportMeta as { contentDisposition?: string | null }).contentDisposition ?? null,
      contentType: (exportMeta as { contentType?: string | null }).contentType ?? null,
      fallbackBase,
    })
    const blob = (exportMeta as { blob?: Blob }).blob ?? (exportMeta as Blob)
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('common.feedback.export.success', { target: t('entity.maintenanceticketheader._self') }))
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.export.failed', { target: t('entity.maintenanceticketheader._self') }))
  } finally {
    loading.value = false
  }
}
function handleTableChange() {}

function handleResizeColumn() {}

/**
 * 主子表内嵌分页变更
 * @param page 页码
 * @param size 每页条数
 */
function handleMasterDetailPaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  void loadData()
}

defineExpose({ reload, loadData })
</script>
